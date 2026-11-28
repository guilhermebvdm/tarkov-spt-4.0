r"""Confere as referências CURTAS (`:374-377`) dos docs da reanálise, que o checar_citacoes.py não lê.

Regra de resolução: o arquivo de uma referência curta é o último `Nome.cs` citado antes dela, na mesma seção
(título ou texto), ou o tipo do título da seção (`## `GClass39` ...` -> GClass39.cs). Verifica:
  1. a linha existe no arquivo;
  2. o identificador em crase imediatamente antes da referência (ex.: `IsFullDisappear` (`:374-377`)) aparece
     dentro do intervalo citado, com folga de 2 linhas; se não aparece, é divergência ("identificador").
Referências sem identificador antes só têm a existência da linha conferida.

Uso: python -I checar_citacoes_curtas.py <doc.md> [--fonte <pasta>] [--detalhe]
Saída: contagens e a lista de divergências (doc:linha, arquivo, intervalo, motivo).
"""
import argparse
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
FONTE = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp")
RE_ARQ = re.compile(r"`?((?:EFT/)?[A-Za-z0-9_\-]+\.cs)(?::\d+)?`?")
RE_TIPO_TITULO = re.compile(r"^#{2,4}\s+`?([A-Za-z0-9_\-]+)`?(?:<[^>]*>)?\s+[—\-(]")
RE_CURTA = re.compile(r"(?:`([^`]+)`\s*)?\((?:[^)`]*?)`:(\d+)(?:[-–](\d+))?`")
RE_CURTA2 = re.compile(r"`:(\d+)(?:[-–](\d+))?`")


def indexar(raiz):
    idx = {}
    for r in raiz.split(";"):  # várias fontes, em ordem de prioridade
        for pasta, _, arquivos in os.walk(r):
            if any(x in pasta for x in ("graphify", os.sep + "obj", os.sep + "bin")):
                continue
            for n in arquivos:
                if n.endswith(".cs"):
                    idx.setdefault(n, os.path.join(pasta, n))
    return idx


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser()
    ap.add_argument("doc")
    ap.add_argument("--fonte", default=FONTE)
    ap.add_argument("--detalhe", action="store_true")
    a = ap.parse_args()
    idx = indexar(a.fonte)
    cache = {}

    def linhas(nome):
        nome = os.path.basename(nome)
        if nome not in idx:
            return None
        if nome not in cache:
            cache[nome] = open(idx[nome], encoding="utf-8", errors="ignore").read().split("\n")
        return cache[nome]

    pinned = []  # arquivos do título da seção atual
    cands = []  # arquivos citados na seção atual, do mais recente para o mais antigo
    total = ok = 0
    ruins = []
    sem_arquivo = 0

    def empilhar(nome):
        nome = os.path.basename(nome)
        if nome in cands:
            cands.remove(nome)
        cands.insert(0, nome)

    for n, linha in enumerate(open(a.doc, encoding="utf-8").read().split("\n"), 1):
        del cands[14:]  # mantém só os 14 arquivos mais recentes (candidatos de contexto)
        if linha.startswith("#"):
            # arquivos/tipos citados em títulos de seção ficam "fixos": as tabelas da seção usam linhas desses arquivos
            fixos = [os.path.basename(m.group(1)) for m in RE_ARQ.finditer(linha) if linhas(m.group(1)) is not None]
            fixos += [m.group(1) + ".cs" for m in re.finditer(r"`([A-Za-z][A-Za-z0-9_]*)(?:<[^`>]*>)?(?:\.[\w]+)?(?:\([^`]*\))?`", linha)
                      if linhas(m.group(1) + ".cs") is not None]
            if fixos:
                pinned[:] = list(dict.fromkeys(fixos))[:6]
        mt = RE_TIPO_TITULO.match(linha)
        if mt and linhas(mt.group(1) + ".cs") is not None:
            empilhar(mt.group(1) + ".cs")
        eventos = []
        for m in RE_ARQ.finditer(linha):
            if linhas(m.group(1)) is not None:
                eventos.append((m.start(), "arq", m.group(1)))
        # tipo citado em crase sem ".cs" (`BotSpawner`, `GClass39.method_3`): o arquivo costuma ter o nome do tipo
        for m in re.finditer(r"`([A-Za-z][A-Za-z0-9_]*)(?:<[^`>]*>)?(?:\.[\w]+)?(?:\([^`]*\))?`", linha):
            if linhas(m.group(1) + ".cs") is not None:
                eventos.append((m.start(), "arq", m.group(1) + ".cs"))
        for m in RE_CURTA2.finditer(linha):
            eventos.append((m.start(), "curta", m))
        eventos.sort(key=lambda e: e[0])
        for pos, tipo, val in eventos:
            if tipo == "arq":
                empilhar(val)
                continue
            m = val
            ini = int(m.group(1))
            fim = int(m.group(2) or ini)
            total += 1
            if not cands and not pinned:
                sem_arquivo += 1
                continue
            ordem = list(pinned) + [c for c in cands if c not in pinned]
            antes = linha[max(0, pos - 80):pos]
            ids = re.findall(r"`([A-Za-z_][\w.]*)(?:\([^`]*\))?`", antes)
            ident = ids[-1].split(".")[-1] if ids else None
            if ident and (len(ident) < 4 or ident in ("true", "false", "null")):
                ident = None
            no_alcance = [c for c in ordem if linhas(c) is not None and fim <= len(linhas(c))]
            if not no_alcance:
                ruins.append((n, ordem[0], ini, fim, "linha além do fim em todos os arquivos da seção (%s)" % ", ".join(ordem[:4])))
                continue
            if ident is None:
                ok += 1
                continue
            achou = False
            for c in no_alcance:
                L = linhas(c)
                # janela: até 60 linhas acima (o método que contém a linha costuma ser declarado antes) e 3 abaixo
                if ident in "\n".join(L[max(0, ini - 60):min(len(L), fim + 3)]):
                    achou = True
                    break
            if achou:
                ok += 1
            else:
                ruins.append((n, no_alcance[0], ini, fim, "`%s` não aparece em :%d-%d (±2) de nenhum arquivo da seção (%s)" % (ident, ini, fim, ", ".join(no_alcance[:4]))))
    print("referências curtas: %d · conferidas ok: %d · sem arquivo de contexto: %d · divergências: %d" % (total, ok, sem_arquivo, len(ruins)))
    for r in ruins[: (999 if a.detalhe else 40)]:
        print("  doc:%d %s:%d-%d — %s" % r)


main()
