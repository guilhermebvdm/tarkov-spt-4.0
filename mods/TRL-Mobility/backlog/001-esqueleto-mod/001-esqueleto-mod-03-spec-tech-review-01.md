# 001 — Esqueleto do mod · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [001-esqueleto-mod-02-spec-tech.md](001-esqueleto-mod-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** subagente independente (leitura de spec, código e Assembly; não teve acesso à conclusão do autor) + conferência do Claude

**Contadores:** 🔴 0 · 🟡 6 · 🟢 4 — todos tratados (8 no código, 2 como regra registrada na spec). Memória do mod: sem memória prévia.

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟡 | `SPT.Reflection.Patching.ModulePatch`: `new Harmony(name ?? GetType().Name)`; `Disable()` faz `Unpatch(target, All, id)` | Identificador do Harmony = nome da classe; um mod com classe de patch de mesmo nome desliga o patch do outro (o TRL-Handling tem `RaidStartPatch`) | ✅ Base `MobilityPatch` com `com.trl.mobility.<Nome>` (`Patches/SessionPatches.cs`). Achado também trazido pela sessão TRL-Handling |
| PA-01-02 | 🟡 | `ModulePatch.Enable` grava `IsActive` só no fim; `Feature.cs` desfazia só patches com `IsActive` | Falha no meio do `Enable` deixava um prefix aplicado fora da sessão | ✅ No tratamento de falha, `Disable()` em todo patch, cada um dentro de `try` (`Core/Feature.cs`) |
| PA-01-03 | 🟡 | `BaseLocalGame-1.cs:1158` → `TarkovApplication.method_51` (`:3077`) → `GameWorld.Dispose` (`GameWorld.cs:2115-2177`, descarta os jogadores) → `Destroy` adiado | Fim da sessão só no `OnDestroy`, depois do descarte dos jogadores; mecânicas ligadas durante a espera de saída | ✅ Fim principal no prefix de `GameWorld.Dispose` (`OnDestroy` de reserva). Regra para 002 a 009 registrada na spec §7 e no comentário de `Feature.OnDisable` |
| PA-01-04 | 🟡 | `Core/MobilityConfig.cs`: `IsAdvanced = true` em `Debug Overlay` | Critério 2 da spec funcional pede a chave visível no F12 | ✅ `IsAdvanced` removido dessa chave; `PROPRIEDADES.md` atualizado |
| PA-01-05 | 🟡 | `Core/SessionLifecycle.cs` `Sync`; `Core/Feature.cs` | Critério 6 pede log de "todas as mecânicas desligadas" pela chave geral; só havia contagem | ✅ Linha própria quando `Enable Mod (Global)` muda (`ON`/`OFF`) e contagem de mecânicas no log |
| PA-01-06 | 🟢 | `references/fika-plugin/Fika.Core/Main/GameMode/CoopGame.cs:529-537`, `FikaPlayer.cs:173` | O headless tem jogador local próprio; mecânicas ligam nele | 📝 Registrado na spec §7; cada mecânica decide. `Application.isBatchMode` no headless não verificado |
| PA-01-07 | 🟢 | `Core/Feature.cs` | Falha ao desligar gravava "failed to turn on" | ✅ Mensagem diz se a falha foi ao ligar ou ao desligar |
| PA-01-08 | 🟢 | `TarkovApplication.cs:461-465`: `ApplyChanges()` antes de `method_11` | Fim do hideout em postfix seria pulado por exceção em `ApplyChanges` | ✅ Trocado para prefix |
| PA-01-09 | 🟢 | `Features/DebugOverlayFeature.cs` | `OnGUI` com passo de layout por quadro; números com vírgula decimal da cultura do sistema | ✅ `useGUILayout = false`; `CultureInfo.InvariantCulture` |
| PA-01-10 | 🟢 | — | `GameWorld.OnDestroy` da base é vazio; o Mono poderia embutir a chamada `base.OnDestroy()` e pular o patch | 📝 Não verificado; outros mods do repositório usam o mesmo ponto. Deixou de ser o sinal principal (PA-01-03) |

## Confirmado pelo revisor no código

- O hideout chama `GameWorld.RegisterPlayer` antes de `method_10` (`TarkovApplication.cs:186` → `:395` → `BaseLocalGame-1.cs:645` → `HideoutGame.cs:64` → `HideoutPlayer.cs:325-326` → `Player.cs:28697` → `GameWorld.cs:2277`): `MainPlayer` existe ao abrir o hideout.
- Hideout → raid: `UnloadHideout` é aguardado (`TarkovApplication.cs:2717`) antes de criar o mundo da raid.
- Mundos do FIKA não sobrescrevem `OnGameStarted` nem `OnDestroy`; o FIKA chama `OnGameStarted` depois de criar o jogador.
- Fim duplo, raid cancelada no carregamento, entrada tardia no FIKA, F12 fora da sessão, religar a chave geral, tela de depuração ligada e desligada várias vezes, configuração quebrada no boot: cobertos.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada; todos os pontos tratados no mesmo dia |
