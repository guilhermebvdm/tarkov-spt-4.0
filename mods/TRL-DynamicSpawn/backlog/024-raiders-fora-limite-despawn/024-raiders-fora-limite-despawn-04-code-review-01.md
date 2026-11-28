# 024 — Raiders fora do limite e do despawn · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [024-raiders-fora-limite-despawn-01-spec.md](024-raiders-fora-limite-despawn-01-spec.md)
**Spec técnica:** [024-raiders-fora-limite-despawn-02-spec-tech.md](024-raiders-fora-limite-despawn-02-spec-tech.md)
**Asbuild:** [024-raiders-fora-limite-despawn-05-asbuild.md](024-raiders-fora-limite-despawn-05-asbuild.md)
**Data:** 2026-11-09

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

Contexto consultado: memória do mod sem snapshot recente (última entrada 2026-09-04), nenhuma pendência 🔴 aplicável. Docs técnicos: `spt-antipatterns.md` (AP-01, AP-02, AP-03, AP-09) e a skill de memory-leak. Build analisado: 3.7.32 compilada localmente (client 245248 bytes, 0 erros e 0 avisos).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | D — Estado entre raids | 🟠 Forte | `_humansBuffer` prende referências de `Player` num componente que vive o processo inteiro | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟢 Menor | Bloco novo de `OnBotCreatedSafetySnap` fica fora do `try` e marca o flag antes de iniciar a corrotina | ✅ Aplicado |
| CR-01-03 | F — Melhoria opcional | 🟢 Menor | `IsGroupEligibleForTeleport` faz linecast de um membro antes de checar se outro é especial | ✅ Aplicado |
| CR-01-04 | E — Legibilidade | 🟢 Menor | A lista de "papéis comuns" continua duplicada em `DisableVanillaWavesPatch` | ✅ Aplicado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · D — Estado entre raids · 🟠 Forte · ✅ Aplicado em 2026-11-09

