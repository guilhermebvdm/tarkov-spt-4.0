# C11-TN4-Client

**Versão base:** unknown · **Licença:** Unknown
**Upstream:** https://github.com/c11gunworks-lab/C11-TN4-Client @ `f720baf8f677af3d5110ba3ef61e6a4279ec985a` (branch `master`)
**Forge:** 

---

## O que é

(TODO: descrever o mod em 1-2 parágrafos)

## Estrutura desta pasta

| Pasta | Conteúdo |
|---|---|
| `original/` | Clone do repositório oficial, sem `.git`. **Não modificar.** Referência intocada usada para diff e atualizações. |
| `modded/` | Cópia de trabalho. Modificações vão aqui. |
| `assets/` | Imagens, prints, documentação externa. |
| `backlog/` | Ideias, bugs, próximos passos. |
| `builds/` | Builds geradas para distribuição. |
| `scripts/` | Scripts auxiliares específicos deste mod. |
| `mod.json` | Metadados machine-readable (alimenta o inventário de mods). |

## Workflow de desenvolvimento

Ciclo completo de backlog/specs/reviews/código/memória/grafos: ver [WORKFLOW.md](../../WORKFLOW.md).

## Mapa de código

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/C11-TN4-Client/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph C11-TN4-Client` (ou `bash scripts/update-graphs.sh C11-TN4-Client`).

## Comparar modificações com o original

```bash
diff -r mods/C11-TN4-Client/original/ mods/C11-TN4-Client/modded/
```

## Atualizar do upstream

Reclonar o repositório oficial e sobrescrever `original/` (sem tocar em `modded/`):

```bash
# TODO: criar /update-mod
```

Após atualizar, o diff acima mostrará suas modificações + drift do upstream.

## Build

(TODO: documentar processo de build — geralmente em `scripts/build.sh` gerando artefato em `builds/`)

---

_Adicionado em 2026-09-26T07:31:33Z_
