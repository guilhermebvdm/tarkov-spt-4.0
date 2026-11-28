# SPTQuestingBots

**Versão base:** 0.11.0 · **Licença:** MIT
**Upstream:** https://github.com/dwesterwick/SPTQuestingBots.git @ `17a09d3701faf49937d33dca0dad88aba46025d9` (tag `0.11.0`)
**SPT Version:** 4.0.13

---

## O que é

**SPTQuestingBots** é um mod desenvolvido por DanW que faz com que PMCs e Scavs realizem missões reais do Tarkov pelo mapa, visitem zonas de extração, plantem sinalizadores e naveguem por objetivos do banco de dados do SPT.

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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/SPTQuestingBots/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph SPTQuestingBots` (ou `bash scripts/update-graphs.sh SPTQuestingBots`).

## Comparar modificações com o original

```bash
diff -r mods/SPTQuestingBots/original/ mods/SPTQuestingBots/modded/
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

_Adicionado em 2026-10-27T01:19:25Z_
