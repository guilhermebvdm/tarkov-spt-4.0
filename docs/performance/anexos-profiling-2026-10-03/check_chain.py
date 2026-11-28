"""Answers one question about a profiler capture: is there a chain of frames 0.2 s apart?

Usage:
  python check_chain.py                 -> checks the newest capture folder
  python check_chain.py <capture_dir>   -> checks that folder (the one that contains frames.csv)
  python check_chain.py --all           -> one line per capture folder
The profiling root defaults to D:/SPT/BepInEx/profiling (override with the SPT_PROFILING_DIR env var).
"""
import csv, os, re, statistics as st, sys

ROOT = os.environ.get("SPT_PROFILING_DIR", "D:/SPT/BepInEx/profiling")
SLOW_MS, WAIT_S = 33.3, 0.2
MIN_CHAIN = 8      # frames in a row that count as a chain
MIN_SHORT = 3      # frames in a row that count as a short chain (may also happen by chance in a busy capture)
EXTRA_MS = 12.0    # a chain frame costs at least this much more than the median frame
MAX_DT_MS = 83.33  # game time advances at most 5 physics steps per frame


def chains(path):
    rows = list(csv.DictReader(open(os.path.join(path, "frames.csv"), encoding="utf-8-sig")))
    ts = [float(r["TimestampSeconds"]) for r in rows]; fm = [float(r["FrameMs"]) for r in rows]
    n = len(ts); med = st.median(fm)
    slow = [i for i in range(n) if fm[i] >= SLOW_MS]
    cand = [i for i in range(n) if fm[i] - med >= EXTRA_MS]
    gt = [0.0]  # game time at the start of each frame
    for f in fm[:-1]:
        gt.append(gt[-1] + min(f, MAX_DT_MS) / 1000)
    found = []
    for i in cand:
        for c in found:
            a = c[-1]
            j = next((k for k in range(a + 1, n) if gt[k] >= gt[a] + WAIT_S), None)
            if j is not None and abs(j - i) <= 1:
                c.append(i); break
        else:
            found.append([i])
    long_cs = [c for c in found if len(c) >= MIN_CHAIN]
    short_cs = [c for c in found if MIN_SHORT <= len(c) < MIN_CHAIN]
    return ts, fm, med, slow, long_cs, short_cs


def timeline_marks(path):
    """Start seconds of the 250 ms buckets with a bullet in flight; buckets with the physics step on; bucket count."""
    shots, physics_on, buckets = set(), 0, set()
    try:
        for r in csv.DictReader(open(os.path.join(path, "timeline.csv"), encoding="utf-8-sig")):
            buckets.add(r["BucketIndex"])
            if r["ThreadId"] != "1" or not float(r["Calls"]):
                continue
            if r["Method"] == "EftBulletClass.Update":
                shots.add(int(r["BucketIndex"]) * 0.25)
            elif r["Method"] == "SyncTransformsClass.Update" and float(r["SelfMs"]) / float(r["Calls"]) > 0.5:
                physics_on += 1
    except Exception:
        return None, 0, 0
    return sorted(shots), physics_on, len(buckets)


def diagnostics(path):
    try:
        head = open(os.path.join(path, "capture.json"), encoding="utf-8-sig").read(4000)
        diag = {k: int(v) for k, v in re.findall(r'"(droppedEntries|droppedFramePackets|stackMismatches)":\s*(\d+)', head)}
        ok = diag.get("droppedEntries", 0) == 0 and diag.get("stackMismatches", 0) == 0
        return "%s -> %s" % (diag, "OK" if ok else "ha registros descartados; anote na ficha (frames.csv continua completo)")
    except Exception as e:
        return "nao foi possivel ler capture.json (%s)" % e


def verdict(long_cs, short_cs):
    return "CADEIA: SIM" if long_cs else ("CADEIA CURTA" if short_cs else "CADEIA: NAO")


def one_line(path):
    ts, fm, med, slow, long_cs, short_cs = chains(path)
    name = os.path.basename(os.path.normpath(path))
    print("%s  %-12s  cadeias: %d  curtas: %d  frames lentos: %3d  FPS medio %.1f" % (name, verdict(long_cs, short_cs), len(long_cs), len(short_cs), len(slow), len(fm) / (sum(fm) / 1000)))


def report(path):
    ts, fm, med, slow, long_cs, short_cs = chains(path)
    shots, physics_on, buckets = timeline_marks(path)
    name = os.path.basename(os.path.normpath(path))
    print("Captura: %s" % name)
    print("Diagnostico do profiler: %s" % diagnostics(path))
    print("Frames: %d | FPS medio: %.1f | frame mediano: %.1f ms | frames lentos (>= %.1f ms): %d" % (len(fm), len(fm) / (sum(fm) / 1000), med, SLOW_MS, len(slow)))
    if shots is not None:
        print("Bala em voo nas janelas que comecam em: %s%s" % (", ".join("%.2f s" % t for t in shots[:12]) or "nenhuma", " ..." if len(shots) > 12 else ""))
        print("Passo de fisica do jogo ligado em %d de %d janelas de 250 ms" % (physics_on, buckets))

    def lines(group):
        for c in group:
            extra = [fm[i] - med for i in c]
            before = [t for t in (shots or []) if t <= ts[c[0]]]
            after = (" | %.1f s depois da bala em voo mais recente" % (ts[c[0]] - before[-1])) if before else ""
            print("  de %5.2f s a %5.2f s | %2d frames de cadeia | duracao %.2f s | custo mediano: +%.0f ms | ultimo: +%.0f ms%s" % (ts[c[0]], ts[c[-1]], len(c), ts[c[-1]] - ts[c[0]], st.median(extra), extra[-1], after))

    print("RESULTADO: %s" % verdict(long_cs, short_cs))
    if long_cs:
        lines(long_cs)
        print("Previsto pela causa apontada no relatorio: ~2,5 s depois do tiro, 1 frame da retomada e 38 conferencias em ~7,7 s, a ultima maior. 30 ou mais frames de cadeia confirmam.")
    elif short_cs:
        lines(short_cs)
        print("Sequencia de %d a %d frames. O codigo preve 3 conferencias quando o objeto atingido esta perto do chao; numa captura com combate, 3 em sequencia tambem acontecem por acaso. Anote na ficha." % (MIN_SHORT, MIN_CHAIN - 1))
    else:
        print("Nenhuma sequencia de %d ou mais frames separados por 0,2 s e pelo menos %.0f ms acima do frame mediano." % (MIN_SHORT, EXTRA_MS))
        if physics_on and shots:
            print("Houve tiro e o passo de fisica ficou ligado em parte da captura: a rotina que liga a fisica do alvo pode ter rodado sem iniciar cadeia. Anote na ficha.")


def captures():
    return sorted(d for d in os.listdir(ROOT) if os.path.exists(os.path.join(ROOT, d, "frames.csv")))


args = sys.argv[1:]
if args and args[0] == "--all":
    for d in captures():
        one_line(os.path.join(ROOT, d))
elif args:
    report(args[0])
else:
    report(os.path.join(ROOT, captures()[-1]))
