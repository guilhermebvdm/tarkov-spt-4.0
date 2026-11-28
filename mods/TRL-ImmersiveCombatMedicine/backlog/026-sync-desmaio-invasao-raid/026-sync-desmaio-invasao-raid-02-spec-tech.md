# 026 — Estado de desmaio/aggro de jogador remoto não sincroniza pra quem invade a raid em andamento · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Fork / Target:** `modded-V4`
**Spec funcional:** [026-sync-desmaio-invasao-raid-01-spec.md](026-sync-desmaio-invasao-raid-01-spec.md)
**Criado:** 2026-09-24

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Padrão de rede FIKA conforme [docs/technical/fika-packet-desync-prevention-plan.md](../../../../docs/technical/fika-packet-desync-prevention-plan.md).

---

## 1. Estratégia

O problema decorre do mecanismo legado de desmaio/aggro (`FikaBridge.cs`, `BandAidNetworkHandler.cs`) emitir a notificação de transição de estado (`TraumaFaintPacketV2`) apenas no momento exato em que o desmaio ocorre (`HealthPatches.cs:140`) ou quando o jogador acorda (`MovementPatches.cs:71`). Como a rede FIKA (baseada em LiteNetLib) não retém buffers históricos de pacotes de mods para entregar a clientes que se conectam tardiamente (Join-In-Progress / Invasão), quem entra na raid após a transição nunca recebe o pacote e fica com `TraumaState.BlackoutTimers` e `TraumaState.FaintedPlayerIds` vazios para aquele jogador.

A solução adota o mesmo padrão arquitetural já estabelecido pelo **Trauma 2.0** (`TraumaEngine.cs:280,338-344`), utilizando a subscrição ao evento nativo do EFT `GameWorld.OnPersonAdd` ([GameWorld.cs:991,2305](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L991)):
1. **Detecção reativa de invasão/entrada (`OnPersonAdd`):** Quando um novo jogador humano remoto é registrado na raid (`!player.IsAI && !player.IsYourPlayer`), qualquer peer já presente detecta o recém-chegado.
2. **Re-anúncio com autoridade e duração remanescente:**
   - Se o jogador local deste peer estiver desmaiado e vivo (`TraumaState.IsFainted && deadline > Time.time`), o peer retransmite seu próprio desmaio via `FikaBridge.SyncFaintStatus` usando o tempo remanescente (`deadline - Time.time`).
   - Se este processo for o Host da partida (`Singleton<FikaServer>.Instantiated`), ele re-anuncia o estado de quaisquer bots desmaiados sob seu controle (`victim.IsAI`) e de jogadores remotos ativos com timer positivo em `TraumaState.BlackoutTimers`, garantindo que o novo peer receba a lista completa mesmo sob latência transitória do cliente remoto.
3. **Tratamento defensivo na recepção (`OnTraumaFaintReceived`):**
   - Correção do fallback legado: se `packet.DurationSeconds <= 0f`, o desmaio é tratado como já expirado (remove do dict, não aplica o default histórico de 20s que criava desmaios fantasma pós-wake).
   - Guard de morte: se o jogador alvo já estiver morto (`!victim.HealthController.IsAlive`), descarta o desmaio ativo.
4. **Zero alteração de wire format:** O pacote utilizado é o `TraumaFaintPacketV2` existente, evitando qualquer incompatibilidade de hash ou risco de `ParseException` (AP-11).

---

## 2. Pontos de patch

Nenhum patch Harmony novo sobre o EFT é necessário. A solução utiliza o evento nativo `GameWorld.OnPersonAdd` já exposto pelo Assembly-CSharp e os pontos de ciclo de vida já integrados no mod:

| Alvo (Assembly / Mod) | Tipo | Motivo |
|---|---|---|
| [`GameWorld.OnPersonAdd` (GameWorld.cs:991,2305)](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L991) | Evento C# nativo | Disparado ao final de `GameWorld.RegisterPlayer` sempre que um jogador ou bot é inserido no mundo (cobre entrada inicial e Join-In-Progress). |
| [`GameWorld.OnGameStarted` (GameWorld.cs:2253)](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2253) | Patch Prefix existente (`Plugin.OnRaidStartCleanup`) | Inicialização de ciclo de vida e ativação de escuta para a raid. |

---

## 3. Novas propriedades F12 (BepInEx)

