r"""Gera o esqueleto de um doc de catálogo da reanálise a partir do inventário do bloco.

Tudo o que dá para tirar do código vem pronto e copiado: título de cada tipo, linha da declaração,
cada membro com a declaração real da linha, chamadores de cada método (il-index), onde o tipo é criado,
e fatos de custo (temporizadores, inscrições em evento, laços, física/navegação, alocações).
O executor só preenche os marcadores ✍️ com texto em português; não edita o que foi gerado.

Uso (da raiz do repositório):
  python -I mods/TRL-Cortex/scripts/gerar_esqueleto.py <inventario.md> <saida.md> --titulo "N11 — ..."
      [--fonte <pasta .cs>] [--sem-chamadores]

Não sobrescreve a saída se ela já existir (use --forcar).
"""
import argparse
import os
import re
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor
from datetime import date

RAIZ_REPO = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
PADRAO_FONTE = os.path.join(RAIZ_REPO, "references", "eft-decompiled", "Assembly-CSharp")
IL_INDEX = os.path.join(RAIZ_REPO, "scripts", "il-index", "bin", "tool", "il-index.dll")

MARCA = "✍️ DESCREVER"
MAX_CODIGO = 140
MAX_CHAMADORES = 8
MAX_FATOS = 12

RE_LINHA_TABELA = re.compile(r"^\|(.+)\|\s*$")
RE_CIT = re.compile(r"`([^`:]+\.cs):(\d+)`")
FATOS = [
    ("Temporizadores", re.compile(r"Time\.time\s*[+-]\s*[^=]|Time\.time\s*>|<\s*Time\.time|Time\.time\s*<|>\s*Time\.time")),
    ("Inscrições em evento", re.compile(r"[+-]=\s*(?:new\s|delegate|[A-Za-z_][\w.]*\s*;)|Delegate\.(?:Combine|Remove)")),
    ("Laços", re.compile(r"^\s*(?:foreach|for|while)\s*\(")),
    ("Física e navegação", re.compile(r"\bPhysics\.|\bNavMesh\.|Raycast|Linecast|SphereCast|OverlapSphere|CalculatePath|GetComponent")),
    ("Alocações", re.compile(r"new\s+(?:List|Dictionary|HashSet|Queue|Stack)<|\.ToList\(|\.ToArray\(|new\s+\w+\[")),
]


def celulas(linha):
    m = RE_LINHA_TABELA.match(linha)
    return [c.strip() for c in m.group(1).split("|")] if m else None


def ler_inventario(caminho):
    texto = open(caminho, encoding="utf-8").read().split("\n")
    secao = None
    arquivos, tipos, membros = {}, [], []
    for linha in texto:
        if linha.startswith("## "):
            secao = linha
            continue
        c = celulas(linha)
        if not c or c[0].startswith("---") or c[0].startswith("Arquivo"):
            continue
        if secao and secao.startswith("## 1."):
            arquivos[c[0].strip("`")] = int(c[1])
        elif secao and secao.startswith("## 2."):
            m = RE_CIT.search(c[0])
            if m:
                tipos.append({"arq": m.group(1), "linha": int(m.group(2)), "especie": c[1],
                              "nome": c[2].strip("`"), "herda": c[4]})
        elif secao and secao.startswith("## 7."):
            m = RE_CIT.search(c[0])
            if m:
                membros.append({"arq": m.group(1), "linha": int(m.group(2)), "tipo": c[1].strip("`"),
                                "especie": c[2], "nome": c[3].strip("`"), "mods": c[4]})
    return arquivos, tipos, membros


class Fontes:
    def __init__(self, raiz):
        self.mapa = {}
        for pasta, _, nomes in os.walk(raiz):
            for n in nomes:
                if n.endswith(".cs"):
                    self.mapa.setdefault(n, os.path.join(pasta, n))
        self.cache = {}

    def linhas(self, arq):
        if arq not in self.cache:
            self.cache[arq] = open(self.mapa[arq], encoding="utf-8", errors="replace").read().split("\n")
        return self.cache[arq]


