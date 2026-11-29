# MoreBotsAPI

**Versão base:** 2.0.1 · **Licença:** see LICENSE
**Upstream:** https://github.com/TacticalToaster/MoreBotsAPI.git @ `fbc561f633a03c3f1502dba21ef6bfee388b1aed` (tag `2.0.1`)
**Forge:** 

---

## O que é

API de cliente (BepInEx + Prepatch) e servidor do TacticalToaster para registrar `WildSpawnType` customizados, facções, sistema de vingança (*revenge*) e comportamento de caça (*hunt*) usados por mods como UNTARGH.

## Modificações aplicadas em `modded/`

- **`Plugin/Components/HuntManager.cs`**:
  - Adicionado null-check em `OnBotCreated` (`bot?.SpawnProfileData?.SpawnParams?.Id_spawn`) e busca case-insensitive sem alocação (`IndexOf`), corrigindo `NullReferenceException` que disparava em todo bot criado sem `SpawnParams`/`Id_spawn` (como bots do `TRL-DynamicSpawn`), cortando a cadeia de `BotSpawner.OnBotCreated` e abortando a criação de esquadrões em `BotCreatorClass`.
  - Adicionado `OnBotCreated -= OnBotCreated` antes de `+=` em `InitRaid` para evitar assinatura duplicada.
- **`Plugin/Components/FactionManager.cs`**:
  - Adicionado `try/catch` e fallback de dicionário vazio em `LoadFactions`, `LoadRevenges` e `SendRevenges`, impedindo que falhas HTTP (`/morebotsapi/getrevenges`, `/morebotsapi/updaterevenge`) quebrem `BotsControllerInitPatch` ou deixem `RevengeRaidsLeftByProfile` nulo.
  - Adicionado null-check em `OnKill` (`killer == null || victim == null`).
- **`Plugin/Plugin.csproj` e `Prepatch/Prepatch.csproj`**:
  - Referências parametrizadas via `$(GameDir)` (padrão `E:\Tarkov Red Line`) e removido `PostBuild` com caminho relativo antigo.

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

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/MoreBotsAPI/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph MoreBotsAPI` (ou `bash scripts/update-graphs.sh MoreBotsAPI`).

## Comparar modificações com o original

```bash
diff -r mods/MoreBotsAPI/original/ mods/MoreBotsAPI/modded/
```

## Atualizar do upstream

Reclonar o repositório oficial e sobrescrever `original/` (sem tocar em `modded/`):

```bash
# TODO: criar /update-mod
```

Após atualizar, o diff acima mostrará suas modificações + drift do upstream.

## Build

```powershell
dotnet build "mods\MoreBotsAPI\modded\Plugin\Plugin.csproj" -c Release
```

Artefato gerado: `mods\MoreBotsAPI\modded\Plugin\bin\Release\net471\MoreBotsPlugin.dll` (copiar para `BepInEx\plugins\MoreBotsAPI\MoreBotsPlugin.dll`).

---

_Adicionado em 2026-11-29T02:55:22Z_
