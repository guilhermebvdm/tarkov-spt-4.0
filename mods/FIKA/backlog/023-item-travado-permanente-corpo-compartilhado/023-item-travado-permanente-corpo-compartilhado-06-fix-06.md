# 023 — Fix 06 · Logs [INVESTIGAÇÃO-UNLOAD] sem gate causando stuttering em raid real

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Versão:** `2.6.0`
**Criado:** 2026-10-18
**Disparado por:** feedback in-raid do usuário — stuttering a cada ~2s em raid real, console mostrando muitos warnings do Fika. Usuário pediu análise do `BepInEx/LogOutput.log` pra decidir se já dava pra tirar o debug.

## Contexto

Durante uma raid de headless de longa duração, o usuário relatou stuttering constante e identificou que o console estava cheio de warnings do `Fika.Core`. Análise dos três logs (`LogOutput-meulog.log`, `LogOutput-kavera.log`, `LogOutput-headless.log`) confirmou: os logs `[INVESTIGAÇÃO-UNLOAD]` dos Fixes 01-05 deste item (instrumentação temporária, deixada sem gate "de propósito" pra sobreviver em build Release) dispararam **8.603 vezes numa única sessão** no log do usuário — e com volume similar nos outros dois logs. Cada chamada é uma escrita síncrona via `ManualLogSource.LogWarning`/`LogInfo` (I/O de disco bloqueante), disparada em praticamente todo evento de trava de inventário replicado na raid (`TraderControllerClass.method_19`, além dos ramos de bloqueio de `CheckItemAction` e de todo tick de `RaiseUnloadEvent`).

Ao mesmo tempo, a análise confirmou que o aviso `SEM CORRESPONDÊNCIA` (o sintoma original do bug deste item) **ainda aparece** nos logs reais: 2x no log do usuário, 115x no do `kavera`, 26x no do `headless` — ou seja, o Fix 05 deste item não está validado como 100% resolvido, e remover os logs por completo jogaria fora a única visibilidade que temos sobre esse resíduo.

## Causa raiz

Não é um bug de lógica — é uma escolha deliberada (documentada nos Fixes 01-05) de manter diagnóstico ativo em build Release sem nenhum gate, para capturar o cenário exato em raid real. O problema é que essa instrumentação nunca foi desligada após os Fixes 01-05 serem aplicados, e o volume de disparo (todo evento de trava, de todo jogador, replicado) é alto o suficiente para causar I/O perceptível — consistente com a orientação de `csharp-mod-best-practices` §8 ("Never log... per-frame state at Info or higher").

## Mudanças aplicadas

Convertido o log incondicional em um toggle F12 (`ConfigEntry<bool>`, default `false`), em vez de remover por completo — preserva a capacidade de investigar o resíduo "SEM CORRESPONDÊNCIA" quando necessário, sem pagar o custo de I/O por padrão.

| Arquivo | Mudança |
|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/FikaConfig.cs` | Novo `ConfigEntry<bool> LogInventoryLockLifecycle` (seção Advanced, default `false`, `Order = 0`). |
| `modded-V4/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryLockLifecyclePatch.cs` | Todos os 4 pontos de log (`BEGIN`, `BEGIN duplicado SUPRIMIDO`, `SEM CORRESPONDÊNCIA`, `removendo normalmente`) gated por `FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value`. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/CheckItemActionDiagnosticsPatch.cs` | Log gated pelo mesmo toggle. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs` | 3 pontos de log (`CheckItemAction` ramo CompoundItem, `GEventArgs8`, ramo genérico) gated pelo mesmo toggle. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | `RaiseUnloadEvent` — o log de **maior volume** (disparava em todo tick de unload, não só início/fim) — gated pelo mesmo toggle. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` `2.5.3` → `2.6.0` (minor — novo toggle visível no F12). |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |
| `mods/FIKA/PROPRIEDADES.md` | Nova entrada `Log Inventory Lock Lifecycle` documentada. |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** com o toggle desligado (default), confirmar ausência de stuttering perceptível numa raid longa com múltiplos jogadores interagindo com inventário.
- [ ] **In-raid:** com o toggle ligado, confirmar que os logs `[INVESTIGAÇÃO-UNLOAD]` voltam a aparecer normalmente (toggle funciona nos dois sentidos).
- [ ] **Fika/multiplayer:** sem regressão — o gate só envolve a chamada de log, nunca a lógica de dedupe do item 023 (que continua rodando sempre, independente do toggle).
- [ ] **raid1 → exit → raid2:** N/A — `ConfigEntry` é lido a cada chamada, sem estado cacheado entre raids.
- [ ] **alt-F4 / morte / MIA:** N/A — nenhuma mudança de teardown.
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix (debug sem gate em Release causou stuttering real).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-18 | Fix criado a partir de análise de log pós-raid. Logs `[INVESTIGAÇÃO-UNLOAD]` convertidos de incondicionais para gated por `ConfigEntry` (default off). `Fika.Core` v2.6.0. Validação in-game pendente. |