Nenhuma propriedade nova é introduzida. A sincronização de rede é automática e governada pelos toggles mestres existentes (`ConfigMasterEnabled` e `ConfigBlackoutEnabled`).

---

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V4/Fika/FikaBridge.cs` | MODIFICAR | Adicionar subscrição a `GameWorld.OnPersonAdd`, método `SyncActiveFaintsOnPlayerJoined` (re-anúncio com tempo restante) e lifecycle `OnRaidStarted`/`OnRaidEnded`. |
| `modded-V4/Patches/Medical/BandAidNetworkHandler.cs` | MODIFICAR | Ajustar `OnTraumaFaintReceived`: descartar timers expirados (`DurationSeconds <= 0f`) e guards contra alvos mortos. |
| `modded-V4/Patches/Trauma/TraumaState.cs` | MODIFICAR | Adicionar chamada de cleanup de lifecycle em `ResetAll()` para garantir desinscrição de eventos e remoção de timers órfãos (AP-01). |
| `modded-V4/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | Invocar `FikaBridge.OnRaidStarted` em `OnRaidStartCleanup` e `FikaBridge.EnsureTrackingActive` em `Update()` (padrão N1 de detecção de mundo). |

---

## 5. Stubs de código

### 5.1 `FikaBridge.cs` (Lifecycle e Re-sincronização)

```csharp
// modded-V4/Fika/FikaBridge.cs
using System;
using EFT;
using Comfort.Common;
using UnityEngine;
using TRLImmersiveCombatMedicine.Trauma;
using TRLImmersiveCombatMedicine.Medical;

namespace TRLImmersiveCombatMedicine.Fika
{
    public static class FikaBridge
    {
        private static GameWorld _trackedWorld;
        private static bool _personAddSubscribed;

        public static void OnRaidStarted(GameWorld gw)
        {
            OnRaidEnded();
            if (gw == null || gw is HideoutGameWorld) return;
            EnsureTrackingActive(gw);
        }

        public static void OnRaidEnded()
        {
            if (_personAddSubscribed && _trackedWorld != null)
            {
                // ref: Assembly-CSharp/EFT/GameWorld.cs:991 — desinscrição explícita no fim de raid (AP-01/AP-04)
                _trackedWorld.OnPersonAdd -= OnPersonAdd;
            }
            _personAddSubscribed = false;
            _trackedWorld = null;
        }

        public static void EnsureTrackingActive(GameWorld gw)
        {
            if (gw == null || gw is HideoutGameWorld || _personAddSubscribed) return;
            _trackedWorld = gw;
            // ref: Assembly-CSharp/EFT/GameWorld.cs:991,2305 — subscribe no evento nativo que avisa novos registros
            gw.OnPersonAdd += OnPersonAdd;
            _personAddSubscribed = true;
        }

        private static void OnPersonAdd(IPlayer person)
        {
            try
            {
                if (person == null) return;
                var p = person as Player;
                // Ignora bots e o próprio jogador local — só reage à chegada de outros jogadores humanos
                if (p == null || p.IsAI || p.IsYourPlayer) return;

                SyncActiveFaintsOnPlayerJoined(p);
            }
            catch (Exception ex)
            {
                TraumaState.Logger?.LogError($"[FikaBridge] Erro em OnPersonAdd: {ex}");
            }
        }

        public static void SyncActiveFaintsOnPlayerJoined(Player newcomer)
        {
            var gw = Singleton<GameWorld>.Instance;
            if (gw == null) return;

            float now = Time.time;

            // 1. Autoridade do próprio jogador: se EU estou desmaiado, retransmito meu estado
            var mainPlayer = gw.MainPlayer;
            if (mainPlayer != null && mainPlayer.HealthController != null && mainPlayer.HealthController.IsAlive)
            {
                if (TraumaState.BlackoutTimers.TryGetValue(mainPlayer.ProfileId, out float deadline) && deadline > now)
                {
                    float remaining = Mathf.Max(0.5f, deadline - now);
                    float grace = remaining + 5f;
                    if (TraumaState.GraceTimers.TryGetValue(mainPlayer.ProfileId, out float graceDeadline) && graceDeadline > now)
                        grace = Mathf.Max(remaining, graceDeadline - now);

                    BandAidNetworkHandler.SendTraumaFaintPacket(mainPlayer.ProfileId, true, remaining, grace);
                    TraumaState.Logger?.LogInfo($"[FaintSync] Re-sincronizando desmaio local para {newcomer.ProfileId}: restam {remaining:F1}s");
                }
            }

            // 2. Autoridade do Host: se este processo for o FikaServer, sincroniza bots desmaiados e reforça peers
            if (Singleton<global::Fika.Core.Networking.FikaServer>.Instantiated)
            {
                foreach (var kvp in TraumaState.BlackoutTimers)
                {
                    string profileId = kvp.Key;
                    float deadline = kvp.Value;

                    if (deadline <= now) continue;
                    if (mainPlayer != null && profileId == mainPlayer.ProfileId) continue; // já tratado acima

                    var victim = gw.GetAlivePlayerByProfileID(profileId);
                    if (victim == null || victim.HealthController == null || !victim.HealthController.IsAlive) continue;

                    float remaining = Mathf.Max(0.5f, deadline - now);
                    float grace = remaining + 5f;
                    if (TraumaState.GraceTimers.TryGetValue(profileId, out float graceDeadline) && graceDeadline > now)
                        grace = Mathf.Max(remaining, graceDeadline - now);

                    BandAidNetworkHandler.SendTraumaFaintPacket(profileId, true, remaining, grace);
                    TraumaState.Logger?.LogInfo($"[FaintSync] Host retransmitiu desmaio de {profileId} para invasor {newcomer.ProfileId}: restam {remaining:F1}s");
                }
            }
        }

        // SyncFaintStatus e UpdateFaintedList existentes mantidos...
    }
}
```

