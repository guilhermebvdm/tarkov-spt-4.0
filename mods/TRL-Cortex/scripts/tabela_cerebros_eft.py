"""Tabela cérebro × camada do EFT, gerada do Assembly-CSharp descompilado.

Lê `StandartBotBrain.Activate` (papel → cérebro) e o construtor de cada `BaseBrain`
(`method_0(id, camada, activeOnStart)`), e resolve nome (`Name()`), prioridade e alias
de cada camada. Ver docs/procedimento-reanalise-mods.md §3.0 (EFT núcleo).

Uso:
    python -I tabela_cerebros_eft.py <Assembly-CSharp> <saida.md>
"""

import collections
import os
import re
import sys

RE_TIPO = re.compile(r"^(?:public|internal)?\s*(?:abstract |sealed |static |partial )*(?:class|struct|enum|interface)\s+(\w+)", re.M)
# "Tipo var = new Tipo(owner, P" ou "Campo_0 = new Tipo(owner, P"
# [Oo]wner: alguns construtores usam o campo `Owner` (GClass360), outros o parâmetro `owner` (fechamento 2026-11-01)
RE_NEW = re.compile(r"(?:(\w+) )?(\w+) = new (\w+)\([Oo]wner(?:, (-?\d+|\w+(?:\.\w+)*))?")
RE_INLINE = re.compile(r"method_0\((\d+), new (\w+)\([Oo]wner(?:, (-?\d+|\w+(?:\.\w+)*))?[^;]*, (?:activeOnStart: )?(true|false|\w+)\)")
RE_ADD = r"method_0\((\d+), {var}, (?:activeOnStart: )?(true|false|\w+)\)"


def indexar(raiz):
    idx = {}
    for pasta, subpastas, arquivos in os.walk(raiz):
        subpastas[:] = [d for d in subpastas if "graphify" not in d]
        for nome in arquivos:
            if nome.endswith(".cs"):
                caminho = os.path.join(pasta, nome)
                with open(caminho, encoding="utf-8", errors="replace") as f:
                    for m in RE_TIPO.finditer(f.read()):
                        idx.setdefault(m.group(1), caminho)
    return idx


def main():
    raiz, saida = sys.argv[1], sys.argv[2]
    idx = indexar(raiz)
    cache = {}

    def ler(n):
        if n not in cache:
            with open(idx[n], encoding="utf-8", errors="replace") as f:
                cache[n] = f.read()
        return cache[n]

    def alias(n):
        m = re.match(r"// \[SPT 4.1 alias[^\]]*\] (\S+)", ler(n))
        return m.group(1) if m else ""

    def nome_literal(n, metodo):
        # sobe a herança até achar "return \"...\"" no override
        visto = set()
        while n in idx and n not in visto:
            visto.add(n)
            t = ler(n)
            m = re.search(r"public override string " + metodo + r"\(\)\s*\{\s*return \"([^\"]*)\";", t)
            if m:
                return m.group(1)
            if re.search(r"public override string " + metodo + r"\(\)", t):
                return None  # existe, mas não é literal
            b = re.search(r"class " + n + r"\s*:\s*(\w+)", t)
            n = b.group(1) if b else None
        return None

    def linhas(n):
        return ler(n).count("\n") + 1

    papeis = collections.defaultdict(list)
    pendentes = []
    for l in ler("StandartBotBrain").split("\n"):
        m = re.search(r"case WildSpawnType\.(\w+):", l)
        if m:
            pendentes.append(m.group(1))
            continue
        if "default:" in l:
            pendentes.append("(default)")
            continue
        m = re.search(r"BaseBrain = new (\w+)\(BotOwner_0(.*)\);", l)
        if m:
            extra = m.group(2).strip(", ")
            for r in pendentes:
                papeis[m.group(1)].append(r + (f" [{extra}]" if extra else ""))
            pendentes = []

    out = [
        "# EFT — Tabela de cérebros e camadas (gerada por script)", "",
        "> Gerada por `mods/TRL-Cortex/scripts/tabela_cerebros_eft.py` a partir de `references/eft-decompiled/Assembly-CSharp/` "
        "(`StandartBotBrain.Activate` + construtor de cada `BaseBrain`). **Alias** = rótulo comunitário SPT 4.1, não verificado. "
        "**`Name()`** = nome real, que é o que o BigBrain usa em `RemoveLayer`; *não literal* = calculado em runtime (o BigBrain não consegue removê-la por um nome fixo confiável). "
        "**Prioridade:** maior vence. **Condicional:** a camada é criada dentro de um `if` do construtor.", "",
        "Comum a todos os cérebros (`BaseBrain.cs:17-28`, `:82-118`): camada de debug ID 1000 (`GClass71`) e camadas de evento 501-507 conforme `EventsPriority()`.", "",
    ]
    todas = collections.Counter()
    prios = collections.defaultdict(set)
    cerebros_por_camada = collections.defaultdict(set)
    for b in sorted(papeis, key=lambda x: papeis[x][0]):
        t = ler(b)
        corpo = t.split("\n")
        out += [
            f"## `{b}` — {alias(b)} — ShortName `{nome_literal(b, 'ShortName')}`", "",
            f"Papéis: {', '.join(papeis[b])} · arquivo `{os.path.relpath(idx[b], raiz).replace(os.sep, '/')}`", "",
            "| ID | Camada | Alias | `Name()` | Prioridade | Ativa no início | Linha | Condicional |",
            "|---|---|---|---|---|---|---|---|",
        ]
        linhas_tab = []
        for i, l in enumerate(corpo, 1):
            achado = None
            m = RE_INLINE.search(l)
            if m and m.group(2) in idx:
                achado = (m.group(1), m.group(2), m.group(3) or "?", m.group(4))
            else:
                m = RE_NEW.search(l)
                if m and m.group(3) in idx and m.group(3) not in papeis:
                    var = m.group(2)
                    for j in range(i - 1, min(i + 20, len(corpo))):  # GClass315: o method_0 vem 13 linhas depois do new
                        mm = re.search(RE_ADD.format(var=re.escape(var)), corpo[j])
                        if mm:
                            achado = (mm.group(1), m.group(3), m.group(4) or "?", mm.group(2))
                            break
            if not achado:
                continue
            cid, cls, pr, ativa = achado
            indent = len(l) - len(l.lstrip("\t"))
            cond = "sim" if indent > 2 else ""
            nm = nome_literal(cls, "Name")
            nm_txt = f"`{nm}`" if nm is not None else "*não literal*"
            todas[(cls, nm_txt)] += 1
            prios[(cls, nm_txt)].add(pr)
            cerebros_por_camada[(cls, nm_txt)].add(b)
            linhas_tab.append(f"| {cid} | `{cls}` | {alias(cls)} | {nm_txt} | {pr} | {ativa} | {i} | {cond} |")
        out += linhas_tab + [""]

    out += [
        "## Índice de camadas", "",
        "| Camada | Alias | `Name()` | Nº de cérebros | Prioridades usadas | Linhas do arquivo |",
        "|---|---|---|---|---|---|",
    ]
    for (c, n), k in sorted(todas.items(), key=lambda x: (-x[1], x[0][0])):
        ps = ", ".join(sorted(prios[(c, n)], key=lambda s: (len(s), s)))
        out.append(f"| `{c}` | {alias(c)} | {n} | {k} | {ps} | {linhas(c)} |")
    with open(saida, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out) + "\n")
    print(f"{len(papeis)} cérebros; {len(todas)} camadas distintas; {sum(todas.values())} ocorrências")


if __name__ == "__main__":
    main()
