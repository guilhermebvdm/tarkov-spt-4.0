# SPT-LootingBots

**Versão base:** 1.7.0 · **Licença:** MIT
**Upstream:** https://github.com/Skwizzy/SPT-LootingBots.git @ `5e5b2607e4e119e208327465bf27f3528a3046fe` (tag `v1.7.0-spt-4.0`)
**SPT Version:** 4.0.13

---

## O que é

**SPT-LootingBots** é um mod desenvolvido por Skwizzy que permite a bots no SPT Tarkov identificarem, se deslocarem e saquearem contêineres, cadáveres de outros jogadores e itens soltos pelo chão, equipando armaduras e armas melhores e armazenando itens de alto valor na mochila.

* Tabela de propriedades F12 (BepInEx): [`PROPRIEDADES.md`](PROPRIEDADES.md)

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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/SPT-LootingBots/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph SPT-LootingBots` (ou `bash scripts/update-graphs.sh SPT-LootingBots`).

## Comparar modificações com o original

```bash
diff -r mods/SPT-LootingBots/original/ mods/SPT-LootingBots/modded/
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

_Adicionado em 2026-10-27T01:19:43Z_