### 5.2 `BandAidNetworkHandler.cs` (Tratamento defensivo)

```csharp
// modded-V4/Patches/Medical/BandAidNetworkHandler.cs — OnTraumaFaintReceived
if (packet.IsFainted)
{
    // Se o pacote traz duração zero ou negativa, o desmaio já terminou — não aceitar default arbitrário
    if (packet.DurationSeconds <= 0f)
    {
        TraumaState.BlackoutTimers.Remove(packet.ProfileId);
        TraumaState.BlackoutStartTimes.Remove(packet.ProfileId);
        TraumaState.GraceTimers.Remove(packet.ProfileId);
        FikaBridge.UpdateFaintedList(packet.ProfileId, false);
        return;
    }

    var victim = gameWorld.GetAlivePlayerByProfileID(packet.ProfileId);
    if (victim != null && victim.HealthController != null && !victim.HealthController.IsAlive)
    {
        // Alvo morto no jogo nativo — não aplicar blackout ativo
        TraumaState.BlackoutTimers.Remove(packet.ProfileId);
        TraumaState.BlackoutStartTimes.Remove(packet.ProfileId);
        TraumaState.GraceTimers.Remove(packet.ProfileId);
        FikaBridge.UpdateFaintedList(packet.ProfileId, false);
        return;
    }

    float duration = packet.DurationSeconds;
    float grace = packet.GraceSeconds > 0f ? packet.GraceSeconds : duration + 5f;
    float now = UnityEngine.Time.time;
    TraumaState.BlackoutTimers[packet.ProfileId] = now + duration;
    TraumaState.BlackoutStartTimes[packet.ProfileId] = now;
    TraumaState.GraceTimers[packet.ProfileId] = now + grace;
}
```

---

## 6. Fluxo de dados

```
[Jogador B conecta/invade raid]
       │
       ▼
GameWorld.RegisterPlayer(Jogador B) [EFT GameWorld.cs:2305]
       │
       ├───────────────────────────────────────────────┐
       ▼ (no cliente do Jogador A desmaiado)           ▼ (no Host / FikaServer)
GameWorld.OnPersonAdd(B)                       GameWorld.OnPersonAdd(B)
       │                                               │
       ▼                                               ▼
FikaBridge.OnPersonAdd                         FikaBridge.OnPersonAdd
       │                                               │
Verifica: A está desmaiado e vivo?             Verifica: existem bots/players fainted ativos?
       │ (SIM)                                         │ (SIM)
remaining = deadline - now;                    remaining = deadline - now;
SendTraumaFaintPacket(A, true, remaining)      SendTraumaFaintPacket(id, true, remaining)
       │                                               │
       └───────────────────────┬───────────────────────┘
                               │
                               ▼ [LiteNetLib ReliableUnordered]
                   Jogador B recebe pacote
                               │
                               ▼
               BandAidNetworkHandler.OnTraumaFaintReceived
                               │
                               ▼
            TraumaState.BlackoutTimers[A] = now + remaining
            TraumaState.FaintedPlayerIds.Add(A)
                               │
                               ▼
            MovementPatches.MainLoopPatch (LateUpdate)
            → Postura deitada (IsInPronePose = true)
            → Mira abaixada (SetAim(false))
            → Falas de dor silenciadas (TraumaVoice / VoiceAndHealthUtils)
```

