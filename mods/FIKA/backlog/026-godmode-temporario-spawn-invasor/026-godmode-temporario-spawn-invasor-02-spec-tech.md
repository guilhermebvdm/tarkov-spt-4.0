# 026 — Proteção temporária (godmode) ao spawnar invadindo/reconectando/início de raid · Spec Técnica

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec funcional:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Criado:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16 (2026-10-13/14). Nenhuma pendência 🔴.
>
> **Docs técnicos lidos (gatilho disparado):** `docs/technical/spt-antipatterns.md` (obrigatório) — AP-01, AP-02, AP-07, AP-08 revisados quanto a aplicabilidade (ver §9).
>
> Fonte primária: Assembly-CSharp (mecanismo nativo de dano/movimento) + código do próprio FIKA (ponto único de criação do jogador local) + código de 4 mods próprios/instalados (`MegaMod`, `PlayerLives`, `TRL-PvpMode`) pra confirmar o risco de conflito de forma concreta.

## 0. Nota de investigação — três descobertas que mudam o desenho em relação ao que a spec funcional supunha

**Descoberta 1 — os três gatilhos (invasão, reconexão, spawn inicial) passam por UM ÚNICO método.** `CoopGame.CreateLocalPlayer()` ([`CoopGame.cs:461-559`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L461-L559)) é chamado exatamente uma vez por raid, de um único call site ([`CoopGame.cs:350`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L350)), **independente de ser spawn normal, invasão ou reconexão** — a diferenciação entre esses casos acontece só em flags lidas (`FikaBackendUtils.IsReconnect`, linha 343) antes/depois dessa chamada, não em métodos diferentes. **Isso significa um único ponto de ativação cobre os três gatilhos da spec funcional, sem precisar de três hooks separados.**

**Descoberta 2 — sinal de movimento certo já existe nativamente, sem precisar comparar posição manualmente.** `Player.MovementContext` expõe `MovementDirection` (`Vector2`, [`MovementContext.cs:942-953`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L942-L953) — atualizado pelo input WASD) e `Velocity` (`Vector3`, [`MovementContext.cs:1110`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1110) — `ICharacterController.velocity`, uma interface própria do EFT ([`ICharacterController.cs`](../../../../references/eft-decompiled/Assembly-CSharp/ICharacterController.cs)) que espelha quase 1:1 a API do `UnityEngine.CharacterController` nativo — mesmo nome de propriedade, mesma semântica de deslocamento físico real, só resolvida por trás de um `Func<ICharacterController>` em vez de ser o componente Unity direto). O critério do usuário ("existe input **e** o personagem de fato se moveu") mapeia exatamente pra checar os dois ao mesmo tempo: `MovementDirection != Vector2.zero && Velocity.sqrMagnitude > epsilon` — sem precisar guardar a posição do frame anterior manualmente.

**Descoberta 3 — `SetDamageCoeff(0f)` é tudo-ou-nada, confirmado no próprio motor de dano.** `ActiveHealthController.ApplyDamage` ([`ActiveHealthController.cs:3721-3727`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L3721-L3727)) e praticamente todo efeito de dano/status da classe (`DoBleed`, `DoFracture`, `DoRadExposure`, `DoStun`, etc.) têm o mesmo guard `if (base.IsAlive && base.DamageCoeff > 0f)` — com `DamageCoeff == 0`, **nenhum tipo de dano aplica, não só combate** (bala, queda, fome, sede, tudo). Mesmo mecanismo, mesma limitação, nos 3 mods já instalados que usam essa API (`MegaMod.GodModeScript`, `PlayerLives.Revival.Invulnerability`, `TRL-PvpMode.RespawnService`). **Decisão do usuário, confirmada nesta sessão: aceitar imunidade total** (não dá pra filtrar só combate sem reescrever a lógica de dano do zero — fora de escopo).

**Risco de conflito entre mods — detalhado e com mitigação concreta (exigido pela spec funcional):**

