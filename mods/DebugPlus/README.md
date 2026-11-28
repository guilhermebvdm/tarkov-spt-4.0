# DebugPlus

**Versão base:** 1.1.0 · **Licença:** MIT
**Upstream:** https://github.com/CJ-SPT/DebugPlus.git @ `c1a9228adb3a791eb740ba1980170f0ec56a446b` (branch `(detached)`)
**Forge:** 

---

## O que é

Mod de diagnóstico da comunidade SPT (CJ-SPT) que sobrepõe painéis de debug in-game (F-something/overlay) com informação ao vivo de vários subsistemas — inclui um `Components/PlayerComponent.cs` que roda um `Update()` por jogador exibindo dados de debug por frame.

Adicionado a este repo por conta de um bug real observado em produção: `PlayerComponent.Update()` lança `NullReferenceException` repetidamente (centenas de milhares de vezes ao longo de uma raid de 48 minutos) num host headless — confirmado que o problema já existe desde o início da raid (não é específico de invasão de raid em andamento), mas gera volume enorme de log/overhead de exceção. Ver `backlog/` para o item formal.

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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/DebugPlus/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph DebugPlus` (ou `bash scripts/update-graphs.sh DebugPlus`).

## Comparar modificações com o original

```bash
diff -r mods/DebugPlus/original/ mods/DebugPlus/modded/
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

_Adicionado em 2026-09-25T01:48:10Z_
