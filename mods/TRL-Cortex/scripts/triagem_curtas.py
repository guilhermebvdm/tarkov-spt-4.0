r"""Ajuda de triagem para as divergências do checar_citacoes_curtas.py: para cada divergência, mostra onde o identificador
realmente aparece no arquivo (linha mais próxima da citada) e a distância. Distância pequena = deslocamento de linha;
identificador ausente do arquivo = suspeita de erro de fato.

Uso: python -I triagem_curtas.py <saida do checar_citacoes_curtas --detalhe> <doc.md>
"""
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
FONTE = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    saida, doc = sys.argv[1:3]
    idx = {}
    for pasta, _, fs in os.walk(FONTE):
        for f in fs:
            if f.endswith(".cs"):
                idx.setdefault(f, os.path.join(pasta, f))
    docl = open(doc, encoding="utf-8").read().split("\n")
    for l in open(saida, encoding="utf-8"):
        m = re.match(r"\s+doc:(\d+) (\S+?):(\d+)-(\d+) — `(.+?)` não aparece .*?\((.*)\)\s*$", l)
        if not m:
            continue
        d, f, a, b, ident, cands = m.groups()
        a, b = int(a), int(b)
        melhor = None
        for c in [f] + [x.strip() for x in cands.split(",")]:
            if c not in idx:
                continue
            L = open(idx[c], encoding="utf-8", errors="ignore").read().split("\n")
            if b > len(L):
                continue
            for i, t in enumerate(L, 1):
                if ident in t:
                    dist = 0 if a <= i <= b else min(abs(i - a), abs(i - b))
                    if melhor is None or dist < melhor[0]:
                        melhor = (dist, c, i)
        ctx = docl[int(d) - 1]
        pos = ctx.find(":%d" % a)
        trecho = ctx[max(0, pos - 70):pos + 14].replace("\n", " ")
        if melhor is None:
            print("doc:%s %s:%d-%d `%s` — AUSENTE nos arquivos da seção | ...%s" % (d, f, a, b, ident, trecho))
        else:
            print("doc:%s %s:%d-%d `%s` — mais perto: %s:%d (dist %d) | ...%s" % (d, f, a, b, ident, melhor[1], melhor[2], melhor[0], trecho))


main()
