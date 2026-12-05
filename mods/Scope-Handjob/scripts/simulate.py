"""Repeats Scope Handjob's part choice (ScopeTargets.ForModePart / Tag) and pose lookup (PoseStore.Find) over the
real 4.0 game models, for every sight item whose model has a built-in pose (colour variants included).
usage: python -P simulate.py <poses.json> <items.json> <StreamingAssets/Windows root>"""
import sys, os, json, UnityPy

poses_path, items_path, sa_root = sys.argv[1:4]
data = json.load(open(poses_path, encoding='utf-8'))
POSES, LINKS = data['Poses'], data['Links']
items = json.load(open(items_path, encoding='utf-8'))

MAGNIFIER = ["g33", "magnifier", "cover", "mount_arm", "mount_pivot"]
LEVER = ["switch", "lever", "selection arm"]
STILL = ["glass", "linza", "lens", "reticle", "camera"]
COLOURS = ["_tan", "_fde", "_black", "_blk", "_od", "_olive", "_sand", "_grey", "_gray", "_white", "_green", "_ranger"]

def model_name(s):
    if not s: return s
    s = s.replace("(Clone)", "").strip().lower()
    changed = True
    while changed:
        changed = False
        for suf in COLOURS:
            sp = " " + suf[1:]
            f = suf if s.endswith(suf) else sp if s.endswith(sp) else None
            if f is None or len(s) <= len(f): continue
            s = s[:-len(f)].rstrip(); changed = True
    return s

def matches(name, keys): return any(k.lower() in name.lower() for k in keys)
def low_lod(n): return any(x in n.upper() for x in ("LOD1", "LOD2", "LOD3"))

class Node:
    def __init__(s, name): s.name, s.children, s.parent, s.mesh_size, s.renderer_on, s.scale, s.comps = name, [], None, None, True, (1, 1, 1), {}
    def walk(s):
        yield s
        for c in s.children: yield from c.walk()
    def descendants(s):
        for c in s.children: yield from c.walk()

def load(bundle):
    env = UnityPy.load(bundle)
    by_id = {o.path_id: o for o in env.objects}
    go_node, tr_node = {}, {}
    for o in env.objects:
        if o.type.name == "GameObject":
            g = o.read(); go_node[o.path_id] = Node(g.m_Name)
    for o in env.objects:
        if o.type.name in ("Transform", "RectTransform"):
            t = o.read(); n = go_node.get(t.m_GameObject.path_id)
            if n is None: continue
            tr_node[o.path_id] = (n, t)
            sc = t.m_LocalScale; n.scale = (sc.x, sc.y, sc.z)
    for pid, (n, t) in tr_node.items():
        for c in t.m_Children:
            cn = tr_node.get(c.path_id)
            if cn: n.children.append(cn[0]); cn[0].parent = n
    roots = [n for n, t in tr_node.values() if n.parent is None]
    for o in env.objects:
        tn = o.type.name
        if tn not in ("MeshFilter", "MeshRenderer", "MonoBehaviour"): continue
        try:
            if tn == "MonoBehaviour":
                tt = o.read_typetree(); n = go_node.get(tt["m_GameObject"]["m_PathID"])
                if n is None: continue
                if "ScopeSwitcher" in tt:
                    sw = tr_node.get(tt["ScopeSwitcher"]["m_PathID"])
                    n.comps["zoom"] = sw[0].name if sw else None
                if "_scopeModeInfos" in tt:
                    order = []
                    for info in tt["_scopeModeInfos"]:
                        g = go_node.get(info["ModeGameObject"]["m_PathID"]); order.append(g)
                    n.comps["cache"] = order
            elif tn == "MeshFilter":
                mf = o.read(); n = go_node.get(mf.m_GameObject.path_id)
                m = mf.m_Mesh
                if n is None or m.path_id == 0: continue
                mo = by_id.get(m.path_id) if m.file_id == 0 else None
                if mo is None: n.mesh_size = (0.0, 0); continue
                mesh = mo.read(); e = mesh.m_LocalAABB.m_Extent
                n.mesh_size = ((2 * e.x, 2 * e.y, 2 * e.z), getattr(mesh.m_VertexData, "m_VertexCount", 0))
            else:
                r = o.read(); n = go_node.get(r.m_GameObject.path_id)
                if n is not None: n.renderer_on = bool(getattr(r, "m_Enabled", True))
        except Exception:
            pass
    return roots

def lossy(n):
    sx = sy = sz = 1.0
    while n is not None:
        sx, sy, sz = sx * n.scale[0], sy * n.scale[1], sz * n.scale[2]; n = n.parent
    return (sx, sy, sz)

def find_named(parent, keys):
    for t in parent.descendants():
        if matches(t.name, keys): return t
    return None

def mode_holder(root):
    q = [root]
    while q:
        t = q.pop(0)
        if any(c.name.lower().startswith("mode_") for c in t.children): return t
        q += [c for c in t.children if not c.name.lower().startswith("mode_")]
    return None

def in_mode(t, root):
    while t is not None and t is not root:
        if t.name.lower().startswith("mode_"): return True
        t = t.parent
    return False

