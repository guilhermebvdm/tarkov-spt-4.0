# 024 — raiders-fora-limite-despawn · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [024-raiders-fora-limite-despawn-01-spec.md](024-raiders-fora-limite-despawn-01-spec.md)
**Criado:** 2026-11-08

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. Os nomes ofuscados citados têm o conceito anexado a partir de `docs/files-from-4.1/consolidated-mappings.txt` (rótulo 4.1, não pinado — AP-09).

## 0. Diagnóstico confirmado no código

Cadeia que impede o Raider de nascer com o mapa cheio (lida e conferida nas linhas citadas):

1. `BossSpawnScenario` dispara a onda por tempo, por gatilho de alavanca ou no instante zero ([`BossSpawnScenario.cs:147-202`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnScenario.cs#L147), [`:233-254`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnScenario.cs#L233), [`:292-324`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnScenario.cs#L292)) e chama `BotSpawner.ActivateBotsByWave(BossLocationSpawn)` ([`BotSpawner.cs:367-373`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L367)), que chama `BossSpawner.Spawn` (`BossSpawnerClass` = `BotBossSpawn` no 4.1).
2. `BossSpawnerClass.Spawn` só confere o teto quando `!wave.IgnoreMaxBots`: `CheckOnMax(escoltas + 1)` e, se `toDelay != 0`, não spawna agora ([`BossSpawnerClass.cs:260-263`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L260)); a onda vai para `method_0` → fila de atraso `GClass1885` (SpawnDelaysService) ([`BossSpawnerClass.cs:287-302`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L287)).
3. A fila de atraso reexecuta `Spawn` a cada ~3 s ([`GClass1885.cs:79-108`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1885.cs#L79)) — cada nova tentativa passa de novo por `Spawn`, o que importa para o ponto de patch (§1). Modelos de boss têm `CanBeRemoved=false` por padrão, então não expiram ([`GClass1885.cs:119-132`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1885.cs#L119)); com o mapa cheio de PMCs a onda fica retentando sem nunca ter vaga. Não há outra checagem de teto no resto do caminho do boss: os `TryToSpawnInZoneAndDelay` internos usam `withCheckMinMax: false` ([`BossSpawnerClass.cs:520`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L520), [`:551`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L551)).
4. As 16 ondas `pmcBot` da Labs vêm com `IgnoreMaxBots=false` (base do SPT em `SPT_Data/database/locations/laboratory/base.json`, conferido); nada no SPT server as altera (`PostDbLoadService.cs:392-416` só trata a Reserve; `:664-678` filtra `TriggerId is null` e os valores reais são `""`, provavelmente sem efeito — não executado).
5. Lado do mod: o teto do mapa é `playerCap + bots especiais vivos` ([`DynamicSpawnManager.cs:593-598`](../../modded/Client/Components/DynamicSpawnManager.cs#L593)), reaplicado a cada segundo no aquecimento ([`:698`](../../modded/Client/Components/DynamicSpawnManager.cs#L698)). Ele só reconhece o especial depois que o especial existe, então a vaga do Raider que ainda vai nascer nunca está reservada.
6. Snipers vanilla: onda regular `BotWaveDataClass` com `WithCheckMinMax = true` por padrão ([`BotWaveDataClass.cs:22`](../../../../references/eft-decompiled/Assembly-CSharp/BotWaveDataClass.cs#L22)) → `TryToSpawnInZoneAndDelay(..., wave.WithCheckMinMax, ...)` ([`BotSpawner.cs:417`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L417)) → `TryToSpawnInZoneInner`, que com a flag verdadeira confere espaço na zona (`HaveFreeSpace`, [`:493`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L493)) e teto (`CheckOnMax`, [`:503-506`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L503)). O spawner contínuo (sem onda) chega ao mesmo funil: as duas implementações de `TrySpawnFreeInner` (`GClass1889.cs:66,82` e `GClass1890.cs:65,77,114,137`, todas com `withCheckMinMax: true`) — resolve a marca `<!-- review -->` da spec funcional: **o sniper contínuo usa a mesma checagem de teto**. Detalhe a mais: o modelo de atraso marca `CanBeRemoved = creationData.IsValidSpawnType(marksman)` ([`GClass1882-1.cs:89`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1882-1.cs#L89)), o que indica que atrasos de sniper expiram em `SIMPLE_BOTS_IN_DELAY_PERIOD` (15 s, `CoreBotSettingsClass.cs:297`) e a onda é perdida, ao contrário da de boss; não li o corpo de `IsValidSpawnType` (delega a `_profileData`), então tratar como indício.
7. Despawn/teleporte: `BotDespawnManager.IsSpecialBot` ([`BotDespawnManager.cs:336-346`](../../modded/Client/Components/BotDespawnManager.cs#L336)) devolve "não especial" para `assault`, `cursedAssault`, `pmcBot`, `(WildSpawnType)41`, `(WildSpawnType)42`, `pmcUSEC` e `pmcBEAR`. **O comentário do código está errado:** pelo enum, `pmcBot = 9` ([`WildSpawnType.cs:14`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/WildSpawnType.cs#L14)), `exUsec = 24` (`:29`), `arenaFighterEvent = 35` (`:39`) e 41/42 são `followerBoarClose1/2` (`:45-46`), os guardas do Kaban. Ou seja, os tipos que escapam do filtro hoje são **Raider e os dois guardas do Kaban**; Bloodhounds e Rogues já são especiais.

8. **Teleporte de grupo (conferido em 2026-11-09, `BotDespawnManager.cs`).** `GetGroupMembers` ([`:689-760`](../../modded/Client/Components/BotDespawnManager.cs#L689)) monta o grupo por `BotsGroup.Members` (reflection cacheada) + seguidores do chefe + chefe do seguidor. `AttemptToTeleportGroup` ([`:766-872`](../../modded/Client/Components/BotDespawnManager.cs#L766)) já escolhe **um** ponto de destino com `GetValidTeleportPoint(bot, ...)` (`:806`, `:427`), valida cooldown de 30 s do grupo inteiro (`:779-790`) e move todos os membros para `spawnPoint.Position` (membro 0 exato, os demais com desvio aleatório de ±1,5 m, `:816-865`). O que falta: a **elegibilidade** é conferida só para o representante (`:215-234`: distância à bolha e `IsBotVisibleToPlayer`), e `AttemptToTeleportGroup` não reconfere nada; e o ajuste ao NavMesh dos seguidores (`:836-839`, raio 1 m) mantém a posição bruta quando falha, podendo deixar o seguidor fora da área caminhável. É o defeito 1 das notas do item 023, incorporado aqui por decisão do usuário (2026-11-09).

## 1. Estratégia

Três alavancas, todas sem estado novo e sem `ConfigEntry`:

**A. Ondas de boss/Raider/Rogue/Bloodhound (isenção do teto).** `Prefix` em `BossSpawnerClass.Spawn(BossLocationSpawn, BotSpawnParams, BotCreationDataClass)` ([`BossSpawnerClass.cs:251`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L251)): se o papel da onda é especial, **não é seita** (cultista) e o processo é host/solo, grava `wave.IgnoreMaxBots = true` ([`BossLocationSpawn.cs:58`](../../../../references/eft-decompiled/Assembly-CSharp/BossLocationSpawn.cs#L58)) antes de o corpo rodar. Escolhido em vez de mexer em `AdjustVanillaBossWaves` porque:
- esse método só roda depois da configuração do painel chegar (`DynamicSpawnManager.cs:399`, após a injeção do componente, janela de até ~30 s), e ondas "instante zero" (`Time < 0` sem gatilho) disparam em `BossSpawnScenario.Run` antes disso — corner case da spec funcional;
- o `Spawn` é reexecutado a cada tentativa da fila de atraso, então o patch pega também ondas que já tinham entrado na fila;
- loga a cada chamada, com `IgnoreMaxBots(antes)`, o que dá a prova de raid2 e de "já tinha de origem" (PA-01-02);
- cobre qualquer onda que outro mod do servidor adicione ao mapa e também o caminho forçado `BotSpawner.cs:820` (`SpawnBotByType`), sem lista de nomes;
- é idempotente e não guarda nada: a flag mora no objeto da onda da raid.
**Cultista fica de fora da isenção (PA-01-01, decisão do usuário):** o bloco `if (!wave.IgnoreMaxBots)` de `Spawn` também faz a seita abrir espaço — `BlockAllZonesSimpleTypes()` e `ClearForPlaces(escoltas+1)`, que expulsa bots comuns ([`BossSpawnerClass.cs:264-277`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L264), [`ZoneLeaveControllerClass.cs:260-300`](../../../../references/eft-decompiled/Assembly-CSharp/ZoneLeaveControllerClass.cs#L260)). O jogo já garante que o cultista nasça, então isentá-lo do teto só removeria esse mecanismo. A exclusão do despawn/teleporte continua valendo para ele.
Alternativa descartada: patch em `BossSpawnScenario.smethod_0` (como o ABPS faz com o progresso de chance) — também roda cedo, mas o nome é ofuscado e só cobre ondas conhecidas no momento da construção.

**B. Snipers vanilla (isenção do teto e do espaço de zona, só com zona vazia).** `Prefix` em `BotSpawner.TryToSpawnInZoneInner` ([`BotSpawner.cs:467`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L467)), método não virtual (AP-03: sem overrides) que é o funil de **todas** as rotas de sniper (onda regular e as duas `TrySpawnFreeInner`). Quando `withCheckMinMax == true`, o papel é `marksman`, o processo é host/solo e a zona alvo **não tem bots** (`Bots.GetListByZone(botZone).Count == 0`, mesma checagem de duplicação do `DisableVanillaWavesPatch`, `Patches.cs:402-424`), o prefix troca `withCheckMinMax` para `false`. Zona ocupada: flag intacta, o motor decide como hoje (preserva o anti-duplicado). **Spawns do próprio mod** não são afetados porque já chegam com `withCheckMinMax: false, forcedSpawn: true` ([`DynamicSpawnManager.cs:1507,1545,1608`](../../modded/Client/Components/DynamicSpawnManager.cs#L1507)) e saem do prefix no primeiro teste; não há guard de `IsGeneratingDynamicWave` (PA-01-05, decisão do desenvolvedor: era redundante e sugeria uma proteção inexistente). Consequência aceita: um sniper do mod devolvido à fila de atraso e reexecutado com `withCheckMinMax: true` ([`BotSpawner.cs:923`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L923)) com a zona vazia também é isentado — é sniper, ou seja, especial. Zona bloqueada por sorteio de chance continua barrada porque `CanAtZoneByType` ([`BotSpawner.cs:487`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L487)) roda antes e não depende da flag, e porque `DisableVanillaWavesPatch` já retorna falso antes de chegar aqui.

**C. Despawn/teleporte.** (1) Reescrever `IsSpecialBot` como "tudo que não é Scav/PMC comum" (mesma definição de `GetSpecialBotsCount`, `DynamicSpawnManager.cs:514-535`), via helper único em `SpawnPointHelper`. (2) Nova função `IsGroupEligibleForTeleport(membros, humanos, bolha)`: o grupo só é elegível se **todos** os membros vivos estão além da bolha e fora de vista de todo humano vivo, e se nenhum é especial; usada na varredura (substitui a conferência só do representante, `:215-234`; o grupo inteiro é marcado como processado uma única vez, elegível ou não) e **de novo** no início de `AttemptToTeleportGroup`, porque as posições mudam entre o enfileiramento e a vez do grupo. Sai no primeiro membro que falha (mesmo custo de raycast de hoje, que já testava cada bot uma vez). (3) Ancorar os seguidores: desvio em **disco** de raio 1,5 m (`Random.insideUnitCircle * 1.5f`, no lugar do desvio independente por eixo, que chega a 2,1 m na diagonal), `NavMesh.SamplePosition` com raio 1 m e, se falhar, o próprio `spawnPoint.Position` (ponto do jogo, sabidamente válido) — nunca a posição bruta fora da malha. Pior caso: 1,5 + 1,0 = **2,5 m** do ponto do grupo (PA-02-01). Mantido: um único ponto de destino por grupo e membro 0 exato. Efeito colateral intencional: os guardas do Kaban (`followerBoarClose1/2`) saem do teleporte — defeito 2 do item 023 resolvido na prática (§7).

**D. Atualização do teto no nascimento (PA-01-03).** Ao nascer um bot especial, `OnBotCreatedSafetySnap` agenda (uma vez por frame, com campo de instância `_capRefreshPending`) a corrotina `RefreshDynamicCapNextFrame`, que reaplica `ApplyDynamicMaxBot(GetDynamicCap(mapa))` no frame seguinte e loga o novo teto. Corrige a defasagem do `MaxBots` do motor durante o cooldown e dá a contagem correta de especiais no log.

**Logs (só com `enableDebugLogs`).** (1) a linha `Native wave found` do `AdjustVanillaBossWaves` ganha `IgnoreMaxBots(snapshot)` e `Trigger` — é um instantâneo tirado ~30 s após o início, não o valor de origem (PA-01-02); (2) o prefix A loga a cada `Spawn` de onda especial (nome, zona, gatilho, escoltas, `IgnoreMaxBots(antes)`); (3) o nascimento de bot especial é logado, já com a contagem correta de especiais, na corrotina de atualização do teto (item D abaixo).

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`BossSpawnerClass.cs:251`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L251) `Spawn(BossLocationSpawn, BotSpawnParams, BotCreationDataClass)` (`BossSpawnerClass` = `BotBossSpawn`, 4.1) | Prefix (void, não cancela) | Marca `IgnoreMaxBots = true` em onda de papel especial; o corpo lê a flag em `:260` |
| [`BotSpawner.cs:467`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L467) `TryToSpawnInZoneInner(BotZone, BotCreationDataClass, int, bool withCheckMinMax, bool, List<ISpawnPoint>, bool)` | Prefix (`ref bool withCheckMinMax`) | Isenta sniper (`marksman`) de teto e espaço de zona, só com zona vazia |
| [`BossLocationSpawn.cs:58`](../../../../references/eft-decompiled/Assembly-CSharp/BossLocationSpawn.cs#L58) `IgnoreMaxBots` | campo | Lido em `BossSpawnerClass.cs:260`; também usado em `BotSpawner.cs:819` (`= forcedSpawn`) |
| [`BossLocationSpawn.cs:82`](../../../../references/eft-decompiled/Assembly-CSharp/BossLocationSpawn.cs#L82) `BossType` | propriedade | Papel da onda, preenchido em `Init()` (`:150`) antes de qualquer `Spawn` |
| [`GClass1889.cs:14`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1889.cs#L14) / [`GClass1890.cs:15`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1890.cs#L15) `TrySpawnFreeInner` (únicos overrides do abstrato `BotSpawner.cs:749`) | auditoria AP-03, sem patch | Ambos terminam em `TryToSpawnInZoneInner` com `withCheckMinMax: true`; o prefix B cobre os dois |
| [`WildSpawnType.cs:14,29,39,45-46`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/WildSpawnType.cs#L14) | referência | `pmcBot=9`, `exUsec=24`, `arenaFighterEvent=35`, `followerBoarClose1/2=41/42` |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. A isenção e a exclusão do teleporte são sempre ativas (a spec funcional não pede chave). `PROPRIEDADES.md` não muda. Se uma chave de desligamento for desejada depois, entra como item novo.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Patches/SpecialBotCapExemptionPatches.cs` | CRIAR | `SpecialWaveCapExemptPatch` (prefix A) e `SniperCapExemptPatch` (prefix B) |
| `modded/Client/Plugin.cs` | MODIFICAR | Registrar os dois patches, depois de `DisableVanillaBossWavesPatch` |
| `modded/Client/Helpers/SpawnPointHelper.cs` | MODIFICAR | `IsNormalBotRole` / `IsSpecialRole` (fonte única da definição de especial) |
| `modded/Client/Components/BotDespawnManager.cs` | MODIFICAR | `IsSpecialBot` por papel; `IsGroupEligibleForTeleport` (todos os membros além da bolha e fora de vista) usada na varredura (`:197-251`) e reconferida em `AttemptToTeleportGroup` (`:766-872`); `CollectAliveHumans` + buffer de instância; ancoragem dos seguidores no NavMesh (desvio em disco de 1,5 m, ajuste de 1 m, queda para o ponto do jogo; pior caso 2,5 m); corrigir o comentário errado dos números do enum |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | `Native wave found` com `IgnoreMaxBots(snapshot)`/`Trigger` (~`:1917`); log de nascimento e refresh do teto em `OnBotCreatedSafetySnap` (`:2152`) + corrotina `RefreshDynamicCapNextFrame`; (opcional) `GetSpecialBotsCount` passa a usar o helper |

Sandbox: tudo em `modded/`; `original/` não é tocado. Sem arquivo de servidor.

## 5. Stubs de código

```csharp
// modded/Client/Helpers/SpawnPointHelper.cs  (acrescentar à classe existente)
// "Normal" = o que o mod mesmo controla; todo o resto é especial (boss, guarda, Rogue, Raider,
// Bloodhound, cultista, sniper...). Mesma definição de DynamicSpawnManager._normalBotRoles
// (DynamicSpawnManager.cs:514-520) — fonte única daqui em diante. ref: 024
public static bool IsNormalBotRole(WildSpawnType role)
{
    return role == WildSpawnType.assault
        || role == WildSpawnType.cursedAssault
        || role == WildSpawnType.pmcUSEC
        || role == WildSpawnType.pmcBEAR;
}

public static bool IsSpecialRole(WildSpawnType role) => !IsNormalBotRole(role);
```

```csharp
// modded/Client/Patches/SpecialBotCapExemptionPatches.cs
using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    /// <summary>
    /// ref: 024 — onda nativa de papel especial não espera vaga no teto de bots.
    /// BossSpawnerClass = BotBossSpawn no 4.1 (consolidated-mappings.txt) — rótulo, não pinado (AP-09).
    /// </summary>
    public class SpecialWaveCapExemptPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/BossSpawnerClass.cs:251 — public async Task Spawn(BossLocationSpawn, BotSpawnParams, BotCreationDataClass = null)
            return AccessTools.Method(typeof(BossSpawnerClass), "Spawn",
                new[] { typeof(BossLocationSpawn), typeof(BotSpawnParams), typeof(BotCreationDataClass) });
        }

        [PatchPrefix]
        private static void Prefix(BossLocationSpawn wave)
        {
            try
            {
                if (wave == null) return;
                if (FikaHelper.IsClient()) return;                       // convidado FIKA: não roda spawn do mod
                var role = wave.BossType;                                // ref: BossLocationSpawn.cs:82/150
                if (!SpawnPointHelper.IsSpecialRole(role)) return;
                // ref: PA-01-01 — seita: o jogo abre espaço expulsando bots comuns (BossSpawnerClass.cs:264-277)
                if (BotSettingsRepoClass.IsSectant(role)) return;        // ref: BotSettingsRepoClass.cs:523

                // ref: PA-01-02 — loga a CADA Spawn (poucas por raid) com o valor antes/depois: prova a isenção
                // na raid2 mesmo que o objeto da onda seja reaproveitado e separa "já veio isenta" de "o mod isentou"
                bool before = wave.IgnoreMaxBots;                        // ref: BossLocationSpawn.cs:58
                wave.IgnoreMaxBots = true;                               // lido em BossSpawnerClass.cs:260
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Special wave Spawn: {wave.BossName} zone='{wave.BossZone}' trigger='{wave.TriggerName}:{wave.TriggerId}' time={wave.Time} escort={wave.EscortCount} IgnoreMaxBots(antes)={before} -> true");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] SpecialWaveCapExemptPatch: {ex}");
            }
        }
    }

    /// <summary>
    /// ref: 024 — sniper vanilla (onda regular ou spawner contínuo) não espera vaga no teto nem no espaço da zona,
    /// desde que a zona esteja vazia (preserva o anti-duplicado do mod). TryToSpawnInZoneInner não é virtual (AP-03).
    /// ref: PA-01-05 — sem guard de IsGeneratingDynamicWave: os spawns do mod já chegam com withCheckMinMax=false.
    /// </summary>
    public class SniperCapExemptPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/EFT/BotSpawner.cs:467
            return AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.TryToSpawnInZoneInner));
        }

        [PatchPrefix]
        private static void Prefix(BotSpawner __instance, BotZone botZone, BotCreationDataClass data, ref bool withCheckMinMax)
        {
            try
            {
                if (!withCheckMinMax || botZone == null) return;           // spawns do mod: withCheckMinMax=false -> saem aqui
                if (FikaHelper.IsClient()) return;

                var profiles = data?.Profiles;                              // ref: BotCreationDataClass.cs:58
                if (profiles == null || profiles.Count == 0) return;
                var settings = profiles[0]?.Info?.Settings;
                if (settings == null || settings.Role != WildSpawnType.marksman) return;

                var inZone = __instance.BotGame?.BotsController?.Bots?.GetListByZone(botZone);  // ref: BotsClass.cs:155
                if (inZone != null && inZone.Count > 0) return;            // zona ocupada: o motor decide (anti-duplicado)

                withCheckMinMax = false;                                    // pula HaveFreeSpace (:493) e CheckOnMax (:503)
                if (Settings.enableDebugLogs.Value)
                    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Sniper spawn exempt from bot cap in zone '{botZone.NameZone}'.");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] SniperCapExemptPatch: {ex}");
            }
        }
    }
}
```

```csharp
// modded/Client/Plugin.cs  (depois de DisableVanillaBossWavesPatch, ~linha 38)
// ref: PA-01-06 — alvo ausente (jogo atualizado) faria Enable() lançar no Awake e abortar o mod: checar antes
if (AccessTools.Method(typeof(BossSpawnerClass), "Spawn",
        new[] { typeof(BossLocationSpawn), typeof(BotSpawnParams), typeof(BotCreationDataClass) }) != null)
    new SpecialWaveCapExemptPatch().Enable();   // ref: 024
else
    LogSource.LogWarning("[TRL-DynamicSpawn] BossSpawnerClass.Spawn não encontrado — isenção de teto das ondas especiais desativada.");

if (AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.TryToSpawnInZoneInner)) != null)
    new SniperCapExemptPatch().Enable();        // ref: 024
else
    LogSource.LogWarning("[TRL-DynamicSpawn] BotSpawner.TryToSpawnInZoneInner não encontrado — isenção de teto dos snipers desativada.");
```

```csharp
// modded/Client/Components/BotDespawnManager.cs
// ref: 024 — antes era uma lista de exceções com números soltos ((WildSpawnType)41/42 = followerBoarClose1/2, NÃO
// arenaFighter; pmcBot = 9, NÃO 39). ref: Assembly-CSharp/EFT/WildSpawnType.cs:14,45-46
private bool IsSpecialBot(BotOwner bot)
{
    return SpawnPointHelper.IsSpecialRole(bot.Profile.Info.Settings.Role);
}

// ref: 024 — elegibilidade do GRUPO: todos os membros vivos além da bolha e fora de vista de todo humano, sem especiais.
// Antes só o representante era conferido (varredura ~linhas 215-234) e o grupo todo era enfileirado.
private bool IsGroupEligibleForTeleport(List<BotOwner> members, List<Player> humans, float bubbleDist)
{
    float bubbleSq = bubbleDist * bubbleDist;
    for (int i = 0; i < members.Count; i++)
    {
        var m = members[i];
        if (m == null || m.GetPlayer == null || m.HealthController == null || !m.HealthController.IsAlive) continue;
        if (IsSpecialBot(m)) return false;                                   // grupo com especial fica de fora
        for (int h = 0; h < humans.Count; h++)
        {
            var human = humans[h];
            if (human == null) continue;
            if ((m.Position - human.Position).sqrMagnitude < bubbleSq) return false;   // dentro da bolha
            if (IsBotVisibleToPlayer(human, m)) return false;                          // à vista
        }
    }
    return true;
}

// ref: PA-02-03 — uma só cópia da coleta de humanos vivos, idêntica à da varredura atual (BotDespawnManager.cs:162-176,
// inclusive IsHeadlessPlayer e a queda para MainPlayer); a varredura passa a chamar esta função.
private readonly List<Player> _humansBuffer = new List<Player>(8);
private float _lastBubbleDist = 300f;                     // ref: PA-02-02 — bolha da varredura, reusada na reconferência

private void CollectAliveHumans(GameWorld gw, List<Player> into)
{
    into.Clear();
    for (int i = 0; i < gw.AllAlivePlayersList.Count; i++)
    {
        var p = gw.AllAlivePlayersList[i];
        if (p != null && (p.IsYourPlayer || !p.IsAI) && !DynamicSpawnManager.IsHeadlessPlayer(p)) into.Add(p);
    }
    if (into.Count == 0 && gw.MainPlayer != null && !DynamicSpawnManager.IsHeadlessPlayer(gw.MainPlayer)) into.Add(gw.MainPlayer);
}

// varredura (~linhas 197-251): o representante só define o grupo; quem decide é o grupo inteiro
// (antes do laço: CollectAliveHumans(gameWorld, alivePlayers); _lastBubbleDist = despawnDist;)
foreach (var bot in allBots)
{
    if (bot == null || bot.GetPlayer == null || bot.HealthController == null || !bot.HealthController.IsAlive) continue;
    string botId = DynamicSpawnManager.SanitizeMongoId(bot.Profile.Id);
    if (processedInLoop.Contains(botId)) continue;
    if (IsSpecialBot(bot)) continue;
    bool isPmc = bot.Profile.Side == EPlayerSide.Bear || bot.Profile.Side == EPlayerSide.Usec;
    if (isPmc && !despawnPmcs) continue;

    var groupMembers = GetGroupMembers(bot);
    foreach (var member in groupMembers)                                     // grupo avaliado UMA vez, elegível ou não
        if (member != null && member.Profile != null)
            processedInLoop.Add(DynamicSpawnManager.SanitizeMongoId(member.Profile.Id));

    if (!IsGroupEligibleForTeleport(groupMembers, alivePlayers, despawnDist)) continue;   // ref: 024
    teleportQueue.Add(bot);
}

// AttemptToTeleportGroup (~linha 776): reconfere, o grupo e as posições mudam entre o enfileiramento e a vez do grupo
var groupMembers = GetGroupMembers(bot);
if (groupMembers.Count == 0) return teleportedList;
// ... checagem de cooldown de 30 s do grupo (inalterada) ...
CollectAliveHumans(gameWorld, _humansBuffer);                                // buffer de instância reutilizado (PA-02-03)
// ref: PA-02-02 — usa a bolha da varredura (_currentLocation), não uma releitura via MainPlayer.Location;
// ref: PA-02-04 — sem humano vivo: não elegível (a varredura já descarta esse caso, mas todos podem ter morrido até a vez do grupo)
if (_humansBuffer.Count == 0 || !IsGroupEligibleForTeleport(groupMembers, _humansBuffer, _lastBubbleDist))        // ref: 024
{
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL] Group teleport skipped: member in bubble/line of sight or special bot (size {groupMembers.Count}).");
    return teleportedList;                                                   // sem cooldown: tenta no próximo ciclo
}

// loop de teleporte (~linhas 816-865): ancoragem do seguidor
// ref: PA-02-01 — desvio em disco de 1,5 m (antes: ±1,5 m por eixo = até 2,1 m na diagonal; BotDespawnManager.cs:823)
Vector2 disc = (i == 0) ? Vector2.zero : UnityEngine.Random.insideUnitCircle * 1.5f;
Vector3 targetPos = spawnPoint.Position + new Vector3(disc.x, 0f, disc.y);   // membro 0: exato
// ... raycast de snap existente ...
if (UnityEngine.AI.NavMesh.SamplePosition(targetPos, out UnityEngine.AI.NavMeshHit navHit, 1.0f, UnityEngine.AI.NavMesh.AllAreas)) targetPos = navHit.position;
else if (i > 0) targetPos = spawnPoint.Position;                             // ref: 024 — ponto do jogo, nunca fora da malha; pior caso 2,5 m
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs
// AdjustVanillaBossWaves (~linha 1917): ampliar a linha de debug existente
Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Native wave found: Name={wave.BossName}, VanillaChance={wave.BossChance}%, VanillaZone='{wave.BossZone}', IgnoreMaxBots(snapshot)={wave.IgnoreMaxBots}, Trigger='{wave.TriggerName}:{wave.TriggerId}', Time={wave.Time}");

// OnBotCreatedSafetySnap (~linha 2152), logo após o null-check inicial, ANTES do early-return de sniper
// ref: PA-01-03 — o teto do motor (BotSpawner/ZonesLeaveController.SetMaxBots) só era recalculado no topo do laço do
// SpawnHordeLoop (1 s no aquecimento, até secondsBetweenWaves no cooldown). Ao nascer um especial, recalcular no
// frame seguinte, quando o bot já está em RegisteredPlayers (GameWorld.cs:2260-2262) e GetSpecialBotsCount o conta.
if (bot.Profile?.Info?.Settings != null && SpawnPointHelper.IsSpecialRole(bot.Profile.Info.Settings.Role))
{
    if (Settings.enableDebugLogs.Value)
        // ref: Assembly-CSharp/EFT/BotOwner.cs:343 — SpawnBotZone
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Special bot created: {bot.Profile.Info.Settings.Role} zone='{bot.SpawnBotZone?.NameZone}' pos={bot.Transform.position}");
    if (!_capRefreshPending)
    {
        _capRefreshPending = true;
        StartCoroutine(RefreshDynamicCapNextFrame());
    }
}

// campo de instância (a corrotina morre com o GameObject no fim da raid; sem estático novo)
private bool _capRefreshPending;

private IEnumerator RefreshDynamicCapNextFrame()
{
    yield return null;                       // um frame: cobre qualquer ordem entre OnBotCreated e RegisteredPlayers
    _capRefreshPending = false;              // antes de qualquer retorno, senão um erro travaria o próximo refresh
    if (_botsController == null || _gameWorld == null) yield break;
    string map = GetCurrentMapName();
    int cap = GetDynamicCap(map);            // playerCap + especiais vivos (DynamicSpawnManager.cs:593-598)
    ApplyDynamicMaxBot(cap);                 // DynamicSpawnManager.cs:604-610
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Bot cap refreshed after special spawn: cap={cap} specialBots={GetSpecialBotsCount()}");
}
```

## 6. Fluxo de dados

```
[A] gatilho (timer / alavanca / instante zero)            BossSpawnScenario.cs:147-202, 292-324
        ↓ SpawnBossAction(wave)
[B] DisableVanillaBossWavesPatch  (mod, Patches.cs:443)    bloqueios do mod (Rogue off, cultista diurno, Raider off, filtros Lighthouse)
        ↓ só segue se o mod não barrou
[C] BotSpawner.ActivateBotsByWave(wave)                    BotSpawner.cs:367-373
        ↓
[D] BossSpawnerClass.Spawn  ← SpecialWaveCapExemptPatch    BossSpawnerClass.cs:251  (IgnoreMaxBots = true se especial)
        ↓ if (!IgnoreMaxBots) CheckOnMax  → PULADO         :260-263
[E] method_2: zonas e pontos → method_3 → bot nasce        :304-406, 408+
        ↓
[F] BotSpawner.OnBotCreated → OnBotCreatedSafetySnap (log de nascimento)   mod DynamicSpawnManager.cs:2152
        ↓
[G] GetSpecialBotsCount() sobe → próxima passada do SpawnHordeLoop: dynamicCap = playerCap + especiais   mod :593-598, :698
```

Sniper: `ActivateBotsByWave(BotWaveDataClass)` (`BotSpawner.cs:380-419`) ou `TrySpawnFreeInner` (`GClass1889/1890`) → `TryToSpawnInZoneInner` ← `SniperCapExemptPatch` (`withCheckMinMax=false` se zona vazia) → `:493`/`:503` pulados → spawn.

Despawn: varredura `BotDespawnManager.cs:197-251` → `IsSpecialBot(bot)` (por papel) → `GetGroupMembers` → `IsGroupEligibleForTeleport` (todos os membros: sem especial, fora da bolha, fora de vista) → `teleportQueue` → `AttemptToTeleportGroup` (reconfere a elegibilidade com as posições atuais) → um ponto de destino → membro 0 exato, demais a ≤2,5 m ancorados no NavMesh → cooldown do grupo.

## 7. Riscos e dependências

- **Patches existentes em `modded/Client/Patches/`:** `DisableVanillaBossWavesPatch` (`Patches.cs:435`) roda antes e continua dono de todos os bloqueios do mod (a onda barrada nunca chega a `Spawn`); `DisableVanillaWavesPatch` (`:350`) continua barrando sniper por zona/sorteio antes da fila; `TryToSpawnInZoneAndDelayPatch` (`:562`) intercepta outro método e só mexe em `assault`/`cursedAssault`, sem sobreposição com o prefix B; `ActivateBotsWithoutWavePatch` já deixa passar `marksman` com zona liberada.
- **Se após a correção o Raider continuar sem nascer:** a causa deixa de ser o teto. Próximos suspeitos, já mapeados: não haver pontos de spawn válidos na zona (`method_2` devolve `false` e a onda volta para a fila, `BossSpawnerClass.cs:330-395`), `ZonesLeaveController.IsZoneBlockFor` (`:332`), ou o sorteio de chance (35-60%). O log `Special wave exempt...` + `Special bot created...` distingue os casos.
- **Quantidade de Raiders:** até 16 ondas × 2-4 bots; a spec funcional não impõe novo limite. Medir com o log `specialBots` e o Developer HUD (`DynamicSpawnManager.cs:2362`).
- **Laço de reposição (P-6.2), verificado e sem código novo:** `aliveRealBots` conta todos os bots vivos, especiais inclusos (`DynamicSpawnManager.cs:453-469`), e `dynamicCap = playerCap + especiais vivos` (`:593-598`); os dois lados sobem e descem juntos, então a comparação do aquecimento equivale a "bots comuns vivos < playerCap" e não depende de quantos especiais existem. Não há laço de ondas de PMC causado pelo teto subir e descer. Validar em raid (checklist).
- **Defasagem do teto (corrigida, PA-01-03):** o `MaxBots` do motor só era recalculado no topo do laço; no cooldown (900 s na Labs) ficava defasado depois de um especial nascer. O item D do §1 recalcula no frame seguinte ao nascimento. A queda quando o especial morre continua lazy (próximo ciclo): o teto fica mais alto do que o necessário por um tempo, sem efeito porque os spawns do mod usam `forcedSpawn`.
- **Tamanho da onda (PA-01-04):** o tamanho real é `EscortCount + 1`, definido por `LocalGame.smethod_8` conforme a opção de quantidade de bots da raid (Low = mínimo de escoltas, Medium = `(máx−mín)/2`, High/Horde = máximo; [`LocalGame.cs:308-324`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/LocalGame.cs#L308)). O prefix lê o valor já resolvido; em Horde cada onda de Raider chega a 4 bots.
- **Ponto único de decisão (PA-02-05):** `IsGroupEligibleForTeleport` é a única função que decide elegibilidade; a varredura e a reconferência a chamam. Os itens 027 e 029 acrescentam as condições dentro dela, na ordem especial → grupo em formação (029) → combate (027) → bolha → visão (mais barato primeiro).
- **Custo da elegibilidade por grupo:** cada bot continua sendo testado uma vez por varredura (agora via grupo, com saída no primeiro membro que falha); a varredura roda a cada `despawnInterval` (20 s por padrão). `_humansBuffer` é lista de instância reaproveitada, sem alocação por chamada. O raycast de visão é o mesmo `IsBotVisibleToPlayer` de hoje.
- **Item 023 (defeito 1, agora incorporado):** a conferência só do representante e a ausência de reconferência na vez do grupo são tratadas aqui; os demais defeitos do teleporte listados no 023 (limpezas de mente sem efeito, `StartCorePoint` desatualizado) continuam lá.
- **Item 023 (defeito 2):** `IsSpecialBot` é a mesma linha. Este item entrega a versão por papel; o 023 não deve reintroduzir a lista numérica. Os guardas do Kaban deixam de ser teleportados (comportamento desejado, citado nas notas do 023).
- **Mods de terceiros:** SAIN/ORBIT só mudam IA; nenhum toca `BossSpawnerClass.Spawn` (ABPS fica fora desta instalação, e mesmo se presente só patcha `smethod_0`). Qualquer mod que também force `IgnoreMaxBots` é compatível (idempotente).
- **Ordem de inicialização:** os patches são aplicados no `Awake` (Harmony), antes de qualquer raid; nenhuma dependência do `DynamicSpawnManager.Instance`.
- **4.1:** `BossSpawnerClass` → `BotBossSpawn` (mapa de deofuscação); `BotSpawner` não tem entrada no mapa (sem entrada ≠ não existe, nome provavelmente estável). O alvo é resolvido por tipo+nome de método, não por `GClassNNNN`, mas o tipo `BossSpawnerClass` do código muda de nome no 4.1 — risco de migração anotado, não pinado (AP-09). Fallback: se `AccessTools.Method` devolver `null` o `Enable()` lançaria no `Awake` — mesmo risco do CR-01-04 do item 022; a checagem de existência do método deve ficar no `Plugin.cs` (ver checklist).

## 8. Checklist de implementação

- [x] `SpawnPointHelper`: adicionar `IsNormalBotRole` / `IsSpecialRole`.
- [x] Criar `SpecialBotCapExemptionPatches.cs` com `SpecialWaveCapExemptPatch` e `SniperCapExemptPatch` (stubs do §5).
- [x] `Plugin.cs`: habilitar os dois patches só se `AccessTools.Method` de cada alvo existir, com `LogWarning` quando faltar (stub do §5; PA-01-06).
- [x] `BotDespawnManager`: `IsSpecialBot` por papel; trocar o comentário dos números errados; `IsGroupEligibleForTeleport` + `CollectAliveHumans` + buffer de instância; usar na varredura (grupo avaliado uma vez) e reconferir em `AttemptToTeleportGroup`; ancoragem dos seguidores (desvio em disco de 1,5 m, ajuste de 1 m, queda para o ponto do jogo; pior caso 2,5 m).
- [ ] Validar em raid (usuário, despawn ligado): grupo com um membro à vista/dentro da bolha não é teleportado; grupo elegível aparece junto no mesmo ponto (log `Teleporting GROUP`), nenhum membro a mais de 2,5 m; nenhum seguidor fora do mapa caminhável.
- [x] `DynamicSpawnManager`: ampliar `Native wave found`; log de nascimento especial; `RefreshDynamicCapNextFrame` com `_capRefreshPending` (PA-01-03); (opcional) `GetSpecialBotsCount` via helper.
- [x] Compilação de verificação do client (`dotnet build`, saída em pasta temporária, sem bump e sem instalar): 0 erros, 0 avisos. A compilação oficial com bump de versão fica para o `/compile-mod` (junto dos ajustes dos itens 021 e 022).
- [ ] Validar em raid (usuário): Labs com mapa cheio → alavanca/timer → log `Special wave exempt` + `Special bot created` + Raider em jogo; Customs/Streets → snipers do início; despawn ligado → Raider/boss/guardas não se movem; opção "Disable Vanilla Raiders" ainda barra; cultista em raid noturna segue o fluxo do jogo (sem isenção); log `Bot cap refreshed after special spawn` com `specialBots` ≥ Raiders vivos; sem laço de ondas de PMC depois de especiais nascerem e morrerem (PA-01-03); raid1 → raid2 com a linha `Special wave Spawn` nas duas.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | §1/§5: nenhum estado novo estático e nenhuma assinatura de evento; a flag mora no objeto da onda e o prefix é idempotente a cada `Spawn`. A única corrotina nova (`RefreshDynamicCapNextFrame`) vive no `DynamicSpawnManager`, dura um frame e morre com o GameObject (`StopAllCoroutines` em `StopSpawnLoops`, `DynamicSpawnManager.cs:509`); `_capRefreshPending` é campo de instância. Nada a limpar em `ClearStaticState`/hooks de fim |
| 2 | Filtro MainPlayer/Fika | ✅ | §5: `FikaHelper.IsClient()` nos dois prefixes; patches não reagem a ação de player. No headless `IsClient()==false`, mesmo comportamento do host |
| 3 | Alvos ofuscados/virtuais; overrides auditados | ✅ | `Spawn` e `TryToSpawnInZoneInner` são não virtuais; o único abstrato envolvido, `TrySpawnFreeInner` (`BotSpawner.cs:749`), tem 2 overrides (`GClass1889.cs:14`, `GClass1890.cs:15`) lidos, ambos terminam em `TryToSpawnInZoneInner` (§2). Grafo MCP indisponível na sessão (falha de conexão); auditoria feita por grep |
| 4 | API canônica do EFT | ✅ | §1: usa as próprias flags do jogo (`IgnoreMaxBots`, `withCheckMinMax`) em vez de reescrever contagem de bots ou o teto |
| 5 | Estado entre raids | ✅ | Sem estado persistente (§9.1); as ondas são recriadas a cada raid e o prefix reaplica a flag a cada chamada de `Spawn`, então raid2 = raid1, inclusive após extração/morte/MIA/alt-F4 |
| 6 | ConfigEntry sem ambiguidade | N/A | §3: nenhuma `ConfigEntry` nova |
| 7 | Reentry-guard | N/A | Os prefixes não reinvocam o método patcheado |
| 8 | Flags de intercept vs. contexto | ✅ | O prefix B reavalia role/zona/`IsGeneratingDynamicWave` a cada chamada; nenhum cache entre chamadas |
| 9 | Patch-points reconfirmados no dump | ✅ | Linhas do §2 lidas nos `.cs` (BossSpawnerClass 251/260/287-302/330-395/520/551, BotSpawner 367-373/380-419/467-506/749, BossLocationSpawn 58/82/150, BotWaveDataClass 22, WildSpawnType 14/29/39/45-46, GClass1885 66-132, GClass1889/1890) e a base do SPT lida da instalação |
| 10 | Skill EFT inerte | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio | N/A | Sem `INetSerializable`; nenhum pacote novo |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Acrescentada, por aprovação do usuário, a elegibilidade do grupo inteiro no teleporte (§0.8, §1.C, §5, §7, §8). **Adição posterior à review 01: pede uma segunda rodada de `/review-technical-spec` antes do `/code-mod`** |
| 2026-11-09 | Atualizada após a review 01: cultista fora da isenção (PA-01-01), log por `Spawn` com valor antes/depois (PA-01-02), refresh do teto no nascimento do especial e verificação do laço (PA-01-03), tamanho da onda (PA-01-04), guard redundante removido do prefix B (PA-01-05), guarda de existência no `Plugin.cs` (PA-01-06) |
| 2026-11-09 | Atualizada após a review 02: desvio em disco e teto de 2,5 m (PA-02-01), bolha da varredura reusada (PA-02-02), `CollectAliveHumans` e buffer definidos (PA-02-03), sem humano vivo = não elegível (PA-02-04), ponto único de decisão e prefixo `UnityEngine.AI` (PA-02-05) |
| 2026-11-09 | Linha do `ApplyDynamicMaxBot` no aquecimento corrigida de `:689` para `:698` (deslocamento causado pelas edições do `Init()` do item 022) |
| 2026-11-09 | Implementado via `/code-mod` (checklist marcado; validação em raid pendente) |
