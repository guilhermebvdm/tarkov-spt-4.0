r"""Confere as citações `Arquivo.cs:linha` de um doc da reanálise contra o código-fonte.

Complementa o checar_cobertura.py (que só prova que cada membro foi citado):
aqui se prova que o que o doc diz estar numa linha está mesmo lá.

Regras:
  1. Assinatura de catálogo: `- `Membro` (`Arq.cs:N`): `código`` -> o código
     (sem espaços; "..." vale como trecho omitido) tem de estar nas linhas N-1..N+1.
  2. Trecho de código citado: `código` (`Arq.cs:N`) com cara de código
     (contém ( = ; + < >) -> mesmo teste da regra 1.
  3. Nome citado: `Tipo.Membro` (`Arq.cs:N`) -> o último nome aparece em N-1..N+1
     ou a linha N fica dentro do método com esse nome (citação do ponto de chamada).
  4. Nenhuma linha citada pode ser vazia, só chave, só atributo ou fora do arquivo.

5. Com --prova: todo método de corpo longo cita trecho na descrição; todo membro tem descrição;
   a natureza da descrição (dicionário, flag, evento, timestamp, construtor) combina com o tipo declarado.

Uso: python -I checar_citacoes.py <doc.md> [--fonte <pasta>] [--de N] [--ate N] [--prova]
Saída 0 = nenhuma divergência.
"""
import argparse
import os
import re
import sys

PADRAO_FONTE = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                            "..", "..", "..", "references", "eft-decompiled", "Assembly-CSharp")

RE_ASSIN = re.compile(r"^\s*-\s*`([^`]+)`\s*\(`([A-Za-z0-9_\-]+\.cs):(\d+)(?:-(\d+))?`\):\s*`([^`]+)`")
RE_TRECHO = re.compile(r"`([^`]+)`\s*\(`([A-Za-z0-9_\-]+\.cs):(\d+)(?:-(\d+))?`\)")
RE_CITA_PRIMEIRO = re.compile(r"`([A-Za-z0-9_\-]+\.cs):(\d+)(?:-(\d+))?`:\s*`([^`]+)`")
RE_CIT = re.compile(r"([A-Za-z0-9_\-]+\.cs):(\d+)(?:-(\d+))?")
RE_METODO = re.compile(r"^\s*(?:public|private|protected|internal)\b[^=;]*?\b([A-Za-z_][A-Za-z0-9_]*)\s*(?:<[^>]*>)?\s*\(")
RE_VAZIA = re.compile(r"^(|\{|\}|\};|\[[A-Za-z][A-Za-z0-9_, ()\"=.]*\])$")


def carregar_fontes(raiz):
    # várias fontes separadas por ";" em ordem de prioridade (a primeira vence em nome repetido, ex.: Utils.cs do BigBrain x EFT)
    mapa = {}
    for r in raiz.split(";"):
        for pasta, _, arquivos in os.walk(r):
            if any(x in pasta for x in ("graphify", os.sep + "obj", os.sep + "bin")):
                continue
            for a in arquivos:
                if a.endswith(".cs"):
                    mapa.setdefault(a, os.path.join(pasta, a))
    return mapa


class Fontes:
    def __init__(self, raiz):
        self.mapa = carregar_fontes(raiz)
        self.cache = {}

    def linhas(self, arq):
        if arq not in self.cache:
            p = self.mapa.get(arq)
            self.cache[arq] = (open(p, encoding="utf-8", errors="replace").read().split("\n")
                               if p else None)
        return self.cache[arq]


def sem_espaco(s):
    return re.sub(r"\s+", "", s)


def trecho_bate(codigo, src, a, b):
    seg = sem_espaco("".join(src[max(0, a - 2):(b or a) + 1]))
    pos = 0
    for parte in re.split(r"\.\.\.|…", sem_espaco(codigo)):
        parte = parte.strip(";{}")
        if not parte:
            continue
        i = seg.find(parte, pos)
        if i < 0:
            return False
        pos = i + len(parte)
    return True


def metodo_que_contem(src, n):
    for k in range(min(n, len(src)) - 1, max(-1, n - 400), -1):
        m = RE_METODO.match(src[k])
        if m:
            return m.group(1)
    return None


MIN_PROVA = 6


def tamanho_do_corpo(src, n):
    """Linhas do corpo do método declarado na linha n (0 se não for método com corpo)."""
    nivel, abriu = 0, False
    for k in range(n - 1, min(len(src), n + 400)):
        s = src[k].split("//")[0]
        if not abriu and k > n + 3:
            return 0
        if not abriu and (s.rstrip().endswith(";") or "=>" in s):
            return 0
        for ch in s:
            if ch == "{":
                nivel += 1
                abriu = True
            elif ch == "}":
                nivel -= 1
                if abriu and nivel == 0:
                    return k + 1 - n
    return 0


RE_MEMBRO = re.compile(r"^\s*- `([^`]+)` \(`([A-Za-z0-9_\-]+\.cs):(\d+)`\): `([^`]*)`(?: — (.*))?$")
# Natureza da descrição x tipo declarado: pega lista de descrições deslocada (descrição de um membro no vizinho).
REGRAS_TIPO = [
    (r"^(Dicion[aá]rio|Mapa)\b", r"Dictionary<"),
    (r"^Conjunto\b", r"(HashSet<|List<|Queue<)"),
    (r"^Lista\b", r"(List<|\[\])"),
    (r"^(Flag|Indicador|Sinalizador|Booleano|Propriedade booleana)\b", r"\bbool\b"),
    (r"^Evento\b", r"\bevent\b|Action<|GDelegate"),
    (r"^(Timestamp|Temporizador|Momento)\b", r"\bfloat\b|\bdouble\b|=> |Timer|GClass\d+"),
    (r"^Construtor\b", r"public [A-Z]\w+\("),
]


