# 027 — teleporte-combate-limpeza · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [027-teleporte-combate-limpeza-01-spec.md](027-teleporte-combate-limpeza-01-spec.md)
**Criado:** 2026-11-09

> Fonte primária: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) para os membros do bot; o restante é o `BotDespawnManager` do mod (linhas conferidas em 2026-11-09). Depende do item 024: `IsGroupEligibleForTeleport` é o ponto único de decisão do teleporte e este item acrescenta o combate dentro dele.

## 0. Diagnóstico confirmado no código

1. **A limpeza pós-teleporte é parcial, não nula.** `SafeResetBotForTeleport` ([`BotDespawnManager.cs:659-686`](../../modded/Client/Components/BotDespawnManager.cs#L659)) **já** zera `Memory.GoalEnemy`, `Memory.LastTimeHit = -1000f`, chama `ShootData.EndShoot()`, `CurrentAiming.LoseTarget()`, `DecisionQueue.Clear()` e o `ClearEnemy` do SAIN. Corrige o texto das notas do 023: o alvo atual **é** esquecido. O que não funciona:
   - `WipeMemoryResidue` ([`:348-358`](../../modded/Client/Components/BotDespawnManager.cs#L348)) procura um **campo** `LastEnemy`/`_lastEnemy` por reflection; `LastEnemy` é **propriedade** ([`BotMemoryClass.cs:267`](../../../../references/eft-decompiled/Assembly-CSharp/BotMemoryClass.cs#L267)), então `GetField` devolve nulo e nada é apagado, em silêncio (`catch {}`).
   - `ForceBackToPatrol` ([`:367-397`](../../modded/Client/Components/BotDespawnManager.cs#L367)) chama `PatrollingData.Unpause()` (existe, `PatrollingData.cs:166`) e depois procura por reflection um método `ComeToPatrol`, que não existe em nenhum arquivo do dump; o `if (_comeToPatrolMethod != null)` nunca entra.
2. **Sem consulta de combate.** A varredura ([`:197-251`](../../modded/Client/Components/BotDespawnManager.cs#L197)) só olha distância à bolha e linha de visão. O jogo já guarda o estado: `Memory.HaveEnemy` (`GoalEnemy != null`, [`BotMemoryClass.cs:430`](../../../../references/eft-decompiled/Assembly-CSharp/BotMemoryClass.cs#L430)), `Memory.IsUnderFire` (`Float_4 > Time.time`, `:428`, alimentado em `:938` por `UnderFireTime + UNDER_FIRE_PERIOD`), `Memory.LastEnemyTimeSeen` (`:372`) e `Memory.LastTimeHit` (usado pelo próprio mod em `:670`).
3. **Ponto de origem não atualizado (a confirmar).** `BotOwner.StartCorePoint { get; set; }` ([`BotOwner.cs:254`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L254)) é gravado em `BotOwner.Create` ([`:473`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L473)) e usado como `ConnectionGroupId` no cálculo de caminho ([`BotPathFinderClass.cs:557`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L557)); nenhum ponto do teleporte o atualiza. O jogo obtém o `AICorePoint` por `AICorePointsHolder.GetCorePoint(id)` ([`BotCreatorClass.cs:160`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L160)); o `ISpawnPoint` expõe `CorePointId` (int, ver `CustomSpawnPoint.cs`).
4. **Estado do teleporte** (`_teleportCooldowns`, `_lastTeleportPositions`, `_lastTeleportZone`) é estático e já é limpo em `:55-66` e `:107`; o item 027 não cria estado estático novo além de contadores de resumo (instância) e flags de aviso único (limpas nos mesmos pontos).

## 1. Estratégia

1. **Combate** em `IsGroupEligibleForTeleport` (item 024): nova condição `IsBotInCombat(membro)`. Combate = `HaveEnemy` **ou** `IsUnderFire` **ou** `Time.time − LastTimeHit < 15 s` **ou** `Time.time − LastEnemyTimeSeen < 15 s`. O tiro ouvido vale pela janela do próprio jogo (`UNDER_FIRE_PERIOD = 2,5 s`, [`BotGlobalsMindSettings.cs:314`](../../../../references/eft-decompiled/Assembly-CSharp/BotGlobalsMindSettings.cs#L314), aplicada em `BotMemoryClass.cs:935-938`), sem janela de 15 s; só dano e avistamento ganham os 15 s (PA-01-02); o alvo recém-morto não conta (`HaveEnemy` já vira falso). `// TODO confirmar` em raid: se `ShootData` expõe um estado de "atirando" estável para acrescentar à lista; sem isso, `HaveEnemy` + `IsUnderFire` + janelas de 15 s cobrem "atirou" porque quem atira tem alvo. Ordem das condições: especial → grupo em formação (029) → **combate** → bolha → visão.
1b. **SAIN (PA-01-01):** o usuário roda com o SAIN, que mantém o próprio controle de inimigos. `IsBotInCombat` consulta, por reflection cacheada no mesmo padrão de `ResetExternalAI` (`BotDespawnManager.cs:399-425`), o inimigo ativo do `EnemyController` do componente `SAIN.Components.BotComponent` (nome da propriedade com `// TODO confirmar`, candidata `ActiveEnemy`); "tem inimigo ativo" conta como combate. Sem o SAIN, vale só o sinal do jogo.
2. **Resumo por varredura**: contadores de instância `_skippedCombat`, `_skippedForming` e `_skippedLeaving` zerados no começo de cada ciclo da varredura (antes do laço de `allBots`) e logados uma vez no fim (debug), sem linha por bot. Só incrementam na varredura: `IsGroupEligibleForTeleport(..., bool count)` recebe `count:false` na reconferência de `AttemptToTeleportGroup`, que loga a própria linha de debug de "cancelado na vez" (PA-01-03).
3. **Reconferência**: como a varredura e a vez do grupo usam a mesma função (item 024, PA-02-05), o combate também é reconferido na vez do grupo; grupo cancelado ali não recebe cooldown.
4. **Limpezas reais**: `WipeMemoryResidue` passa a fazer `memory.LastEnemy = null;` direto (sem reflection). `ForceBackToPatrol` mantém `DecisionQueue.Clear()` e `PatrollingData.Unpause()` e acrescenta `PatrollingData.RefreshStatus()` ([`PatrollingData.cs:419`](../../../../references/eft-decompiled/Assembly-CSharp/PatrollingData.cs#L419)); o caminho de `ComeToPatrol` por reflection é removido (código morto). `// TODO confirmar` em raid o efeito de `RefreshStatus` e registrar `PatrollingData.Status` antes/depois no log de debug; se não bastar, a spec de correção sai do que o log mostrar.
5. **Saída do mapa**: bot cujo `LeaveData.WannaLeave` é verdadeiro (ordem de saída já dada, usada em `ZoneLeaveControllerClass.cs:265`) **não recebe** `Unpause`/`RefreshStatus` e nem é teleportado (tratado como "em saída"); contado no resumo.
6. **Aviso único por tipo**: duas flags estáticas `_warnedWipeFailed` e `_warnedPatrolFailed` (limpas em `:55-66`); a limpeza passa a ter `try/catch` que registra `LogWarning` uma vez por raid em vez de engolir.
7. **Ponto de origem**: logo depois de teleportar cada membro e **antes** do reset da mente e da patrulha (PA-01-04), `bot.StartCorePoint = holder.GetCorePoint(spawnPoint.CorePointId)` quando o resultado não é nulo, e log de debug com `ConnectionGroupId` antes/depois. Se a verificação em raid mostrar que o valor já era igual ou que o motor ignora o campo, a mudança é revertida sem impacto (um `if` isolado).
8. **Grupo em formação** (item 029): `DynamicSpawnManager.IsGroupForming(BotOwner)` consultado dentro de `IsGroupEligibleForTeleport`; este item só chama e conta no resumo.

Alternativas descartadas: ler combate por patch em eventos de tiro/dano (custo contínuo e superfície maior); ampliar o cooldown de 30 s em vez de consultar combate (não resolve o grupo no meio do tiroteio).

## 2. Pontos de patch

Sem patch de Harmony.

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BotMemoryClass.cs:428-432`, `:372`, `:267`](../../../../references/eft-decompiled/Assembly-CSharp/BotMemoryClass.cs#L428) | leitura | Estado de combate e `LastEnemy` |
| [`BotOwner.cs:254`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L254) | escrita | `StartCorePoint` |
| [`PatrollingData.cs:166,419`](../../../../references/eft-decompiled/Assembly-CSharp/PatrollingData.cs#L166) | chamada | `Unpause` / `RefreshStatus` |
| [`BotDespawnManager.cs:348-358,367-397,659-686`](../../modded/Client/Components/BotDespawnManager.cs#L348) | edição | Limpezas e reset |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. A janela de 15 s é constante (`CombatWindowSeconds`). Se virar configurável, entra como item novo.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Components/BotDespawnManager.cs` | MODIFICAR | `IsBotInCombat`; condição no `IsGroupEligibleForTeleport`; resumo por varredura; limpezas reais; `StartCorePoint`; remoção do código de `ComeToPatrol` |

## 5. Stubs de código

```csharp
// modded/Client/Components/BotDespawnManager.cs
private const float CombatWindowSeconds = 15f;                 // ref: 027 — decisão do usuário (2026-11-09)
private int _skippedCombat, _skippedForming, _skippedLeaving;
private static bool _warnedWipeFailed, _warnedPatrolFailed;    // limpas junto de _teleportCooldowns (:55-66)

// ref: Assembly-CSharp/BotMemoryClass.cs:428 (IsUnderFire), :430 (HaveEnemy), :372 (LastEnemyTimeSeen)
private static bool IsBotInCombat(BotOwner bot)
{
    var mem = bot?.Memory;
    if (mem == null) return false;
    if (mem.HaveEnemy || mem.IsUnderFire) return true;
    float now = Time.time;
    if (now - mem.LastTimeHit < CombatWindowSeconds || now - mem.LastEnemyTimeSeen < CombatWindowSeconds) return true;
    return IsSainEnemyActive(bot);                              // PA-01-01 — false quando o SAIN não está instalado
}

// dentro de IsGroupEligibleForTeleport (item 024), na ordem: especial -> formação (029) -> saída -> combate -> bolha -> visão
if (DynamicSpawnManager.IsGroupForming(m)) { if (count) _skippedForming++; return false; }
if (m.LeaveData != null && m.LeaveData.WannaLeave) { if (count) _skippedLeaving++; return false; }   // ref: ZoneLeaveControllerClass.cs:265
if (IsBotInCombat(m)) { if (count) _skippedCombat++; return false; }

// fim da varredura (debug): um resumo, sem linha por bot
if (Settings.enableDebugLogs.Value && (_skippedCombat + _skippedForming + _skippedLeaving) > 0)
    Plugin.LogSource.LogInfo($"[TRL] Teleport scan: pulados combate={_skippedCombat} formação={_skippedForming} saindo={_skippedLeaving}");

// limpezas reais
private static void WipeMemoryResidue(BotMemoryClass memory)
{
    if (memory == null) return;
    try { memory.LastEnemy = null; }                            // ref: BotMemoryClass.cs:267 — propriedade, não campo
    catch (Exception ex) { if (!_warnedWipeFailed) { _warnedWipeFailed = true; Plugin.LogSource.LogWarning($"[TRL] LastEnemy não pôde ser limpo: {ex.Message}"); } }
}

private static void ForceBackToPatrol(BotOwner bot)
{
    if (bot == null || bot.PatrollingData == null) return;
    if (bot.LeaveData != null && bot.LeaveData.WannaLeave) return;     // não cancelar a saída do mapa
    try
    {
        bot.DecisionQueue?.Clear();
        bot.PatrollingData.Unpause();                                  // ref: PatrollingData.cs:166
        bot.PatrollingData.RefreshStatus();                            // ref: PatrollingData.cs:419 — TODO confirmar em raid
    }
    catch (Exception ex) { if (!_warnedPatrolFailed) { _warnedPatrolFailed = true; Plugin.LogSource.LogWarning($"[TRL] Volta à patrulha falhou: {ex.Message}"); } }
}

// AttemptToTeleportGroup, logo depois de GetPlayer.Teleport(...) e ANTES de SafeResetBotForTeleport(m) (~linha 856-859) — PA-01-04
var holder = Singleton<IBotGame>.Instance?.BotsController?.CoversData?.AICorePointsHolder;   // ref: BotCreatorClass.cs:160
var core = holder?.GetCorePoint(spawnPoint.CorePointId);
if (core != null) m.StartCorePoint = core;                                                   // ref: BotOwner.cs:254 — TODO confirmar tipo de CorePointId
```

```csharp
// PA-01-01 — sinal do SAIN por reflection, cache estático no mesmo padrão de ResetExternalAI (BotDespawnManager.cs:399-425)
private static PropertyInfo _sainActiveEnemyProp;
private static bool _sainActiveEnemyResolved;
private static bool IsSainEnemyActive(BotOwner bot)
{
    try
    {
        var sain = bot?.gameObject?.GetComponent("SAIN.Components.BotComponent");
        if (sain == null) return false;
        var ec = _enemyControllerProp?.GetValue(sain);               // já resolvido por ResetExternalAI
        if (ec == null) return false;
        if (!_sainActiveEnemyResolved) { _sainActiveEnemyResolved = true; _sainActiveEnemyProp = ec.GetType().GetProperty("ActiveEnemy", BindingFlags.Public | BindingFlags.Instance); }   // TODO confirmar o nome
        return _sainActiveEnemyProp?.GetValue(ec) != null;
    }
    catch { return false; }
}
```

## 6. Fluxo de dados

```
varredura (20 s) → IsSpecialBot → GetGroupMembers → IsGroupEligibleForTeleport (024)
      → [formação (029)] → [saindo] → [combate (027)] → bolha → visão → teleportQueue
fila → AttemptToTeleportGroup → reconfere IsGroupEligibleForTeleport (mesma função)
      → 1 ponto de destino → membro 0 exato, demais ≤2,5 m (024) → StartCorePoint atualizado
      → SafeResetBotForTeleport: GoalEnemy/LastEnemy limpos, DecisionQueue, Unpause + RefreshStatus
      → cooldown de 30 s do grupo
fim da varredura → resumo de pulados (debug)
```

## 7. Riscos e dependências

- **Item 024:** implementação depois dele (a função de elegibilidade nasce lá). **Item 029:** `IsGroupForming` precisa existir (retornar falso até 029 ser implementado; deixar o gancho pronto).
- **`LastEnemyTimeSeen`:** inferido pelo nome (`Float_9`); confirmar em raid que é o instante da última vez que viu o inimigo. Se for o contrário, a janela dispara falso positivo (bot sempre "em combate") — o resumo de pulados denuncia.
- **Guerra permanente entre bots:** grupos que lutam longe do jogador não são teleportados; comportamento desejado, mas pode manter bots longe da bolha por mais tempo. A dependência com o item 030 (nascer fora da bolha) é que um grupo em guerra fora da bolha só vem depois da luta.
- **SAIN/ORBIT:** `ResetExternalAI` continua chamando `ClearEnemy` do SAIN por reflection (cache existente `:419-425`); sem mudança.
- **`StartCorePoint`:** mudança isolada e reversível; se o `GetCorePoint` não existir para pontos do mod (`CustomSpawnPoint.CorePointId = 0`, item 028), o `core` pode ser inválido — tratar `null` e não escrever.
- **Reflection removida:** `_comeToPatrol*` (`:360-364`) sai; menos estado estático.

## 8. Checklist de implementação

- [x] `IsBotInCombat` e condições (formação, saída, combate) em `IsGroupEligibleForTeleport` (depois do item 024).
- [x] Resumo por varredura; flags de aviso limpas junto de `_teleportCooldowns`.
- [x] `WipeMemoryResidue` por propriedade; `ForceBackToPatrol` com `Unpause` + `RefreshStatus`; remover `ComeToPatrol`.
- [x] `StartCorePoint` atualizado com log `ConnectionGroupId` antes/depois (debug).
- [ ] Compilar local (bump) sem instalar.
- [x] Nome confirmado no SAIN do repositório: `GoalEnemy` do `BotComponent` (não `ActiveEnemy`). Falta testar com ele em raid — instalado (`EnemyController`) e testar com ele: bot em tiroteio longe do jogador não teleporta (PA-01-01).
- [ ] Validar em raid (usuário, despawn ligado): bots em guerra longe não teleportam; grupo teleporta depois de 15 s sem combate; bot teleportado volta a patrulhar (log `PatrollingData.Status`); saída do mapa não cancelada; avisos únicos.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | §0.4/§1: flags estáticas limpas nos pontos existentes (`BotDespawnManager.cs:55-66`); sem assinatura de evento nem corrotina nova |
| 2 | Filtro MainPlayer/Fika | ✅ | A varredura já está sob `FikaHelper.IsHostOrSolo()` (`:153`); combate vale contra qualquer inimigo |
| 3 | Alvos ofuscados/virtuais | N/A | Sem patch; membros públicos de `BotMemoryClass`/`BotOwner`/`PatrollingData` |
| 4 | API canônica | ✅ | §1.4: propriedade pública `LastEnemy` e `PatrollingData.Unpause/RefreshStatus` em vez de reflection por nome inexistente |
| 5 | Estado entre raids | ✅ | §0.4 |
| 6 | ConfigEntry/defaults | N/A | Sem `ConfigEntry`; janela fixa de 15 s |
| 7 | Reentry-guard | N/A | Sem patch |
| 8 | Flags/caches stale | ✅ | A elegibilidade é reconferida na vez do grupo (item 024) com o estado de combate atual |
| 9 | Patch-points reconfirmados | ✅ | Membros e linhas do §2 lidos no dump em 2026-11-09; os `// TODO confirmar` de §1.1/§1.4/§7 são explícitos |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | — |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: sinal do SAIN (PA-01-01), janelas por sinal (PA-01-02), contadores só na varredura (PA-01-03), `StartCorePoint` antes do reset (PA-01-04) |
| 2026-11-09 | Implementado via `/code-mod` (verificação de build do cliente: 0 erros, 0 avisos); SAIN usa `GoalEnemy` |
