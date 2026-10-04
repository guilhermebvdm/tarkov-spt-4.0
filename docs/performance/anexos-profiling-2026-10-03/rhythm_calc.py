"""Slow-frame rhythm analysis for the SPT Runtime Profiler captures of 2026-10-03.

Reads frames.csv of each capture and reports: frame-time distribution, share of
frame time the profiler instrumented, slow-frame (>= 33.3 ms) intervals, bursts,
and a test of the "wait 0.2 s, re-armed in the slow frame" timing model.
Usage: python rhythm_calc.py [profiling_dir]   (default D:/SPT/BepInEx/profiling)
Writes rhythm-series.json next to this script.
"""
import csv, hashlib, json, os, statistics as st, sys
from collections import Counter

BASE = (sys.argv[1] if len(sys.argv) > 1 else "D:/SPT/BepInEx/profiling").rstrip("/") + "/"
TODAY = ["2026-10-03_214722", "2026-10-03_215021"]
SLOW_MS = 33.3
WAIT_S = 0.2


def pct(values, p):
    v = sorted(values)
    return v[min(len(v) - 1, int(round(p / 100 * (len(v) - 1))))]


def load(cap):
    rows = list(csv.DictReader(open(BASE + cap + "/frames.csv", encoding="utf-8-sig")))
    return ([float(r["TimestampSeconds"]) for r in rows], [float(r["FrameMs"]) for r in rows],
            [float(r["ManagedProfiledMs"]) for r in rows])


def bursts(ts, slow_idx, gap=0.45):
    out, cur = [], [slow_idx[0]]
    for a, b in zip(slow_idx, slow_idx[1:]):
        if ts[b] - ts[a] <= gap:
            cur.append(b)
        else:
            out.append(cur); cur = [b]
    out.append(cur)
    return [c for c in out if len(c) >= 5]


out = {}
for cap in TODAY:
    ts, fm, mm = load(cap)
    n = len(fm); med = st.median(fm)
    # FrameMs of row i == timestamp[i+1] - timestamp[i] ? (which frame owns the duration)
    d_next = [abs((ts[i + 1] - ts[i]) * 1000 - fm[i]) for i in range(n - 1)]
    d_prev = [abs((ts[i] - ts[i - 1]) * 1000 - fm[i]) for i in range(1, n)]
    slow = [i for i, f in enumerate(fm) if f >= SLOW_MS]
    dt = [ts[b] - ts[a] for a, b in zip(slow, slow[1:])]
    in02 = sum(1 for d in dt if 0.195 <= d <= 0.225)
    bs = bursts(ts, slow)
    inb = set()
    for b in bs:
        inb.update(range(b[0], b[-1] + 1))
    t_in = sum(fm[i] for i in inb) / 1000; t_out = sum(fm) / 1000 - t_in
    # model: coroutine resumes in slow frame i, waits >= 0.2 s of game time -> next resume is the first
    # frame j with ts[j] >= ts[i] + 0.2. Variant "same": the cost lands in the resume frame.
    # Variant "next": the cost lands in the frame after the resume frame.
    hit_same = hit_next = total = 0
    for b in bs:
        for a, c in zip(b, b[1:]):
            if ts[c] - ts[a] > 0.3:
                continue
            total += 1
            j = next(k for k in range(a + 1, n) if ts[k] >= ts[a] + WAIT_S)
            hit_same += (j == c)
            # resume frame r = a-1 (cost one frame later): next resume = first k with ts[k] >= ts[a-1]+0.2, cost at k+1
            j2 = next(k for k in range(a, n) if ts[k] >= ts[a - 1] + WAIT_S) + 1
            hit_next += (j2 == c)
    print("=====", cap)
    print(" frames %d  fps medio %.1f  mediana %.1f ms  p95 %.1f  p99 %.1f  max %.1f" % (n, n / (sum(fm) / 1000), med, pct(fm, 95), pct(fm, 99), max(fm)))
    print(" FrameMs[i] vs ts[i+1]-ts[i]: erro mediano %.3f ms | vs ts[i]-ts[i-1]: erro mediano %.3f ms" % (st.median(d_next), st.median(d_prev)))
    print(" tempo instrumentado: %.1f%% do tempo de frame" % (100 * sum(mm) / sum(fm)))
    print(" frames lentos (>=%.1f ms): %d = %.1f%% dos frames, %.1f%% do tempo" % (SLOW_MS, len(slow), 100 * len(slow) / n, 100 * sum(fm[i] for i in slow) / sum(fm)))
    print(" intervalos entre frames lentos: %d, dos quais %d entre 0,195 e 0,225 s; mediana %.4f s; media dos que estao na faixa %.4f s" % (len(dt), in02, st.median(dt), st.mean([d for d in dt if 0.195 <= d <= 0.225])))
    print(" rajadas (>=5 frames lentos com intervalo <=0,45 s):")
    for b in bs:
        dur = ts[b[-1]] - ts[b[0]]
        print("   %.2f s -> %.2f s  duracao %.2f s  %d frames lentos  taxa %.2f/s  frame lento mediano %.1f ms  instrumentado mediano %.1f ms" % (ts[b[0]], ts[b[-1]], dur, len(b), (len(b) - 1) / dur, st.median(fm[i] for i in b), st.median(mm[i] for i in b)))
    print(" FPS dentro das rajadas %.1f | fora %.1f" % (len(inb) / t_in, (n - len(inb)) / t_out))
    nb = [f for i, f in enumerate(fm) if i not in inb]
    print(" frame mediano fora das rajadas %.1f ms | frames normais dentro das rajadas %.1f ms" % (st.median(nb), st.median(fm[i] for i in inb if fm[i] < SLOW_MS)))
    print(" modelo 'espera 0,2 s rearmada no frame lento': %d pares; proximo frame lento = previsto em %d (custo no frame da retomada) | %d (custo no frame seguinte)" % (total, hit_same, hit_next))
    exc = [fm[i] - med for i in slow]
    print(" excesso do frame lento sobre a mediana: p10 %.1f  p50 %.1f  p90 %.1f ms" % (pct(exc, 10), pct(exc, 50), pct(exc, 90)))
    out[cap] = {"ts": [round(t, 4) for t in ts], "frameMs": [round(f, 2) for f in fm], "managedMs": [round(m, 2) for m in mm],
                "bursts": [[round(ts[b[0]], 2), round(ts[b[-1]], 2), len(b)] for b in bs],
                "intervals": [round(d, 4) for d in dt], "median": med}

print("===== capturas de agosto: conjuntos distintos (md5 de frames.csv)")
seen = {}
for cap in sorted(os.listdir(BASE)):
    p = BASE + cap + "/frames.csv"
    if cap.startswith("2026-08") and os.path.exists(p):
        h = hashlib.md5(open(p, "rb").read()).hexdigest()
        seen.setdefault(h, []).append(cap)
for h, caps in seen.items():
    ts, fm, mm = load(caps[0]); med = st.median(fm)
    slow = [i for i, f in enumerate(fm) if f >= SLOW_MS]
    dt = [ts[b] - ts[a] for a, b in zip(slow, slow[1:])]
    print("  %s  (%d pasta(s): %s)  frames %d  mediana %.1f ms  frames lentos %d  intervalos 0,195-0,225 s: %d" % (h[:8], len(caps), ", ".join(c[11:] for c in caps), len(fm), med, len(slow), sum(1 for d in dt if 0.195 <= d <= 0.225)))
json.dump(out, open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "rhythm-series.json"), "w"))
