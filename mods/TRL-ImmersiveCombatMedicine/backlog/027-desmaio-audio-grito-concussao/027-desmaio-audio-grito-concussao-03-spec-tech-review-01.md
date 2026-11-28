# 027 — Desmaio: áudio atrasado, sem grito, transição de visão e concussão ao acordar · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [027-desmaio-audio-grito-concussao-02-spec-tech.md](027-desmaio-audio-grito-concussao-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 6 · ⏭️ Adiados: 1 (PA-01-07) · Total: 7

**Conferido e OK (sem ponto):** `PhraseSpeakerClass.Play` é não-virtual, tem uma só sobrecarga e dispara `OnPhraseTold` na linha 232 (silenciar no Prefix realmente impede a rede); `ToggleDowned` (`FikaPlayer.cs:595-683`) tem um só override (`ObservedPlayer`); no ramo de despertar, `IsAlive=true`/`SetDamageCoeff(1)` rodam **antes** do Postfix (`:649-651`); `Downed` tem getter público (`:91`); `FindActiveEffect<GInterface352>` **compila** (`GInterface352 : IEffect`, `GInterface352.cs:2`) — o TODO da §7 pode ser fechado; mapeamento `GInterface352 -> EFT.HealthSystem.IContusion` bate (`consolidated-mappings.txt:1970`); registro de patches é por classe com `CreateClassProcessor` (`Plugin.cs:325-336`), as 3 classes novas entram sem mexer no Awake; curva de áudio `min(subida, descida)` é equivalente à antiga para `duração ≥ 3 s` (mínimo do mod é 5 s).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | Retry por frame do `DoContusion` empilha dezenas de concussões | ✅ Aplicado |
| PA-01-02 | C — Erro de Lógica | 🔴 Bloqueador | Blur "garantido" depende da curva/duração do `FastBlur.Hit` (0,5 s, auto-desliga) | ✅ Aplicado |
| PA-01-03 | B — Edge Case | 🟡 Importante | Revive de aliado durante o desmaio ICM: concussão no momento errado e nenhuma no wake final | ✅ Aplicado |
| PA-01-04 | A — Gap | 🟡 Importante | Onde o `Tick` roda não está especificado — `Update` tem early-returns | ✅ Aplicado |
| PA-01-05 | B — Edge Case | 🟡 Importante | `ToggleDowned(true)` adiado: sem guarda de vida/estado e blur sem limpeza no cancelamento | ✅ Aplicado |
| PA-01-06 | B — Edge Case | 🟢 Menor | O silenciador também engole as falas `OnAgony` do próprio ICM enquanto desmaiado | ✅ Aplicado |
| PA-01-07 | A — Gap | 🟢 Menor | Linhas citadas do Plugin/Bleedout não batem com o V5 | ⏭️ Adiado |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Aplicado em 2026-11-12

**Retry por frame do `DoContusion` empilha dezenas de concussões**

