# c11-tn-4-old

**Versão base:** 4.0.0 · **Licença:** MIT
**Upstream:** https://github.com/c11gunworks-lab/c11-tn-4-old.git @ `874a466d5fc3758053bda350de13bbefb1d070ac` (branch `(detached)`)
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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/c11-tn-4-old/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph c11-tn-4-old` (ou `bash scripts/update-graphs.sh c11-tn-4-old`).

## Comparar modificações com o original

```bash
diff -r mods/c11-tn-4-old/original/ mods/c11-tn-4-old/modded/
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

_Adicionado em 2026-09-26T07:31:23Z_
