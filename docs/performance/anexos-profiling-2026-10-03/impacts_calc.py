"""Tests "a slow-frame chain starts ~2.7 s after a bullet impact".
Per 250 ms bucket, marks HollywoodFX.BulletKinetics.Update (runs once per bullet impact) and
EftBulletClass.Update (bullet in flight), next to the first slow frame of each chain.
Usage: python impacts_calc.py [profiling_dir]
"""
import csv, sys
from collections import defaultdict

BASE = (sys.argv[1] if len(sys.argv) > 1 else "D:/SPT/BepInEx/profiling").rstrip("/") + "/"
CHAIN_STARTS = {"2026-10-03_214722": [2.84, 12.96, 16.33, 27.30], "2026-10-03_215021": [12.21, 23.58]}
IMPACT, FLIGHT = "HollywoodFX.BulletKinetics.Update", "EftBulletClass.Update"

for cap, starts in CHAIN_STARTS.items():
    per = defaultdict(lambda: defaultdict(float))
    for r in csv.DictReader(open(BASE + cap + "/timeline.csv", encoding="utf-8-sig")):
        if r["ThreadId"] == "1" and r["Method"] in (IMPACT, FLIGHT):
            per[int(r["BucketIndex"])][r["Method"]] += float(r["Calls"])
    line = "".join("I" if per[b][IMPACT] else ("b" if per[b][FLIGHT] else ".") for b in range(120))
    print("=====", cap, "| 1 caractere = 250 ms; I = impacto de bala, b = bala em voo, . = nada")
    for s in range(0, 120, 40):
        print("  %5.1f s  %s" % (s * 0.25, line[s:s + 40]))
    print("  baldes com impacto: %d de 120" % sum(1 for b in range(120) if per[b][IMPACT]))
    for st in starts:
        want = st - 2.7
        b0 = int(want / 0.25)
        hits = [round(b * 0.25, 2) for b in range(max(0, b0 - 1), b0 + 2) if per[b][IMPACT]]
        print("  cadeia inicia em %5.2f s -> impacto esperado em ~%5.2f s | baldes com impacto em +-250 ms: %s" % (st, want, hits))
