# Scope-Handjob

**Versão base:** 1.3.0 · **Licença:** MIT
**Upstream:** https://github.com/runrunromeo/Scope-Handjob @ `cb6a513d2b7054efec1f53ba57d3ece8712b2e85` (branch `main`)
**Forge:** — · **SPT alvo:** 4.0.13 (upstream é 4.1.6; port no [backlog 001](backlog/001-port-spt-41-to-40/))

---

## O que é

Plugin BepInEx de cliente. Ao trocar a ampliação de uma mira (roda do mouse ou tecla de modo), a mão esquerda do personagem sai da empunhadura, vai até a mira e mexe na peça certa (anel de zoom, alavanca, botão, magnificador basculante, tampa de lente) antes de a ampliação mudar. Recarga, checagens, portas e saque esperam a mão voltar. Opções no F12: [PROPRIEDADES.md](PROPRIEDADES.md).

`modded/` = upstream 1.3.0 convertido para os nomes do SPT 4.0 (conversão do Antigravity + 3 correções; ver [code review 01](backlog/001-port-spt-41-to-40/001-port-spt-41-to-40-04-code-review-01.md)).

## Multiplayer (FIKA)

Desde a 1.4.0 ([backlog 002](backlog/002-sync-mao-fika/)), os outros jogadores veem em terceira pessoa a mão esquerda indo até a mira, os dedos e o balanço da arma. A partir de então o mod é **obrigatório em todos os PCs da partida, inclusive no headless, na mesma versão** — regra do grupo, não conferida pelo FIKA (`mods.required` não é usado porque barraria qualquer outro mod não listado). Um PC sem o mod recebe pacotes que não conhece e o FIKA descarta junto os demais pacotes daquele frame (movimento dos jogadores incluído).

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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/Scope-Handjob/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph Scope-Handjob` (ou `bash scripts/update-graphs.sh Scope-Handjob`).

## Comparar modificações com o original

```bash
diff -r mods/Scope-Handjob/original/ mods/Scope-Handjob/modded/
```

## Atualizar do upstream

Reclonar o repositório oficial e sobrescrever `original/` (sem tocar em `modded/`):

```bash
# TODO: criar /update-mod
```

Após atualizar, o diff acima mostrará suas modificações + drift do upstream.

## Build

```bash
dotnet build mods/Scope-Handjob/modded/source/ScopeHandjob.csproj -c Release -p:GameDir="<SPT_PATH do .spt-path>"
# saída: modded/source/bin/Release/ScopeHandjob.dll → instalar em BepInEx/plugins/ScopeHandjob/
```

---

_Adicionado em 2026-12-05T03:21:23Z_
