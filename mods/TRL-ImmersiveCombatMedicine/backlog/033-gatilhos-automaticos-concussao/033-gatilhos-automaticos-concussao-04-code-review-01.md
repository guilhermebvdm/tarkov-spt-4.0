# 033 — Gatilhos automáticos da concussão · Code Review 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [033-gatilhos-automaticos-concussao-01-spec.md](033-gatilhos-automaticos-concussao-01-spec.md)
**Spec técnica:** [033-gatilhos-automaticos-concussao-02-spec-tech.md](033-gatilhos-automaticos-concussao-02-spec-tech.md)
**Asbuild:** [033-gatilhos-automaticos-concussao-05-asbuild.md](033-gatilhos-automaticos-concussao-05-asbuild.md)
**Data:** 2026-11-11

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Escopo desta rodada:** o pacote conjunto 031–034 (medidor, gatilhos, esforço/acúmulo, movimento, áudio, bots) **na v1.19.1** (`modded-V5`), com atenção especial ao que mudou depois da v1.19.0: mergulho (`TraumaPose.PlayDive`), flashbang que nunca desmaia (`EShockKind.Flash`), concussão ao acordar (`TraumaWakeConcussion`) e o bloco do desmaio extraído para `TraumaFaint`. A extração foi comparada linha a linha com o bloco original do `modded-V4/Patches/Trauma/HealthPatches.cs`.

**Memória consultada:** `mods/TRL-ImmersiveCombatMedicine/memory/sessions.md` — snapshot parado em 2026-09-12 (Sessão 13, v1.14.x); nenhuma pendência cobre concussão, medidor ou desmaio. Sem pendência 🔴 que afete esta revisão.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 7 · ⏭️ Rejeitados: 1 · Total: 9 (pendente: CR-01-09)

**Verificado, sem achado:** (a) `TraumaFaint.Start` é fiel ao bloco original (mesmos timers, log, stamina, escada, prone, mira, `SyncFaintStatus`); só ganhou a guarda de reentrada, o `LastFaintAt`, o aviso ao medidor e o `PlayDive`. (b) Os `ConcussionExplosionPatch`/`AdoptContusionPatch`/`DoContusionGuard` seguem AP-02/AP-03/AP-09 (varredura por assinatura, patch na base + `IsYourPlayer`, finalizer limpando a flag). (c) `BreathEffector.Initialize` recria `StaminaLevel` a cada chamada (`BreathEffector.cs:144`), então o embrulho do `ConcussionHandsPatch` **não** empilha. (d) Estado estático: todos os novos tipos têm `ResetAll` ligado ao `TraumaState.ResetAll`. (e) Build: 0 erros, 0 avisos.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟠 Forte | Mergulho forçado às cegas: sem conferir se o estado entrou | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟡 Médio | Concussão do despertar dispara uma sub-concussão de minutos | ⏭️ Rejeitado |
| CR-01-03 | B — Bug latente | 🟡 Médio | Queda grande pode gerar uma concussão por parte do corpo | ✅ Aplicado |
| CR-01-04 | C — Gap vs. pedido | 🟡 Médio | Mergulho não cobre todos os caminhos que deitam o personagem | ✅ Aplicado |
| CR-01-05 | B — Bug latente | 🟡 Médio | Flashbang reconhecida por `Blindness.z`; o jogo usa `Blindness.y` | ✅ Aplicado |
| CR-01-06 | B — Bug latente | 🟢 Menor | Bloqueio de desmaio por esforço só vale enquanto a flashbang está viva | ✅ Aplicado |
| CR-01-07 | B — Bug latente | 🟢 Menor | Golpe na cabeça é ignorado durante a graça pós-despertar; explosão e queda não | ✅ Aplicado |
| CR-01-08 | F — Melhoria | 🟢 Menor | Alocação por quadro (closure) no abafamento do áudio | ✅ Aplicado |
| CR-01-09 | C — Gap vs. pedido | 🟢 Menor | Concussão do despertar não cobre reanimação por aliado (027) | Pendente |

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

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-11-11

**Mergulho forçado às cegas: sem conferir se o estado entrou**

