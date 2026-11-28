r"""Cruza o registro de camadas do SAIN 4.4.3 (BigBrainHandler) com a tabela de cérebros do EFT (00a) e gera, por cérebro,
o que o SAIN adiciona, o que remove de fato, os nomes da lista de remoção que não existem naquele cérebro e as camadas
vanilla que sobram acima da camada de combate do SAIN.

Uso: python -I tabela_sain_camadas.py <00a-tabela-cerebros-camadas.md> <saida.md>

As regras abaixo são cópia dos valores padrão do SAIN original (Vanilla* = false, SAIN_EXTRACT_TOGGLE = false), com a linha
de origem em `mods/SAIN/original/SAIN/Plugin/BigBrainHandler.cs`. Nome de camada é comparado com `Name()` no momento da
remoção (postfix de `StandartBotBrain.Activate`, sem pedido de grupo ativo), como faz o BigBrain (`BrainHelpers.cs:64`).
"""
import re
import sys

COMUNS = ["Help", "AdvAssaultTarget", "AssaultEnemyFar", "Hit", "Simple Target", "Pmc", "AssaultHaveEnemy",
          "Assault Building", "Enemy Building", "PushAndSup", "Pursuit"]  # BigBrainHandler.cs:19-32
PMC_LIKE = ["Request", "KnightFight", "PmcBear", "PmcUsec"] + COMUNS  # :128-138, :170-180, :189, :198-207, :217-226
BOSS = ["KnightFight", "BirdEyeFight", "BossBoarFight", "BossGlFight", "PrtFight", "KojaniyB_Enemy", "Bully Layer", "KlnSolo",
        "KolontayFight", "KlnTrg", "BossSanitarFight"] + COMUNS  # :236-250
FOLLOWER = ["KnightFight", "BoarGrenadeDanger", "FBoarFght", "SecurityKln", "Kln_NIMH", "FolKojEnemy", "KlnForceAtk",
            "KolontayAP", "GluhAssKilla", "KlnTrg", "FlSanFight"] + COMUNS  # :258-272
GOONS = ["KnightFight", "BirdEyeFight", "Kill logic"] + COMUNS  # :281-289
SCAV = ["PmcBear", "PmcUsec"] + COMUNS  # :152-159

PADRAO = [("SAIN : SAIN Debug", 99), ("SAIN : Avoid Threat", 80), ("SAIN : Extract", 24), ("SAIN : Squad Layer", 22),
          ("SAIN : Combat Layer", 20)]  # LayerSettings.cs:10-20
SEM_EXTRACAO_70 = [("SAIN : SAIN Debug", 99), ("SAIN : Avoid Threat", 80), ("SAIN : Squad Layer", 70), ("SAIN : Combat Layer", 69)]
GOON_CAMADAS = [("SAIN : SAIN Debug", 99), ("SAIN : Avoid Threat", 80), ("SAIN : Squad Layer", 64), ("SAIN : Combat Layer", 62)]

# (grupo, cérebros SAIN, papéis ou None = todos, remover, adicionar, linhas)
GRUPOS = [
    ("PMCs", ["PmcBear", "PmcUsec"], None, PMC_LIKE, PADRAO, ":124-146, :371-386"),
    ("Raiders (PMC + papéis)", ["PMC"], ["pmcBEAR", "pmcUSEC", "assaultGroup", "pmcBot"], PMC_LIKE, PADRAO, ":166-183, :403-413"),
    ("Scavs", ["CursAssault", "Assault"], None, SCAV, PADRAO, ":148-164, :388-401"),
    ("Others", ["Obdolbs"], None, PMC_LIKE, PADRAO, ":185-192, :415-426"),
    ("Rogues", ["ExUsec"], None, PMC_LIKE, PADRAO, ":194-211, :428-439"),
    ("BloodHounds", ["ArenaFighter"], None, PMC_LIKE, PADRAO, ":213-230, :441-452"),
    ("Bosses", ["BossBully", "BossGluhar", "BossKojaniy", "BossSanitar", "Tagilla", "TagillaAgro", "BossTest", "Gifter", "Killa",
                "KillaAgro", "SectantPriest", "BossBoar", "BossKolontay", "BossPartisan"], None, BOSS, SEM_EXTRACAO_70, ":232-252, :454-464"),
    ("Followers", ["FollowerBully", "FollowerGluharAssault", "FollowerGluharProtect", "FollowerGluharScout", "FollowerKojaniy",
                   "FollowerSanitar", "TagillaFollower", "TagillaHelperAgro", "FollowerBoar", "FollowerBoarClose1", "FollowerBoarClose2",
                   "BossBoarSniper", "FollowerKolontayAssault", "FollowerKolontaySecurity", "FlBoarCl", "FlBoarSt"], None, FOLLOWER,
     SEM_EXTRACAO_70, ":254-275, :466-476"),
    ("Goons", ["Knight", "BirdEye", "BigPipe"], None, GOONS, GOON_CAMADAS, ":277-292, :478-486"),
]

# Nome no momento da remoção para as camadas de nome não literal (EFT: GClass84.cs:47-54, GClass139.cs:38-45)
NAO_LITERAL = {"GClass84": "FightReqNull", "GClass139": "PeacecReqNull"}
# ShortName calculado (EFT: GClass331.cs:57, :62)
SHORTNAME_REAL = {"GClass331": ["FlBoarCl", "FlBoarSt"]}


