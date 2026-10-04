"""Checks of numbers quoted in the report: active bots, pair counts, StanceManager cost today vs August,
frame time with the physics step on vs off, and the top self-time methods on the main thread.
Usage: python verify_calc.py [profiling_dir]
"""
import csv, os, statistics as st, sys
from collections import defaultdict

BASE = (sys.argv[1] if len(sys.argv) > 1 else "D:/SPT/BepInEx/profiling").rstrip("/") + "/"


def methods(cap):
    rows = list(csv.DictReader(open(BASE + cap + "/methods.csv", encoding="utf-8-sig")))
    return [r for r in rows if r["ThreadId"] == "1"]


def per_frame(rows, typ, meth, col="CallsPerFrame"):
    return sum(float(r[col]) for r in rows if r["DeclaringType"] == typ and r["Method"] == meth)


for cap in ["2026-10-03_214722", "2026-10-03_215021"]:
    m = methods(cap)
    print("=====", cap)
    for typ, meth in [("BotStandBy", "Update"), ("AICoreLayerClass`1", "Update"), ("PlayerDataExtensions", "Update"), ("EnemyPartsClass", "Update"),
                      ("EnemyPartDataClass", "Update"), ("Player", "FixedUpdate"), ("BotOwner", "FixedUpdate"), ("GameWorldUnityTickListener", "FixedUpdate"),
                      ("DismemberedLimbScaler", "LateUpdate")]:
        print("   %-28s.%-12s chamadas/frame %8.2f   self ms/frame %.4f" % (typ, meth, per_frame(m, typ, meth), per_frame(m, typ, meth, "SelfPerFrameMs")))
    bots = per_frame(m, "BotStandBy", "Update")
    m1 = per_frame(m, "GameWorldUnityTickListener", "Update", "InclusivePerFrameMs")
    m2 = per_frame(m, "BotStateManager", "Update", "InclusivePerFrameMs")
    m6 = per_frame(m, "RaycastResult", "Update", "SelfPerFrameMs")
    print("   metodos que crescem com bots, com tudo o que chamam: M1 %.3f + M2 %.3f + raios do SAIN %.3f = %.2f ms/frame | por bot ativo: %.3f ms" % (m1, m2, m6, m1 + m2 + m6, (m1 + m2 + m6) / bots))
    print("   pares bot x inimigo do SAIN: %.0f = %.3f x N^2 (N = %d bots ativos)" % (per_frame(m, "EnemyPartsClass", "Update"), per_frame(m, "EnemyPartsClass", "Update") / bots ** 2, bots))
    tot = sum(float(r["SelfPerFrameMs"]) for r in m)
    print("   total self medido na thread principal: %.2f ms/frame" % tot)
    # physics step on/off per 250 ms bucket (SyncTransformsClass.Update self > 0.5 ms per call on average)
    fr = list(csv.DictReader(open(BASE + cap + "/frames.csv", encoding="utf-8-sig")))
    on = set()
    for r in csv.DictReader(open(BASE + cap + "/timeline.csv", encoding="utf-8-sig")):
        if r["ThreadId"] == "1" and r["Method"] == "SyncTransformsClass.Update" and float(r["Calls"]) and float(r["SelfMs"]) / float(r["Calls"]) > 0.5:
            on.add(int(r["BucketIndex"]))
    f_on = [float(r["FrameMs"]) for r in fr if int(float(r["TimestampSeconds"]) / 0.25) in on and float(r["FrameMs"]) < 33.3]
    f_off = [float(r["FrameMs"]) for r in fr if int(float(r["TimestampSeconds"]) / 0.25) not in on and float(r["FrameMs"]) < 33.3]
    print("   janelas de 250 ms com passo de fisica ligado: %d de 120 | frame normal mediano: ligado %s ms, desligado %.1f ms" % (len(on), ("%.1f" % st.median(f_on)) if f_on else "-", st.median(f_off)))

print("===== StanceManager.Update por captura (self ms/frame)")
seen = set()
for cap in sorted(os.listdir(BASE)):
    p = BASE + cap + "/methods.csv"
    if not os.path.exists(p):
        continue
    m = methods(cap)
    key = (len(m), round(sum(float(r["SelfTotalMs"]) for r in m), 1))
    if key in seen:
        continue
    seen.add(key)
    s = [r for r in m if r["DeclaringType"] == "StanceManager" and r["Method"] == "Update"]
    print("   %s  %s" % (cap, ", ".join("%s v%s: %.4f ms/frame (max %.2f ms)" % (r["PluginName"], r["PluginVersion"], float(r["SelfPerFrameMs"]), float(r["MaxSelfMs"])) for r in s) or "nao aparece"))
