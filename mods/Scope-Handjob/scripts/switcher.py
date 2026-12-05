import sys, os, UnityPy
root = sys.argv[1]
for scope in sys.argv[2:]:
    p = None
    for d, _, fs in os.walk(root):
        if scope + '.bundle' in fs: p = os.path.join(d, scope + '.bundle'); break
    if not p: print(f"{scope}: sem bundle"); continue
    env = UnityPy.load(p); out = []
    for o in env.objects:
        if o.type.name != 'MonoBehaviour': continue
        try:
            tt = o.read_typetree()
        except Exception as e:
            continue
        if 'ScopeSwitcher' in tt:
            ref = tt['ScopeSwitcher']; pid = ref.get('m_PathID')
            name = '?'
            for o2 in env.objects:
                if o2.path_id == pid:
                    try: name = o2.read().m_GameObject.read().m_Name
                    except Exception: pass
            out.append(name)
    print(f"{scope}: ScopeSwitcher = {out}")
