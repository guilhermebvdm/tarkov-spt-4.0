r"""Preenche a coluna "Coberto em" do inventário mestre (00-inventario.md) a partir dos inventários dos blocos.

Fonte da verdade: a seção "1. Arquivos" de cada `Nxx-inventario-membros.md` (arquivo -> bloco). Um arquivo do mestre
fica "coberto" se algum bloco o lista E o inventário desse bloco já foi marcado pelo checar_cobertura.py (coluna
"Coberto em" com `<rótulo> §doc` nos membros). Acusa os arquivos do mestre sem bloco.

Uso: python -I marcar_inventario_mestre.py <pasta EFT-NUCLEO> [--gravar]
Sem --gravar só relata.
"""
import glob
import os
import re
import sys


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    gravar = "--gravar" in sys.argv
    if len(args) != 1:
        sys.exit(__doc__)
    pasta = args[0]
    # arquivo -> blocos (rótulo = parte antes do primeiro '-')
    blocos = {}
    marcado = {}
    for inv in sorted(glob.glob(os.path.join(pasta, "N*-inventario-membros.md"))):
        rot = os.path.basename(inv).split("-")[0]
        txt = open(inv, encoding="utf-8").read().split("\n")
        secao = None
        total = com_marca = 0
        for l in txt:
            if l.startswith("## "):
                secao = l
                continue
            if secao and secao.startswith("## 1."):
                m = re.match(r"\|\s*`?([^`|]+\.cs)`?\s*\|", l)
                if m:
                    blocos.setdefault(m.group(1).strip(), set()).add(rot)
            if secao and secao.startswith("## 2."):
                if re.match(r"\|\s*`", l):
                    total += 1
                    if "§doc" in l:
                        com_marca += 1
        marcado[rot] = (total, com_marca)
    nao_marcados = [r for r, (t, c) in marcado.items() if t and c < t]
    mestre = os.path.join(pasta, "00-inventario.md")
    linhas = open(mestre, encoding="utf-8").read().split("\n")
    secao = None
    saida = []
    sem_bloco = []
    total_arq = 0
    for l in linhas:
        if l.startswith("## "):
            secao = l
        m = re.match(r"^\|\s*`([^`]+\.cs)`\s*\|", l)
        if m and secao and secao.startswith("## 1."):
            total_arq += 1
            arq = m.group(1)
            b = sorted(blocos.get(arq, []))
            if not b:
                sem_bloco.append(arq)
            else:
                partes = l.split("|")
                # colunas: '', arquivo, linhas, tipos, bloco, coberto, ''
                partes[5] = " " + ", ".join(b) + " "
                l = "|".join(partes)
        m2 = re.match(r"^\|\s*`([^`]+\.cs):\d+`\s*\|", l)
        if m2 and secao and secao.startswith("## 2."):
            b = sorted(blocos.get(m2.group(1), []))
            if b:
                partes = l.split("|")
                partes[-2] = " " + ", ".join(b) + " "
                l = "|".join(partes)
        saida.append(l)
    print("arquivos no mestre:", total_arq, "· sem bloco:", len(sem_bloco), "· blocos com inventário não marcado:", nao_marcados or "nenhum")
    for s in sem_bloco[:30]:
        print("  SEM BLOCO:", s)
    if gravar and not sem_bloco and not nao_marcados:
        open(mestre, "w", encoding="utf-8", newline="").write("\n".join(saida))
        print("gravado:", mestre)
    elif gravar:
        print("(nada gravado: há arquivo sem bloco ou bloco não marcado)")


main()