def body_mesh(root):
    for shown in (True, False):
        best, big = None, -1
        for f in root.walk():
            if not f.mesh_size or not f.mesh_size[0]: continue
            n = f.name.lower()
            if "glass" in n or "linza" in n or "lens" in n or low_lod(f.name) or in_mode(f, root): continue
            if shown and not f.renderer_on: continue
            s, ls = f.mesh_size[0], lossy(f)
            size = sum((s[i] * ls[i]) ** 2 for i in range(3))
            if size > big: big, best = size, f
        if best: return best
    return None

def choose(root):
    """Returns (kind, filed part, alternates, note) as Tag() would file it."""
    zoom = None
    for t in root.walk():
        if "zoom" in t.comps: zoom = t.comps["zoom"]; break
    if zoom is not None or any("zoom" in t.comps for t in root.walk()):
        return ("knob", zoom or "(sem ScopeSwitcher: centro da lente)", [], "")
    cache = next((t.comps["cache"] for t in root.walk() if "cache" in t.comps), None)
    modes = mode_holder(root)
    if modes is None:
        if cache is not None and len(cache) < 2: return ("nada", None, [], "menos de 2 modos")
        b = body_mesh(root)
        return ("botão", b.name if b else None, [], "")
    mode_list = [c for c in modes.children if c.name.lower().startswith("mode_")]
    if not mode_list: return ("nada", None, [], "")
    # Any mode works as the current one for the filing key; try the first one shown in the hierarchy.
    current = mode_list[0]
    mag = find_named(current, MAGNIFIER)
    if mag is not None:
        home = None
        for m in mode_list:
            home = find_named(m, MAGNIFIER)
            if home: break
        others = [find_named(m, MAGNIFIER) for m in mode_list if m is not current]
        if any(others): return ("magnificador", home.name, [], "")
    lever = find_named(current, LEVER)
    if lever is not None:
        order = [g for g in (cache or []) if g is not None] or mode_list
        levers = [find_named(m, LEVER) for m in order]
        if any(l is None for l in levers): levers = [find_named(m, LEVER) for m in mode_list]
        levers = [l for l in levers if l]
        return ("alavanca", levers[0].name, [l.name for l in levers[1:]], "")
    # Moving part: a mesh in the current mode whose twin (same base name, same vertex count) sits elsewhere.
    def base(n):
        s = n
        while "." in s and s.rsplit(".", 1)[1].isdigit(): s = s.rsplit(".", 1)[0]
        return s
    for mine in current.descendants():
        if not mine.mesh_size or matches(mine.name, STILL) or low_lod(mine.name): continue
        found, moves = [], False
        for other in mode_list:
            if other is current: found.append(mine); continue
            for th in other.descendants():
                if th.mesh_size and base(th.name) == base(mine.name) and th.mesh_size[1] == mine.mesh_size[1]:
                    found.append(th); moves = True; break  # position check not simulated
        if moves: return ("parte móvel", mine.name, [f.name for f in found if f is not mine], "posição não simulada")
    b = body_mesh(root)
    return ("botão", b.name if b else None, [], "")

def get(key): return POSES.get(key)
def linked(key): return LINKS.get(key) or key

def find(template, scope_name, kind, part, alts):
    if part is None: return None, "sem peça"
    prefix = template + "|"
    k = linked(prefix + part + "|Left")
    if get(k): return k, "chave direta" + (" (via Links)" if k != prefix + part + "|Left" else "")
    for a in alts:
        if get(prefix + a + "|Left"): return prefix + a + "|Left", "outra alavanca"
    model = model_name(scope_name)
    for p in [part] + alts:
        for ek, ev in POSES.items():
            if model_name(ev.get("Scope")) == model and ek.endswith("|" + p + "|Left"):
                return ek, "variante de cor"
    return None, "NÃO ACHA"

# Bundles named by models that have a pose (pose template's prefab, or the pose's Scope name).
pose_models = set()
for k, v in POSES.items():
    pose_models.add(model_name(v.get("Scope")))
    it = items.get(k.split("|")[0])
    if it: pose_models.add(model_name(os.path.basename(it["_props"]["Prefab"]["path"])[:-7]))
for k in LINKS:
    it = items.get(k.split("|")[0])
    if it: pose_models.add(model_name(os.path.basename(it["_props"]["Prefab"]["path"])[:-7]))

rows, cache = [], {}
for tid, it in items.items():
    props = it.get("_props") or {}
    path = (props.get("Prefab") or {}).get("path", "")
    if not path.endswith(".bundle"): continue
    scope = os.path.basename(path)[:-7]
    if model_name(scope) not in pose_models: continue
    full = os.path.join(sa_root, path)
    if not os.path.exists(full): rows.append((it["_name"], tid, "-", "-", "bundle ausente", "")); continue
    if full not in cache:
        roots = load(full); cache[full] = choose(roots[0]) if roots else ("erro", None, [], "")
    kind, part, alts, note = cache[full]
    key, how = find(tid, scope, kind, part, alts)
    rows.append((it["_name"], tid, kind, part, how, note))

for r in sorted(rows, key=lambda r: (r[4] != "NÃO ACHA", r[0])):
    print(" | ".join(str(x) for x in r))
print("total", len(rows), "nao acha", sum(1 for r in rows if r[4] == "NÃO ACHA"))
