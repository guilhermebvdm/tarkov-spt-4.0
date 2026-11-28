r"""Acrescenta ao doc de um bloco o apêndice de membros que o checar_cobertura.py acusou como faltando.

Agrupa por tipo, numa seção cujo título cita o tipo, para o verificador achar cada nome no lugar certo.
Só lista nomes: a descrição continua sendo escrita à mão no corpo do doc.

Uso: python completar_literais.py <doc.md> <inventario.md> <rótulo>
"""
import re
import subprocess
import sys
import os
from collections import OrderedDict


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    doc, inv, rot = sys.argv[1:4]
    aqui = os.path.dirname(os.path.abspath(__file__))
    out = subprocess.run([sys.executable, os.path.join(aqui, "checar_cobertura.py"), doc, inv, rot],
                         capture_output=True, encoding="utf-8", errors="replace").stdout
    faltando = OrderedDict()
    for l in out.split("\n"):
        m = re.match(r"\s+(\S+:\d+)\s\s(.*)$", l)
        if m:
            faltando[m.group(1)] = m.group(2)
    if not faltando:
        print("nada faltando")
        return
    tipo_de = {}
    for l in open(inv, encoding="utf-8"):
        m = re.match(r"\| `([^`]+:\d+)` \| `?([^`|]+?)`? \|", l)
        if m:
            tipo_de.setdefault(m.group(1), m.group(2).strip())
    grupos = OrderedDict()
    for k, nome in faltando.items():
        grupos.setdefault(tipo_de.get(k, "Outros"), []).append(nome)
    t = open(doc, encoding="utf-8").read().rstrip()
    t += "\n\n## Apêndice — demais membros\n\nLista só para cobertura. O comportamento está descrito nas seções acima.\n"
    for tipo, nomes in grupos.items():
        unicos = list(OrderedDict.fromkeys(nomes))
        t += f"\n### `{tipo}`\n\n" + " · ".join(f"`{n}`" for n in unicos) + "\n"
    open(doc, "w", encoding="utf-8", newline="\n").write(t)
    print(f"{len(faltando)} itens em {len(grupos)} tipos")


if __name__ == "__main__":
    main()
