r"""Executa a bateria de checagem mecânica sobre todos os docs da reanálise do EFT núcleo e compara com a linha de base.

Testes por bloco: (1) cobertura de membros (checar_cobertura), (2) citações completas (checar_citacoes), (3) identificador ausente do
arquivo citado (checar_identificadores), (4) referências curtas (checar_citacoes_curtas). Mais: inventário mestre 100% coberto
(marcar_inventario_mestre), tabela decisão->nó do N10 contra a fábrica, e regeneração da tabela 00a sem diferença.

"Rodada limpa" = nenhuma ocorrência NOVA em relação à linha de base (`rodada_baseline.json`). A linha de base guarda só ocorrências que foram lidas
e classificadas como falso positivo do formato (tabelas com várias linhas por célula, identificador que descreve outro arquivo etc.).

Uso: python -I rodada_checagem.py [--gravar-baseline]
"""
import glob
import json
import os
import re
import subprocess
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
DOCS = os.path.join(RAIZ, "mods", "TRL-Cortex", "docs", "EFT-NUCLEO")
SC = os.path.join(RAIZ, "mods", "TRL-Cortex", "scripts")
BASE = os.path.join(SC, "rodada_baseline.json")
FONTE = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp")

BLOCOS = [
    ("N01", "N01-arquitetura-do-cerebro"), ("N02", "N02-classes-mae"), ("N03", "N03-ciclo-de-vida"), ("N04a", "N04a-visao-e-sentidos"),
    ("N04b", "N04b-mira-e-tiro"), ("N05a", "N05a-movimento-giro-portas"), ("N05b", "N05b-memoria-tatica-subsistemas"),
    ("N06a", "N06a-percepcao-do-inimigo"), ("N06b", "N06b-cobertura"), ("N06c", "N06c-caminhos"), ("N06d", "N06d-perigo-procura-corrida-deitar"),
    ("N07a", "N07a-camadas-de-combate"), ("N07b", "N07b-reacoes-e-grupo"), ("N08", "N08-paz-patrulha-loot-extracao"), ("N09", "N09-cerebros"),
    ("N10", "N10-nos"), ("N11", "N11-subsistemas-combate"), ("N12", "N12-subsistemas-paz-itens-grupo"), ("N13", "N13-bosses-goons-tagilla-killa"),
    ("N14", "N14-bosses-seguidores-partisan"), ("N15", "N15-bosses-zryachiy-kolontay"), ("N16", "N16-seitas-eventos-zumbis"),
    ("N17", "N17-classes-mae-bosses"),
]


def rodar(args):
    r = subprocess.run([sys.executable, "-I"] + args, capture_output=True, text=True, encoding="utf-8", errors="replace")
    return r.stdout + r.stderr


BIGBRAIN = os.path.join(RAIZ, "mods", "TRL-Cortex", "docs", "BIGBRAIN")
FONTE_BB = os.path.join(RAIZ, "references", "spt-bigbrain") + ";" + FONTE  # BigBrain primeiro: Utils.cs existe nos dois
WAYPOINTS = os.path.join(RAIZ, "mods", "TRL-Cortex", "docs", "WAYPOINTS")
FONTE_WP = os.path.join(RAIZ, "references", "SPT-Waypoints-1.8.2") + ";" + FONTE
SAIN_DOCS = os.path.join(RAIZ, "mods", "TRL-Cortex", "docs", "SAIN")
FONTE_SAIN = os.path.join(RAIZ, "mods", "SAIN", "original") + ";" + FONTE
LB_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "LOOTING-BOTS")
FONTE_LB = FONTE_SAIN.replace(os.path.join("SAIN", "original"), os.path.join("SPT-LootingBots", "original")).replace("../../SAIN/original", "../../SPT-LootingBots/original")
ORBIT_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "ORBIT")
FONTE_ORBIT = os.path.join(RAIZ, "mods", "ORBIT", "original") + ";" + FONTE
QB_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "QUESTING-BOTS")
FONTE_QB = os.path.join(RAIZ, "mods", "SPTQuestingBots", "original") + ";" + FONTE
SPAWN_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "SPAWN-6A")
FONTE_DS = os.path.join(RAIZ, "mods", "TRL-DynamicSpawn", "modded") + ";" + os.path.join(RAIZ, "mods", "SAIN", "original") + ";" + FONTE
FONTE_APBS = os.path.join(RAIZ, "mods", "progressivebotsystem-csharp", "original") + ";" + FONTE
CINTO_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "CINTO-6B")
FIKA_DOCS = os.path.join(os.path.dirname(SAIN_DOCS), "FIKA")
FONTE_FIKA = os.path.join(RAIZ, "mods", "FIKA", "original") + ";" + os.path.join(RAIZ, "mods", "FIKA", "modded-V4") + ";" + os.path.join(RAIZ, "mods", "progressivebotsystem-csharp", "original") + ";" + FONTE
FONTE_CINTO = os.path.join(os.path.dirname(RAIZ), "gemini-investigacao") + ";" + os.path.join(RAIZ, "mods", "progressivebotsystem-csharp", "original") + ";" + os.path.join(RAIZ, "mods", "SPT-LootingBots", "original") + ";" + FONTE
FONTE_ABPS = os.path.join(RAIZ, "mods", "botplacementsystem-csharp-2.0.19") + ";" + os.path.join(RAIZ, "mods", "TRL-DynamicSpawn", "modded") + ";" + os.path.join(RAIZ, "mods", "SPTQuestingBots", "original") + ";" + FONTE


