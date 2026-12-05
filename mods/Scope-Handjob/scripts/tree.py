import sys, UnityPy
env = UnityPy.load(sys.argv[1])
gos = {}
for obj in env.objects:
    if obj.type.name == "Transform":
        t = obj.read()
        gos[obj.path_id] = t
def name(t):
    try: return t.m_GameObject.read().m_Name
    except Exception: return "?"
roots = [t for t in gos.values() if not t.m_Father or t.m_Father.path_id == 0]
def walk(t, d):
    if d > int(sys.argv[2] if len(sys.argv) > 2 else 6): return
    print("  " * d + name(t))
    for c in t.m_Children:
        try: walk(c.read(), d + 1)
        except Exception as e: print("  " * (d+1) + "<err>")
for r in roots: walk(r, 0)