| Mod | Arquivo | Padrão de captura/restauração | Risco pra nós |
|---|---|---|---|
| `MegaMod` | [`GodModeScript.cs:18-24`](../../../MegaMod/modded/src/CWX-MegaMod/ChadMode/GodModeScript.cs#L18-L24) | Captura `_oldHealthCoef` **uma vez**, no `Awake()` do componente (início da raid) | Se nosso godmode já estiver ativo nesse instante, grava `0` como "normal" — ao desligar o deles depois, trava o jogador invulnerável pra sempre |
| `PlayerLives` | [`Revival.Invulnerability.cs:97-120`](../../../PlayerLives/modded/Features/Revival.Invulnerability.cs#L97-L120) | Dicionário por jogador, captura **no instante exato** de cada ativação — padrão mais seguro | Ainda vulnerável se duas ativações (a deles + a nossa) se sobrepuserem no mesmo jogador |
| `TRL-PvpMode` (nosso) | [`RespawnService.cs:254-282`](../../../TRL-PvpMode/modded/RespawnService.cs#L254-L282) | Temporizador fixo, sempre restaura pra `1f` hardcoded | Mesmo risco do MegaMod — pode desligar à força o godmode manual de alguém |

**Mitigação adotada (nível de defesa definido pela spec funcional: capturar no instante de ativação + não restaurar às cegas):**
1. Capturar o valor de `DamageCoeff` **só no instante exato** em que esta proteção ativa (não uma vez só no início da raid, como o MegaMod faz).
2. Ao desligar, só restaurar se o valor atual ainda for **exatamente** o que esta proteção gravou (`0f`) — se mudou, não sobrescrever, só logar aviso.
3. **Limitação residual aceita, documentada explicitamente:** isso não elimina 100% o risco de ativações simultâneas de dois sistemas diferentes (nem o `PlayerLives` teria como, com o padrão que já usa) — resolver isso por completo exigiria um registro compartilhado entre mods que não existe hoje. Fora de escopo desta spec; não é um bloqueador porque o cenário (dois sistemas de invulnerabilidade ativos no MESMO jogador, no MESMO instante) é incomum na prática.

## 1. Estratégia

Um novo componente `MonoBehaviour` (`SpawnProtectionController`), anexado ao `GameObject` do jogador local dentro de `CoopGame.CreateLocalPlayer()`, logo após sua criação — cobrindo os três gatilhos de uma vez (Descoberta 1). Sem patch Harmony, sem tocar Assembly-CSharp.

**Por que um componente, não um evento/coroutine solto:** o ciclo de vida de `MonoBehaviour.OnDestroy()` já é acionado automaticamente pela própria Unity quando o `GameObject` do jogador é destruído — morte, extração, fim de raid e desconexão **todos** passam por essa destruição mais cedo ou mais tarde, dando um único ponto de limpeza de segurança sem precisar assinar múltiplos eventos. Evita depender de `FikaEventDispatcher.SubscribeEvent`/`UnsubscribeEvent` pra esse propósito — **achado incidental desta sessão**: `UnsubscribeEvent` ([`FikaEventDispatcher.cs:54-63`](../../modded-V4/Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs#L54-L63)) cria uma NOVA lambda a cada chamada pra tentar remover a inscrição, o que nunca remove de fato a lambda original (`-=` só remove delegate idêntico, e duas lambdas diferentes nunca são); depender dele pra cleanup crítico vazaria instâncias entre raids. Não é escopo desta spec corrigir esse bug do dispatcher — só evitar depender dele aqui.

**Alternativas descartadas:**
- *Harmony Postfix em `CreateLocalPlayer`* — descartado: o método já é nosso (`CoopGame.cs`, não Assembly-CSharp), editar direto é mais simples e não precisa de patch.
- *Usar `FikaGameEndedEvent`/`FikaEventDispatcher` como gatilho de limpeza* — descartado pelo motivo acima (bug de unsubscribe); `OnDestroy()` do próprio componente é suficiente e mais robusto.
- *Comparar posição manualmente frame a frame* — descartado: `MovementContext.Velocity` (Descoberta 2) já expõe exatamente esse sinal, sem precisar guardar estado extra.

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`Main/GameMode/CoopGame.cs:554-558`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L554-L558) (`CreateLocalPlayer`, logo após `_localPlayer = myPlayer as FikaPlayer`) | Modificar | Anexa `SpawnProtectionController` ao jogador local recém-criado, cobrindo os três gatilhos (Descoberta 1). |
| `Main/Components/SpawnProtectionController.cs` (novo) | Criar | Componente com a máquina de estados (esperando movimento → carência de 5s → encerrado) e a captura/restauração defensiva de `DamageCoeff`. |

Referências usadas pra confirmar o mecanismo (não são pontos de patch): `MovementContext.cs:942-953`/`:1110`, `ActiveHealthController.cs:3673-3727`, `GodModeScript.cs` (MegaMod), `Revival.Invulnerability.cs` (PlayerLives), `RespawnService.cs` (TRL-PvpMode), `FikaEventDispatcher.cs:38-63`.

## 3. Novas propriedades F12 (BepInEx)

N/A — correção de proteção automática, sem trade-off de UX que justifique toggle. O período de carência (5s) e o epsilon de velocidade ficam como constantes internas.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | CRIAR | Componente novo — máquina de estados + captura/restauração defensiva de `DamageCoeff`. |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs` | MODIFICAR | `CreateLocalPlayer` anexa o componente novo ao jogador local. |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão (minor — feature nova visível). |
| `Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima. |

## 5. Stubs de código

```csharp
// Main/Components/SpawnProtectionController.cs (NOVO)
using Comfort.Common;
using EFT;
using Fika.Core.Main.Utils;
using UnityEngine;

namespace Fika.Core.Main.Components;

/// <summary>
/// ref: item 026 — proteção temporária contra dano ao spawnar (invasão, reconexão ou início
/// normal de raid — os três passam por CoopGame.CreateLocalPlayer, ver spec técnica §0).
/// Fica ativa até o jogador se deslocar de verdade (input + velocidade real, não só tecla
/// pressionada), depois disso conta mais um período curto e desliga sozinha.
/// </summary>
public class SpawnProtectionController : MonoBehaviour
{
    private const float GracePeriodSeconds = 5f;
    // ref: Assembly-CSharp/EFT/MovementContext.cs:1110 (Velocity = ICharacterController.velocity,
    // interface própria do EFT que espelha a API do CharacterController nativo da Unity --
    // EFT/ICharacterController.cs, PA-01-01 da review 01) -- 0.01 = raiz de ~0.1 m/s, filtra
    // jitter de ponto flutuante sem atrasar percepção real.
    private const float MovementVelocitySqrEpsilon = 0.01f;

    private enum EState { WaitingForMovement, GracePeriod, Done }

    private Player _player;
    private EState _state = EState.WaitingForMovement;
    private float _graceTimeLeft;
    private float _preProtectionDamageCoeff;
    private bool _protectionApplied;

    public void Init(Player player)
    {
        _player = player;

        var healthController = _player?.ActiveHealthController;
        if (healthController == null)
        {
            Destroy(this);
            return;
        }

        // ref: item 026 — captura no INSTANTE exato de ativação (não uma vez só no início da
        // raid, como o GodModeScript do MegaMod faz) -- ver mitigação de conflito em §0.
        _preProtectionDamageCoeff = healthController.DamageCoeff;
        healthController.SetDamageCoeff(0f);
        _protectionApplied = true;
    }

    private void Update()
    {
        if (_state == EState.Done || _player == null)
        {
            return;
        }

        if (_state == EState.WaitingForMovement)
        {
            var movementContext = _player.MovementContext;
            if (movementContext != null
                && movementContext.MovementDirection != Vector2.zero
                && movementContext.Velocity.sqrMagnitude > MovementVelocitySqrEpsilon)
            {
                _state = EState.GracePeriod;
                _graceTimeLeft = GracePeriodSeconds;
            }
            return;
        }

        if (_state == EState.GracePeriod)
        {
            _graceTimeLeft -= Time.deltaTime;
            if (_graceTimeLeft <= 0f)
            {
                EndProtection();
            }
        }
    }

    private void EndProtection()
    {
        if (_state == EState.Done)
        {
            return;
        }
        _state = EState.Done;

        if (!_protectionApplied)
        {
            return;
        }

        var healthController = _player?.ActiveHealthController;
        if (healthController == null)
        {
            return;
        }

        // ref: item 026 — só restaura se o valor ainda for exatamente o que esta proteção
        // gravou; se outro mod (ou outra ativação) mudou no meio do caminho, não sobrescreve
        // às cegas (mitigação de conflito, §0 -- não resolve 100% dos casos, documentado).
        if (healthController.DamageCoeff == 0f)
        {
            healthController.SetDamageCoeff(_preProtectionDamageCoeff);
        }
        else
        {
            // ref: Main/Utils/FikaGlobals.cs:391 — mesmo helper estático de log já usado em
            // outros componentes do mod, sem precisar de ManualLogSource próprio.
            FikaGlobals.LogWarning(
                $"[SpawnProtectionController] DamageCoeff já não era mais 0 ao encerrar a proteção " +
                $"(valor atual: {healthController.DamageCoeff}) -- outro sistema deve ter alterado; não restaurando.");
        }
    }

    // ref: item 026 — rede de segurança universal: Unity chama OnDestroy quando o GameObject do
    // jogador é destruído (morte, extração, fim de raid, desconexão) -- cobre todos os corner
    // cases da spec funcional sem precisar assinar eventos separados pra cada um.
    private void OnDestroy()
    {
        EndProtection();
    }
}
```

```csharp
// Main/GameMode/CoopGame.cs — CreateLocalPlayer (trecho modificado, logo após a linha existente)
myPlayer.OnEpInteraction += OnEpInteraction;

_localPlayer = myPlayer as FikaPlayer;
GameController.SetLocalPlayer(_localPlayer);

// ref: item 026 — cobre os três gatilhos (spawn normal, invasão, reconexão) de uma vez,
// já que CreateLocalPlayer é o único ponto de criação do jogador local pra todos eles
// (ver spec técnica §0, Descoberta 1).
myPlayer.gameObject.AddComponent<SpawnProtectionController>().Init(myPlayer);

_logger.LogInfo("Local player created");
return myPlayer;
```

## 6. Fluxo de dados

```
Cenário A (qualquer um dos 3 gatilhos -- spawn normal, invasão ou reconexão):
CoopGame.CreateLocalPlayer() cria o Player -> AddComponent<SpawnProtectionController>().Init(myPlayer)
  -> Init captura DamageCoeff atual e seta 0 -> jogador imune a QUALQUER dano
  -> Update() a cada frame: MovementDirection == zero OU Velocity abaixo do epsilon -> continua esperando,
     SEM TETO DE TEMPO (decisão deliberada do usuário)
  -> primeiro frame em que AMBOS (input E velocidade real) são verdadeiros -> entra em GracePeriod (5s)
  -> 5s depois (contínuos, sem reiniciar por paradas no meio) -> EndProtection()
  -> DamageCoeff ainda é 0 (ninguém mais mexeu) -> restaura o valor capturado -> dano normal volta.

Cenário B (morte/extração/fim de raid/desconexão com proteção ainda ativa):
GameObject do jogador é destruído (por qualquer um desses motivos) -> Unity chama OnDestroy()
  -> EndProtection() roda como rede de segurança, mesma lógica de restauração defensiva.

Cenário C (conflito com outro mod -- mitigado, não eliminado):
Proteção desta spec ativa (DamageCoeff = 0) -> usuário liga godmode manual de outro mod (também
  seta 0, sem efeito visível, já era 0) -> esta proteção termina primeiro (5s) -> EndProtection()
  checa DamageCoeff == 0f -> AINDA é 0 (o outro mod também quer 0) -> restaura pro valor capturado
  ANTES desta proteção (ex.: 1f) -> efeito colateral: desliga sem querer o godmode manual do outro
  mod, que esperava continuar ativo. Risco residual documentado em §0 -- não solucionável sem um
  registro compartilhado entre mods que não existe hoje.
```

## 7. Riscos e dependências

- **Risco residual de conflito entre mods não é 100% eliminado** (Cenário C acima) — mitigação reduz a janela de problema (captura just-in-time) mas não cobre ativação simultânea de dois sistemas diferentes no mesmo jogador. Aceito como limitação conhecida pela spec funcional.
- **`FikaEventDispatcher.UnsubscribeEvent` tem bug de remoção** (achado incidental, §1) — não é corrigido por esta spec (fora de escopo), só evitado como dependência. Se um fix futuro desse dispatcher for feito, não deveria mudar nada aqui (não dependemos dele).
- **Transições de mapa dentro da mesma raid** (ex.: Lighthouse → ilha via `FikaHostTransitController`) — se `CreateLocalPlayer` for reinvocado nesse fluxo, a proteção reaplica automaticamente; não é um requisito explícito da spec funcional, mas é um efeito colateral provavelmente desejável (mesma vulnerabilidade de carregamento existe na transição) — confirmar comportamento no code-review, não é uma regressão se simplesmente "funcionar de novo".
- **Imunidade é total, não só contra combate** (Descoberta 3, decisão do usuário) — jogador não pode morrer de fome/sede/queda/qualquer coisa enquanto a proteção estiver ativa. Documentado explicitamente na spec funcional após a descoberta.
- **Item 025 (ponto de spawn)** — sem dependência de ordem: 025 decide ONDE o jogador aparece, 026 decide SE toma dano depois de já posicionado; `CreateLocalPlayer` já roda depois da seleção de spawn point (`GameController.ReceiveSpawnPoint`/`CreateSpawnSystem`, chamados antes na mesma função, linhas 473-489), então não há conflito de ordem.
- **Item 009 (reconexão)** — a proteção se aplica no MESMO `CreateLocalPlayer`, que roda tanto pra reconexão quanto pra spawn normal/invasão (Descoberta 1); a lógica específica de reposicionamento do item 009 (`Reconnect()`, linhas 425-453) roda DEPOIS de `CreateLocalPlayer` retornar — a proteção já está ativa durante esse reposicionamento também, o que é desejável (cobre a janela toda, não só a criação do objeto).

## 8. Checklist de implementação

- [x] Criar `Main/Components/SpawnProtectionController.cs` conforme stub §5.
- [x] Modificar `CoopGame.CreateLocalPlayer` pra anexar o componente, conforme stub §5.
- [x] Logger confirmado nesta spec: `FikaGlobals.LogWarning`/`LogError` (`Main/Utils/FikaGlobals.cs:391`/`:401`) — mesmo helper estático já usado em outros pontos do mod, sem precisar de `ManualLogSource` próprio no componente.
- [x] Bump de versão (minor — feature nova) em `FikaPlugin.cs` e `Fika.Core.csproj`.
- [x] Build Release (0 erros) em `modded-V4`.
- [ ] Validar em raid real: spawn normal de raid — personagem fica imune até o primeiro passo, depois 5s, depois dano normal volta.
- [ ] Validar em raid real: invadir uma raid em andamento — mesmo comportamento.
- [ ] Validar em raid real: cair e reconectar — mesmo comportamento, incluindo durante o reposicionamento do item 009.
- [ ] Validar em raid real: morrer ou extrair enquanto a proteção ainda está ativa (antes de se mover) — sem exceção/erro no log, sem estado residual.
- [ ] Validar manualmente (não automatizável): ativar o godmode manual do MegaMod enquanto esta proteção está ativa, e confirmar o comportamento no Cenário C (§6) — documentar o resultado real observado, já que é um risco aceito, não eliminado.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `SpawnProtectionController` é um componente anexado ao `GameObject` do jogador local, criado uma vez por raid (`CreateLocalPlayer`, chamado uma única vez por raid — Descoberta 1) e destruído junto com o jogador no fim da raid; `OnDestroy()` idempotente via guard `_state == EState.Done`. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | O componente só é anexado ao jogador LOCAL (`myPlayer`/`_localPlayer`, não a `ObservedPlayer`s de outros jogadores) — `CreateLocalPlayer` por definição só cria o próprio personagem do cliente atual. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Não é patch sobre Assembly-CSharp; `CreateLocalPlayer` é método do próprio fork FIKA. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Usa exclusivamente `ActiveHealthController.SetDamageCoeff`/`.DamageCoeff` (API pública já usada por 3 outros mods instalados pro mesmo fim) e `MovementContext.MovementDirection`/`.Velocity` (ambos propriedades públicas de leitura). Side-effects de `SetDamageCoeff(0f)` mapeados em detalhe na Descoberta 3 (§0). |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Estado (`_state`, `_preProtectionDamageCoeff`) é campo de instância do componente, destruído junto com o `GameObject` do jogador a cada raid; `OnDestroy()` garante restauração/limpeza mesmo em saída anormal (morte, alt-F4 — a Unity ainda dispara `OnDestroy` ao encerrar a aplicação/sair da cena de raid). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | Não é patch Harmony, mas `EndProtection()` tem guard explícito (`if (_state == EState.Done) return;`) contra dupla execução — pode ser chamado tanto pelo fim natural da carência quanto por `OnDestroy()`, sem efeito colateral de rodar duas vezes. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | `EndProtection` revalida o `DamageCoeff` atual contra o valor capturado antes de restaurar (não confia num cache velho de que "ainda sou eu quem controla isso") — é exatamente a mitigação de conflito entre mods descrita em §0. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as refs (`CoopGame.cs:343-559`, `MovementContext.cs:942-953`/`:1110`, `ActiveHealthController.cs:3673-3727`, `FikaEventDispatcher.cs:38-63`, mais os 3 mods externos citados) foram lidas diretamente nesta sessão, com trechos citados literalmente em §0. |
| 10 | Skill EFT como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como mecanismo. |
| 11 | Pacote FIKA próprio: envelope/TryGet*/Valid/etc. — AP-11 | N/A | Não introduz nem modifica nenhum pacote de rede — toda a lógica é local ao cliente que possui o jogador (sem sincronização de rede nova; o resultado — jogador não morre — já se propaga pelos pacotes de saúde/estado que já existem). |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-14 | Spec técnica criada via `/create-technical-spec` — três descobertas que simplificam/corrigem o desenho (ponto único de criação do jogador local cobre os 3 gatilhos; sinal nativo de movimento pronto pra uso; imunidade via `DamageCoeff` é tudo-ou-nada, confirmado e aceito pelo usuário). Mitigação concreta de conflito com 3 mods externos desenhada (captura just-in-time + restauração condicional) |
