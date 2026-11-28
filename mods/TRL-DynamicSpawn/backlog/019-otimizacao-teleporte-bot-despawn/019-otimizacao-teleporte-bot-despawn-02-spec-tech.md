# 019 — otimizacao-teleporte-bot-despawn · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [019-otimizacao-teleporte-bot-despawn-01-spec.md](019-otimizacao-teleporte-bot-despawn-01-spec.md)
**Criado:** 2026-10-21

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

Não há Harmony patch novo — tudo vive no próprio `BotDespawnManager.cs`, código do mod. Dois ajustes independentes, na mesma função (`DespawnLoop`):

1. **Cache de reflection.** `ForceBackToPatrol` ([BotDespawnManager.cs:324-342](../../modded/Client/Components/BotDespawnManager.cs#L324-L342)) e `ResetExternalAI` ([:344-362](../../modded/Client/Components/BotDespawnManager.cs#L344-L362)) resolvem `MethodInfo`/`PropertyInfo` via `GetType().GetMethod(...)`/`GetType().GetProperty(...)` a cada chamada, sem cache — contradiz `csharp-mod-best-practices` §3 ("Cache every MethodInfo, FieldInfo, PropertyInfo... Reflection lookup is orders of magnitude slower than the call itself"). A própria classe já tem o padrão correto pra outro caso (`_botsGroupMembersProp`/`_botsGroupMembersField`, campos estáticos declarados em [:31-34](../../modded/Client/Components/BotDespawnManager.cs#L31-L34)) — este item só estende o mesmo padrão pras duas funções que não o seguem ainda.
2. **Fila de teleporte escalonada.** Dentro de `DespawnLoop` ([:77-249](../../modded/Client/Components/BotDespawnManager.cs#L77-L249)), o `foreach` que varre todos os bots vivos ([:192](../../modded/Client/Components/BotDespawnManager.cs#L192)) hoje chama `AttemptToTeleportGroup` ([:233](../../modded/Client/Components/BotDespawnManager.cs#L233)) **imediatamente** pra cada bot/grupo elegível, dentro do mesmo `try` síncrono ([:122-247](../../modded/Client/Components/BotDespawnManager.cs#L122-L247)) — sem nenhum `yield` entre eles. A correção separa a varredura (decide quem é elegível) do processamento (teleporta de fato), e o processamento passa a ser uma fila drenada um item por vez com `yield return null` entre cada.

**Restrição técnica real que molda o design:** `yield return` não é permitido dentro de um bloco `try` que tem `catch` (só é permitido em `try`/`finally` sem `catch`). O `try/catch` atual ([:122-247](../../modded/Client/Components/BotDespawnManager.cs#L122-L247)) envolve a varredura inteira — por isso a fila não pode ser drenada *dentro* desse mesmo bloco. A solução é: a varredura (sem yield) continua dentro do `try/catch` existente, só populando a fila em vez de teleportar; o dreno da fila (com `yield return null` entre itens) roda **depois**, fora desse `try/catch`, com cada iteração da fila protegida pelo próprio `try/catch` individual (`spt-mod-best-practices` §5 — todo patch/trecho sensível precisa de try/catch próprio).

**Por que `yield return null` (1 frame) e não um `WaitForSeconds`:** um bot elegível pra teleporte já está, por definição, fora da linha de visão de todo jogador humano (é o próprio critério de elegibilidade, [:211-229](../../modded/Client/Components/BotDespawnManager.cs#L211-L229)) — não existe risco de "pop" visível que justifique um atraso maior. Um frame de intervalo já é suficiente pra nunca fazer o reposicionamento (raycast + NavMesh + reset de IA) de dois bots/grupos diferentes no mesmo quadro, sem esticar perceptivelmente o intervalo configurado entre varreduras (critério da spec funcional).

**Alternativas descartadas:**
- *Trocar o `try/catch` por `try/finally` pra permitir yield dentro do mesmo bloco* — descartada: perderia o log de erro específico (`catch (Exception ex) { LogError(...) }`) que já existe e é útil pra diagnóstico; separar varredura de dreno preserva o try/catch de cada etapa sem perder esse log.
- *Cache de reflection por instância (campo não-estático em `BotOwner`)* — descartada: o `MethodInfo`/`PropertyInfo` resolvido é o mesmo pra **todas** as instâncias do mesmo tipo (`PatrollingData`, `SAIN.Components.BotComponent`) — cache estático (1x por processo, não por bot) é o correto e já é o padrão usado em `_botsGroupMembersProp`/`_botsGroupMembersField`.

## 2. Pontos de patch

Sem Harmony patch novo. Tabela lista os pontos de edição no mod:

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BotDespawnManager.cs:324-342`](../../modded/Client/Components/BotDespawnManager.cs#L324-L342) (`ForceBackToPatrol`) | Adicionar cache estático | Elimina `GetType().GetMethod("ComeToPatrol", ...)` repetido |
| [`BotDespawnManager.cs:344-362`](../../modded/Client/Components/BotDespawnManager.cs#L344-L362) (`ResetExternalAI`) | Adicionar cache estático | Elimina `GetType().GetProperty("EnemyController", ...)` e `GetType().GetMethod("ClearEnemy", ...)` repetidos |
| [`BotDespawnManager.cs:120-122`](../../modded/Client/Components/BotDespawnManager.cs#L120-L122) (dentro de `DespawnLoop`) | Adicionar 1 linha | Declara `teleportQueue` antes do `try` existente (não tocado) |
| [`BotDespawnManager.cs:231-241`](../../modded/Client/Components/BotDespawnManager.cs#L231-L241) (dentro de `DespawnLoop`, dentro do `try` existente) | Modificar | Troca teleporte imediato por enfileiramento — `try`/`catch` original (122-247) não muda |
| `BotDespawnManager.cs` (código novo, depois da linha 247) | Criar | Dreno da fila com `yield return null` entre itens, `try`/`catch` próprio (único try/catch genuinamente novo) |

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. Reaproveita o `masterDespawnToggle`/intervalo por mapa já existentes.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Components/BotDespawnManager.cs` | MODIFICAR | Cache de reflection em `ForceBackToPatrol`/`ResetExternalAI`; `DespawnLoop` separa varredura (fila) de teleporte (dreno escalonado com `yield return null`) |

## 5. Stubs de código

```csharp
// Trecho de modded/Client/Components/BotDespawnManager.cs — substitui ForceBackToPatrol (linhas 324-342)
// ref: CR-019-01 — item 019 (otimizacao-teleporte-bot-despawn)
private static MethodInfo _comeToPatrolMethod;
private static bool _comeToPatrolResolved = false;
private static int _comeToPatrolParamCount = -1;

private static void ForceBackToPatrol(BotOwner bot)
{
    if (bot == null || bot.PatrollingData == null) return;
    try
    {
        bot.DecisionQueue?.Clear();
        bot.PatrollingData.Unpause();

        // ref: CR-019-01 — resolvido 1x por processo (mesmo tipo pra todo bot), não por chamada.
        if (!_comeToPatrolResolved)
        {
            _comeToPatrolResolved = true;
            _comeToPatrolMethod = bot.PatrollingData.GetType().GetMethod("ComeToPatrol", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _comeToPatrolParamCount = _comeToPatrolMethod?.GetParameters().Length ?? -1;
        }

        if (_comeToPatrolMethod != null)
        {
            if (_comeToPatrolParamCount == 2) _comeToPatrolMethod.Invoke(bot.PatrollingData, new object[] { true, true });
            else if (_comeToPatrolParamCount == 1) _comeToPatrolMethod.Invoke(bot.PatrollingData, new object[] { true });
            else _comeToPatrolMethod.Invoke(bot.PatrollingData, null);
        }
    }
    catch { }
}
```

```csharp
// Trecho de modded/Client/Components/BotDespawnManager.cs — substitui ResetExternalAI (linhas 344-362)
// ref: CR-019-01 — item 019 (otimizacao-teleporte-bot-despawn)
private static PropertyInfo _enemyControllerProp;
private static MethodInfo _clearEnemyMethod;
private static bool _sainPropResolved = false;

private static void ResetExternalAI(BotOwner bot)
{
    if (bot == null || bot.gameObject == null) return;
    try
    {
        var sainComponent = bot.gameObject.GetComponent("SAIN.Components.BotComponent");
        if (sainComponent == null) return;

        // ref: CR-019-01 — resolvido 1x por processo. GetComponent continua por instância (não dá
        // pra cachear — cada bot tem seu próprio componente), só a reflection de tipo é cacheada.
        if (!_sainPropResolved)
        {
            _sainPropResolved = true;
            _enemyControllerProp = sainComponent.GetType().GetProperty("EnemyController", BindingFlags.Public | BindingFlags.Instance);
        }

        var enemyController = _enemyControllerProp?.GetValue(sainComponent);
        if (enemyController != null)
        {
            if (_clearEnemyMethod == null)
            {
                _clearEnemyMethod = enemyController.GetType().GetMethod("ClearEnemy", BindingFlags.Public | BindingFlags.Instance);
            }
            _clearEnemyMethod?.Invoke(enemyController, null);
        }
    }
    catch { }
}
```

> **PA-01-01 (review 01):** o `try` de `DespawnLoop` já abre na linha 122 ([:122-123](../../modded/Client/Components/BotDespawnManager.cs#L122-L123)) — a mudança **não** reabre nem reestrutura esse `try`/`catch` existente (122-247, intocado). São três edições pontuais, não uma substituição monolítica:

```csharp
// Edição 1 — modded/Client/Components/BotDespawnManager.cs:120-122 (entre o yield existente e o
// `try` existente). Só adiciona uma linha; nada do try original muda.
// ref: CR-019-02 — item 019 (otimizacao-teleporte-bot-despawn)

yield return new WaitForSeconds(interval);

var teleportQueue = new List<BotOwner>();   // <- linha nova

try
{
    // ... corpo do try inalterado até a linha 230 ...
```

```csharp
// Edição 2 — modded/Client/Components/BotDespawnManager.cs:231-241 (dentro do `if (canDespawn)`
// já existente, ainda dentro do try original — nenhum try/catch novo aqui).
// ref: CR-019-02 — item 019 (otimizacao-teleporte-bot-despawn)

if (canDespawn)
{
    // Antes: var teleportedGroup = AttemptToTeleportGroup(bot); foreach (member in teleportedGroup) ...
    // Agora: só enfileira — GetGroupMembers já usa o cache de reflection de BotsGroup.Members (:31-34,
    // não tocado por este item) e marca os membros como processados, igual antes.
    var groupMembers = GetGroupMembers(bot);
    foreach (var member in groupMembers)
    {
        if (member != null && member.Profile != null)
        {
            processedInLoop.Add(DynamicSpawnManager.SanitizeMongoId(member.Profile.Id));
        }
    }
    teleportQueue.Add(bot);
}
```

```csharp
// Edição 3 — modded/Client/Components/BotDespawnManager.cs — código NOVO inserido depois do
// `catch` existente (depois da linha 247), ainda dentro do `while (true)`, antes do `}` da linha 248.
// Este é o único try/catch genuinamente novo — protege só o dreno, que é o único trecho com yield.
// ref: CR-019-02 — item 019 (otimizacao-teleporte-bot-despawn)

// ... linha 247: fecha o catch original, sem nenhuma mudança ...

// Dreno da fila — fora do try/catch de varredura (yield não é permitido dentro de try/catch).
// Um grupo por iteração; bot elegível já está fora de vista, então 1 frame de espaço já evita
// empilhar raycast+NavMesh+reflection de vários grupos no mesmo quadro sem atraso perceptível.
for (int qIdx = 0; qIdx < teleportQueue.Count; qIdx++)
{
    var queuedBot = teleportQueue[qIdx];
    try
    {
        // Corner case (spec funcional): bot pode ter morrido entre ser enfileirado e sua vez chegar.
        if (queuedBot != null && queuedBot.HealthController != null && queuedBot.HealthController.IsAlive)
        {
            AttemptToTeleportGroup(queuedBot);
        }
    }
    catch (System.Exception ex)
    {
        Plugin.LogSource.LogError($"[TRL-DynamicSpawn] Error in DespawnLoop (teleport): {ex.Message}");
    }

    if (qIdx < teleportQueue.Count - 1)
    {
        yield return null;
    }
}
```

## 6. Fluxo de dados

```
[A] DespawnLoop (loop a cada `interval` segundos, 30s padrão, min 5s)
  → [B] foreach bot vivo (:192) — avalia distância/LoS contra cada jogador humano
        elegível? → GetGroupMembers (reflection já cacheada, :31-34) → marca processado
                  → enfileira o bot representante (teleportQueue.Add), SEM teleportar ainda
  → [C] fim do try/catch de varredura — fila pronta, nenhum bot movido ainda
  → [D] for cada item da fila (fora do try/catch de varredura, dreno próprio)
        → AttemptToTeleportGroup (raycast de chão + NavMesh.SamplePosition + reset de IA
          agora com reflection cacheada via [E]/[F]) → yield return null antes do próximo item
  → [E] ForceBackToPatrol — MethodInfo resolvido 1x (CR-019-01), reaproveitado em toda chamada
  → [F] ResetExternalAI — PropertyInfo/MethodInfo resolvidos 1x (CR-019-01), reaproveitados
```

## 7. Riscos e dependências

- **Patches existentes:** nenhum patch Harmony toca `BotDespawnManager`. Sem conflito.
- **`yield` fora do try/catch original:** a varredura perde a cobertura de try/catch pra qualquer exceção que ocorra **depois** do loop de enfileiramento mas antes do dreno (não deveria haver nenhuma, já que a fila só guarda referências) — risco baixo, mas documentado aqui pra quem revisar depois.
- **Cache estático sobrevive entre raids (intencional):** `MethodInfo`/`PropertyInfo` resolvidos continuam válidos durante todo o processo do jogo (o tipo não muda entre raids sem reiniciar o BepInEx) — não precisa de `ClearStaticState()`/raid-end hook pra isso, consistente com o padrão já usado em `_botsGroupMembersProp`/`_botsGroupMembersField` (não limpos no `ClearStaticState()` atual, [:62-67](../../modded/Client/Components/BotDespawnManager.cs#L62-L67)).
- **Ordem de inicialização:** nenhuma mudança — `DespawnLoop` continua chamado pelo mesmo `StartLoop()`/`RaidLifecycle.OnRaidStart`.
- **Compatibilidade com SAIN:** nenhuma API pública do SAIN é tocada — `ResetExternalAI` já usa reflection pra acessar SAIN de forma desacoplada (sem referência direta no csproj); o cache só evita refazer a mesma busca, sem mudar o que é buscado.

## 8. Checklist de implementação

- [x] Adicionar cache estático em `ForceBackToPatrol` (`_comeToPatrolMethod`/`_comeToPatrolResolved`/`_comeToPatrolParamCount`).
- [x] Adicionar cache estático em `ResetExternalAI` (`_enemyControllerProp`/`_clearEnemyMethod`/`_sainPropResolved`).
- [x] `DespawnLoop`: declarar `teleportQueue` entre a linha 120 e o `try` existente (não tocado); dentro do `if (canDespawn)` (dentro do try existente), trocar o teleporte imediato por enfileiramento; depois do `catch` existente (não tocado), adicionar o `for` de dreno com `yield return null` e try/catch próprio.
- [ ] Compilar (`/compile-mod TRL-DynamicSpawn`, build local) e confirmar 0 erros/0 avisos novos. **(pendente)**
- [ ] Teste manual — raid com `enableSpawnBubble`/`masterDespawnToggle` ativos, múltiplos bots elegíveis pro teleporte no mesmo ciclo: com `Enable Perf Instrumentation` do item 018 ligado, confirmar que não há mais engasgo de centenas de ms correlacionado com o ciclo de despawn (comparar com o log anterior que mostrou 637ms).
- [ ] Teste manual — confirmar visualmente (ou via log de debug) que bots continuam sendo reposicionados corretamente (grupo junto, patrulha reconvocada, SAIN resetado) — comportamento idêntico ao de antes, só sem o engasgo.
- [ ] Teste manual — confirmar que o intervalo entre varreduras não ficou perceptivelmente maior que o configurado.
- [ ] Atualizar `019-otimizacao-teleporte-bot-despawn-05-asbuild.md` com os números antes/depois coletados.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | `DespawnLoop` já é gerenciado por `StartLoop`/`StopLoop` existentes (não tocados); a fila é local à função, não sobrevive além de um ciclo. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Já roda só host/solo (`FikaHelper.IsHostOrSolo()`, não tocado); não reage a ação de player. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum patch Harmony; edição é em método próprio do mod. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | `AttemptToTeleportGroup`/`ForceBackToPatrol`/`ResetExternalAI` continuam chamando exatamente as mesmas APIs/métodos de antes — só a ORDEM/TIMING muda (fila), não o que é chamado. §1, §5. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `teleportQueue` é variável local da coroutine, recriada a cada iteração do `while(true)` — não sobrevive entre raids nem entre ciclos. Cache de reflection é intencionalmente cross-raid (§7), sem necessidade de limpeza. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Sem Harmony patch, sem re-invocação. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | N/A | Sem cache de operação/arma/tela. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | N/A | Nenhuma referência nova ao Assembly do EFT — métodos/propriedades usados já são os mesmos que o código atual busca via reflection, sem mudança de nome/assinatura. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Sem `INetSerializable`; host-only, sem rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-21 | PA-01-01 (review 01) resolvido: terceiro stub reescrito em 3 edições pontuais (não substitui o `try`/`catch` original de `DespawnLoop`, que fica intocado) — ver [019-...-03-spec-tech-review-01.md](019-otimizacao-teleporte-bot-despawn-03-spec-tech-review-01.md) |
