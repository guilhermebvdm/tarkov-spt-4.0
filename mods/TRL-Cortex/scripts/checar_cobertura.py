"""Confere se um doc de bloco cobre todos os itens do inventário do bloco.

Para cada linha `arquivo:linha` do inventário, procura o nome do item (tipo, campo,
propriedade, método) no texto do doc. Marca os encontrados na coluna "Coberto em"
e lista os que faltam. Ver docs/procedimento-reanalise-mods.md §5 e §6.

Uso:
    python -I checar_cobertura.py <doc.md> <inventario.md> <rotulo-do-bloco> [--marcar] [--sem-const]

Sem --marcar só relata. Com --marcar, grava "<rotulo> §doc" no inventário.
--sem-const ignora campos `public const` (ex.: IDs de camada já tabelados por script).
Sai com código 1 se faltar algum item.

Se o doc tem uma seção cujo título cita o tipo (ex.: "## `GClass350` — PmcUsec"), o membro
desse tipo precisa aparecer DENTRO dessa seção, não em qualquer lugar do doc.

Regra: cada membro precisa estar escrito por extenso no doc. Intervalos
("Float_1…Float_9") e "demais membros" não contam (ver procedimento §6).
"""

import re
import sys


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    marcar = "--marcar" in sys.argv
    if len(args) != 3:
        sys.exit(__doc__)
    doc_path, inv_path, rotulo = args
    with open(doc_path, encoding="utf-8") as f:
        doc = f.read()
    with open(inv_path, encoding="utf-8") as f:
        inv = f.read().split("\n")

    # Seções do doc: cada título (#, ##, ###…) até o próximo título de nível igual ou maior.
    # Um membro do tipo T precisa aparecer numa seção cujo título cite `T`; se nenhum título
    # cita T, vale o doc inteiro (blocos organizados por tema, não por tipo).
    titulos = [(m.start(), len(m.group(1)), m.group(2)) for m in re.finditer(r"^(#+) (.*)$", doc, re.M)]
    secoes = {}
    for i, (ini, nivel, titulo) in enumerate(titulos):
        fim = len(doc)
        for ini2, nivel2, _ in titulos[i + 1:]:
            if nivel2 <= nivel:
                fim = ini2
                break
        for tipo in re.findall(r"`(\w+)(?:<[^`]*>)?`", titulo):
            secoes.setdefault(tipo, []).append(doc[ini:fim])
    ignorar = ("public const",) if "--sem-const" in sys.argv else ()

    faltando = []
    saida = []
    for linha in inv:
        m = re.match(r"\| `([^`:]+):(\d+)` \|", linha)
        if m and linha.endswith("| |"):
            campos = re.findall(r"`([^`]+)`", linha)
            nome = re.sub(r"<.*", "", campos[-1])
            tipo = re.sub(r"<.*", "", campos[1]) if len(campos) > 2 else None
            alvo = "\n".join(secoes[tipo]) if tipo in secoes else doc
            if any(f"| {mod} |" in linha for mod in ignorar):
                saida.append(linha)
                continue
            if nome in alvo or nome.startswith(("AccessTools", "[")):
                if marcar:
                    linha = linha[:-3] + f"| {rotulo} §doc |"
            else:
                faltando.append(f"{m.group(1)}:{m.group(2)}  {nome}")
        elif marcar and re.match(r"\| `[^`:]+` \| \d+ \| .* \| \| \|$", linha):
            linha = linha[:-7] + f"| {rotulo} | {rotulo} §doc |"
        saida.append(linha)

    # Texto-padrão: a mesma frase repetida em vários itens, trocando só o nome do membro,
    # cobre o inventário sem explicar nada. Normaliza nomes em crases, números e
    # citações de linha, e acusa frases longas que se repetem LIMITE_REPETICAO+ vezes.
    LIMITE_REPETICAO = 5
    contagem = {}
    for linha_doc in doc.split("\n"):
        texto = linha_doc.strip()
        if not texto or texto.startswith(("|", "#", "```")):
            continue
        norm = re.sub(r"`[^`]*`", "`X`", texto)
        norm = re.sub(r"\d+", "N", norm)
        norm = re.sub(r"^[-*\s]*(\*\*[^*]+\*\*:?)?\s*", "", norm)
        # Partes geradas pelo gerar_esqueleto.py são padronizadas de propósito: só conta a descrição.
        sem_rotulo = re.sub(r"^[^*`]{1,40}:\*\*\s*", "", norm)
        if re.match(r"^(`X`, N linhas|(Temporizadores|Inscrições em evento|Laços|Física e navegação|Alocações): "
                    r"|construtor chamado por \(il-index|Fatos copiados do código|_Preenchido pelo revisor"
                    r"|> Esqueleto gerado"
                    # veredito uniforme e deliberado dos blocos de catálogo enxuto (bosses/eventos): decisão de família, não descrição
                    r"|ficar no vanilla \(|descartar \()", sem_rotulo) or not sem_rotulo:
            continue
        if "chamado por despacho virtual" in norm:  # texto gerado pelo preencher_enxuto.py, não descrição
            continue
        norm = re.sub(r"^`X` \(`X`\): `X` — ", "", norm)
        norm = re.sub(r"\.?\s*chamadores \(il-index.*$", "", norm)
        if len(norm) < 30:
            continue
        contagem[norm] = contagem.get(norm, 0) + 1
    repetidas = sorted(((n, t) for t, n in contagem.items() if n >= LIMITE_REPETICAO), reverse=True)

    pendentes = doc.count("✍️")
    if marcar and not faltando and not repetidas and not pendentes:
        with open(inv_path, "w", encoding="utf-8", newline="\n") as f:
            f.write("\n".join(saida))

    total = sum(1 for l in inv if re.match(r"\| `[^`:]+:\d+` \|", l))
    print(f"itens com arquivo:linha no inventário: {total}")
    print(f"sem cobertura no doc: {len(faltando)}")
    for item in faltando:
        print("  " + item)
    print(f"frases-padrão repetidas ({LIMITE_REPETICAO}+ vezes): {len(repetidas)}")
    for n, t in repetidas[:15]:
        print(f"  {n}x  {t[:110]}")
    print(f"marcadores ✍️ pendentes: {pendentes}")
    if marcar and (faltando or repetidas or pendentes):
        print("(nada foi marcado: corrija o doc e rode de novo)")
    sys.exit(1 if (faltando or repetidas or pendentes) else 0)


if __name__ == "__main__":
    main()