def alvos():
    """(rótulo, doc, inventário ou None, rótulo de cobertura, fonte). Inclui docs sem inventário (índice, conclusões, BigBrain)."""
    a = [(rot, os.path.join(DOCS, nome + ".md"), os.path.join(DOCS, rot + "-inventario-membros.md"), rot, FONTE) for rot, nome in BLOCOS]
    a += [("EFT-90", os.path.join(DOCS, "90-conclusao.md"), None, None, FONTE),
          ("EFT-91", os.path.join(DOCS, "91-indice-achados.md"), None, None, FONTE),
          ("BB-01", os.path.join(BIGBRAIN, "01-bloco-api-publica.md"), os.path.join(BIGBRAIN, "00-inventario.md"), "01", FONTE_BB),
          ("BB-02", os.path.join(BIGBRAIN, "02-bloco-integracao-eft.md"), os.path.join(BIGBRAIN, "00-inventario.md"), "02", FONTE_BB),
          ("BB-90", os.path.join(BIGBRAIN, "90-conclusao.md"), None, None, FONTE_BB),
          ("BB-99", os.path.join(BIGBRAIN, "99-divergencias-gemini-v1.md"), None, None, FONTE_BB)]
    a += [("WP-W01", os.path.join(WAYPOINTS, "W01-malha-caminho-ativacao.md"), os.path.join(WAYPOINTS, "W01-inventario-membros.md"), "W01", FONTE_WP),
          ("WP-W02", os.path.join(WAYPOINTS, "W02-portas-bloqueios-depuracao.md"), os.path.join(WAYPOINTS, "W02-inventario-membros.md"), "W02", FONTE_WP)]
    a += [("WP-" + n, os.path.join(WAYPOINTS, n + ".md"), None, None, FONTE_WP)
          for n in ("90-conclusao", "91-indice-achados", "99-divergencias-gemini-v1")]
    a += [("SAIN-S01", os.path.join(SAIN_DOCS, "S01-entrada-registro-interop.md"), os.path.join(SAIN_DOCS, "S01-inventario-membros.md"), "S01", FONTE_SAIN),
          ("SAIN-S02", os.path.join(SAIN_DOCS, "S02-ciclo-de-vida-custo.md"), os.path.join(SAIN_DOCS, "S02-inventario-membros.md"), "S02", FONTE_SAIN),
          ("SAIN-S03", os.path.join(SAIN_DOCS, "S03-camadas.md"), os.path.join(SAIN_DOCS, "S03-inventario-membros.md"), "S03", FONTE_SAIN),
          ("SAIN-S04", os.path.join(SAIN_DOCS, "S04-visao-luz.md"), os.path.join(SAIN_DOCS, "S04-inventario-membros.md"), "S04", FONTE_SAIN),
          ("SAIN-S05", os.path.join(SAIN_DOCS, "S05-audicao.md"), os.path.join(SAIN_DOCS, "S05-inventario-membros.md"), "S05", FONTE_SAIN),
          ("SAIN-S06", os.path.join(SAIN_DOCS, "S06-estado-por-inimigo.md"), os.path.join(SAIN_DOCS, "S06-inventario-membros.md"), "S06", FONTE_SAIN),
          ("SAIN-S07", os.path.join(SAIN_DOCS, "S07-cobertura.md"), os.path.join(SAIN_DOCS, "S07-inventario-membros.md"), "S07", FONTE_SAIN),
          ("SAIN-S08", os.path.join(SAIN_DOCS, "S08-movimento.md"), os.path.join(SAIN_DOCS, "S08-inventario-membros.md"), "S08", FONTE_SAIN),
          ("SAIN-S09", os.path.join(SAIN_DOCS, "S09-decisao-combate.md"), os.path.join(SAIN_DOCS, "S09-inventario-membros.md"), "S09", FONTE_SAIN),
          ("SAIN-S10", os.path.join(SAIN_DOCS, "S10-armas-tiro-granadas.md"), os.path.join(SAIN_DOCS, "S10-inventario-membros.md"), "S10", FONTE_SAIN),
          ("SAIN-S11", os.path.join(SAIN_DOCS, "S11-grupo-busca-fala.md"), os.path.join(SAIN_DOCS, "S11-inventario-membros.md"), "S11", FONTE_SAIN),
          ("SAIN-S12", os.path.join(SAIN_DOCS, "S12-medicina-extracao-ambiente.md"), os.path.join(SAIN_DOCS, "S12-inventario-membros.md"), "S12", FONTE_SAIN),
          ("SAIN-S13", os.path.join(SAIN_DOCS, "S13-patches-gerais-utilitarios.md"), os.path.join(SAIN_DOCS, "S13-inventario-membros.md"), "S13", FONTE_SAIN),
          ("SAIN-S14a", os.path.join(SAIN_DOCS, "S14a-config-global.md"), os.path.join(SAIN_DOCS, "S14a-inventario-membros.md"), "S14a", FONTE_SAIN),
          ("SAIN-S14b", os.path.join(SAIN_DOCS, "S14b-config-bot-personalidades.md"), os.path.join(SAIN_DOCS, "S14b-inventario-membros.md"), "S14b", FONTE_SAIN),
    ("SAIN-S15", os.path.join(SAIN_DOCS, "S15-editor-presets.md"), os.path.join(SAIN_DOCS, "S15-inventario-membros.md"), "S15", FONTE_SAIN)]
    a += [("SAIN-" + n, os.path.join(SAIN_DOCS, n + ".md"), None, None, FONTE_SAIN)
          for n in ("90-conclusao", "91-indice-achados", "99-divergencias-gemini-v1")]
    a += [("LB-L01", os.path.join(LB_DOCS, "L01-entrada-integracao.md"), os.path.join(LB_DOCS, "L01-inventario-membros.md"), "L01", FONTE_LB),
          ("LB-L02", os.path.join(LB_DOCS, "L02-decidir-procurar.md"), os.path.join(LB_DOCS, "L02-inventario-membros.md"), "L02", FONTE_LB),
          ("LB-L03", os.path.join(LB_DOCS, "L03-inventario.md"), os.path.join(LB_DOCS, "L03-inventario-membros.md"), "L03", FONTE_LB)]
    a += [("LB-" + n, os.path.join(LB_DOCS, n + ".md"), None, None, FONTE_LB)
          for n in ("90-conclusao", "91-indice-achados", "99-divergencias-gemini-v1")]
    a += [("OR-O01", os.path.join(ORBIT_DOCS, "O01-entrada-gestor.md"), os.path.join(ORBIT_DOCS, "O01-inventario-membros.md"), "O01", FONTE_ORBIT),
          ("OR-O02", os.path.join(ORBIT_DOCS, "O02-agentes-objetivos.md"), os.path.join(ORBIT_DOCS, "O02-inventario-membros.md"), "O02", FONTE_ORBIT),
          ("OR-O03", os.path.join(ORBIT_DOCS, "O03-pontos-de-interesse.md"), os.path.join(ORBIT_DOCS, "O03-inventario-membros.md"), "O03", FONTE_ORBIT),
          ("OR-O04", os.path.join(ORBIT_DOCS, "O04-movimento-portas.md"), os.path.join(ORBIT_DOCS, "O04-inventario-membros.md"), "O04", FONTE_ORBIT),
          ("OR-O05", os.path.join(ORBIT_DOCS, "O05-estrategia-extracao.md"), os.path.join(ORBIT_DOCS, "O05-inventario-membros.md"), "O05", FONTE_ORBIT),
          ("OR-O06", os.path.join(ORBIT_DOCS, "O06-saque.md"), os.path.join(ORBIT_DOCS, "O06-inventario-membros.md"), "O06", FONTE_ORBIT),
          ("OR-O07", os.path.join(ORBIT_DOCS, "O07-troca-equipamento.md"), os.path.join(ORBIT_DOCS, "O07-inventario-membros.md"), "O07", FONTE_ORBIT)]
    a += [("OR-" + n, os.path.join(ORBIT_DOCS, n + ".md"), None, None, FONTE_ORBIT)
          for n in ("90-conclusao", "91-indice-achados", "99-divergencias-gemini-v1")]
    a += [("QB-Q01", os.path.join(QB_DOCS, "Q01-entrada-config.md"), os.path.join(QB_DOCS, "Q01-inventario-membros.md"), "Q01", FONTE_QB),
          ("QB-Q02", os.path.join(QB_DOCS, "Q02-cerebro-integracao.md"), os.path.join(QB_DOCS, "Q02-inventario-membros.md"), "Q02", FONTE_QB),
          ("QB-Q03", os.path.join(QB_DOCS, "Q03-monitores-seguidores-hivemind.md"), os.path.join(QB_DOCS, "Q03-inventario-membros.md"), "Q03", FONTE_QB),
          ("QB-Q04", os.path.join(QB_DOCS, "Q04-quests-modelo-construcao.md"), os.path.join(QB_DOCS, "Q04-inventario-membros.md"), "Q04", FONTE_QB),
          ("QB-Q05", os.path.join(QB_DOCS, "Q05-execucao-objetivo.md"), os.path.join(QB_DOCS, "Q05-inventario-membros.md"), "Q05", FONTE_QB),
          ("QB-Q06", os.path.join(QB_DOCS, "Q06-mapa-ajustes.md"), os.path.join(QB_DOCS, "Q06-inventario-membros.md"), "Q06", FONTE_QB),
          ("QB-Q07", os.path.join(QB_DOCS, "Q07-spawn-pmc-pscav.md"), os.path.join(QB_DOCS, "Q07-inventario-membros.md"), "Q07", FONTE_QB),
          ("QB-Q08", os.path.join(QB_DOCS, "Q08-servidor.md"), os.path.join(QB_DOCS, "Q08-inventario-membros.md"), "Q08", FONTE_QB),
          ("QB-Q09", os.path.join(QB_DOCS, "Q09-depuracao-medicao-testes.md"), os.path.join(QB_DOCS, "Q09-inventario-membros.md"), "Q09", FONTE_QB)]
    a += [("QB-" + n, os.path.join(QB_DOCS, n + ".md"), None, None, FONTE_QB)
          for n in ("90-conclusao", "91-indice-achados", "99-divergencias-gemini-v1")]
    a += [("6A-D01", os.path.join(SPAWN_DOCS, "D01-dynamicspawn.md"), os.path.join(SPAWN_DOCS, "D01-inventario-membros.md"), "D01", FONTE_DS)]
    a += [("6A-B01", os.path.join(SPAWN_DOCS, "B01-abps.md"), os.path.join(SPAWN_DOCS, "B01-inventario-membros.md"), "B01", FONTE_ABPS)]
    a += [("6A-P01", os.path.join(SPAWN_DOCS, "P01-apbs.md"), os.path.join(SPAWN_DOCS, "P01-inventario-membros.md"), "P01", FONTE_APBS)]
    a += [("6A-90", os.path.join(SPAWN_DOCS, "90-conclusao.md"), None, None, FONTE_DS)]
    a += [("6B-C01", os.path.join(CINTO_DOCS, "C01-cinto.md"), os.path.join(CINTO_DOCS, "C01-inventario-membros.md"), "C01", FONTE_CINTO)]
    a += [("FK-F01", os.path.join(FIKA_DOCS, "F01-entrada-config-api.md"), os.path.join(FIKA_DOCS, "F01-inventario-membros.md"), "F01", FONTE_FIKA)]
    a += [("FK-F02", os.path.join(FIKA_DOCS, "F02-partida-raid.md"), os.path.join(FIKA_DOCS, "F02-inventario-membros.md"), "F02", FONTE_FIKA)]
    a += [("FK-F03", os.path.join(FIKA_DOCS, "F03-bots-host.md"), os.path.join(FIKA_DOCS, "F03-inventario-membros.md"), "F03", FONTE_FIKA)]
    a += [("FK-F04", os.path.join(FIKA_DOCS, "F04-jogador-host.md"), os.path.join(FIKA_DOCS, "F04-inventario-membros.md"), "F04", FONTE_FIKA)]
    a += [("FK-F05a", os.path.join(FIKA_DOCS, "F05a-personagem-observado.md"), os.path.join(FIKA_DOCS, "F05a-inventario-membros.md"), "F05a", FONTE_FIKA)]
    a += [("FK-F05b", os.path.join(FIKA_DOCS, "F05b-maos-inventario-observados.md"), os.path.join(FIKA_DOCS, "F05b-inventario-membros.md"), "F05b", FONTE_FIKA)]
    a += [("FK-F06", os.path.join(FIKA_DOCS, "F06-convidado-maos.md"), os.path.join(FIKA_DOCS, "F06-inventario-membros.md"), "F06", FONTE_FIKA)]
    a += [("FK-F07", os.path.join(FIKA_DOCS, "F07-rede.md"), os.path.join(FIKA_DOCS, "F07-inventario-membros.md"), "F07", FONTE_FIKA)]
    a += [("FK-F08", os.path.join(FIKA_DOCS, "F08-pacotes-jogador-arma.md"), os.path.join(FIKA_DOCS, "F08-inventario-membros.md"), "F08", FONTE_FIKA)]
    a += [("FK-F09", os.path.join(FIKA_DOCS, "F09-pacotes-mundo.md"), os.path.join(FIKA_DOCS, "F09-inventario-membros.md"), "F09", FONTE_FIKA)]
    a += [("FK-F10", os.path.join(FIKA_DOCS, "F10-mundo.md"), os.path.join(FIKA_DOCS, "F10-inventario-membros.md"), "F10", FONTE_FIKA)]
    a += [("FK-F11", os.path.join(FIKA_DOCS, "F11-serializacao-modelos.md"), os.path.join(FIKA_DOCS, "F11-inventario-membros.md"), "F11", FONTE_FIKA)]
    a += [("FK-F12a", os.path.join(FIKA_DOCS, "F12a-interface.md"), os.path.join(FIKA_DOCS, "F12a-inventario-membros.md"), "F12a", FONTE_FIKA)]
    a += [("FK-F12b", os.path.join(FIKA_DOCS, "F12b-camera-voz-console.md"), os.path.join(FIKA_DOCS, "F12b-inventario-membros.md"), "F12b", FONTE_FIKA)]
    a += [("FK-F13", os.path.join(FIKA_DOCS, "F13-headless.md"), os.path.join(FIKA_DOCS, "F13-inventario-membros.md"), "F13", FONTE_FIKA)]
    a += [("FK-90", os.path.join(FIKA_DOCS, "90-conclusao.md"), None, None, FONTE_FIKA)]
    a += [("FK-91", os.path.join(FIKA_DOCS, "91-indice-achados.md"), None, None, FONTE_FIKA)]
    return a


