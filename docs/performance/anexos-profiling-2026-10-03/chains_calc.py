"""Splits the slow frames of a capture into chains that follow the timing model
"next chain frame = first frame that starts >= 0.2 s of game time after the previous one of the chain".
Game time is the frame time clamped to 83.33 ms, which is how WaitForSeconds counts after a long frame.
More than one simultaneous chain means more than one 0.2 s wait loop running.
Usage: python chains_calc.py [profiling_dir]
"""
import csv, statistics as st, sys

BASE = (sys.argv[1] if len(sys.argv) > 1 else "D:/SPT/BepInEx/profiling").rstrip("/") + "/"
SLOW_MS, WAIT_S, TOL = 33.3, 0.2, 1  # TOL: frames of tolerance around the predicted frame
EXTRA_MS = 12.0    # a chain frame costs at least this much more than the median frame
MAX_DT_MS = 83.33  # game time advances at most 5 physics steps (5/60 s) per frame, so a longer frame stretches the wait

for cap in ["2026-10-03_214722", "2026-10-03_215021"]:
    rows = list(csv.DictReader(open(BASE + cap + "/frames.csv", encoding="utf-8-sig")))
    ts = [float(r["TimestampSeconds"]) for r in rows]; fm = [float(r["FrameMs"]) for r in rows]
    n = len(ts); med = st.median(fm)
    slow = [i for i in range(n) if fm[i] - med >= EXTRA_MS]
    gt = [0.0]  # game time at the start of each frame
    for f in fm[:-1]:
        gt.append(gt[-1] + min(f, MAX_DT_MS) / 1000)
    chains = []  # each: list of frame indexes
    for i in slow:
        placed = False
        for c in chains:
            a = c[-1]
            j = next((k for k in range(a + 1, n) if gt[k] >= gt[a] + WAIT_S), None)
            if j is not None and abs(j - i) <= TOL:
                c.append(i); placed = True; break
        if not placed:
            chains.append([i])
    long_chains = [c for c in chains if len(c) >= 4]
    lone = sum(len(c) for c in chains if len(c) < 4)
    print("=====", cap, "| frames com excesso >= 12 ms:", len(slow), "| em cadeias de >=4:", sum(len(c) for c in long_chains), "| fora de cadeia:", lone)
    for c in long_chains:
        ex = [fm[i] - med for i in c]
        print("   cadeia %6.2f s -> %6.2f s  (%5.2f s)  %3d frames de cadeia  excesso mediano %5.1f ms  (min %5.1f  max %5.1f)  ultimo %5.1f ms = %.2f x a mediana" % (ts[c[0]], ts[c[-1]], ts[c[-1]] - ts[c[0]], len(c), st.median(ex), min(ex), max(ex), ex[-1], ex[-1] / st.median(ex)))
    odd = [i for c in chains if len(c) < 4 for i in c]
    print("   frames com excesso fora de cadeia (t, ms):", [(round(ts[i], 2), round(fm[i])) for i in odd])
