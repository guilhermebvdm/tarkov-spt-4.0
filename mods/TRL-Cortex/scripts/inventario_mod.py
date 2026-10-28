"""Inventário mecânico de um mod C# para a reanálise do TRL-Cortex.

Lista arquivos, tipos, membros, patches Harmony/SPT, camadas e lógicas BigBrain
e entradas de configuração BepInEx. Gera markdown com a coluna "coberto em"
vazia, para o checklist de cobertura (ver docs/procedimento-reanalise-mods.md §5).

Uso:
    python -I inventario_mod.py <raiz-do-fonte> <saida.md> [--nome NOME] [--sem-membros] [--lista ARQUIVOS.txt]

É baseado em regex, não em parser C#: serve para não esquecer nada, não para
provar semântica. Itens estranhos (tipos aninhados, partial, genéricos) devem
ser conferidos na leitura.
"""

import argparse
import os
import re
import sys

PASTAS_IGNORADAS = {"obj", "bin", ".git", ".vs", "graphify-out", "node_modules"}

RE_TIPO = re.compile(
    r"^\s*(?:\[[^\]]*\]\s*)*"
    r"(?P<mods>(?:(?:public|private|protected|internal|static|abstract|sealed|partial|readonly|unsafe|new|file|ref)\s+)*)"
    r"(?P<kind>class|struct|interface|enum|record)\s+"
    r"(?P<name>[A-Za-z_]\w*)(?P<gen><[^>{]*>)?"
    r"(?:\s*\([^)]*\))?"
    r"(?:\s*:\s*(?P<bases>[^{\n]+?))?\s*(?:where\b[^{\n]*)?\s*(?:\{|$)"
)
RE_METODO = re.compile(
    r"^\s*(?:\[[^\]]*\]\s*)*"
    r"(?P<mods>(?:(?:public|private|protected|internal|static|virtual|override|abstract|sealed|async|extern|unsafe|new|partial|readonly)\s+)+)"
    r"(?P<ret>[\w<>\[\],.?() ]+?)\s+(?P<name>[A-Za-z_]\w*)\s*(?:<[^>(]*>)?\s*\("
)
RE_CTOR_TPL = r"^\s*(?:(?:public|private|protected|internal|static)\s+)+{name}\s*\("
RE_PROP = re.compile(
    r"^\s*(?:\[[^\]]*\]\s*)*"
    r"(?P<mods>(?:(?:public|private|protected|internal|static|virtual|override|abstract|readonly|new)\s+)+)"
    r"(?P<type>[\w<>\[\],.? ]+?)\s+(?P<name>[A-Za-z_]\w*)\s*(?:\{|=>)"
)
RE_CAMPO = re.compile(
    r"^\s*(?:\[[^\]]*\]\s*)*"
    r"(?P<mods>(?:(?:public|private|protected|internal|static|readonly|const|volatile|new)\s+)+)"
    r"(?P<type>[\w<>\[\],.? ]+?)\s+(?P<name>[A-Za-z_]\w*)\s*(?:=|;)"
)
RE_ATTR_PATCH = re.compile(r"\[(HarmonyPatch|HarmonyPrefix|HarmonyPostfix|HarmonyTranspiler|HarmonyFinalizer|PatchPrefix|PatchPostfix|PatchTranspiler|PatchFinalizer|PatchILManipulator)\b[^\]]*\]")
RE_ALVO = re.compile(r"(AccessTools\.\w+\s*\([^;]*|typeof\([^)]*\)\.Get(?:Method|Property|Constructor)s?\s*\([^;]*|\.GetMethod\s*\([^;]*)")
RE_BIGBRAIN = re.compile(r"BrainManager\.(AddCustomLayers?|RemoveLayers?|AddCustomLayer|AddCustomLogic|ExcludeLayers?|RestoreLayers?)\s*\(")
RE_CONFIG = re.compile(r"\.Bind\s*(?:<[^>]*>)?\s*\(")
RE_BEPIN = re.compile(r"\[(BepInPlugin|BepInDependency|BepInIncompatibility|BepInProcess)\b[^\]]*\]")
PALAVRAS_NAO_METODO = {"if", "for", "foreach", "while", "switch", "using", "lock", "return", "catch", "nameof", "typeof", "sizeof", "new", "base", "this"}