def achados():
    f = {}
    for rot, doc, inv, rotcob, fonte in alvos():
        chaves = set()
        if inv:
            args = [os.path.join(SC, "checar_cobertura.py"), doc, inv, rotcob] + (["--sem-const"] if rotcob.startswith("N") else [])
            out = rodar(args)
            m = re.search(r"sem cobertura no doc: (\d+)", out)
            if m and int(m.group(1)) > 0:
                chaves.add("cobertura|%s faltando" % m.group(1))
            m = re.search(r"marcadores ✍️ pendentes: (\d+)", out)
            if m and int(m.group(1)) > 0:
                chaves.add("marcadores|%s pendentes" % m.group(1))
        out = rodar([os.path.join(SC, "checar_citacoes.py"), doc, "--fonte", fonte])
        for mm in re.finditer(r"doc:\d+ \[(\w[\w-]*)\] (\S+)", out):
            chaves.add("cit|%s|%s" % (mm.group(1), mm.group(2)))
        out = rodar([os.path.join(SC, "checar_identificadores.py"), doc, "--fonte", fonte])
        for mm in re.finditer(r"doc:\d+ (\S+) — `(.*?)` não existe", out):
            chaves.add("id|%s|%s" % (mm.group(1), mm.group(2)))
        out = rodar([os.path.join(SC, "checar_citacoes_curtas.py"), doc, "--detalhe", "--fonte", fonte])
        for mm in re.finditer(r"doc:\d+ (\S+) — (.*)", out):
            ident = re.match(r"`(.*?)`", mm.group(2))
            chaves.add("curta|%s|%s" % (mm.group(1), ident.group(1) if ident else mm.group(2)[:40]))
        f[rot] = sorted(chaves)
    return f