**`_humansBuffer` prende referências de `Player` num componente que vive o processo inteiro**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs:319`](../../modded/Client/Components/BotDespawnManager.cs#L319) (campo), [`:163`](../../modded/Client/Components/BotDespawnManager.cs#L163) e [`:807`](../../modded/Client/Components/BotDespawnManager.cs#L807) (preenchimento), [`:62-75`](../../modded/Client/Components/BotDespawnManager.cs#L62-L75) (`ClearStaticState` / `StopLoop`)

**Problema:** o `BotDespawnManager` é criado uma vez por processo (`Enable()` faz `DontDestroyOnLoad`, linhas 36-42). O campo novo `_humansBuffer` é preenchido com os `Player` vivos a cada varredura e só é esvaziado na varredura seguinte (`CollectAliveHumans` começa com `into.Clear()`). Nem `StopLoop()` nem `ClearStaticState()` o tocam:

```csharp
private readonly List<Player> _humansBuffer = new List<Player>(8);   // :319
...
public static void ClearStaticState() { _teleportCooldowns.Clear(); _lastTeleportPositions.Clear(); _lastTeleportZone = null; }
```

Quando a raid acaba, a lista continua apontando para o `Player` do jogador local, dos convidados FIKA e dos bots humanos, e por eles para `Profile`, inventário e a árvore de itens daquela raid. Essa retenção dura até a primeira varredura da raid seguinte, que acontece só depois de o loop reiniciar e esperar o `DespawnInterval` (30 s por padrão).

**Por que importa:** a spec 01 pede "nada persiste de uma raid para a outra" e "nenhum estado novo em memória estática". O estado novo está num objeto de vida longa e carrega referências de raid. O vazamento é limitado (uma raid, até 8 jogadores), mas o grafo retido é grande e se repete em cada raid. É o cenário da headless FIKA que roda raids em sequência. O custo do conserto é de duas linhas.

**Sugestão:**
1. Em `StopLoop()` (linha 70), limpar a lista **antes** da guarda que sai cedo quando não há rotina, para que a limpeza rode mesmo sem loop ativo:
   ```csharp
   public static void StopLoop()
   {
       if (_instance == null) return;
       _instance._humansBuffer.Clear();   // ref: CR-01-01
       if (_instance._despawnRoutine == null) return;
       ...
   }
   ```
2. Em `ClearStaticState()` (linha 62), acrescentar `_instance?._humansBuffer.Clear();` e zerar `_instance._lastBubbleDist = 300f;`.
3. Opcional, para reduzir a janela durante a raid: no fim de `AttemptToTeleportGroup` (bloco `finally` novo) chamar `_humansBuffer.Clear();`. Isso é seguro porque a varredura já terminou quando a fila é drenada e cada chamada repreenche a lista no começo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto (itens 1, 2 e 3).
**Aplicação:** `BotDespawnManager.cs`: `StopLoop()` limpa `_humansBuffer` antes da guarda de saída; `ClearStaticState()` limpa a lista e zera `_lastBubbleDist` (via `_instance`); `AttemptToTeleportGroup` ganhou `finally { _humansBuffer.Clear(); }`.

---

### CR-01-02 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-11-09

**Bloco novo de `OnBotCreatedSafetySnap` fica fora do `try` e marca o flag antes de iniciar a corrotina**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:2169-2178`](../../modded/Client/Components/DynamicSpawnManager.cs#L2169-L2178)

**Problema:** o bloco de log e refresh do teto vem antes do `try` que cobre o resto do método:

```csharp
if (bot.Profile?.Info?.Settings != null && SpawnPointHelper.IsSpecialRole(...))
{
    ...Plugin.LogSource.LogInfo(... bot.Transform.position ...);
    if (!_capRefreshPending)
    {
        _capRefreshPending = true;
        StartCoroutine(RefreshDynamicCapNextFrame());
    }
}
try { ... snap ... }
```

Uma exceção ali (ou um `StartCoroutine` que falhe sem iniciar a corrotina) sobe para o evento `OnBotCreated`, o que interrompe os handlers seguintes na mesma invocação, inclusive o snap logo abaixo e os de outros mods. Se a corrotina não iniciar, `_capRefreshPending` fica `true` e nenhum refresh de teto acontece de novo naquela raid. O componente é recriado a cada raid (`DynamicSpawnManagerPatch.cs:60` o adiciona ao `gameObject` do `GameWorld`), então o flag preso morre com a raid.

**Por que importa:** a probabilidade é baixa, porque o manager está ativo durante a raid e o handler é cancelado em `StopSpawnLoops`. Mas o caminho novo é o único do método sem proteção, e a falha seria silenciosa (teto sem refresh, sem log de erro).

**Sugestão:** mover o bloco para dentro do `try` existente (no topo dele) e ligar o flag só depois de a corrotina ter sido criada:

```csharp
var routine = StartCoroutine(RefreshDynamicCapNextFrame());
_capRefreshPending = routine != null;
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs` (`OnBotCreatedSafetySnap`): bloco de log e refresh do teto movido para o topo do `try`; `_capRefreshPending = routine != null` depois de `StartCoroutine`.

---

### CR-01-03 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-11-09

**`IsGroupEligibleForTeleport` faz linecast de um membro antes de checar se outro é especial**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/BotDespawnManager.cs:341-358`](../../modded/Client/Components/BotDespawnManager.cs#L341-L358)

**Problema:** o laço único confere, para cada membro, "é especial?", depois bolha e visão. Num grupo misto em que o especial é o último da lista, os membros anteriores já gastaram `Physics.Linecast` por humano (`IsBotVisibleToPlayer`, linha 276) antes de o grupo ser descartado. A spec técnica (comentário da própria função, linha 339) pedia "mais barata primeiro: especial → ... → bolha → visão", e a ordem vale entre membros também.

**Por que importa:** o custo é pequeno (varredura a cada 30 s, grupos de até uns 6 bots), mas a ordem pedida na spec não é cumprida entre membros e o desperdício cresce com o número de jogadores no FIKA.

**Sugestão:** fazer duas passadas em `IsGroupEligibleForTeleport`: a primeira só com `IsSpecialBot(m)` sobre os membros vivos (retorna `false` no primeiro especial), a segunda com bolha e visão. A semântica de retorno não muda.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BotDespawnManager.cs` (`IsGroupEligibleForTeleport`): passada 1 só com `IsSpecialBot` sobre os membros vivos; passada 2 com bolha e visão. Semântica de retorno inalterada.

---

### CR-01-04 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-09

**A lista de "papéis comuns" continua duplicada em `DisableVanillaWavesPatch`**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Patches/Patches.cs:365-368`](../../modded/Client/Patches/Patches.cs#L365-L368)

**Problema:** o asbuild e o comentário do helper dizem que `SpawnPointHelper.IsNormalBotRole` é a "fonte única" da classificação. Mas o bloqueio de ondas vanilla ainda escreve à mão o mesmo conjunto:

```csharp
wave.WildSpawnType == WildSpawnType.assault ||
wave.WildSpawnType == WildSpawnType.cursedAssault ||
wave.WildSpawnType == WildSpawnType.pmcUSEC ||
wave.WildSpawnType == WildSpawnType.pmcBEAR
```

**Por que importa:** se um papel novo entrar em `IsNormalBotRole` (por exemplo, um Scav de evento), o bloqueio de ondas vanilla ficaria de fora e o mod passaria a disputar vagas com a onda do jogo.

**Sugestão:** trocar a condição por `SpawnPointHelper.IsNormalBotRole(wave.WildSpawnType)` e ajustar o comentário do helper para citar `Patches.cs` como consumidor. Os usos em `SpawnGatePatches.cs:47` e `DynamicSpawnManager.cs:1007` contam só Scavs e têm semântica diferente; não mexer.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Patches.cs` (`DisableVanillaWavesPatch`): condição trocada por `SpawnPointHelper.IsNormalBotRole(wave.WildSpawnType)`; comentário do helper em `SpawnPointHelper.cs` passou a citar o consumidor.

---

## Verificado sem achado

- **Cadeia da isenção:** `BotSpawner.ActivateBotsByWave(BossLocationSpawn)` (BotSpawner.cs:367-373) chama `BossSpawner.Spawn(wave, params)` com `data` nulo; o Prefix lê `IgnoreMaxBots` antes de `BossSpawnerClass.cs:260`. A reentrada pela fila de atraso (`method_1`, :301) passa pelo mesmo Prefix.
- **Escoltas:** `method_5` usa `withCheckMinMax: false` (BossSpawnerClass.cs:520), então boss e guardas nascem juntos sem checar o teto. `CanSpawnRole` (BotSpawner.cs:237) só trata papéis bloqueados, não o teto.
- **Nomes de parâmetro:** `wave` em `Spawn` e `botZone`, `data`, `withCheckMinMax` em `TryToSpawnInZoneInner` batem com o assembly (BossSpawnerClass.cs:251, BotSpawner.cs:467); o Harmony liga por nome, e um erro de nome só apareceria em runtime.
- **Bloqueios do mod preservados:** `DisableVanillaBossWavesPatch` (Patches.cs:435-) retorna `false` antes de a onda chegar a `Spawn`, então a opção de desligar Raiders, Rogues e cultista diurno continua valendo.
- **Spawns do próprio mod:** nenhum caminho do mod cria `BossLocationSpawn` nem chama `ActivateBotsByWave`; os Raiders do painel não passam pelo patch. Os spawns do mod entram em `TryToSpawnInZoneInner` com `withCheckMinMax: false`, e o Prefix do sniper sai na primeira linha.
- **Ciclo de vida do `DynamicSpawnManager`:** é adicionado ao `gameObject` do `GameWorld` (DynamicSpawnManagerPatch.cs:60) e `StopSpawnLoops` cancela o handler e as corrotinas; `_capRefreshPending` não vaza entre raids.
- **Fika:** os dois Prefixes saem em `FikaHelper.IsClient()`; `CollectAliveHumans` mantém o filtro de headless.
- **Hot path:** nenhum LINQ nem alocação nova por quadro; os logs novos estão atrás de `enableDebugLogs`.
- **Limite de 2,5 m do grupo:** disco de 1,5 m mais ajuste de NavMesh de 1 m dá 2,5 m ao ponto do jogo; o membro 0 também pode se mover até 1 m por causa do NavMesh, então a distância entre dois membros pode chegar a 3,5 m. A spec mede a distância ao ponto do grupo, então fica dentro.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-09 | Code review 01 criada via `/code-review` |
| 2026-11-09 | Aplicação automática de 4 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03, CR-01-04; rejeitados: nenhum |