def tipo_incompativel(decl, desc):
    for rd, rt in REGRAS_TIPO:
        if re.match(rd, desc) and not re.search(rt, decl):
            return True
    return False


def parece_codigo(s):
    if re.fullmatch(r"[A-Za-z_][A-Za-z0-9_.:`]*(\(\))?", s):
        return False
    return bool(re.search(r"[(=;+<>]", s))


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser()
    ap.add_argument("doc")
    ap.add_argument("--fonte", default=PADRAO_FONTE)
    ap.add_argument("--de", type=int, default=1)
    ap.add_argument("--ate", type=int, default=10**9)
    ap.add_argument("--prova", action="store_true",
                    help="exige citação de código na descrição de todo método com corpo de MIN_PROVA+ linhas")
    args = ap.parse_args()

    fontes = Fontes(args.fonte)
    doc = open(args.doc, encoding="utf-8").read().split("\n")
    erros = []
    total = 0
    faltando = set()
    em_bloco = False

    for i, linha in enumerate(doc, 1):
        if linha.lstrip().startswith("```"):
            em_bloco = not em_bloco
            continue
        if em_bloco or not (args.de <= i <= args.ate):
            continue
        ja = set()
        if args.prova:
            mm = RE_MEMBRO.match(linha)
            if mm:
                desc = (mm.group(5) or "").strip()
                desc = re.split(r"\.?\s*chamadores \(il-index", desc)[0].strip()
                if not desc:
                    erros.append((i, "sem-descricao", f"{mm.group(2)}:{mm.group(3)}", mm.group(1), "membro sem descrição (marcador apagado em vez de preenchido)"))
                elif tipo_incompativel(mm.group(4), desc):
                    erros.append((i, "descricao-tipo", f"{mm.group(2)}:{mm.group(3)}", mm.group(4)[:90], "descrição: " + desc[:90]))
        m = RE_ASSIN.match(linha)
        if m:
            arq, a, b, codigo = m.group(2), int(m.group(3)), m.group(4), m.group(5)
            src = fontes.linhas(arq)
            if src is None:
                faltando.add(arq)
            else:
                total += 1
                ja.add(m.start(2))
                if not trecho_bate(codigo, src, a, int(b) if b else None):
                    erros.append((i, "assinatura", f"{arq}:{a}", codigo, src[a - 1].strip() if a <= len(src) else "<fora>"))
                elif args.prova and "(" in codigo and tamanho_do_corpo(src, a) >= MIN_PROVA:
                    resto = linha[m.end():]
                    resto = re.split(r"\.?\s*chamadores \(il-index", resto)[0]
                    if not RE_TRECHO.search(resto):
                        erros.append((i, "sem-prova", f"{arq}:{a}", m.group(1), f"corpo de {tamanho_do_corpo(src, a)} linhas sem trecho citado na descrição"))
        for m in RE_TRECHO.finditer(linha):
            if m.start(2) in ja:
                continue
            texto, arq, a, b = m.group(1), m.group(2), int(m.group(3)), m.group(4)
            src = fontes.linhas(arq)
            if src is None:
                faltando.add(arq)
                continue
            total += 1
            ja.add(m.start(2))
            b = int(b) if b else None
            if parece_codigo(texto):
                if not trecho_bate(texto, src, a, b):
                    erros.append((i, "trecho", f"{arq}:{a}", texto, src[a - 1].strip() if a <= len(src) else "<fora>"))
            else:
                nomes = re.findall(r"[A-Za-z_][A-Za-z0-9_]*", texto)
                if not nomes:
                    continue
                nome = nomes[-1]
                seg = "\n".join(src[max(0, a - 2):(b or a) + 1])
                if nome not in seg and metodo_que_contem(src, a) != nome:
                    erros.append((i, "nome", f"{arq}:{a}", texto, src[a - 1].strip() if a <= len(src) else "<fora>"))
        for m in RE_CITA_PRIMEIRO.finditer(linha):
            arq, a, b2, texto = m.group(1), int(m.group(2)), m.group(3), m.group(4)
            src = fontes.linhas(arq)
            if src is None:
                faltando.add(arq)
                continue
            total += 1
            if parece_codigo(texto) and not trecho_bate(texto, src, a, int(b2) if b2 else None):
                erros.append((i, "trecho", f"{arq}:{a}", texto, src[a - 1].strip() if a <= len(src) else "<fora>"))
        for m in RE_CIT.finditer(linha):
            arq, a = m.group(1), int(m.group(2))
            src = fontes.linhas(arq)
            if src is None:
                faltando.add(arq)
                continue
            s = src[a - 1].strip() if 0 < a <= len(src) else "<fora>"
            if s == "<fora>" or RE_VAZIA.match(s):
                erros.append((i, "linha-vazia", f"{arq}:{a}", "", s))

    print(f"citações conferidas: {total}")
    print(f"divergências: {len(erros)}")
    for (i, tipo, onde, doc_txt, src_txt) in erros:
        print(f"  doc:{i} [{tipo}] {onde}")
        if doc_txt:
            print(f"      doc:    {doc_txt[:110]}")
        print(f"      código: {src_txt[:110]}")
    if faltando:
        print("arquivos citados que não existem na fonte:", ", ".join(sorted(faltando)))
    return 1 if erros or faltando else 0


if __name__ == "__main__":
    sys.exit(main())