def testes_globais():
    problemas = []
    out = rodar([os.path.join(SC, "marcar_inventario_mestre.py"), DOCS])
    if "sem bloco: 0" not in out or "nenhum" not in out:
        problemas.append("inventário mestre: " + out.strip()[:160])
    # tabela decisão -> nó do N10 contra a fábrica
    fab = open(os.path.join(FONTE, "BotActionNodesClass.cs"), encoding="utf-8", errors="ignore").read().split("\n")
    real, dec = {}, None
    for i, l in enumerate(fab, 1):
        m = re.search(r"case BotLogicDecision\.(\w+):", l)
        if m:
            dec = (m.group(1), i)
            continue
        m = re.search(r"return new (\w+)\(bot\);", l)
        if m and dec:
            real[dec[0]] = (m.group(1), dec[1])
            dec = None
    doc = {}
    for l in open(os.path.join(DOCS, "N10-nos.md"), encoding="utf-8"):
        m = re.match(r"\| `(\w+)` \| `(\w+)` \| `BotActionNodesClass\.cs:(\d+)` \|", l)
        if m:
            doc[m.group(1)] = (m.group(2), int(m.group(3)))
    if doc != real:
        problemas.append("N10: tabela decisão->nó difere da fábrica (%d no doc, %d na fábrica)" % (len(doc), len(real)))
    # títulos do N10 não existem mais no formato antigo; confere as decisões citadas nas seções
    for l in open(os.path.join(DOCS, "N10-nos.md"), encoding="utf-8"):
        m = re.match(r"`(GClass\d+)` \(.*?\), herda de `.*?`; decisão `(\w+)` \(`BotActionNodesClass\.cs:(\d+)`\)", l)
        if m and (m.group(2) not in real or real[m.group(2)][0] != m.group(1) or real[m.group(2)][1] != int(m.group(3))):
            problemas.append("N10: seção %s cita decisão %s incorreta" % (m.group(1), m.group(2)))
    # tabela 00a regenerada sem diferença
    tmp = os.path.join(os.environ.get("TEMP", "."), "00a-regerada.md")
    rodar([os.path.join(SC, "tabela_cerebros_eft.py"), FONTE, tmp])
    if open(tmp, encoding="utf-8").read() != open(os.path.join(DOCS, "00a-tabela-cerebros-camadas.md"), encoding="utf-8").read():
        problemas.append("tabela 00a difere da regeneração")
    tmp2 = os.path.join(os.environ.get("TEMP", "."), "S01a-regerada.md")
    rodar([os.path.join(SC, "tabela_sain_camadas.py"), os.path.join(DOCS, "00a-tabela-cerebros-camadas.md"), tmp2])
    if open(tmp2, encoding="utf-8").read() != open(os.path.join(SAIN_DOCS, "S01a-tabela-camadas-sain.md"), encoding="utf-8").read():
        problemas.append("tabela S01a difere da regeneração")
    return problemas


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    atual = achados()
    if "--gravar-baseline" in sys.argv:
        json.dump(atual, open(BASE, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
        print("linha de base gravada:", sum(len(v) for v in atual.values()), "ocorrências em", len(atual), "blocos")
        return
    base = json.load(open(BASE, encoding="utf-8")) if os.path.exists(BASE) else {}
    novos, resolvidos = [], []
    for rot in sorted(set(atual) | set(base)):
        a, b = set(atual.get(rot, [])), set(base.get(rot, []))
        novos += ["%s: %s" % (rot, x) for x in sorted(a - b)]
        resolvidos += ["%s: %s" % (rot, x) for x in sorted(b - a)]
    glob_ = testes_globais()
    print("ocorrências atuais: %d · na linha de base: %d" % (sum(len(v) for v in atual.values()), sum(len(v) for v in base.values())))
    print("NOVAS: %d · resolvidas desde a base: %d · testes globais com problema: %d" % (len(novos), len(resolvidos), len(glob_)))
    for x in novos:
        print("  NOVA  ", x)
    for x in glob_:
        print("  GLOBAL", x)
    print("RODADA LIMPA" if not novos and not glob_ else "RODADA COM ACHADOS")
    sys.exit(0 if not novos and not glob_ else 1)


main()