def sem_strings(s):
    return re.sub(r"\"(?:\\.|[^\"\\])*\"|'(?:\\.|[^'\\])'", "\"\"", s)


def fim_do_bloco(src, ini):
    nivel, abriu = 0, False
    for k in range(ini - 1, len(src)):
        s = sem_strings(src[k].split("//")[0])
        for ch in s:
            if ch == "{":
                nivel += 1
                abriu = True
            elif ch == "}":
                nivel -= 1
                if abriu and nivel == 0:
                    return k + 1
        if not abriu and s.rstrip().endswith(";"):
            return k + 1
    return len(src)


def codigo(s):
    s = s.strip().replace("`", "'")
    if s.endswith("{"):
        s = s[:-1].rstrip()
    if len(s) > MAX_CODIGO:
        s = s[:MAX_CODIGO - 10].rstrip() + " …"
    return s


def declaracao(src, n):
    """Declaração da linha n; junta linhas seguintes se a lista de parâmetros não fecha."""
    s = src[n - 1].strip()
    k = n
    while s.count("(") > s.count(")") and k < len(src) and k < n + 4:
        s += " " + src[k].strip()
        k += 1
    return codigo(s)


def contar_params(sig):
    i = sig.find("(")
    if i < 0:
        return None
    nivel, atual, n = 0, "", 0
    for ch in sig[i + 1:]:
        if ch in "<([":
            nivel += 1
        elif ch in ">)]":
            if nivel == 0 and ch == ")":
                break
            nivel -= 1
        if ch == "," and nivel == 0:
            n += 1
            atual = ""
        else:
            atual += ch
    return n + 1 if (atual.strip() or n) else 0


def namespace(src):
    for linha in src[:40]:
        m = re.match(r"^\s*namespace\s+([\w.]+)", linha)
        if m:
            return m.group(1) + "."
    return ""


def consultar(alvo):
    try:
        r = subprocess.run(["dotnet", IL_INDEX, "callers", alvo, "--asm", "eft"],
                           capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=120)
    except Exception as e:  # noqa: BLE001
        return {"erro": str(e)}
    blocos, atual = [], None
    for linha in r.stdout.split("\n"):
        m = re.match(r"^callers of (.+?)\s+\[", linha)
        if m:
            atual = {"sig": m.group(1), "chamadores": []}
            blocos.append(atual)
            continue
        m = re.match(r"^\s+(call|callvirt|newobj|ldftn|ldvirtftn)\s+(.+?)\s+\[[^\]]+\](?:\s+(x\d+))?", linha)
        if m and atual is not None:
            quem = re.sub(r"\(.*\)", "", m.group(2)).replace("`1", "<T>").replace("`2", "<T1,T2>")
            atual["chamadores"].append((m.group(1), quem, m.group(3) or ""))
    if not blocos:
        return {"erro": "não resolvido no il-index"}
    return {"blocos": blocos}


def formatar_chamadores(res, n_params):
    if "erro" in res:
        return f"chamadores: {res['erro']}"
    blocos = res["blocos"]
    if n_params is not None:
        iguais = [b for b in blocos if contar_params(b["sig"]) == n_params]
        if iguais:
            blocos = iguais
    lista = []
    for b in blocos:
        for op, quem, vezes in b["chamadores"]:
            item = f"`{quem}`" + (f" {vezes.replace('x', '×')}" if vezes else "") + (" (ponteiro)" if op.startswith("ld") else "")
            if item not in lista:
                lista.append(item)
    if not lista:
        return "chamadores (il-index): **nenhum**"
    extra = f" e mais {len(lista) - MAX_CHAMADORES}" if len(lista) > MAX_CHAMADORES else ""
    nota = " (sobrecargas com o mesmo nº de parâmetros somadas)" if len(blocos) > 1 else ""
    return "chamadores (il-index" + nota + "): " + ", ".join(lista[:MAX_CHAMADORES]) + extra