def ler_00a(caminho):
    cerebros, atual = [], None
    for l in open(caminho, encoding="utf-8"):
        m = re.match(r"## `(\w+)` — (\S+) — ShortName `(.*?)`", l)
        if m:
            atual = {"classe": m.group(1), "alias": m.group(2), "short": m.group(3), "papeis": "", "camadas": []}
            cerebros.append(atual)
            continue
        if l.startswith("## "):
            atual = None
            continue
        if atual is None:
            continue
        m = re.match(r"Papéis: (.*?) · arquivo", l)
        if m:
            atual["papeis"] = m.group(1)
            continue
        c = [x.strip() for x in l.strip().strip("|").split("|")]
        if len(c) >= 6 and c[0].isdigit():
            classe = c[1].strip("`")
            nome = c[3].strip("`")
            if nome.startswith("*"):
                nome = NAO_LITERAL.get(classe, "?" + classe)
            atual["camadas"].append((nome, int(c[4]), classe, c[2]))
    return cerebros


def papeis_set(texto):
    return set(re.sub(r"\[.*?\]", "", p).strip() for p in texto.split(","))


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    cerebros = ler_00a(sys.argv[1])
    linhas = ["# SAIN — Camadas por cérebro do EFT (gerada por script)", "",
              "> Gerada por `mods/TRL-Cortex/scripts/tabela_sain_camadas.py` a partir do registro de camadas do SAIN 4.4.3 "
              "(`SAIN/Plugin/BigBrainHandler.cs`, valores padrão do preset) e da tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) "
              "do EFT núcleo. Explicação no [S01 §3](S01-entrada-registro-interop.md#3-registro-das-camadas--bigbrainhandler).", ""]
    resumo = []
    todos_nomes_sain = set()
    for g in GRUPOS:
        todos_nomes_sain.update(g[1])
    shorts_eft = set()
    for c in cerebros:
        shorts = SHORTNAME_REAL.get(c["classe"], [c["short"]])
        shorts_eft.update(shorts)
        papeis = papeis_set(c["papeis"])
        aplic = []
        for g in GRUPOS:
            if not set(shorts) & set(g[1]):
                continue
            if g[2] is not None and not (papeis & set(g[2])):
                continue
            aplic.append(g)
        nomes = {n for n, _, _, _ in c["camadas"]}
        linhas.append("## `%s` — %s — ShortName `%s`" % (c["classe"], c["alias"], "`, `".join(shorts)))
        linhas.append("")
        linhas.append("Papéis: %s" % c["papeis"])
        linhas.append("")
        if not aplic:
            linhas.append("**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.")
            linhas.append("")
            resumo.append((c["classe"], "/".join(shorts), "—", "sem SAIN", "", ""))
            continue
        for g in aplic:
            pap = "todos" if g[2] is None else ", ".join(sorted(papeis & set(g[2])))
            removidas = [n for n in g[3] if n in nomes]
            inexistentes = [n for n in g[3] if n not in nomes]
            combate = min(p for n, p in g[4] if n == "SAIN : Combat Layer")
            squad = min(p for n, p in g[4] if n == "SAIN : Squad Layer")
            sobram = [(n, p) for n, p, _, _ in c["camadas"] if n not in g[3] and p > combate]
            linhas.append("**Grupo SAIN:** %s (`BigBrainHandler.cs%s`) · papéis afetados: %s" % (g[0], g[5], pap))
            linhas.append("")
            linhas.append("- Adiciona: " + ", ".join("`%s` (%d)" % x for x in g[4]))
            linhas.append("- Remove (%d): %s" % (len(removidas), ", ".join("`%s`" % n for n in removidas) or "nenhuma"))
            linhas.append("- Nomes da lista que **não existem** neste cérebro (%d): %s" % (len(inexistentes), ", ".join("`%s`" % n for n in inexistentes)))
            linhas.append("- Vanilla que **sobra acima** da `Combat Layer` (%d): %s" % (combate, ", ".join(
                "`%s` (%d)%s" % (n, p, " ⚠️ acima da Squad" if p > squad else "") for n, p in sorted(sobram, key=lambda x: -x[1])) or "nenhuma"))
            linhas.append("")
            resumo.append((c["classe"], "/".join(shorts), g[0], "%d removidas" % len(removidas), "%d inexistentes" % len(inexistentes),
                           ", ".join("%s(%d)" % (n, p) for n, p in sorted(sobram, key=lambda x: -x[1]))))
    linhas.append("## Nomes de cérebro do SAIN que nenhum cérebro do EFT usa")
    linhas.append("")
    orfaos = sorted(todos_nomes_sain - shorts_eft)
    linhas.append(", ".join("`%s`" % n for n in orfaos) + " (%d)" % len(orfaos))
    linhas.append("")
    linhas.append("## Resumo")
    linhas.append("")
    linhas.append("| Classe | ShortName | Grupo SAIN | Removidas | Inexistentes | Vanilla acima da Combat Layer |")
    linhas.append("|---|---|---|---|---|---|")
    for r in resumo:
        linhas.append("| `%s` | `%s` | %s | %s | %s | %s |" % r)
    open(sys.argv[2], "w", encoding="utf-8", newline="\n").write("\n".join(linhas) + "\n")
    print("ok: %d cérebros, %d sem SAIN, órfãos: %s" % (len(cerebros), sum(1 for r in resumo if r[3] == "sem SAIN"), orfaos))


main()