def listar_cs(raiz, lista=None):
    if lista:
        with open(lista, encoding="utf-8") as f:
            for linha in f:
                rel = linha.strip()
                if rel and not rel.startswith("#"):
                    yield os.path.join(raiz, rel)
        return
    for pasta, subpastas, arquivos in os.walk(raiz):
        subpastas[:] = sorted(d for d in subpastas if d not in PASTAS_IGNORADAS)
        for nome in sorted(arquivos):
            if nome.endswith(".cs"):
                yield os.path.join(pasta, nome)


def ler(caminho):
    with open(caminho, encoding="utf-8-sig", errors="replace") as f:
        return f.read().splitlines()


def analisar(caminho, rel, com_membros):
    linhas = ler(caminho)
    tipos, membros, patches, bigbrain, configs, bepin = [], [], [], [], [], []
    pilha = []  # [nome, profundidade_na_declaração, já_entrou_no_corpo]
    profundidade = 0
    em_comentario = False

    def atualizar_escopo(texto):
        nonlocal profundidade
        sem_strings = re.sub(r'@?"(?:[^"\\]|\\.)*"|\'(?:[^\'\\]|\\.)\'', "", texto)
        for c in sem_strings:
            if c == "{":
                profundidade += 1
            elif c == "}":
                profundidade -= 1
            for item in pilha:
                if profundidade > item[1]:
                    item[2] = True
            while pilha and pilha[-1][2] and profundidade <= pilha[-1][1]:
                pilha.pop()

    for i, bruta in enumerate(linhas, 1):
        tipo_atual = pilha[-1][0] if pilha else None
        linha = bruta
        if em_comentario:
            if "*/" in linha:
                linha = linha.split("*/", 1)[1]
                em_comentario = False
            else:
                continue
        if "/*" in linha and "*/" not in linha.split("/*", 1)[1]:
            linha = linha.split("/*", 1)[0]
            em_comentario = True
        sem_comentario = linha.split("//", 1)[0]
        if not sem_comentario.strip():
            continue

        m = RE_TIPO.match(sem_comentario)
        if m:
            nome = m.group("name")
            pilha.append([nome, profundidade, False])
            bases = (m.group("bases") or "").strip()
            tipos.append((i, m.group("kind"), nome + (m.group("gen") or ""), " ".join(m.group("mods").split()), bases))
            atualizar_escopo(sem_comentario)
            continue
        processar_linha(i, sem_comentario, tipo_atual, com_membros, patches, bigbrain, configs, bepin, membros)
        atualizar_escopo(sem_comentario)
    return {
        "rel": rel, "linhas": len(linhas), "vazio": sum(1 for l in linhas if l.strip()) == 0,
        "tipos": tipos, "membros": membros, "patches": patches,
        "bigbrain": bigbrain, "configs": configs, "bepin": bepin,
    }


def processar_linha(i, sem_comentario, tipo_atual, com_membros, patches, bigbrain, configs, bepin, membros):
    for a in RE_ATTR_PATCH.finditer(sem_comentario):
        patches.append((i, tipo_atual, "atributo", a.group(0)))
    for a in RE_ALVO.finditer(sem_comentario):
        patches.append((i, tipo_atual, "alvo", a.group(0).strip()[:160]))
    if RE_BIGBRAIN.search(sem_comentario):
        bigbrain.append((i, tipo_atual, sem_comentario.strip()[:160]))
    if RE_CONFIG.search(sem_comentario):
        configs.append((i, tipo_atual, sem_comentario.strip()[:160]))
    for a in RE_BEPIN.finditer(sem_comentario):
        bepin.append((i, a.group(0)[:160]))

    if not com_membros:
        return
    m = RE_METODO.match(sem_comentario)
    if m and m.group("name") not in PALAVRAS_NAO_METODO and m.group("ret").split()[-1] not in PALAVRAS_NAO_METODO:
        membros.append((i, tipo_atual, "método", m.group("name"), " ".join(m.group("mods").split())))
        return
    if tipo_atual and re.match(RE_CTOR_TPL.format(name=re.escape(tipo_atual)), sem_comentario):
        membros.append((i, tipo_atual, "construtor", tipo_atual, ""))
        return
    m = RE_PROP.match(sem_comentario)
    if m and m.group("type").split()[-1] not in PALAVRAS_NAO_METODO:
        membros.append((i, tipo_atual, "propriedade", m.group("name"), " ".join(m.group("mods").split())))
        return
    m = RE_CAMPO.match(sem_comentario)
    if m and m.group("type").split()[-1] not in PALAVRAS_NAO_METODO:
        membros.append((i, tipo_atual, "campo", m.group("name"), " ".join(m.group("mods").split())))