**Local:** [`modded-V5/Patches/Trauma/TraumaPose.cs:288-312`](../../modded-V5/Patches/Trauma/TraumaPose.cs#L288)

**Problema:** `PlayDive` chama `Play(hash("Run0_Prone"), camada, 0f)` nas camadas 0, 4 e 7 e registra `"[Mergulho] … Run0_Prone forçado"` logo em seguida. O log só prova que a chamada **não lançou exceção**, não que o animador entrou no estado. O estado `Run0_Prone` só é alcançável no controlador vindo de `Sprint` com `Prone=true` e `Direct_Y>0,5`; entrar nele por `Play` direto pode (1) ser ignorado, (2) durar um quadro e voltar para outro estado se a saída depender de `Prone` que ainda não foi propagado, ou (3) deslizar para a frente por movimento de raiz. Nada disso aparece em log.

```csharp
for (int i = 0; i < DiveLayers.Length; i++) _playMethod.Invoke(anim, new object[] { _diveHash, DiveLayers[i], 0f });
TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Mergulho] {why}: Run0_Prone forçado {p.ProfileId}");
```

**Por que importa:** o item depende de teste visual do usuário. Se o mergulho falhar de modo sutil (estalo de 1 quadro), o log diz "ok" e a investigação começa do zero. Também há o risco de `Play` com hash inexistente numa camada.

**Sugestão:** (1) criar a verificação 0,3 s depois: ler o estado atual do animador do jogador e logar `[Mergulho] confirmado` ou `[Mergulho] NÃO confirmado (estado=<hash>)`. Antes de codar, conferir em `AnimationSystem.Types.IAnimator` qual método devolve o estado atual (não citado na spec; **TODO confirmar**). (2) Se a API não existir, logar ao menos `p.MovementContext.IsInPronePose` e a posição após 0,3 s, para provar que o personagem não voltou em pé. (3) Manter o `try/catch` com aviso único.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/TraumaPose.cs` (`PlayDive` agenda a conferência; novos `TickDive`/`VerifyDive`; `CancelAll` limpa a fila) e `TRLImmersiveCombatMedicinePlugin.cs` (`TraumaPose.TickDive` no `Update`). 0,3 s depois do mergulho o log traz `[Mergulho] conferência 0,3 s (<motivo>): deitado=<bool> estado-Run0_Prone=sim/não/n/d`, com aviso explícito se o personagem não estiver deitado. A leitura do estado usa `GetCurrentAnimatorStateInfo(0)` + `IsName` por reflexão (`FastAnimatorProcessorClass.cs:698`); se a API não responder, o campo sai `n/d` e `deitado` continua valendo. Observação: `Play` com hash inexistente é ignorado em silêncio pelo jogo (`FastAnimatorProcessorClass.cs:917-924`), não lança exceção.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ⏭️ Rejeitado em 2026-11-11

**Concussão do despertar dispara uma sub-concussão de minutos**

**Local:** [`ConcussionShockMeter.cs:99`](../../modded-V5/Patches/Trauma/ConcussionShockMeter.cs#L99) e [`ConcussionEffort.cs:64-72`](../../modded-V5/Patches/Trauma/ConcussionEffort.cs#L64)

**Problema:** `Adopt` grava `_episodePeak = Max(_episodePeak, peak)` **antes** de o acúmulo descartar o tipo `Wake`. Quando a fonte `Wake` (pico 0,75) termina, `ConcussionEffort.Tick` vê `peak >= 0.3f` e chama `StartSub` com `SubSeconds()`, e `ArmRecovery` inicia o relógio de recuperação. Cada desmaio passa a ser seguido de 15 s de concussão + vários minutos de sub-concussão (visão dupla esporádica), embora o `Wake` seja declarado "×1 e não conta no acúmulo" (`ConcussionAccumulation.cs:18`).

**Por que importa:** pode ser exatamente o que o usuário quer (desmaio → concussão → repouso), mas **não foi decidido**: nenhum pedido, spec ou review diz que o despertar deve gerar sub-concussão. Se o usuário não quiser, ele vai estranhar a visão dupla esporádica logo depois de acordar.

**Sugestão:** decidir com o usuário. Se não quiser: em `Adopt`, não somar `Wake` em `_episodePeak` (`if (kind != EShockKind.Wake) _episodePeak = ...`), de modo que o fim da fonte `Wake` só encerra o episódio. Se quiser, registrar a decisão na spec 027/034 e no as-build.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[x]` Rejeitar (deferir / aceitar como dívida): manter como está (decisão do usuário)

**Resolução:** Rejeitado — decisão do usuário (2026-11-11): manter como está; a concussão do despertar inicia a sub-concussão normalmente (desmaio → concussão → sub-concussão). Reforço do usuário: a sub-concussão **nunca soma tempo**, só reinicia a contagem (conferido: `StartSub` sobrescreve início e duração).

---

### CR-01-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-11

**Queda grande pode gerar uma concussão por parte do corpo**

**Local:** [`ConcussionTriggers.cs:91-100`](../../modded-V5/Patches/Trauma/ConcussionTriggers.cs#L91)

**Problema:** o gatilho de queda assina `IHealthController.ApplyDamageEvent`, que o jogo dispara **por parte do corpo** (o tratador do jogo tem a assinatura `(EBodyPart bodyPart, float damage, DamageInfoStruct)` — `Player.cs:28340`). Uma queda que fere várias partes com dano individual ≥ `Fall Min Damage` chama `ApplyNative` uma vez por parte. Cada chamada é uma fonte, e as fontes se combinam por produto (`v *= 1 - p`).

**Por que importa:** uma queda pode virar uma concussão bem mais forte do que `0,2 + 0,6·dano/60` prevê, e a segunda fonte ainda mexe no acúmulo (multiplicadores da 2ª/3ª). Não confirmei quantas partes uma queda atinge no 0.16.9, por isso o rótulo é "latente".

**Sugestão:** deduplicar por instante: guardar `_lastFallAt` e ignorar eventos `Fall` a menos de ~0,25 s do anterior, ou usar o maior dano do quadro. Confirmar em jogo: duas linhas `[Choque] queda dano=…` no mesmo instante no log.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/ConcussionTriggers.cs` (`OnDamage`): `_lastFallAt` ignora eventos de queda a menos de 0,25 s do primeiro; zerado no `Unbind`. Fica valendo o primeiro evento do instante (não o de maior dano).

---

### CR-01-04 · C — Gap vs. pedido · 🟡 Médio · ✅ Aplicado em 2026-11-11

**Mergulho não cobre todos os caminhos que deitam o personagem**

**Local:** [`TraumaPose.cs:512-518`](../../modded-V5/Patches/Trauma/TraumaPose.cs#L512), [`MovementPatches.cs:42-45`](../../modded-V5/Patches/Trauma/MovementPatches.cs#L42), [`TraumaPose.cs:358,370`](../../modded-V5/Patches/Trauma/TraumaPose.cs#L358), [`TraumaBotFall.cs:390,441`](../../modded-V5/Patches/Trauma/TraumaBotFall.cs#L390)

**Problema:** o pedido foi "tudo que o ICM faz o personagem pronar". O `PlayDive` entra em: queda das pernas, perna quebrada (uma vez), tropeço do jogador, tropeço de bot **sem** `BotLay`, desmaio (`TraumaFaint.Start`). Ficam de fora: (1) a nova tentativa de prone do 004 (`_pronePending`), que deita depois de um fallback agachado; (2) o reforço de prone durante o desmaio (`MovementPatches.cs:44`); (3) bots que usam `BotLay.IsLay` (`BotStumbleDown`, `BotProneDip`, `TraumaBotFall`). Para bots o mergulho depende de como `BotLay` anima, que não foi investigado.

**Por que importa:** o jogador pode ver um tombo com mergulho e outro (a nova tentativa) sem. Para bots, o pedido pode ou não valer (o usuário falou de "personagem").

**Sugestão:** (1) chamar `PlayDive(p, "queda das pernas (nova tentativa)")` no ramo `if (mc.IsInPronePose)` de `TraumaPose.cs:517`, só para jogador local. (2) Não mexer em `MovementPatches.cs:44` (é reforço, não entrada). (3) Perguntar ao usuário se bots devem mergulhar; se sim, abrir investigação de `BotLay` antes de codar.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada, com uma extensão pedida pelo usuário ("CR-01-04 pode fazer"): os bots também.
**Aplicação:** `modded-V5/Patches/Trauma/TraumaPose.cs`: (1) `PumpPronePending` chama `PlayDive(p, "queda (nova tentativa)")` quando a nova tentativa de prone do 004 dá certo, só para o jogador local; (2) `MovementPatches.cs:44` não foi tocado (é reforço durante o desmaio, não entrada); (3) `BotStumbleDown` e `BotProneDip` chamam `PlayDive` também no caminho `BotLay`. Para bots é **tentativa**: o `BotLay.IsLay` deita via `Mover.DoProne` (`BotLay.cs:46-48`) e não confirmei que `IsInPronePose` já esteja verdadeiro no mesmo quadro; se não estiver, `PlayDive` não faz nada (ele confere `IsInPronePose` antes) e o bot deita como antes. `TraumaBotFall` (retenção do 004 em bot) ficou de fora. O log `[Mergulho] conferência` vale para bots também.

---

### CR-01-05 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-11

**Flashbang reconhecida por `Blindness.z`; o jogo usa `Blindness.y`**

**Local:** [`ConcussionExplosionPatch.cs:59-62`](../../modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs#L59)

**Problema:** o código classifica "flash" com `FragmentsCount <= 0 && MaxExplosionDistance <= 0f && Blindness.z > 0f`. No jogo, `Blindness.z` é a **duração** (`GClass2080.cs:44,57`) e `Blindness.y` é o **raio** (`GClass2085.cs:306`; `ThrowWeapItemClass.cs:88` usa `Blindness.y` para decidir se a granada é "dummy"). Uma granada de luz e som com raio mas duração 0 no template, ou o contrário, seria classificada diferente do critério do próprio jogo.

**Por que importa:** é a regra que impede o desmaio com flashbang; um falso negativo faz a granada voltar a poder causar apagão. Para as 3 granadas conhecidas (Zarya, M7290, PS-12) o critério atual funciona, mas a regra deveria acompanhar o jogo.

**Sugestão:** trocar para `grenadeItem.Blindness.y > 0f || grenadeItem.Blindness.z > 0f`, mantendo `FragmentsCount <= 0 && MaxExplosionDistance <= 0f`. Registrar no log da explosão o tipo escolhido (`tipo=Flash/Acoustic`) para o usuário confirmar o caso real.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs`: critério `FragmentsCount <= 0 && MaxExplosionDistance <= 0 && (Blindness.y > 0 || Blindness.z > 0)`; o log `[Choque] explosao …` passou a trazer `tipo=Flash/Acoustic`.

---

### CR-01-06 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-11-11

**Bloqueio de desmaio por esforço só vale enquanto a flashbang está viva**

**Local:** [`ConcussionEffort.cs:144-147`](../../modded-V5/Patches/Trauma/ConcussionEffort.cs#L144)

**Problema:** `byEffort` exige `!HasKind(Flash)`, mas `_bar` e `_fullSince` continuam evoluindo durante a flashbang (o jogador cego gira bastante). Quando a fonte `Flash` acaba e ainda há outra fonte viva (queda, golpe, despertar), `_fullSince` já passou de `Faint Full Seconds` e o desmaio por esforço dispara na hora.

**Por que importa:** o desmaio vem logo depois da flashbang, o que o usuário vai ler como "flashbang desmaiou". Cenário raro (precisa de outra fonte viva).

**Sugestão:** enquanto `HasKind(Flash)`, manter `_fullSince = -1f` em `UpdateBar` (ou zerar o cronômetro na saída da flash), para a contagem recomeçar do zero.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/ConcussionEffort.cs` (`UpdateBar`): com fonte `Flash` viva, `_fullSince` fica em -1; o cronômetro de barra cheia recomeça do zero quando a flashbang acaba.

---

### CR-01-07 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-11-11

**Golpe na cabeça é ignorado durante a graça pós-despertar; explosão e queda não**

**Local:** [`ConcussionTriggers.cs:51`](../../modded-V5/Patches/Trauma/ConcussionTriggers.cs#L51) × [`ConcussionExplosionPatch.cs:76`](../../modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs#L76)

**Problema:** `OnHeadHit` descarta o golpe se `FaintedPlayerIds.Contains(id)`, e esse conjunto fica preenchido durante os 5 s de graça **depois** do despertar. A explosão e a queda só olham `IsFainted`/`IsDowned`/`BlackoutTimers`. Depois da concussão do despertar (item 027), os 5 s de graça já têm concussão ativa e o jogo bloqueia dano de combate nesse período (`HealthPatches.cs:35-45`), então o golpe nem chegaria; o buraco só aparece para tipos de dano não bloqueados.

**Por que importa:** inconsistência pequena entre gatilhos, difícil de explicar numa investigação.

**Sugestão:** usar o mesmo critério nos três (`TraumaState.IsFainted || BlackoutTimers.ContainsKey(id)`), ou comentar a diferença como intencional.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/ConcussionTriggers.cs` (`OnHeadHit`): critério passou a `BlackoutTimers.ContainsKey(id) || (IsYourPlayer && (IsFainted || IsDowned))`, igual ao da explosão e da queda; a graça de 5 s não bloqueia mais o gatilho de golpe na cabeça.

---

### CR-01-08 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-11-11

**Alocação por quadro (closure) no abafamento do áudio**

**Local:** [`ConcussionAudio.cs:162`](../../modded-V5/Patches/Trauma/ConcussionAudio.cs#L162)

**Problema:** `Drive(mx, _low, 0f, b => Mathf.Min(b, freq))` captura `freq`, então cria um delegate novo a cada quadro enquanto o efeito de áudio existe (os outros dois lambdas não capturam e são cacheados).

**Por que importa:** só roda durante a concussão, mas pode ser minutos de lixo por quadro numa sessão longa.

**Sugestão:** trocar o parâmetro `Func<float,float>` por uma enumeração simples (`Add`/`MinWith`) e um `float arg`, ou calcular `Math.Min` dentro de `Drive` com `if (p == _low)`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `modded-V5/Patches/Trauma/ConcussionAudio.cs`: `Drive(mx, param, delta, ceiling)` recebe o teto como `float` (`PositiveInfinity` = sem teto) em vez de `Func<float,float>`; nenhuma alocação por quadro.

---

### CR-01-09 · C — Gap vs. pedido · 🟢 Menor

**Concussão do despertar não cobre reanimação por aliado (027)**

**Local:** [`TRLImmersiveCombatMedicinePlugin.cs:813`](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L813)

**Problema:** `TraumaWakeConcussion.Begin` só tem uma chamada, no fim de `WakeLocalPlayer`. O despertar por reanimação de aliado (FIKA, `FikaRevivePatch`) não passa por ali e acorda sem concussão. A spec técnica 027 ainda tem os pontos de review 03–07 sem decisão e o item não foi codado.

**Por que importa:** o pedido do usuário foi "ao acordar tem que ter visão toda zuada"; nesse caminho ainda não tem. Já avisado ao usuário, aqui para rastreio.

**Sugestão:** tratar dentro do `/code-mod` do 027, depois de decididos os pontos 03–07: chamar `TraumaWakeConcussion.Begin` também do caminho de revive (jogador local).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Code review 01 criada via `/code-review` (escopo: pacote 031–034 na v1.19.1) |
| 2026-11-11 | Aplicação de 6 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-03, CR-01-05, CR-01-06, CR-01-07, CR-01-08; rejeitado: CR-01-02; pendentes: CR-01-04, CR-01-09. Build de verificação: 0 erros, 0 avisos |
| 2026-11-11 | Aplicação do CR-01-04 via `/apply-code-review` (dive na nova tentativa de prone do jogador e, em tentativa, nos bots com `BotLay`). Pendente: CR-01-09 |
