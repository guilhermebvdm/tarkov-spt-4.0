# 022 — pausar-ondas-durante-join-peer · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [022-pausar-ondas-durante-join-peer-01-spec.md](022-pausar-ondas-durante-join-peer-01-spec.md)
**Criado:** 2026-10-23

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Para FIKA, a fonte é o fork efetivamente usado em produção (`mods/FIKA/modded-V4/`), não `references/fika-plugin/` (snapshot upstream, pode divergir em número de linha).

## 1. Estratégia

**Início da pausa — patch em `FikaServer.OnPeerConnected`.** Confirmei o método em `Fika.Core.Networking.FikaServer` ([`FikaServer.cs:908`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L908) no fork de produção `modded-V4`; `:760` no original) — assinatura `public void OnPeerConnected(NetPeer peer)`, única (sem overload), e é o próprio método que dispara `FikaEventDispatcher.DispatchEvent(new PeerConnectedEvent(...))`. Patchear o método diretamente (em vez de assinar o barramento de eventos do FIKA) evita precisar referenciar `Fika.Core.Modding.Events.PeerConnectedEvent` ou `LiteNetLib.NetPeer` em tempo de compilação — nenhum dos dois está nas referências atuais do mod (`TRL-DynamicSpawn-Client.csproj` só referencia `Spt.Common`/`Spt.Reflection`/`Spt.Custom`, nunca `Fika.Core.dll` nem LiteNetLib). Resolvido por nome via `AccessTools.TypeByName`/`AccessTools.Method(type, "OnPeerConnected")` (sem especificar tipos de parâmetro — só funciona porque o método não é sobrecarregado, confirmado pelo grep único no arquivo-fonte).

