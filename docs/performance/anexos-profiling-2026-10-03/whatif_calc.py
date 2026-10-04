"""What-if: frame-time statistics if every slow frame (>= 33.3 ms) that belongs to a 0.2 s chain
lasted as long as the median frame. Also the frame decomposition by band.
Usage: python whatif_calc.py [profiling_dir]
"""
import csv, statistics as st, sys

BASE = (sys.argv[1] if len(sys.argv) > 1 else "D:/SPT/BepInEx/profiling").rstrip("/") + "/"
SLOW_MS, WAIT_S = 33.3, 0.2


def pct(v, p):
    v = sorted(v)
    return v[min(len(v) - 1, int(round(p / 100 * (len(v) - 1))))]


for cap in ["2026-10-03_214722", "2026-10-03_215021"]:
    rows = list(csv.DictReader(open(BASE + cap + "/frames.csv", encoding="utf-8-sig")))
    ts = [float(r["TimestampSeconds"]) for r in rows]; fm = [float(r["FrameMs"]) for r in rows]; mm = [float(r["ManagedProfiledMs"]) for r in rows]
    n = len(fm); med = st.median(fm)
    slow = [i for i in range(n) if fm[i] >= SLOW_MS]
    chained = set()
    # a slow frame is "chained" if another slow frame sits 0.195-0.225 s before or after it
    for i in slow:
        if any(0.195 <= abs(ts[j] - ts[i]) <= 0.225 for j in slow if j != i):
            chained.add(i)
    wi = [med if i in chained else fm[i] for i in range(n)]
    print("=====", cap)
    print("  frames lentos: %d | em cadeia de 0,2 s: %d | fora de cadeia: %d" % (len(slow), len(chained), len(slow) - len(chained)))
    print("  hoje:        FPS medio %5.1f | mediana %5.1f ms | p95 %5.1f | p99 %5.1f ms (%4.1f FPS) | tempo em frames lentos de cadeia %4.1f%%" % (n / (sum(fm) / 1000), med, pct(fm, 95), pct(fm, 99), 1000 / pct(fm, 99), 100 * sum(fm[i] for i in chained) / sum(fm)))
    print("  sem cadeias: FPS medio %5.1f | mediana %5.1f ms | p95 %5.1f | p99 %5.1f ms (%4.1f FPS)" % (n / (sum(wi) / 1000), st.median(wi), pct(wi, 95), pct(wi, 99), 1000 / pct(wi, 99)))
    print("  faixa (ms)      frames   %tempo   medido(ms)  nao medido(ms)")
    for lo, hi in [(0, 16.7), (16.7, 33.3), (33.3, 50), (50, 100), (100, 1e9)]:
        sel = [i for i in range(n) if lo <= fm[i] < hi]
        if sel:
            print("  %5.1f-%-7s %6d   %5.1f   %8.2f   %10.2f" % (lo, "inf" if hi > 1e8 else hi, len(sel), 100 * sum(fm[i] for i in sel) / sum(fm), st.mean(mm[i] for i in sel), st.mean(fm[i] - mm[i] for i in sel)))