def esc(texto):
    return (texto or "").replace("|", "\\|")


def gerar(raiz, nome, com_membros, lista=None):
    arquivos = [analisar(p, os.path.relpath(p, raiz).replace("\\", "/"), com_membros) for p in listar_cs(raiz, lista)]
    total = sum(a["linhas"] for a in arquivos)
    out = [
        f"# Inventário — {nome}",
        "",
        f"> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `{raiz.replace(os.sep, '/')}`.",
        "> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.",
        "",
        "## Resumo",
        "",
        f"- Arquivos `.cs`: **{len(arquivos)}** · Linhas: **{total}**",
        f"- Tipos: **{sum(len(a['tipos']) for a in arquivos)}**",
        f"- Ocorrências de patch (atributos + alvos): **{sum(len(a['patches']) for a in arquivos)}**",
        f"- Chamadas BigBrain: **{sum(len(a['bigbrain']) for a in arquivos)}** · Entradas de configuração (`.Bind`): **{sum(len(a['configs']) for a in arquivos)}**",
        f"- Arquivos vazios (stubs): **{sum(1 for a in arquivos if a['vazio'])}**",
        "",
        "## 1. Arquivos",
        "",
        "| Arquivo | Linhas | Tipos | Bloco | Coberto em |",
        "|---|---|---|---|---|",
    ]
    for a in arquivos:
        tipos = ", ".join(t[2] for t in a["tipos"]) or ("*(vazio)*" if a["vazio"] else "—")
        out.append(f"| `{a['rel']}` | {a['linhas']} | {esc(tipos)} | | |")

    out += ["", "## 2. Tipos", "", "| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |", "|---|---|---|---|---|---|"]
    for a in arquivos:
        for (i, kind, name, mods, bases) in a["tipos"]:
            out.append(f"| `{a['rel']}:{i}` | {kind} | `{esc(name)}` | {mods} | {esc(bases)} | |")

    out += ["", "## 3. Patches (atributos e alvos)", "", "| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |", "|---|---|---|---|---|"]
    for a in arquivos:
        for (i, tipo, kind, txt) in a["patches"]:
            out.append(f"| `{a['rel']}:{i}` | `{tipo}` | {kind} | `{esc(txt)}` | |")

    out += ["", "## 4. Chamadas BigBrain", "", "| Arquivo:linha | Classe | Trecho | Coberto em |", "|---|---|---|---|"]
    for a in arquivos:
        for (i, tipo, txt) in a["bigbrain"]:
            out.append(f"| `{a['rel']}:{i}` | `{tipo}` | `{esc(txt)}` | |")

    out += ["", "## 5. Configuração (`.Bind`)", "", "| Arquivo:linha | Classe | Trecho | Coberto em |", "|---|---|---|---|"]
    for a in arquivos:
        for (i, tipo, txt) in a["configs"]:
            out.append(f"| `{a['rel']}:{i}` | `{tipo}` | `{esc(txt)}` | |")

    out += ["", "## 6. Atributos BepInEx", "", "| Arquivo:linha | Atributo | Coberto em |", "|---|---|---|"]
    for a in arquivos:
        for (i, txt) in a["bepin"]:
            out.append(f"| `{a['rel']}:{i}` | `{esc(txt)}` | |")

    if com_membros:
        out += ["", "## 7. Membros", "", "| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |", "|---|---|---|---|---|---|"]
        for a in arquivos:
            for (i, tipo, kind, name, mods) in a["membros"]:
                out.append(f"| `{a['rel']}:{i}` | `{tipo}` | {kind} | `{name}` | {mods} | |")
    return "\n".join(out) + "\n"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("raiz")
    ap.add_argument("saida")
    ap.add_argument("--nome", default=None)
    ap.add_argument("--sem-membros", action="store_true")
    ap.add_argument("--lista", default=None, help="arquivo com caminhos .cs relativos à raiz, um por linha")
    args = ap.parse_args()
    raiz = os.path.abspath(args.raiz)
    if not os.path.isdir(raiz):
        sys.exit(f"raiz não encontrada: {raiz}")
    texto = gerar(raiz, args.nome or os.path.basename(raiz), not args.sem_membros, args.lista)
    with open(args.saida, "w", encoding="utf-8", newline="\n") as f:
        f.write(texto)
    print(f"ok: {args.saida}")


if __name__ == "__main__":
    main()