CICLO_DE_VIDA = {"EFT.BotOwner::Create", "EFT.BotOwner::method_10", "EFT.BotOwner::Dispose", "EFT.BotOwner::PreActivate"}
MAX_ENTRADAS = 6


def classe_de_entrada(op, quem):
    """Classifica o chamador pelo nome do método: só heurística, o executor confirma."""
    if op.startswith("ld"):
        return "delegado/evento"
    nome = quem.split("::")[-1]
    if nome == "UpdateNodeByBrain":
        return "nó"
    if nome in ("GetDecision", "ShallUseNow", "FindPoint") or nome.startswith("End"):
        return "camada"
    return "outro"


def tabela_quem_chama(tipos, membros, resultados, nome_il, fontes):
    """§2 gerada: para cada tipo de 1º nível, os métodos chamados de fora dele (sem o ciclo de vida do BotOwner)."""
    linhas = ["Gerada pelo `gerar_esqueleto.py` a partir do il-index. **Entradas externas:** métodos do tipo chamados por outro tipo, "
              "sem o ciclo de vida do `BotOwner` (`Create`, `method_10`, `Dispose`). **Classe:** heurística pelo nome do chamador "
              "(`UpdateNodeByBrain` = nó, a cada frame enquanto a decisão dura; `GetDecision`/`ShallUseNow`/`FindPoint`/`End…` = camada; "
              "ponteiro = delegado ou evento; resto = outro). Tipo que entra por evento aparece como \"só ciclo de vida\" "
              "(a inscrição fica no `Activate`): veja \"Inscrições em evento\" no catálogo. A última coluna é do executor, com citação.",
              "",
              "| Tipo | Entradas externas (método ← chamador) | Classe | Frequência real e trava interna |",
              "|---|---|---|---|"]
    for t in tipos:
        if t["pai"]:
            continue
        proprio = nome_il(t).replace("`1", "<T>").replace("`2", "<T1,T2>")
        entradas, classes = [], []
        for m in membros:
            if m["tipo"] != t["nome"] or m["arq"] != t["arq"] or m["especie"] != "método":
                continue
            res = resultados.get(f"{nome_il(t)}::{m['nome']}", {})
            if "blocos" not in res:
                continue
            n_params = contar_params(declaracao(fontes.linhas(m["arq"]), m["linha"]))
            blocos = [b for b in res["blocos"] if contar_params(b["sig"]) == n_params] or res["blocos"]
            externos = []
            for b in blocos:
                for op, quem, _ in b["chamadores"]:
                    tipo_chamador = quem.split("::")[0]
                    if tipo_chamador == proprio or tipo_chamador.startswith(proprio + "/") or quem in CICLO_DE_VIDA:
                        continue
                    if quem not in externos:
                        externos.append(quem)
                        c = classe_de_entrada(op, quem)
                        if c not in classes:
                            classes.append(c)
            if externos:
                mais = f" +{len(externos) - 4}" if len(externos) > 4 else ""
                item = f"`{m['nome']}` ← " + ", ".join(f"`{q}`" for q in externos[:4]) + mais
                if item not in entradas:
                    entradas.append(item)
        if not entradas:
            txt, cls = "só ciclo de vida ou nenhuma", "—"
        else:
            mais = f"; e mais {len(entradas) - MAX_ENTRADAS} métodos" if len(entradas) > MAX_ENTRADAS else ""
            txt, cls = "; ".join(entradas[:MAX_ENTRADAS]) + mais, ", ".join(classes)
        linhas.append(f"| `{t['nome']}` | {txt} | {cls} | {MARCA} |")
    return linhas


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser()
    ap.add_argument("inventario")
    ap.add_argument("saida")
    ap.add_argument("--titulo", required=True)
    ap.add_argument("--fonte", default=PADRAO_FONTE)
    ap.add_argument("--sem-chamadores", action="store_true")
    ap.add_argument("--forcar", action="store_true")
    args = ap.parse_args()

    if os.path.exists(args.saida) and not args.forcar:
        sys.exit(f"{args.saida} já existe; use --forcar para sobrescrever")

    fontes = Fontes(args.fonte)
    arquivos, tipos, membros = ler_inventario(args.inventario)

    for t in tipos:
        src = fontes.linhas(t["arq"])
        t["fim"] = fim_do_bloco(src, t["linha"])
        t["decl"] = codigo(src[t["linha"] - 1])
        m = re.search(r"\b" + re.escape(t["nome"]) + r"\s*<([^>]*)>", src[t["linha"] - 1])
        t["aridade"] = len(m.group(1).split(",")) if m else 0
        t["ns"] = namespace(src)
    for t in tipos:
        pais = [p for p in tipos if p is not t and p["arq"] == t["arq"] and p["linha"] < t["linha"] <= p["fim"]]
        t["pai"] = max(pais, key=lambda p: p["linha"]) if pais else None

    def nome_il(t):
        base = t["nome"] + (f"`{t['aridade']}" if t["aridade"] else "")
        return (nome_il(t["pai"]) + "/" + base) if t["pai"] else t["ns"] + base

    consultas = set()
    if not args.sem_chamadores:
        for t in tipos:
            if t["especie"] != "enum":
                consultas.add(f"{nome_il(t)}::.ctor")
        for m in membros:
            if m["especie"] == "método":
                t = next((x for x in tipos if x["nome"] == m["tipo"] and x["arq"] == m["arq"]), None)
                if t:
                    consultas.add(f"{nome_il(t)}::{m['nome']}")
        print(f"consultando o il-index: {len(consultas)} alvos …", flush=True)
        with ThreadPoolExecutor(max_workers=8) as ex:
            resultados = dict(zip(sorted(consultas), ex.map(consultar, sorted(consultas))))
    else:
        resultados = {}

    saida = []
    w = saida.append
    w("---")
    w(f"title: EFT núcleo — {args.titulo}")
    w("fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)")
    w(f"date: {date.today().isoformat()}")
    w("authors: [Saraiva, Gemini, Claude]")
    w("status: esqueleto")
    w("executor: Gemini (catálogo com prova, última coluna da §2) · Claude (§1, §4 e conferência dos achados)")
    w("---")
    w("")
    w(f"# EFT núcleo — {args.titulo}")
    w("")
    w(f"> Esqueleto gerado por `mods/TRL-Cortex/scripts/gerar_esqueleto.py` em {date.today().isoformat()}. "
      "Tudo que não é marcador ✍️ foi copiado do código ou do il-index: **não edite** títulos de tipo, linhas de membro "
      "até o `—`, nem os blocos \"Fatos copiados\". Preencha só os ✍️; ao terminar, `grep -c \"✍️\"` tem de dar 0.")
    w("")
    w("## 1. Resumo")
    w("")
    w("_Preenchido pelo revisor (Claude) depois do catálogo._")
    w("")
    w("## 2. Quem chama")
    w("")
    if resultados:
        for linha in tabela_quem_chama(tipos, membros, resultados, nome_il, fontes):
            w(linha)
    else:
        w(f"{MARCA} (gerado sem chamadores: preencher com `il-index callers`)")
    w("")
    w("## 3. Catálogo")
    w("")

    por_tipo = {}
    for m in membros:
        por_tipo.setdefault((m["arq"], m["tipo"]), []).append(m)

    for t in tipos:
        src = fontes.linhas(t["arq"])
        nivel = "###" if t["pai"] else "##"
        pai = f" (aninhada em `{t['pai']['nome']}`)" if t["pai"] else ""
        w(f"{nivel} `{t['nome']}`{pai} — {MARCA} (apelido de 2 a 5 palavras)")
        w("")
        herda = f", herda de `{t['herda'].split('(')[0].strip()}`" if t["herda"] else ""
        w(f"`{t['arq']}`, {arquivos.get(t['arq'], '?')} linhas{herda}. Declaração: `{t['decl']}` (`{t['arq']}:{t['linha']}`), "
          f"corpo até `:{t['fim']}`.")
        w("")
        w(f"{MARCA}: o que o tipo faz, em 2 a 4 frases, com base no código.")
        w("")
        if not args.sem_chamadores and t["especie"] != "enum":
            w(f"- **Criação:** {formatar_chamadores(resultados.get(nome_il(t) + '::.ctor', {'erro': 'sem consulta'}), None).replace('chamadores', 'construtor chamado por', 1)}")
        filhos = [x for x in tipos if x["pai"] is t]
        fatos = []
        for k in range(t["linha"], t["fim"] + 1):
            if any(f["linha"] <= k <= f["fim"] for f in filhos):
                continue
            s = src[k - 1]
            for rot, rx in FATOS:
                if rx.search(s):
                    fatos.append((rot, k, codigo(s)))
        if fatos:
            w("- **Fatos copiados do código (não editar):**")
            for rot, _ in FATOS:
                itens = [(k, c) for r, k, c in fatos if r == rot]
                if not itens:
                    continue
                txt = ", ".join(f"`{c}` (`{t['arq']}:{k}`)" for k, c in itens[:MAX_FATOS])
                extra = f" e mais {len(itens) - MAX_FATOS}" if len(itens) > MAX_FATOS else ""
                w(f"  - {rot}: {txt}{extra}")
        lista = por_tipo.get((t["arq"], t["nome"]), [])
        estado = [m for m in lista if m["especie"] not in ("método", "construtor")]
        metodos = [m for m in lista if m["especie"] in ("método", "construtor")]
        if estado:
            w("- **Estado:**")
            for m in estado:
                w(f"  - `{m['nome']}` (`{m['arq']}:{m['linha']}`): `{declaracao(src, m['linha'])}` — {MARCA}")
        if metodos:
            w("- **Métodos:**")
            for m in metodos:
                d = declaracao(src, m["linha"])
                linha = f"  - `{m['nome']}` (`{m['arq']}:{m['linha']}`): `{d}` — {MARCA}"
                if m["especie"] == "método" and not args.sem_chamadores:
                    res = resultados.get(f"{nome_il(t)}::{m['nome']}", {"erro": "sem consulta"})
                    linha += ". " + formatar_chamadores(res, contar_params(d))
                w(linha)
        w(f"- **Para o Cortex:** {MARCA}")
        w("")

    w("## 4. Respostas às perguntas do briefing")
    w("")
    w("_Preenchido pelo revisor (Claude)._")
    w("")
    w("## 5. Divergências com os docs do repositório")
    w("")
    w(f"{MARCA} (só divergência com `mods/TRL-Cortex/docs/`; se não houver, escreva \"nenhuma\").")
    w("")
    w("## 6. Achados candidatos e hipóteses")
    w("")
    w(f"{MARCA} (cada item no formato de prova: afirmação; trecho(s) de código com `Arquivo.cs:N`; saída do il-index que sustenta; "
      "o que falta para confirmar. Marque ⚠️ HIPÓTESE quando não estiver provado. Se não houver, \"nenhum\").")
    w("")

    with open(args.saida, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(saida))
    marcas = sum(linha.count("✍️") for linha in saida)
    sem_res = sum(1 for v in resultados.values() if "erro" in v)
    print(f"esqueleto: {args.saida}")
    print(f"tipos: {len(tipos)} · membros: {len(membros)} · marcadores ✍️: {marcas} · consultas sem resultado: {sem_res}")


if __name__ == "__main__":
    main()
