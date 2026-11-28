# 017 — Voz Nativa Aciona Bots · Spec Técnica

**Mod:** TRL-SpeakFromTarkov
**Spec funcional:** [017-voz-nativa-aciona-bots-01-spec.md](017-voz-nativa-aciona-bots-01-spec.md)
**Criado:** 2026-10-21

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/).

## 0. Localização do ponto de disparo do "Double F1" (Tier 1, confirmado por leitura de código)

A spec funcional deixou o ponto de disparo exato como `TODO confirmar`. Rastreado nesta sessão, partindo de `EPhraseTrigger.MumblePhrase` (o item "MUMBLE" da roda de gestos nativa, `references/eft-decompiled/Assembly-CSharp/EFT.UI.Gestures/GesturesMenu.cs:474`) até seus callers reais:

- [`EFT/GamePlayerOwner.cs:614-624`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GamePlayerOwner.cs#L614) — `public void QuickMumbleStart()`:
  ```csharp
  public void QuickMumbleStart()
  {
      if (!BattleUIScreenController.GesturesQuickPanel.DropdownPanelActive && bool_3)
      {
          EPhraseTrigger ePhraseTrigger = BattleUIScreenController.GesturesQuickPanel.ActivateCommand();
          if (ePhraseTrigger != EPhraseTrigger.PhraseNone)
          {
              base.Player.Say(ePhraseTrigger, demand: true);
          }
      }
  }
  ```
  Este é o atalho rápido (toque duplo — "Double F1" na configuração padrão) que ativa o comando MUMBLE sem abrir a roda completa. **É o único ponto do jogo nomeado explicitamente "Quick Mumble"** e distinto dos outros dois caminhos que também levam a `Player.Say`:
  - `GamePlayerOwner.cs:587-612` (`MakeBindAction`/`PlayPhraseOrGesture`) — keybind genérico pra qualquer frase específica configurada (fora de escopo, ver spec funcional).
  - `GamePlayerOwner.cs:652-657` (callback de `CloseDropdown`) — seleção manual na roda aberta (fora de escopo).

- [`EFT.UI.Gestures/GesturesQuickPanel.cs:381-391`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.Gestures/GesturesQuickPanel.cs#L381) — `public EPhraseTrigger ActivateCommand()`:
  ```csharp
  public EPhraseTrigger ActivateCommand()
  {
      EPhraseTrigger ePhraseTrigger_ = EPhraseTrigger_0;
      if (dictionary_0.ContainsKey(ePhraseTrigger_) && !bool_0)
      {
          ephraseTrigger_0 = ePhraseTrigger_;
          dictionary_0[ePhraseTrigger_] -= 10;
          return ePhraseTrigger_;
      }
      return EPhraseTrigger.PhraseNone;
  }
  ```
  **Descoberta importante (revisão pedida pelo usuário após a 1ª versão desta spec):** `QuickMumbleStart` não é um grito genérico fixo — ele é **sensível a contexto**. `EPhraseTrigger_0` (`GesturesQuickPanel.cs:262-264`) escolhe a entrada de maior prioridade em `dictionary_0`, que é populado dinamicamente conforme o que o jogador está olhando/interagindo (`method_1`, `GesturesQuickPanel.cs:393-411`: `LootKey`/`LootMoney`/`LootBody`/`CheckHim`/`LockedDoor`/`OpenDoor`/`Cooperation`, cada um só adicionado quando o contexto correspondente se aplica). **`EPhraseTrigger.MumblePhrase` é a entrada-base/fallback**, retornada só quando nenhum contexto mais específico está ativo — é esse o caso que corresponde ao "grito/provocação genérico" que este item quer notificar os bots. Patchear `QuickMumbleStart` diretamente (como a primeira versão desta spec propunha) notificaria os bots também quando o jogador só disse "porta trancada" ou "confere ele" perto de um corpo — fora do que a spec funcional pede.
  - Confirmado por grep: `ActivateCommand()` é chamado de **um único lugar** no jogo inteiro — `GamePlayerOwner.cs:618`, dentro de `QuickMumbleStart()`. Patchear `ActivateCommand()` continua tão específico ao atalho Double F1 quanto patchear `QuickMumbleStart()` diretamente, mas com a vantagem de expor o `EPhraseTrigger` resolvido como `__result`, permitindo filtrar por `MumblePhrase`.

- [`EFT/PlayerOwner.cs:224`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/PlayerOwner.cs#L224) — `public Player Player` — propriedade pública; não é necessária para o novo patch (que usa `Singleton<GameWorld>.Instance.MainPlayer` em vez de acessar um campo privado de `GesturesQuickPanel`), mas documentada aqui porque foi o caminho original considerado.

- `GesturesQuickPanel.ActivateCommand` não é `virtual`/`override` (confirmado por leitura do arquivo inteiro); não há overrides a auditar (AP-03 não se aplica).

**Conclusão:** Harmony Postfix em `GesturesQuickPanel.ActivateCommand()`, filtrando `__result == EPhraseTrigger.MumblePhrase`, captura exatamente e apenas o caso "grito/provocação genérico" do atalho Double F1 — sem notificar bots por frases contextuais (porta, loot, corpo, cooperação) nem interceptar o keybind genérico ou a roda completa.

## 1. Estratégia

**Postfix** em `GesturesQuickPanel.ActivateCommand()` (seção 0), filtrando pelo `__result` retornado. Postfix (não Prefix) porque não há necessidade de alterar/bloquear o comportamento nativo — a fala audível e o `SayPhrase` nativo continuam rodando normalmente (critério de aceite: "efeito cosmético inalterado"); só precisamos reagir *depois* que o jogo decidiu qual frase foi ativada, e só quando essa frase for o grito genérico (`MumblePhrase`), não uma contextual.

O Postfix chama um método novo em `Audio/BotVoiceBridge.cs` (`TriggerNativeShout`), que reaproveita **sem nenhuma mudança** os métodos já existentes do item `010-bot-nao-ouve-convidado/`: `SendVoicePowerToHost` (convidado) e `NotifyBotsOfVoice` (host) — a mesma bifurcação por `FikaBackendUtils.IsClient`, o mesmo pacote `SftBotVoicePowerPacket`, o mesmo handler `OnReceiveBotVoicePower` no host. Zero pacote de rede novo, zero lógica de autoridade host/convidado nova.

**Nota importante sobre dependência do item 010:** diferente do que foi registrado na descrição do item no backlog, este caminho **não passa** pelo guard quebrado em `Core/VoipController.cs:290-302` (`Singleton<IBotGame>.Instantiated`, achado `CR-01-01` do code-review do item 010) — esse guard só afeta o polling de `BotVoiceBridge.ProcessVoiceFrame` a partir do microfone. O Postfix deste item chama `TriggerNativeShout` diretamente, de forma independente do loop de `VoipController.Update()`. **Este item pode ser implementado e testado mesmo antes do `CR-01-01` ser corrigido** — e, se funcionar corretamente para um convidado, é evidência prática adicional de que o pipeline `SendVoicePowerToHost`/`OnReceiveBotVoicePower`/`NotifyBotsOfVoice` em si está correto, isolando ainda mais que o problema do item 010 é só aquele guard específico.

**Alternativas descartadas:**
- Patchear o método genérico `EFT.Player.Say()` diretamente. Descartada porque `Say()` é chamado de dezenas de lugares internos do jogo (efeitos de status, como o Berserk em `Player.cs:28994`, itens, etc.) sem relação com uma ação deliberada do jogador, e não tem como diferenciar ali "veio do Double F1 genérico" de "veio de uma frase contextual ou de um efeito interno" sem duplicar a mesma lógica de prioridade que `GesturesQuickPanel` já resolve.
- Patchear `GamePlayerOwner.QuickMumbleStart()` diretamente (versão anterior desta spec). Descartada após a descoberta de que o atalho é sensível a contexto (seção 0) — `QuickMumbleStart` não expõe qual `EPhraseTrigger` foi de fato resolvido, então não haveria como filtrar ali sem reimplementar a leitura de `ActivateCommand()`.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT.UI.Gestures/GesturesQuickPanel.cs:381`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.Gestures/GesturesQuickPanel.cs#L381) (`ActivateCommand`) | Postfix | Único caller é `QuickMumbleStart` (atalho Double F1) — expõe o `EPhraseTrigger` resolvido via `__result`, permitindo notificar bots só quando for o grito genérico (`MumblePhrase`), não uma frase contextual. |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Reaproveita o `EnableBotInteraction` já existente (mesma dupla checagem do item 010 — ver seção 7).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `GameSessionPatcher.cs` | MODIFICAR | Novo `internal class QuickMumbleBotNotifyPatch : ModulePatch` (mesmo padrão das classes já existentes no arquivo); `.Enable()` adicionado em `GameSessionPatcher.Init()`. |
| `Audio/BotVoiceBridge.cs` | MODIFICAR | Novo método público `TriggerNativeShout(Player player)`, com debounce próprio (1.5s, campo separado do usado pelo microfone — ver corner case da spec funcional sobre os dois estímulos não se cancelarem). |

## 5. Stubs de código

```csharp
// GameSessionPatcher.cs — nova classe interna, mesmo padrão de PlayerOnDeadPatch/GameWorldDisposePatch já existentes no arquivo
internal class QuickMumbleBotNotifyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/EFT.UI.Gestures/GesturesQuickPanel.cs:381 — ActivateCommand,
        // único caller é GamePlayerOwner.QuickMumbleStart (atalho "Double F1", GamePlayerOwner.cs:618)
        return AccessTools.Method(typeof(EFT.UI.Gestures.GesturesQuickPanel), nameof(EFT.UI.Gestures.GesturesQuickPanel.ActivateCommand));
    }

    [PatchPostfix]
    static void Postfix(EPhraseTrigger __result)
    {
        // Só o grito/provocação genérico (fallback sem contexto) — não frases contextuais
        // (porta trancada, loot, corpo, cooperação) resolvidas pela mesma tecla (seção 0).
        if (__result != EPhraseTrigger.MumblePhrase) return;

        if (!Singleton<EFT.GameWorld>.Instantiated) return; // defensivo — AP-02
        var player = Singleton<EFT.GameWorld>.Instance.MainPlayer;
        if (player == null) return;

        Core.VoipController.Instance?.botVoiceBridge?.TriggerNativeShout(player);
    }
}
```

```csharp
// Audio/BotVoiceBridge.cs — método novo, adicionado na classe BotVoiceBridge existente
private float lastNativeShoutTime = 0f;
private const float NATIVE_SHOUT_COOLDOWN = 1.5f; // mesmo valor do debounce do microfone (COOLDOWN_INTERVAL),
                                                    // campo PRÓPRIO e separado — microfone e grito nativo não
                                                    // devem se bloquear um ao outro (corner case da spec funcional)

/// <summary>
/// Chamado pelo Postfix de GamePlayerOwner.QuickMumbleStart() (item 017) — o atalho rápido de
/// grito/provocação nativo ("Double F1"). Reaproveita 100% o pipeline de notificação de bots do
/// item 010 (SendVoicePowerToHost/NotifyBotsOfVoice), sem depender do guard de
/// VoipController.Update() usado pelo caminho do microfone.
/// </summary>
public void TriggerNativeShout(Player player)
{
    if (player == null || player.HealthController == null || !player.HealthController.IsAlive) return;
    if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;
    if (Time.time - lastNativeShoutTime < NATIVE_SHOUT_COOLDOWN) return;
    lastNativeShoutTime = Time.time;

    const float power = 45f; // raio fixo "Grito" — decisão do usuário, sem interpolação (não há sinal de volume)
    const EPhraseTrigger trigger = EPhraseTrigger.OnFight;

    // ref: Fika.Core/Main/Utils/FikaBackendUtils.cs:136 — mesma bifurcação do item 010
    if (Fika.Core.Main.Utils.FikaBackendUtils.IsClient)
    {
        SendVoicePowerToHost(player.ProfileId, power, trigger); // método existente do item 010, sem mudança
    }
    else
    {
        NotifyBotsOfVoice(player, power, trigger); // método existente do item 010, sem mudança
    }
}
```

## 6. Fluxo de dados

```
[Jogador aperta Double F1] → EFT.GamePlayerOwner.QuickMumbleStart() (nativo, inalterado)
  → GesturesQuickPanel.ActivateCommand() (nativo, inalterado) → resolve EPhraseTrigger por contexto
    → [Postfix novo] QuickMumbleBotNotifyPatch — só segue se __result == MumblePhrase (grito genérico)
      → BotVoiceBridge.TriggerNativeShout(player) (novo método, debounce próprio)
        → FikaBackendUtils.IsClient == true (convidado)
          → SendVoicePowerToHost (item 010, sem mudança) → SftBotVoicePowerPacket → host
            → SftNetwork.OnReceiveBotVoicePower (item 010, sem mudança) → NotifyBotsOfVoice
        → FikaBackendUtils.IsClient == false (host)
          → NotifyBotsOfVoice direto (item 010, sem mudança)
            → BotEventHandler.PlaySound(..., AISoundType.step) + ForceBotResponsesInRadius (item 010/011, sem mudança — oclusão e escalada de combate herdadas de graça)
  → [de volta em QuickMumbleStart, nativo] Player.Say(trigger, demand:true) (efeito cosmético, SayPhrase ignorado pela IA, sem mudança — roda depois do Postfix acima, mas é independente dele)
```

## 7. Riscos e dependências

- **Independência do bloqueador `CR-01-01` do item 010** — detalhado na seção 1. Este item não precisa esperar aquele fix para ser implementado ou testado; pode até servir de validação parcial do pipeline host-autoridade antes do mic path estar 100% funcional.
- **`EnableBotInteraction` dupla checagem** — já herdada automaticamente: `TriggerNativeShout` checa no lado de quem aperta a tecla (host ou convidado), e `OnReceiveBotVoicePower` já checa de novo no host (código existente do item 010, não tocado aqui).
- **Oclusão por parede/porta e não-escalada de combate ativo** — herdadas de graça via `ForceBotResponsesInRadius` (item 010/011), sem código novo necessário para esses dois critérios da spec funcional.
- **Nenhum patch Harmony existente é afetado** — `QuickMumbleBotNotifyPatch` é uma classe nova e independente em `GameSessionPatcher.cs`; os demais patches do arquivo continuam intocados.
- **Debounce separado do microfone** — campo novo (`lastNativeShoutTime`) deliberadamente distinto de `lastTriggerTime` (usado só pelo microfone), pra que os dois estímulos não se bloqueiem mutuamente (corner case da spec funcional).

## 8. Checklist de implementação

- [x] Criar `QuickMumbleBotNotifyPatch` em `GameSessionPatcher.cs`, registrar `.Enable()` em `VOIPPlugin.cs` (mesmo padrão dos demais patches do arquivo, não em `GameSessionPatcher.Init()` — ver nota no asbuild).
- [x] Adicionar `TriggerNativeShout(Player player)` em `BotVoiceBridge.cs`, com campo de debounce próprio (`lastNativeShoutTime`/`NATIVE_SHOUT_COOLDOWN`).
- [ ] Testar: Double F1 perto de um bot hostil dentro de 45m (deve reagir); fora de 45m (não deve reagir); jogador morto (não deve notificar); convidado apertando a tecla (deve funcionar igual ao host); atrás de porta/parede (alcance reduzido, mesma regra do microfone); apertar repetidamente em sequência rápida (no máx. 1 notificação por 1.5s); apertar Double F1 e falar no microfone ao mesmo tempo (ambos devem funcionar, sem um bloquear o outro). — pendente, requer jogo real.
- [x] Compilar via `dotnet build` com 0 erros/0 avisos.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | `TriggerNativeShout` não introduz recurso persistente — é uma chamada pontual disparada pelo Postfix, sem registro/desregistro de evento novo. O patch Harmony em si é registrado uma única vez em `GameSessionPatcher.Init()` (padrão já existente, nunca desabilitado). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Postfix checa `Singleton<GameWorld>.Instantiated` e `player == null` antes de notificar (seção 5) — `ActivateCommand` só é chamado pela UI do jogador local (único caller confirmado: `GamePlayerOwner.QuickMumbleStart`), mas a checagem fica explícita por defensividade em vez de assumir. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | `GesturesQuickPanel.ActivateCommand` não é `virtual`/`abstract` (confirmado por leitura do arquivo inteiro, seção 0) — não há overrides a auditar. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Reaproveita `BotEventHandler.PlaySound`/`ForceBotResponsesInRadius`, as mesmas APIs já usadas e validadas pelo item 010 — nenhuma reflection nova. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `lastNativeShoutTime` é campo de instância do `BotVoiceBridge`, recriado a cada raid junto com o `VoipController` (mesmo ciclo de vida de `lastTriggerTime`, já validado no item 010/011) — sem herdar valor de raid anterior. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhum `ConfigEntry` novo (seção 3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Postfix não modifica nem re-invoca `ActivateCommand` — só observa o `__result`. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | N/A | Sem cache de intercept nesta correção. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `GamePlayerOwner.cs:614-624`, `GesturesQuickPanel.cs:262-264,381-391,393-411` lidos diretamente nesta sessão (seção 0), incluindo confirmação por grep de que `ActivateCommand` tem um único caller. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não se aplica. |
| 11 | Pacote FIKA próprio: envelope + `TryGet*` + campos resetados, main thread, registro por instância, zero `UnregisterPacket`, airbag com throttle — AP-11 | N/A | Nenhum pacote de rede novo — reaproveita `SftBotVoicePowerPacket` do item 010 sem modificação. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Spec técnica criada via `/create-technical-spec`. Ponto de disparo "Double F1" identificado com certeza (`GamePlayerOwner.QuickMumbleStart`, antes marcado `TODO confirmar` na spec funcional). Descoberta corrigindo a descrição original do item no backlog: este item **não depende** do bloqueador `CR-01-01` do item 010 para funcionar. |
| 2026-10-21 | Correção do ponto de patch a pedido do usuário: `QuickMumbleStart` é sensível a contexto (porta/loot/corpo/cooperação têm prioridade sobre o grito genérico). Patch movido pra `GesturesQuickPanel.ActivateCommand()`, filtrando `__result == EPhraseTrigger.MumblePhrase`, pra notificar bots só no caso de grito genérico, não em frases contextuais disparadas pela mesma tecla. |
