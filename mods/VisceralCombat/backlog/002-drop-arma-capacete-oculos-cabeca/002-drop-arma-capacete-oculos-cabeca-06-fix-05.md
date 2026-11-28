# 002 — Fix 05 · Chamada duplicada de FastForwardCurrentOperations causando crash nativo em morte por granada

**Mod:** VisceralCombat
**Item raiz:** [002-drop-arma-capacete-oculos-cabeca-01-spec.md](002-drop-arma-capacete-oculos-cabeca-01-spec.md)
**Asbuild:** [002-drop-arma-capacete-oculos-cabeca-05-asbuild.md](002-drop-arma-capacete-oculos-cabeca-05-asbuild.md)
**Criado:** 2026-10-20
**Disparado por:** investigação de 2 crashes nativos reais do jogo (Factory e Reserve, 2026-10-20), ambos durante processamento de morte de bot por granada — relatados pelo usuário via `Player.log`/`Player-prev.log`.

## Contexto

Dois crashes nativos reportados no mesmo dia, em raids diferentes (Factory e Reserve), ambos
durante a morte de um bot por granada. Os stack traces divergem em pontos diferentes do mesmo
método vanilla `Player.OnDead`:

- **Reserve:** `HandPoser:Lerp2Target` → `MonoBehaviour:StartCoroutine` → `StartCoroutineManaged2` → crash nativo.
- **Factory:** `Corpse.CreateCorpse<T_REF>` → `GameObject.AddComponent<T_REF>()` → `Internal_AddComponentWithType` → crash nativo.

Investigação prévia (leitura/análise, sem alterar código) descartou como causa direta os patches
de ragdoll/corpse do mod (`CreateBSGRagdollPatch`, `RagdollClassPatch`, `CreateCorpsePatch`,
`KillPatch`) — todos Postfix ou disparados só depois do ponto exato do crash em ambos os traces
(ver análise completa na conversa que originou este fix; não reproduzida aqui por ser exploratória,
não normativa — repo-workflow-best-practices §4).

## Causa raiz

**Fato, confirmado no Assembly (`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs`):**

`Player.OnDead` chama `FastForwardCurrentOperations()` incondicionalmente em
[Player.cs:30607](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30607),
e 15 linhas depois chama `HandPosers[0].Lerp2Target(...)` em
[Player.cs:30622](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30622) —
exatamente o frame nativo onde o crash do Reserve se origina. Mais adiante, na mesma `OnDead`,
`Corpse = CreateCorpse();` em
[Player.cs:30641](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30641)
desce até `Corpse.CreateCorpse<T>` →
[Corpse.cs:145](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/Corpse.cs#L145)
`gameObject.AddComponent<T>()` — o frame nativo do crash do Factory.

`FastForwardCurrentOperations()` ([Player.cs:31662](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L31662))
chama `HandsController.FastForwardCurrentState()`, que por operação ativa (ex. firing/reload,
[Player.cs:21759](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L21759))
delega pra `Interface11_0.FastForward()` — um força-conclusão síncrono da operação de mão em
andamento. O jogo vanilla chama isso **uma vez** por morte.

`DeathInventoryDropPatch.Prefix`
([`modded/.../VisceralCombat.Combined.Patches/DeathInventoryDropPatch.cs:109`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/DeathInventoryDropPatch.cs#L109))
chama o **mesmo** `player.FastForwardCurrentOperations()` mais cedo — em
`ActiveHealthController.method_35`, dentro de `Kill()`, antes de `DiedEvent.Invoke()` disparar
`OnDead` — exatamente pra destravar o `HandsController` a tempo do `ThrowItem` da arma em mãos
(documentado no cabeçalho daquele arquivo, linhas 11-50). Isso é necessário: adiar essa chamada
pro ponto vanilla reintroduz a duplicação de item (MP-133) que aquele patch foi criado pra
resolver.

**Consequência:** com o mod ativo, `FastForwardCurrentState()`/`Interface11_0.FastForward()` roda
**2x** pra uma única morte (nossa chamada antecipada + a chamada vanilla de `OnDead:30607`) em vez
de 1x como o jogo foi testado. É a única chamada duplicada identificada no mod em toda a cadeia de
morte. **Hipótese** (não confirmada por repro controlado, mas é a única duplicação real
encontrada): forçar a conclusão da operação de mão duas vezes seguidas, sem fronteira de frame
entre as chamadas, deixa estado de animação/coroutine inconsistente o suficiente pra quebrar
depois, nativamente, em `HandPoser.Lerp2Target` (Reserve) e possivelmente contribuir pra
instabilidade que se manifesta no `AddComponent` do corpo pouco depois (Factory — conexão mais
fraca, não comprovada).

**Por que correlaciona com granada:** uma única explosão pode matar vários bots na mesma chamada
nativa de `Grenade.Explosion()` — cada morte roda sua própria cadeia
`Kill→method_35→DiedEvent→OnDead` encadeada, sincronamente, dentro do mesmo frame nativo não
retornado. Isso multiplica quantas vezes a sequência de double-FastForward roda num único tick,
tornando um raid com várias mortes simultâneas por fragmentação estatisticamente mais propenso a
expor o bug do que uma morte isolada por bala. Isso é raciocínio sobre o mecanismo, não uma
medição — não há como confirmar sem repro controlado.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded/VisceralCombat/VisceralCombat.Combined.Patches/FastForwardReentryGuardPatch.cs` | **Criado.** Prefix em `Player.FastForwardCurrentOperations()`. Só age quando `HealthController.IsAlive == false` (janela de morte). Primeira chamada (a nossa, antecipada) passa normal e marca um "crédito" por `player.Id`; a segunda chamada (sempre a do vanilla `OnDead`) consome o crédito e é suprimida — restaura o invariante "uma vez por morte" sem remover a mecânica de drop antecipado. |
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | Registra `FastForwardReentryGuardPatch` (`.Enable()`), logo após `DeathInventoryDropPatch`. |
| `modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/GameStartedPatch.cs` | Chama `FastForwardReentryGuardPatch.ClearFastForwardCredits()` no início de cada raid (mesmo padrão de `KillPatch.ClearPendingHeadOutcomes()`), defensivo contra qualquer crédito que não tenha sido consumido (não deveria acontecer no fluxo normal, já que o vanilla sempre chama a segunda vez incondicionalmente). |
| `modded/VisceralCombat/VisceralCombat.csproj` | Versão 3.13.1 → 3.13.2. |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** arma/capacete/óculos continuam sendo dropados normalmente na morte (mecânica preservada)
- [ ] **In-raid:** sem novo crash em morte por granada (Factory/Reserve ou outro mapa) — melhor evidência é ausência prolongada, não um teste único
- [ ] **Fika/multiplayer:** sem regressão com outros players — guard só afeta a própria sequência de morte de cada player/bot, isolado por `Id`
- [ ] **raid1 → exit → raid2:** `_fastForwardCreditByPlayerId` limpo em `GameStartedPatch` — sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-20 | Fix criado — guard de reentrância em `Player.FastForwardCurrentOperations()` pra eliminar a chamada duplicada identificada na investigação dos crashes de Factory/Reserve. |
