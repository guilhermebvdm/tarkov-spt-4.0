r"""Para cada citação completa `Arquivo.cs:linha` de um doc, o identificador em crase imediatamente antes (ex.:
`Float_0` (`GClass298.cs:19`)) precisa existir no ARQUIVO citado (em qualquer linha). Ausente do arquivo inteiro é sinal
forte de afirmação inventada. Complementa checar_citacoes.py (que compara a linha) e checar_citacoes_curtas.py.

Uso: python -I checar_identificadores.py <doc.md> [--fonte <pasta>]
"""
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
FONTE = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp")
RE_CIT = re.compile(r"`?((?:EFT[\w.]*/)?[A-Za-z0-9_\-]+\.cs):(\d+)(?:[-–](\d+))?")
RE_ID = re.compile(r"`([^`]+)`")
PULAR = {"true", "false", "null", "void", "this", "base", "class", "public", "private", "static", "return", "override", "virtual",
         "abstract", "float", "bool", "string", "int", "new", "default"}


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    doc = args[0]
    fonte = FONTE
    if "--fonte" in sys.argv:
        fonte = sys.argv[sys.argv.index("--fonte") + 1]
    idx = {}
    for r in fonte.split(";"):  # várias fontes, em ordem de prioridade
        for pasta, _, fs in os.walk(r):
            if any(x in pasta for x in ("graphify", os.sep + "obj", os.sep + "bin")):
                continue
            for f in fs:
                if f.endswith(".cs"):
                    idx.setdefault(f, os.path.join(pasta, f))
    cache = {}

    def texto(f):
        f = os.path.basename(f)
        if f not in idx:
            return None
        if f not in cache:
            cache[f] = open(idx[f], encoding="utf-8", errors="ignore").read()
        return cache[f]

    total = ruins = 0
    saida = []
    for n, linha in enumerate(open(doc, encoding="utf-8").read().split("\n"), 1):
        # trechos de código = segmentos de índice ímpar quando se divide a linha pelas crases (pareamento correto)
        pedacos, pos = [], 0
        for i, seg in enumerate(linha.split("`")):
            if i % 2 == 1:
                pedacos.append((pos, pos + len(seg), seg))
            pos += len(seg) + 1
        for m in RE_CIT.finditer(linha):
            arq = os.path.basename(m.group(1))
            t = texto(arq)
            if t is None:
                continue
            ids = [s for (a, b, s) in pedacos if b <= m.start() and m.start() - b <= 110 and ".cs" not in s]
            if not ids:
                continue
            cand = ids[-1]
            partes = [p for p in re.split(r"[^\w]+", cand) if len(p) >= 4 and p not in PULAR and not p.isdigit()]
            if not partes:
                continue
            total += 1
            if not any(p in t for p in partes):
                ruins += 1
                saida.append((n, arq, m.group(2), cand))
    print("citações com identificador: %d · identificador ausente do arquivo: %d" % (total, ruins))
    for s in saida[:60]:
        print("  doc:%d %s:%s — `%s` não existe no arquivo" % s)


main()
