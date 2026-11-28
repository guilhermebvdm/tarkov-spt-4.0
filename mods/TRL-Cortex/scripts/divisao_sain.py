r"""Distribui os arquivos .cs do SAIN original pelos blocos da reanálise e prova que nenhum ficou de fora.

Uso: python -I divisao_sain.py [--listas PASTA]   (com --listas grava S<nn>-lista-arquivos.txt por bloco)
Regras: a primeira regra que casa vence; caminhos relativos a mods/SAIN/original, com barra normal.
"""
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
FONTE = os.path.join(RAIZ, "mods", "SAIN", "original")

# (bloco, regex do caminho)
REGRAS = [
    # S01 — entrada, registro no BigBrain, liga/desliga, interop, servidor
    ("S01", r"^SAIN/SAINPlugin\.cs$|^SAIN/Plugin/|^SAIN/Interop/|^SAIN/Interfaces\.cs$|^SAINServerMod/|^SAIN/Properties/|^SAIN/GlobalSuppressions\.cs$"),
    # S02 — componentes, ciclo de vida do bot, ativação, limite de IA, jobs
    ("S02", r"^SAIN/Components/(BotComponent|BotComponentBase|PlayerComponent|GameWorldComponent|BotManagerComponent|ISPlayer)\.cs$"
            r"|^SAIN/Classes/Bot/(BotBase|SAINActivationClass|SAINAILimit|SAINNotLooking|BotGlobalEventsClass|OperationResult)\.cs$"
            r"|^SAIN/Classes/BotManager/(Jobs/|BotManagerBase|BotSpawnController)|^SAIN/Classes/PlayerManager/(?!Doors/)|^SAIN/Types/|^SAIN/Classes/(ExpirableBool|PlayerTransformClass)\.cs$|^SAIN/Patches/GameWorld/"),
    # S03 — camadas BigBrain (o que roda em cada momento)
    ("S03", r"^SAIN/Layers/"),
    # S09 — decisão de combate
    ("S09", r"^SAIN/Classes/Bot/(Decision/|Info/|CurrentTargetClass)"),
    # S04 — visão e luz
    ("S04", r"^SAIN/Classes/Bot/Sense/(?!Hearing/)|^SAIN/Classes/Bot/EnemyClasses/Vision/|^SAIN/Patches/VisionPatches\.cs$|^SAIN/Patches/Aim/"
            r"|^SAIN/Classes/Player/(BodyPartsClass|LightDetectionClass|FlashLightClass|PartDictionary|DeviceMode|Equipment/)"),
    # S05 — audição e som
    ("S05", r"^SAIN/Classes/Bot/Sense/Hearing/|^SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing|^SAIN/Classes/BotManager/BotHearingClass|^SAIN/Patches/HearingPatches\.cs$|^SAIN/Patches/BotHearing/"
            r"|^SAIN/Classes/Player/(PlayerSoundController|AISoundData|SoundEvent|PlayerAISoundPlayer)|^SAIN/Helpers/SAINSoundTypeHandler"),
    # S06 — estado por inimigo
    ("S06", r"^SAIN/Classes/Bot/(EnemyClasses|EnemyControllers)/"),
    # S07 — cobertura
    ("S07", r"^SAIN/Classes/Bot/SAINCoverClass|^SAIN/Classes/Coverfinder/|^SAIN/Components/CoverFinderComponent"),
    # S08 — movimento, giro, portas, destravamento
    ("S08", r"^SAIN/Classes/Bot/(Mover|Steering|Doors)/|^SAIN/Classes/Bot/SAINBotUnstuckClass|^SAIN/Patches/MovementPatches\.cs$|^SAIN/Helpers/NavMeshHelpers"
            r"|^SAIN/Classes/Player/(PlayerMovementController|PlayerLocationClass)|^SAIN/Classes/PlayerManager/Doors/"),
    # S10 — armas, tiro, granadas
    ("S10", r"^SAIN/Classes/Bot/WeaponFunction/|^SAIN/Patches/Shoot/|^SAIN/Classes/Bot/(GrenadeTrackerClass|BotBusyHandsDetector)|^SAIN/Components/GrenadeController|^SAIN/Helpers/ShootHelpers"),
    # S11 — grupo, busca, fala
    ("S11", r"^SAIN/Classes/BotManager/(Squad|BotSquads|MemberInfo|SquadPersonality)|^SAIN/Classes/Bot/(Search|Talk)/|^SAIN/Patches/TalkPatches\.cs$"),
    # S12 — medicina, extração, memória, itens e ambiente
    ("S12", r"^SAIN/Classes/Bot/(Medical|Memory)/|^SAIN/Classes/Bot/(BotBackpackDropClass|BotWeightManagement)|^SAIN/Classes/BotManager/(BotExtractManager|SAINWeatherClass|TimeClass)"
            r"|^SAIN/Components/ExtractFinderComponent|^SAIN/Classes/ExtractPositionFinder\.cs$"),
    # S13 — patches gerais e correções, utilitários, modelos
    ("S13", r"^SAIN/Patches/|^SAIN/Helpers/|^SAIN/Extensions/|^SAIN/Models/|^SAIN/Logger\.cs$|^SAIN/SAINEnum\.cs$"
            r"|^SAIN/Classes/Player/|^SAIN/Classes/PlayerManager/"),
    # S14 — presets: valores, personalidades, dificuldade
    ("S14", r"^SAIN/Preset/(BotSettings|GlobalSettings|Personalities|GearStealthValues)/|^SAIN/Preset/[^/]+\.cs$"),
    # S15 — editor de presets (interface F6), formato enxuto
    ("S15", r"^SAIN/Preset/Editor/"),
]


def arquivos():
    out = []
    for dp, dn, fn in os.walk(FONTE):
        dn[:] = [d for d in dn if d not in ("obj", "bin", ".git", ".vs")]
        for f in fn:
            if f.endswith(".cs"):
                p = os.path.relpath(os.path.join(dp, f), FONTE).replace("\\", "/")
                out.append(p)
    return sorted(out)


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    por_bloco, sem = {}, []
    for p in arquivos():
        n = sum(1 for _ in open(os.path.join(FONTE, p), encoding="utf-8", errors="ignore"))
        for b, rx in REGRAS:
            if re.search(rx, p):
                por_bloco.setdefault(b, []).append((p, n))
                break
        else:
            sem.append(p)
    tot_a = tot_l = 0
    for b in sorted(set(b for b, _ in REGRAS)):
        it = por_bloco.get(b, [])
        l = sum(n for _, n in it)
        tot_a += len(it)
        tot_l += l
        print("%s  %4d arquivos  %6d linhas" % (b, len(it), l))
    print("total %d arquivos, %d linhas; sem bloco: %d" % (tot_a, tot_l, len(sem)))
    for p in sem:
        print("  SEM BLOCO", p)
    if "--listas" in sys.argv:
        pasta = sys.argv[sys.argv.index("--listas") + 1]
        for b, it in por_bloco.items():
            with open(os.path.join(pasta, b + "-lista-arquivos.txt"), "w", encoding="utf-8") as f:
                f.write("\n".join(p for p, _ in it) + "\n")


main()
