r"""Preenche um esqueleto de catálogo (gerar_esqueleto.py) no formato ENXUTO.

Formato enxuto (decisão do usuário de poupar cota, 2026-11-01): cada TIPO recebe apelido, descrição, frequência e
veredito para o Cortex escritos pelo revisor; os MEMBROS ficam só com a declaração e os chamadores copiados do
código/il-index, sem descrição individual. A cobertura mecânica (nome de cada membro no doc) continua valendo.

Uso: python -I preencher_enxuto.py <esqueleto.md> <dados.json>
dados.json: {"resumo": "...", "cortex": "veredito padrão",
             "tipos": {"GClassN": {"apelido": "...", "texto": "...", "freq": "...", "cortex": "opcional"}},
             "s4": "...", "s5": "...", "s6": "..."}
Tipos aninhados entram em "tipos" pelo próprio nome.
"""
import json
import re
import sys

NOTA = ("> **Formato enxuto:** cada tipo tem apelido, descrição e frequência escritos pelo revisor a partir da leitura do "
        "código; os membros trazem só a declaração e os chamadores (il-index), sem descrição individual.")
MARCA = "✍️ DESCREVER"


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    md_path, js_path = sys.argv[1:]
    d = json.load(open(js_path, encoding="utf-8"))
    t = open(md_path, encoding="utf-8").read()
    tipos = d["tipos"]

    for nome, v in tipos.items():
        pad_cab = r"(#{2,3} `%s`[^\n]*? — )%s \(apelido de 2 a 5 palavras\)" % (re.escape(nome), MARCA)
        t = re.sub(pad_cab, lambda m: m.group(1) + v["apelido"], t)
        pad_freq = r"(\| `%s` \|[^\n]*\|) %s \|" % (re.escape(nome), MARCA)
        t = re.sub(pad_freq, lambda m: m.group(1) + " " + v["freq"] + " |", t)

    partes = re.split(r"(?m)^(?=#{2,3} `)", t)
    out = []
    for p in partes:
        m = re.match(r"#{2,3} `(\w+)`", p)
        if m and m.group(1) in tipos:
            v = tipos[m.group(1)]
            p = p.replace(MARCA + ": o que o tipo faz, em 2 a 4 frases, com base no código.", v["texto"], 1)
            p = p.replace("- **Para o Cortex:** " + MARCA, "- **Para o Cortex:** " + v.get("cortex", d.get("cortex", "ficar no vanilla")), 1)
        out.append(p)
    t = "".join(out)
    t = t.replace("— " + MARCA + ". chamadores", "— chamadores")
    t = t.replace(". chamadores: não resolvido no il-index", "")
    t = t.replace(" — chamadores: não resolvido no il-index", " — chamado por despacho virtual (o il-index não resolve)")
    t = t.replace("construtor chamado por: não resolvido no il-index", "criada no construtor do cérebro (ver tabela 00a)")
    t = re.sub(r"(?m)^> Esqueleto gerado por [^\n]*\n?", "", t)
    t = re.sub(r" — " + MARCA + r"[ \t]*$", "", t, flags=re.M)
    t = t.replace("_Preenchido pelo revisor (Claude) depois do catálogo._", d["resumo"])
    t = t.replace("_Preenchido pelo revisor (Claude)._", d["s4"])
    t = t.replace(MARCA + " (só divergência com `mods/TRL-Cortex/docs/`; se não houver, escreva \"nenhuma\").", d["s5"])
    t = re.sub(MARCA + r" \(cada item no formato de prova.*?\"nenhum\"\)\.", lambda m: d["s6"], t, flags=re.S)
    t = t.replace("EFT núcleo — EFT núcleo —", "EFT núcleo —")
    t = t.replace("status: esqueleto", "status: catálogo enxuto (revisor Claude, aguardando validação)")
    t = t.replace("authors: [Saraiva, Gemini, Claude]", "authors: [Saraiva, Claude]")
    t = re.sub(r"(?m)^executor: .*$", "executor: Claude (leitura e descrição por tipo; esqueleto por script)", t)
    if NOTA not in t:
        t = re.sub(r"(?m)^(# EFT núcleo.*)$", lambda m: m.group(1) + "\n\n" + NOTA, t, count=1)
    restantes = [m.group(0) for m in re.finditer(r"(?m)^.*" + MARCA + r".*$", t) if "Tudo que não é marcador" not in m.group(0)]
    open(md_path, "w", encoding="utf-8").write(t)
    print("marcadores restantes:", len(restantes))
    for r in restantes[:12]:
        print("  ", r[:140])


main()