**Problema:** A spec (§1 peça 4, stub `Tick`/`TryApplyConcussion`) repete `DoContusion` **a cada frame** até `FindActiveEffect<GInterface352>(Head)` confirmar. Três fatos do Assembly quebram isso:
1. `DoContusion` cria o efeito com `delay = 0.1f` ([ActiveHealthController.cs:4178](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4178)).
2. `FindActiveEffects` só devolve efeitos com `e.Active` ([GClass3009-1.cs:1022-1026](../../../../references/eft-decompiled/Assembly-CSharp/GClass3009-1.cs#L1022)) — durante o atraso de 0,1 s o efeito existe mas **não está ativo**, então `IsConcussed` dá `false` por ~6–12 frames.
3. `Contusion` implementa `GInterface331` ([ActiveHealthController.cs:1097](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L1097)) e `AddEffect` **só mescla com efeito existente quando o tipo NÃO é `GInterface331`** ([:3516-3527](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L3516)). Para `Contusion` cada chamada cria um efeito **novo**.

**Por que importa:** o laço "repetir até confirmar" gera, no caso feliz, uma pilha de 6–12 concussões simultâneas de 15 s (força 0,75 cada) em vez de uma. O "fix" de robustez vira o bug: concussão muito mais forte/longa do que configurada, e o teste 4 ("ícone em ≤ 0,5 s") passaria enquanto o jogador sofre o efeito empilhado.

**Sugestão:** (a) o motivo real de "não pegar" é só o guarda de `DoContusion` (`IsAlive && DamageCoeff > 0`, `:4176`). Trocar o retry por: **chamar uma única vez, e só quando o guarda estiver verdadeiro** (`ahc.IsAlive` — **TODO confirmar** se `DamageCoeff` é público em `ActiveHealthController`; se não for, usar `p.HealthController.IsAlive` + o fato de `ToggleDowned(false)` já tê-lo restaurado). (b) Depois de chamar, `Tick` **só verifica**, nunca reaplica; a janela de confirmação passa de 0,5 s para **1,0 s a partir da chamada** (cobre o atraso de 0,1 s + folga). (c) Se não confirmar em 1,0 s: `LogError` e **uma** reaplicação única (flag `_retried`), nunca por frame. (d) Atualizar a §7 (item "Duração total") e o teste 4: conferir no log que existe **um** efeito (`FindActiveEffects<GInterface352>(Head).Count() == 1`) logo após a confirmação.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aplicado: uma única chamada `ApplyNative(…, Wake)` e confirmação pelo medidor (`HasKind`/`HasPendingTicket`), no máximo 3 tentativas e nunca empilha — `TraumaWakeConcussion.cs`.

---

### PA-01-02 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Aplicado em 2026-11-12 (com decisão do usuário)

**Blur "garantido" depende da curva/duração do `FastBlur.Hit` (0,5 s, auto-desliga)**

**Problema:** O requisito do usuário é "garantido, sem hipótese" (visão embaçada ao acordar e antes de apagar). A spec o resolve com `Hit(1f)`+`Update()` e declara a curva "não legível" (§7, TODO). Do `FastBlur.cs` dá para provar que isso **não** garante o que promete:
- `Hit` arma `float_0 = _hitTime` (padrão **0,5 s**) e a curva `_hitCurve` ([FastBlur.cs:37,75-84](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L75)); quando `num >= 1`, `Update` faz `base.enabled = false` ([:111-114](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L111)). Ou seja: o blur do despertar dura ~0,5 s, **menos** que o véu de 1 s (`Wake Blur Seconds`) — na 2ª metade o véu clareia sem blur algum (só o motion blur da concussão).
- Se `_hitCurve` começa em 0 (pulso que sobe), o **primeiro quadro visível** não está embaçado — contradiz "o 1º quadro não-preto já embaçado" (§1, §6).
- Na entrada: `Hit(1f)` dura 0,5 s e some; com `Blackout Blur Lead Seconds` > 0,5 (faixa vai até 2) há um **intervalo de visão limpa** antes de o FIKA chamar `Die()`, e mesmo com 0,5 o blur termina exatamente quando o `Die` começa (a curva da morte parte do zero).

**Por que importa:** o critério 1 do usuário (o único que ele pediu como garantido) fica na mão de dados do prefab que a spec admite não ter lido.

**Sugestão:** parar de depender das curvas e **dirigir o valor diretamente**. `_value` é campo serializado **com nome real** (não ofuscado — [FastBlur.cs:20](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L20)), usado em `OnRenderImageImpl` ([:132-146](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L132)); o `Update` do jogo o sobrescreve, mas um `LateUpdate` nosso roda **depois** e o valor que vale é o último. Plano: (a) `TraumaWakeEffects` cria `FieldRef/AccessTools.Field(typeof(FastBlur), "_value")` uma vez; (b) um `LateUpdate` do Plugin (hoje não existe — adicionar, barato: sai na 1ª linha se `!HasBlurDrive`) escreve `_value` conforme perfil e mantém `fb.enabled = true` (o jogo o desliga em `num>=1`); perfil do despertar `1 → 0` em `Wake Blur Seconds`, **do primeiro quadro**; perfil da entrada: sobe até 1 durante o lead e **entrega** ao FIKA, que chama `Die()` (nesse ponto desligar o drive e deixar o jogo seguir). (c) Mantém o véu como proteção do 1º quadro. (d) Cancelamento (`DownedPending` cancelado, `ResetAll`): desligar o drive e, se o jogo não vai fazer, `fb.Reset(); fb.enabled = false`. (e) Fallback: se o campo `_value` não for encontrado, `LogError` único e cair no `Hit(1f)` atual. Teste 3 passa a validar o perfil (gravar tela). Se preferir manter `Hit/Die`, o mínimo aceitável é `Hit(1f)` **seguido de `Die()` na entrada** (o `Die` do FIKA depois vira no-op porque `bool_0` já é true — [FastBlur.cs:88](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L88)) e extrair `_hitCurve`/`_hitTime` do prefab com UnityPy **antes** do `/code-mod`.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: decisão do usuário, ver Resolução

**Resolução:** Decisão do usuário (2026-11-12): o embaçado ao acordar **não** usa o `FastBlur` do jogo; é a mesma concussão visual do ICM (shader do 030), sem zunido. O véu preto e o `FastBlur` do despertar saíram da spec. A visão limpa dos ~0,1 s antes de a fonte nascer é coberta por uma ponte no medidor (o ticket `Wake` já vale como concussão) — `ConcussionShockMeter.Tick`. O embaçado ANTES de apagar (lead de blur na entrada) **não foi implementado** e segue aberto.

---

### PA-01-03 · B — Edge Case · 🟡 Importante · ✅ Aplicado em 2026-11-12

**Revive de aliado durante o desmaio ICM: concussão no momento errado e nenhuma no wake final**

**Problema:** O desmaio ICM chama `ToggleDowned(true)`, então o FIKA replica o jogador como caído e o aliado pode reanimá-lo (`RevivedPlayerPacket.Execute` → `ToggleDowned(false)`, [RevivedPlayerPacket.cs:25-27](../../../../references/fika-plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs#L25)). O `FikaRevivePatch` do ICM só consome o desfibrilador (`FikaRevivePatch.cs:87-115`) e **não mexe** em `IsFainted`/`BlackoutTimers`. Consequência com a spec: o Postfix dispara `BeginWake` **no revive** (concussão + véu) enquanto o ICM ainda considera o jogador desmaiado (input travado, áudio abafado, prone forçado); quando o timer vence, `WakeLocalPlayer` chama `ToggleDowned(false)` de novo, que dá early-return ("already") — `__state` é `false`, **não há segundo `BeginWake`**.

**Por que importa:** os 15 s de concussão começam enquanto o jogador ainda está travado e são gastos em parte antes de ele poder agir; o véu clareia sobre uma tela ainda "morta". O "acordar" real, que é o que o usuário quer sentir, não recebe efeito.

**Sugestão:** ligar o efeito ao **despertar do ICM**, não ao evento do FIKA, quando os dois divergem. (a) No Postfix: `if (TraumaState.IsFainted) return;` (o ICM ainda manda; o efeito vem no wake dele). (b) Em `WakeLocalPlayer`, capturar `bool wasDowned = fikaPlayer != null && fikaPlayer.Downed;` **antes** de `ToggleDowned(false)`; se `fikaPlayer == null || !wasDowned` chamar `TraumaWakeEffects.BeginWake` direto (o Postfix não vai rodar). `IsFainted` já é `false` nesse ponto (`Plugin.cs:679`), então o Postfix normal (queda real sem ICM, `IsFainted == false`) continua cobrindo o revive de caído real. (c) Registrar o cenário no teste 4 ("revive de aliado durante o desmaio").

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceito (usuário, 2026-11-12) e aplicado: Postfix em `FikaPlayer.ToggleDowned` (`FikaDownedPatches.cs`) concussiona só quando o jogador local deixa de estar caído **e** o ICM não está no controle (`IsFainted`/`BlackoutTimers`); o desmaio do ICM concussiona no despertar dele (`WakeLocalPlayer`). `Begin` é idempotente.

---

### PA-01-04 · A — Gap · 🟡 Importante · ✅ Aplicado em 2026-11-12

**Onde o `Tick` roda não está especificado — `Update` tem early-returns**

**Problema:** A §4/§8 dizem "`TraumaWakeEffects.Tick(Time.time)` a cada frame no Plugin.Update", mas o stub da §5 não mostra o ponto, e o `Update` do V5 tem saídas antecipadas: desmaio/mod desligado ([TRLImmersiveCombatMedicinePlugin.cs:597-612](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L597)) e `gameWorld/MainPlayer == null` (`:615`). Colocar o `Tick` no fim do método (onde cai naturalmente) o deixa sem rodar nesses casos.

**Por que importa:** desligar o mod/desmaio no F12 durante o véu (ou o `MainPlayer` ficar nulo num transit) deixa o véu **preto de tela cheia preso** ou a verificação da concussão congelada. É o mesmo tipo de falha que o CR-01-02 do item 028 já corrigiu para `TraumaBotDaze`.

**Sugestão:** especificar no stub: `TraumaWakeEffects.Tick(Time.time);` como **primeira linha do `Update`** (antes do bloco `IsFikaInstalled`), contador-gated (`if (!HasPending) return;` dentro do `Tick`, custo zero fora do efeito). No ramo `!ConfigMasterEnabled || !ConfigBlackoutEnabled`, chamar também `TraumaWakeEffects.ResetAll()` quando `HasPending` (desligar o mod limpa véu e drive de blur). Se o PA-01-02 for aceito, o mesmo vale para o `LateUpdate`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aplicado: o `Tick` do despertar roda no topo do `Update` (antes dos early-returns), com custo zero fora do efeito.

---

### PA-01-05 · B — Edge Case · 🟡 Importante · ✅ Aplicado em 2026-11-12

**`ToggleDowned(true)` adiado: sem guarda de vida/estado e blur sem limpeza no cancelamento**

**Problema:** No stub (§5, bloco do `Update`), quando `DownedPendingAt` vence o código chama `fikaPlayer.ToggleDowned(true)` sem checar nada. Em 0,5–2 s o jogador pode ter morrido (fogo, queda, sangramento fora do bloqueio de combate — a própria §7 admite que dano ambiental não é bloqueado) ou já ter sido derrubado pelo FIKA (queda real em `ClientHealthController.cs:171`). `ToggleDowned(true)` em jogador morto chama `SetDamageCoeff(0)`, cria `Bleedout` e `DeathFade` sobre um cadáver; em jogador já caído apenas loga "already" (inofensivo). Além disso, o cancelamento pelo `WakeLocalPlayer` ("nada a desfazer") deixa o blur do `Hit` ligado se o PA-01-02 for resolvido com `Die()`/drive.

**Por que importa:** hoje a janela é de 1 frame; com lead de até 2 s a chance de cair nesse estado deixa de ser desprezível.

**Sugestão:** (a) no disparo adiado: `if (!gameWorld.MainPlayer.HealthController.IsAlive) { DownedPending = false; return-equivalente }` e `if (fikaPlayer.Downed) { DownedPending = false; }` (não chama de novo). (b) No cancelamento do `WakeLocalPlayer`, chamar `TraumaWakeEffects.CancelFaintVisuals()` (desliga o drive/`Reset()` do blur). (c) Registrar na §7 que, no lead, os peers ainda veem o jogador em pé (o `DownedSyncPacket` sai no `ToggleDowned`, `FikaPlayer.cs:680-682`), enquanto os bots já o ignoram (`FaintedPlayerIds`).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: adiado, ver Resolução

**Resolução:** Aplicado junto com o lead de 1 s pedido pelo usuário: `ToggleDowned(true)` adiado com guarda de vivo/não caído e cancelamento no despertar (`TRLImmersiveCombatMedicinePlugin.Update`, `EnterDowned`).

---

### PA-01-06 · B — Edge Case · 🟢 Menor · ✅ Aplicado em 2026-11-12 (com decisão do usuário)

**O silenciador também engole as falas `OnAgony` do próprio ICM enquanto desmaiado**

**Problema:** O Prefix em `PhraseSpeakerClass.Play` filtra por `trigger == OnAgony` + falante local + desmaiado/caído, **sem distinguir quem chamou**. O ICM também toca `OnAgony` pelo mesmo método (`TraumaVoice.cs:42,74,94`; `TraumaFallCycleConsumer.cs:170-175`, que cita "OnAgony de um inconsciente (replicado aos peers)"), e usa o retorno `== null` como "não tocou" (`TraumaVoice.cs:74`). O Prefix devolve `false` com `__result` nulo, então o ICM interpreta como "falha" (não consome o canal anti-spam) — seguro, mas silencioso.

**Por que importa:** não é bug (o usuário pediu silêncio total no desmaio/caído e aceitou perder a pista sonora), mas é um efeito colateral não declarado e um dos "gritos" da queda executada deixa de ser replicado.

**Sugestão:** documentar na §7 ("o silenciador cobre **todo** `OnAgony` do jogador local enquanto `IsFainted`/`Downed`, inclusive o do ICM") e acrescentar ao teste 2: "cair com perna/braço zerado e logo desmaiar: nenhuma fala `OnAgony`; ao acordar, fala de dor volta". Sem mudança de código.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: decisão do usuário, ver Resolução

**Resolução:** Decisão do usuário (2026-11-12), mais ampla que a sugestão: desmaiado ou caído **não fala nada** (qualquer fala, jogador e bots), não só `OnAgony`. Aplicado em `DownedVoicePatch.cs` (Prefix em `PhraseSpeakerClass.Play`; morto não é silenciado) + opção `Silence Downed Voice`.

---

### PA-01-07 · A — Gap · 🟢 Menor · ⏭️ Adiado em 2026-11-12

**Linhas citadas do Plugin/Bleedout não batem com o V5**

**Problema:** A spec cita `Plugin.cs:~619-632, ~672-690` (§0), "início de raid `Plugin.cs:529`" (§9 check 1) e `Bleedout.cs:38,104`. No V5 atual: faixa do desmaio `:636-649`, wake `:676-693`, `TraumaState.ResetAll()` do início de raid em `:560`, `Update` em `:583`; no FIKA, `InvokeRepeating` está em `Bleedout.cs:38` (✓) mas a chamada `Speaker.Play` é a `:111` (`:104` é a declaração de `AgonySFX`). O `BandAidController.cs:1345` (fim de raid) **bate**.

**Por que importa:** evidência da §9 que não confere vale como check sem evidência; quem implementar procura a faixa errada.

**Sugestão:** corrigir as quatro linhas na §0 e no check 1 da §9. Aproveitar para anotar que `Update`/`WakeLocalPlayer` já referenciam `global::Fika.Core...FikaPlayer` direto (`Plugin.cs:642,682`) com FIKA como `SoftDependency` (`:23`) — pré-existente, fora do escopo, mas o ramo "sem FIKA" da spec só é alcançável se o JIT passar; manter o `BeginWake` direto como está.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: adiado, ver Resolução

**Resolução:** Dívida de documentação: as linhas citadas do texto da spec não foram corrigidas; o código não depende delas.
| 2026-11-12 | Decisões do usuário (02, 03, 06) e aplicação de PA-01-01/02/03/04/06; PA-01-05 e PA-01-07 adiados |
| 2026-11-12 | Lead de 1 s de concussão visual antes de escurecer implementado; PA-01-05 aplicado |
