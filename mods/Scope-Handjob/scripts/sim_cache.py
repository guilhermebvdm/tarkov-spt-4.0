import sys, os
sys.argv = [sys.argv[0], sys.argv[1], sys.argv[2], sys.argv[3], sys.argv[4]]
cache_root = sys.argv.pop()
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "simulate.py"), encoding="utf-8").read().split("# Bundles named by models")[0])
models = {model_name(v.get("Scope")): v.get("Scope") for v in POSES.values()}
hits = []
for d, _, fs in os.walk(cache_root):
    for f in fs:
        if not f.endswith(".bundle"): continue
        p = os.path.join(d, f)
        try:
            roots = load(p)
        except Exception:
            continue
        for r in roots:
            m = model_name(r.name)
            if m in models:
                kind, part, alts, note = choose(r)
                key, how = find("?", r.name, kind, part, alts)
                hits.append((r.name, os.path.relpath(p, cache_root), kind, part, how, note))
for h in sorted(hits): print(" | ".join(str(x) for x in h))
print("achadas", len(hits), "de", len(models), "modelos com pose")