**Fim da pausa — sem patch novo no FIKA.** Em vez de tentar capturar "registro completo" do lado do FIKA (que exigiria depender de `CoopHandler.IsPlayerFullyRegistered`, confirmado existir **só** no fork de teste `modded-V4-teste-sync`, ausente em `original`/`modded`/`modded-V2`/`modded-V3`/`modded-V4` — violaria a restrição de não depender de API instável), a pausa termina por **polling do próprio `GameWorld.RegisteredPlayers`**, que o mod já teria disponível (`_gameWorld` já é um campo de `DynamicSpawnManager`, e `GetAliveHumanCount()` já existe e é usado em [`DynamicSpawnManager.cs:528`](../../modded/Client/Components/DynamicSpawnManager.cs#L528)/`:575`): quando a contagem de humanos vivos sobe, um dos joins pendentes é considerado concluído. É uma correlação por contagem, não por identidade exata de peer — ver §7 sobre essa simplificação deliberada.

**Suspensão do disparo de ondas — guarda inserida no próprio loop existente**, não um patch novo: `SpawnHordeLoop()` ([`DynamicSpawnManager.cs:463`](../../modded/Client/Components/DynamicSpawnManager.cs#L463)) já dispara cada onda nova num ponto único e já citado no diagnóstico original — o log `"Triggering {warmupInterval}s Warmup Wave (Attempt {warmupAttempt})..."` em [`:560`](../../modded/Client/Components/DynamicSpawnManager.cs#L560), seguido do `StartCoroutine(ProcessWave(isFirstWave))` em `:564`. Uma checagem de pausa inserida **antes** dessas duas linhas, dentro do `while(true)` interno que já tickeia a cada 1s (`:521-603`), satisfaz o critério "o retrigger para de tentar, não só é bloqueado no fim" sem alterar a cadência nem a numeração de tentativas do mecanismo existente.

**Fim de pausa por desconexão — patch em `FikaServer.OnPeerDisconnected`**, mesmo padrão do início (`FikaServer.cs:1011` em `modded-V4`).

Nenhum dos dois patches novos toca `mods/FIKA/` — ambos vivem só em `mods/TRL-DynamicSpawn/modded/`, patcheando o assembly `Fika.Core.dll` já carregado em runtime, exatamente como `CoopGameStopPatch` já faz hoje com `Fika.Core.Main.GameMode.CoopGame` ([`RaidLifecyclePatches.cs:80-93`](../../modded/Client/Patches/RaidLifecyclePatches.cs#L80) — mesmo padrão de soft-dependency: `AccessTools.TypeByName`, guard de `TargetType != null` antes de `.Enable()` em `Plugin.cs:43-46`).

## 2. Pontos de patch

| Alvo (Assembly/Mod) | Tipo | Motivo |
|---|---|---|
| `Fika.Core.Networking.FikaServer.OnPeerConnected(NetPeer)` ([`FikaServer.cs:908`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L908)) | Postfix, soft-dependency por nome | Início da pausa — peer conectou |
| `Fika.Core.Networking.FikaServer.OnPeerDisconnected(NetPeer, DisconnectInfo)` ([`FikaServer.cs:1011`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L1011)) | Postfix, soft-dependency por nome | Fim antecipado da pausa — peer desconectou antes de terminar o join |
| [`DynamicSpawnManager.cs:558-560`](../../modded/Client/Components/DynamicSpawnManager.cs#L558) (dentro de `SpawnHordeLoop`) | Edição direta (não-patch, código do mod) | Guarda de pausa antes do trigger de onda — ponto único já usado pelo mecanismo de warmup existente |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. O teto de segurança (90s) e o comportamento geral não são expostos como `ConfigEntry` — é um detalhe de robustez interna, não uma preferência de gameplay (mesma régua aplicada a outros tetos internos do mod, ex. `AliveCheckTimeoutSeconds` do lado do FIKA não é exposto a usuário nenhum).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Patches/PeerJoinPausePatches.cs` | CRIAR | `PeerConnectedPausePatch` + `PeerDisconnectedPausePatch` — soft-dependency sobre `FikaServer`, chamam `DynamicSpawnManager.OnPeerJoinStarted()`/`OnPeerJoinEnded()` |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Estado de pausa (`_pendingPeerJoins`, teto de segurança, contador de ondas adiadas), watcher coroutine, guarda no `SpawnHordeLoop`, limpeza nos hooks de fim de raid |
| `modded/Client/Plugin.cs` | MODIFICAR | Registro dos 2 patches novos, com o mesmo guard de soft-dependency (`TargetType != null`) já usado pra `CoopGameStopPatch` (`:43-46`) |

## 5. Stubs de código

```csharp
// modded/Client/Patches/PeerJoinPausePatches.cs
using System;
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    /// <summary>
    /// ref: 022 — mesmo padrão de soft-dependency por nome de CoopGameStopPatch (RaidLifecyclePatches.cs:82):
    /// resolvido por AccessTools.TypeByName pra não exigir referência de compilação a Fika.Core.dll nem a
    /// LiteNetLib (NetPeer/DisconnectInfo não estão nas referências do mod). Alvo:
    /// Fika.Core.Networking.FikaServer.OnPeerConnected(NetPeer) — FikaServer.cs:908 (modded-V4) / :760 (original),
    /// assinatura única (sem overload), é o próprio método que despacha PeerConnectedEvent.
    /// </summary>
    public class PeerConnectedPausePatch : ModulePatch
    {
        public static readonly Type TargetType = AccessTools.TypeByName("Fika.Core.Networking.FikaServer");

        protected override MethodBase GetTargetMethod()
            => AccessTools.Method(TargetType, "OnPeerConnected");

        [PatchPostfix]
        private static void Postfix()
        {
            try
            {
                if (!FikaHelper.IsHostOrSolo()) return; // defensivo — FikaServer só deveria existir no host
                DynamicSpawnManager.OnPeerJoinStarted();
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] PeerConnectedPausePatch: {ex}");
            }
        }
    }

    /// <summary>
    /// ref: 022 — FikaServer.cs:1011 (modded-V4). Mesmo padrão do patch de conexão.
    /// </summary>
    public class PeerDisconnectedPausePatch : ModulePatch
    {
        public static readonly Type TargetType = AccessTools.TypeByName("Fika.Core.Networking.FikaServer");

        protected override MethodBase GetTargetMethod()
            => AccessTools.Method(TargetType, "OnPeerDisconnected");

        [PatchPostfix]
        private static void Postfix()
        {
            try
            {
                if (!FikaHelper.IsHostOrSolo()) return;
                DynamicSpawnManager.OnPeerJoinEnded("peer-disconnected");
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-DynamicSpawn] PeerDisconnectedPausePatch: {ex}");
            }
        }
    }
}
```

```csharp
// modded/Client/Plugin.cs — registro dos 2 patches novos (perto de CoopGameStopPatch, Plugin.cs:43-46)
if (TRLDynamicSpawn.Patches.PeerConnectedPausePatch.TargetType != null)
{
    new TRLDynamicSpawn.Patches.PeerConnectedPausePatch().Enable();
    new TRLDynamicSpawn.Patches.PeerDisconnectedPausePatch().Enable();
}
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs — novo estado, perto de IsWarmupActive (linha 23)
// ref: 022 — pausa o disparo de ondas novas enquanto >=1 peer está entrando na raid (host/solo only).
public static bool IsJoinPauseActive => _pendingPeerJoins > 0;

private static int _pendingPeerJoins = 0;
private static float _joinPauseDeadline = 0f;
private static int _deferredWaveCount = 0;
private static bool _joinPauseWatcherRunning = false;

// FIKA desiste de esperar peer carregar um bot em 120s (HostGameController.cs:83 do fork modded-V4).
// 90s é o teto acordado pra este mecanismo — menor que o do FIKA de propósito: nunca trava o host
// por mais tempo do que o próprio FIKA já travaria sozinho.
private const float JoinPauseSafetyTimeoutSeconds = 90f;

public static void OnPeerJoinStarted()
{
    _pendingPeerJoins++;
    _joinPauseDeadline = Time.time + JoinPauseSafetyTimeoutSeconds; // cada novo peer estende o teto
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Peer conectando — pausa de ondas ativa (pendentes: {_pendingPeerJoins}).");

    TryStartJoinPauseWatcherIfNeeded();
}

// ref: PA-01-01 (review 01) — chamado tanto daqui quanto do fim de Init(). Sem isso, um peer que
// conecta ANTES do componente terminar de se injetar (janela de até 30s, DynamicSpawnManagerPatch.cs:69)
// incrementa _pendingPeerJoins com Instance == null, o watcher nunca inicia, e nada mais no sistema
// decrementa esse contador — IsJoinPauseActive fica true pro resto da raid e nenhuma onda nova nasce.
private static void TryStartJoinPauseWatcherIfNeeded()
{
    if (_pendingPeerJoins > 0 && !_joinPauseWatcherRunning && Instance != null)
    {
        _joinPauseWatcherRunning = true;
        Instance.StartCoroutine(Instance.JoinPauseWatcherCoroutine());
    }
}

// ref: PA-01-01 (review 01) — chamado no fim de Init(), depois de Instance = this. Pega o caso em
// que OnPeerJoinStarted() já rodou com Instance == null (peer conectou antes da injeção terminar).
// modded/Client/Components/DynamicSpawnManager.cs:47-61 (Init existente) — adicionar como última
// linha do método:
//
//     public void Init(GameWorld gameWorld, IBotCreator botCreator, BotsController botsController)
//     {
//         Instance = this;
//         _gameWorld = gameWorld;
//         _botCreator = botCreator;
//         _botsController = botsController;
//
//         ZoneCache.Initialize();
//         if (_botsController?.BotSpawner != null)
//         {
//             _botsController.BotSpawner.OnBotCreated += OnBotCreatedSafetySnap;
//         }
//         StartCoroutine(FetchServerConfigAndStart());
//         _cultistDawnCoroutine = StartCoroutine(CultistDawnEvacuationWatcher());
//
//         TryStartJoinPauseWatcherIfNeeded(); // <- linha nova
//     }

public static void OnPeerJoinEnded(string reason)
{
    if (_pendingPeerJoins <= 0) return;
    _pendingPeerJoins--;
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Peer join concluído ({reason}) — pendentes: {_pendingPeerJoins}.");
}

// Chamado em RaidLifecycle.OnRaidEnd/OnWorldDestroyed — estado é static, sobrevive à destruição do
// GameObject (csharp-mod-best-practices §1: coleção/estado static raid-scoped precisa de ponto de limpeza).
public static void ResetJoinPauseState()
{
    _pendingPeerJoins = 0;
    _deferredWaveCount = 0;
    _joinPauseWatcherRunning = false; // a coroutine em si já morre com o GameObject destruído pela Unity
}

private IEnumerator JoinPauseWatcherCoroutine()
{
    int lastAliveHumans = GetAliveHumanCount();
    while (_pendingPeerJoins > 0)
    {
        yield return new WaitForSeconds(1f);

        int aliveHumans = GetAliveHumanCount();
        if (aliveHumans > lastAliveHumans)
        {
            int newlyJoined = aliveHumans - lastAliveHumans;
            for (int i = 0; i < newlyJoined && _pendingPeerJoins > 0; i++)
            {
                OnPeerJoinEnded("player-alive-in-gameworld");
            }
        }
        lastAliveHumans = aliveHumans;

        if (_pendingPeerJoins > 0 && Time.time >= _joinPauseDeadline)
        {
            Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Pausa de join excedeu {JoinPauseSafetyTimeoutSeconds}s — retomando ondas por segurança (pendentes descartados: {_pendingPeerJoins}).");
            _pendingPeerJoins = 0;
        }
    }

    if (_deferredWaveCount > 0 && Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Pausa de join encerrada — {_deferredWaveCount} onda(s) adiada(s) durante a pausa.");

    _deferredWaveCount = 0;
    _joinPauseWatcherRunning = false;
}
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs:558-560 — guarda inserida no loop existente
// (SpawnHordeLoop, dentro do while(true) interno que já roda a cada 1s)
if (aliveRealBots >= dynamicCap)
{
    Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Map is 100% full of REAL alive bots ({aliveRealBots}/{dynamicCap} | playerCap={playerCap}). Stopping {warmupInterval}s Warmup loop.");
    break;
}

// ref: 022 — suspende o disparo de onda nova (inclusive o próprio retrigger) enquanto um peer está
// entrando. Ondas já em StartCoroutine(ProcessWave(...)) anteriores continuam normalmente — esta
// checagem só impede que UMA NOVA comece.
if (IsJoinPauseActive)
{
    _deferredWaveCount++;
    if (Settings.enableDebugLogs.Value)
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Warmup Wave suspenso — jogador entrando na partida ({_pendingPeerJoins} pendente(s), {_deferredWaveCount} onda(s) adiada(s) até agora).");
    yield return new WaitForSeconds(1f);
    continue;
}

Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Map needs bots (REAL Alive: {aliveRealBots}/{dynamicCap} | playerCap={playerCap}). Triggering {warmupInterval}s Warmup Wave (Attempt {warmupAttempt})...");
// ... resto inalterado (StartCoroutine(ProcessWave(isFirstWave)), etc.)
```

## 6. Fluxo de dados

```
[A] Peer conecta no host → FikaServer.OnPeerConnected(peer) (FikaServer.cs:908)
  → [B] PeerConnectedPausePatch.Postfix → DynamicSpawnManager.OnPeerJoinStarted()
    → [C] _pendingPeerJoins++, teto de 90s armado, JoinPauseWatcherCoroutine inicia (se não rodando)
      → [D] SpawnHordeLoop (:463) tickeia a cada 1s; ao chegar no ponto de trigger (:558-560),
            IsJoinPauseActive == true → incrementa _deferredWaveCount, NÃO dispara ProcessWave, continue
      → [E] JoinPauseWatcherCoroutine tickeia a cada 1s; compara GetAliveHumanCount() com o valor anterior
        → [F] jogador aparece vivo em GameWorld.RegisteredPlayers → contagem sobe → OnPeerJoinEnded("player-alive-in-gameworld")
          → [G] _pendingPeerJoins chega a 0 → IsJoinPauseActive volta a false
            → [H] próximo tick do SpawnHordeLoop em [D] já segue o fluxo normal (loga + StartCoroutine(ProcessWave))
```

Caminho alternativo em [E]: se o peer desconectar antes de [F], `FikaServer.OnPeerDisconnected` (`:1011`) → `PeerDisconnectedPausePatch.Postfix` → `OnPeerJoinEnded("peer-disconnected")`, pulando direto pra [G]. Caminho de segurança: se nem [F] nem a desconexão acontecerem em 90s, o próprio `JoinPauseWatcherCoroutine` zera `_pendingPeerJoins` em `:`"excedeu {JoinPauseSafetyTimeoutSeconds}s"`` e cai em [G] mesmo assim.

## 7. Riscos e dependências

- **Correlação por contagem, não por identidade de peer:** `JoinPauseWatcherCoroutine` decrementa `_pendingPeerJoins` quando a contagem de humanos vivos sobe, sem checar QUAL peer virou QUAL jogador. Simplificação deliberada — correlacionar `NetPeer.Id` ↔ `Profile`/`LocalPlayer` exigiria reflection mais profunda em `CoopHandler` (que já mostrou ter campos/métodos divergentes entre forks — ver achado sobre `IsPlayerFullyRegistered`). Pior caso da simplificação: a pausa libera uma "vaga" quando qualquer humano novo aparece vivo, não necessariamente o peer mais recente — inofensivo, porque o teto de 90s e a contagem (não um UUID específico) já garantem que a pausa nunca fica presa indefinidamente nem libera cedo demais no caso comum (um peer por vez, que é o cenário do diagnóstico original).
- **`FikaServer` ausente (SPT solo sem FIKA instalado):** `AccessTools.TypeByName` retorna `null`, `TargetType != null` falha, os dois patches nunca são habilitados (mesmo padrão de `CoopGameStopPatch`, `Plugin.cs:43-46`) — degrada graciosamente, sem erro, sem pausa (consistente com a spec funcional: comportamento normal preservado).
- **Assinatura de `OnPeerConnected`/`OnPeerDisconnected` muda entre forks/versões do FIKA:** `AccessTools.Method(type, "NomeDoMetodo")` (sem tipos de parâmetro) falha silenciosamente se o nome mudar ou virar overload — `GetTargetMethod()` retorna `null`, e `SPT.Reflection.Patching` trata isso sem derrubar o mod (mesma degradação graciosa documentada em `ActivateBotsWithoutWavePatch`, `SpawnGatePatches.cs:36-37`). Validar manualmente contra o fork em uso a cada atualização do FIKA.
- **`JoinPauseWatcherCoroutine` rodando em paralelo com `SpawnHordeLoop`:** são duas coroutines independentes na mesma instância de `DynamicSpawnManager` — não há seção crítica nem race real porque ambas só tocam campos `static int`/`static bool` simples, e Unity executa coroutines de forma cooperativa (nunca duas ao mesmo tempo na mesma thread) — sem necessidade de lock.
- **Teto de 90s vs. teto de 120s do FIKA:** deliberadamente menor — ver comentário no stub (`JoinPauseSafetyTimeoutSeconds`). Se o teto do FIKA mudar numa atualização futura do fork, revisar esta constante junto.
- **Interação com Estágio B (cooldown longo) do `SpawnHordeLoop`:** a guarda só existe no trecho de Estágio A (`:558-560`, dentro do loop de 1s). Se um peer conectar durante o cooldown longo (mapa já cheio, sem onda planejada mesmo sem pausa), a pausa fica "pendurada" tecnicamente ativa até o loop voltar pro Estágio A — sem efeito comportamental (nenhuma onda seria disparada de qualquer forma nesse estado), e o teto de 90s ainda zera o estado por segurança caso o cooldown seja mais longo que isso.

## 8. Checklist de implementação

- [x] Criar `modded/Client/Patches/PeerJoinPausePatches.cs` com `PeerConnectedPausePatch` e `PeerDisconnectedPausePatch`.
- [x] Registrar os 2 patches em `Plugin.cs` com guard `TargetType != null`.
- [x] Adicionar estado (`_pendingPeerJoins`, `_joinPauseDeadline`, `_deferredWaveCount`, `_joinPauseWatcherRunning`, `IsJoinPauseActive`), `OnPeerJoinStarted`, `OnPeerJoinEnded`, `TryStartJoinPauseWatcherIfNeeded`, `JoinPauseWatcherCoroutine` em `DynamicSpawnManager.cs` (o `ResetJoinPauseState` separado do stub virou linhas dentro do `ClearStaticState()` já existente — ver asbuild).
- [x] Chamar `TryStartJoinPauseWatcherIfNeeded()` ao fim de `Init()` (ref: PA-01-01) — sem isso, um peer que conecta antes da injeção do componente terminar trava a pausa pra sempre.
- [x] Inserir a guarda de pausa em `SpawnHordeLoop`, antes do log/trigger de onda.
- [x] Resetar `_pendingPeerJoins`/`_deferredWaveCount`/`_joinPauseWatcherRunning` em `DynamicSpawnManager.ClearStaticState()` (já chamado por `RaidLifecycle.OnRaidEnd`, cobre `OnWorldDestroyed` via `OnRaidEnd`).
- [ ] Testar: raid solo — nenhuma mudança de comportamento (patches nunca habilitam, `FikaServer` nem existe).
- [ ] Testar: host FIKA com 1 peer entrando em raid já em andamento, host sob déficit de bots — confirmar nenhum `"Triggering ... Warmup Wave"` novo entre conectar e aparecer vivo, e a linha de resumo (`N onda(s) adiada(s)`) no log ao final da pausa.
- [ ] Testar: peer desconecta no meio do carregamento — pausa encerra imediatamente, sem esperar os 90s.
- [ ] Testar: 2 peers entrando quase ao mesmo tempo — pausa só libera depois dos dois aparecerem vivos (ou do teto).
- [ ] Testar: raid1 → sair → raid2 com join de peer em ambas — sem estado preso entre raids.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | `ResetJoinPauseState()` chamado em `RaidLifecycle.OnRaidEnd` (`:42`, cobre `LocalGame.Stop`/`CoopGame.Stop`) e `OnWorldDestroyed` (`:59`, cobre `GameWorld.OnDestroy`) — hooks já existentes e idempotentes, este item só soma uma chamada |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Os 2 patches novos reagem a evento de **rede** (peer conectar/desconectar), não a ação do `MainPlayer`; guard `FikaHelper.IsHostOrSolo()` garante que só roda no host/solo, nunca num cliente convidado (que nem instancia `FikaServer`) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | N/A | `OnPeerConnected`/`OnPeerDisconnected` não são ofuscados nem virtuais/overridable — métodos públicos concretos de `FikaServer` (`sealed partial class`) |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Não muta estado de jogo — só lê `GameWorld.RegisteredPlayers`/`GetAliveHumanCount()` (já existente) e suspende o PRÓPRIO loop do mod, nunca escreve em estado do EFT |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `_pendingPeerJoins`/`_deferredWaveCount`/`_joinPauseWatcherRunning` são `static`; `ResetJoinPauseState()` nos 2 hooks de fim de raid (§8) cobre extração/morte/MIA e alt-F4/fim abrupto |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3) |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | N/A | Nenhum patch chama de volta o método que ele mesmo patcheia; `OnPeerJoinStarted`/`OnPeerJoinEnded` não re-invocam `OnPeerConnected`/`OnPeerDisconnected` |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | N/A | Não há cache de contexto de arma/operação/tela envolvido |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | `OnPeerConnected` confirmado em `FikaServer.cs:908` (modded-V4), `:766` (modded prod), `:760` (original) via leitura direta do arquivo-fonte (não é tipo ofuscado — FIKA não usa `GClassNNNN`, é código fonte legível do próprio FIKA) |
| 10 | Skill EFT usada como lever confirmada não-inerte (`SkillsSettings` ≠ `[]` no `globals.json`); se inerte, efeito entregue por patch direto — AP-10 | N/A | Não usa skill do EFT como alavanca |
| 11 | Pacote FIKA próprio: envelope de comprimento + só `TryGet*` + flag `Valid`, campos resetados no `Deserialize`, envio só na main thread, registro por instância/evento (nunca `bool`), zero `UnregisterPacket`, airbag com throttle em todo callback — AP-11 | N/A | Não declara pacote `INetSerializable` próprio — só reage a eventos de conexão já existentes do FIKA, não envia nada pela rede |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-23 | Review técnica 01 — PA-01-01 (🔴) resolvido: `TryStartJoinPauseWatcherIfNeeded()` extraído e chamado também no fim de `Init()`, evitando que um peer conectando antes da injeção do componente trave a pausa pra sempre |