---

## 7. Riscos e dependências

- **Compatibilidade com Trauma 2.0:** O Trauma 2.0 opera com eventos próprios de `IHealthController` e assinaturas separadas. A solução não toca em nenhuma classe do Trauma 2.0 (`TraumaEngine`, `TraumaMatrixResolver`, `TraumaArmsConsumer`, etc.).
- **Compatibilidade com Fika Revive:** O fluxo de desfibrilador (`FikaRevivePatch.cs`) e revive nativo permanece inalterado.
- **Isolamento de HandsController:** Nenhuma chamada a `SetInHands`, `TrySetLastEquippedWeapon` ou `DestroyController` é realizada — sem risco para o subsistema de mãos corrigido no item 025.
- **Wire Compatibility (AP-11):** O struct `TraumaFaintPacketV2` permanece com o mesmo layout de bytes, garantindo 100% de compatibilidade binária e sem geração de `ParseException`.

---

## 8. Checklist de implementação

- [x] 1. Em `FikaBridge.cs`: implementar `OnRaidStarted`, `OnRaidEnded`, `EnsureTrackingActive`, `OnPersonAdd` e `SyncActiveFaintsOnPlayerJoined` (com debounce PA-01-01 e world swap PA-01-02).
- [x] 2. Em `Patches/Medical/BandAidNetworkHandler.cs`: atualizar `OnTraumaFaintReceived` com guarda contra `DurationSeconds <= 0f` e alvos mortos.
- [x] 3. Em `Patches/Trauma/TraumaState.cs`: invocar `FikaBridge.OnRaidEnded()` em `ResetAll()`.
- [x] 4. Em `TRLImmersiveCombatMedicinePlugin.cs`: integrar chamadas de ciclo de vida em `OnRaidStartCleanup` e `Update()`.
- [x] 5. Bump de versão SemVer patch (v1.15.0 → v1.15.1) em `TRL-ImmersiveCombatMedicine.csproj` e `TRLImmersiveCombatMedicinePlugin.cs`.
- [x] 6. Compilação Release via `dotnet build` em `modded-V4/` validando 0 erros e 0 warnings.

---

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | `FikaBridge.OnRaidStarted` / `OnRaidEnded`, reset idempotente em `TraumaState.ResetAll()`. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `OnPersonAdd` filtra `if (p.IsAI \|\| p.IsYourPlayer) return;` reagindo apenas a remotos; emissão restrita ao dono/host. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | N/A | Nenhum método virtual EFT novo patcheado; uso direto de evento C# nativo `GameWorld.OnPersonAdd`. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Sincronização exclusiva de estado de desmaio do mod via LiteNetLib/FIKA. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `OnRaidEnded` desinscreve `_trackedWorld.OnPersonAdd -= OnPersonAdd` e zera referências em `TraumaState.ResetAll()`. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | N/A | Nenhuma ConfigEntry nova adicionada. |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | N/A | Nenhum patch com reentry. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | N/A | Não há interceptação de troca de armas ou telas. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | `GameWorld.cs:991` (`OnPersonAdd`) e `GameWorld.cs:2305` (`action_2?.Invoke(iPlayer)`) verificados diretamente no dump local. |
| 10 | Skill EFT usada como lever confirmada **não-inerte** (`SkillsSettings` ≠ `[]` no `globals.json`); se inerte, efeito entregue por patch direto — AP-10 | N/A | Nenhuma skill do EFT utilizada. |
| 11 | Pacote FIKA próprio: envelope de comprimento + só `TryGet*` + flag `Valid`, campos resetados no `Deserialize`, envio só na main thread, registro por instância/evento (nunca `bool`), zero `UnregisterPacket`, airbag com throttle em todo callback — AP-11 | ✅ | Reuso integral do `TraumaFaintPacketV2` existente, já em conformidade estrita com envelope de comprimento e `RegisterPacket` por evento. |

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Spec técnica criada via `/create-technical-spec` |
