# 032 — Cambaleio, sprint, tropeção, mãos e atraso da arma · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [032-cambaleio-sprint-tropecao-02-spec-tech.md](032-cambaleio-sprint-tropecao-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 8 · Total: 8

**Conferido e correto na spec (não vira ponto):** `Class1728.cs:40-50` (mapa dos eixos: `axes[0..1]` movimento, `[2..3]` giro, `[4..5]` olhada livre); `Player.Move` virtual sem override em `Player` (`Player.cs:25756`); `MotionEffector` como inércia vanilla (`MotionEffector.cs:12,28,45,147`; `ProceduralWeaponAnimation.cs:222,2245-2250`) e `_headRotationVec` movendo a câmera (`:1893`); `BreathEffector.StaminaLevel`/`Initialize` (`BreathEffector.cs:126,133-145`) e `GClass848.Func_0`; `Player.cs:26669` (`Breath.Physical` atribuído depois); causas de velocidade 1000/1001/1002 em uso; `CanSprintPatch`, `TraumaPose.CanForcePose` e `TraumaBotDaze.Begin`. Conformidade §9: evidências conferidas.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | A entrada de andar é **digital** (`Math.Sign`): o desvio contínuo vira um passo lateral inteiro | ✅ Resolvido |
| PA-01-02 | B — Edge Case | 🟡 Importante | A retenção dos bots só é solta dentro do `Tick` do jogador, que sai cedo; a tecla de teste de bot pode não mostrar o tropeço | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟡 Importante | O tropeção ignora o ciclo de queda das pernas (004) e quedas pendentes, e não divide o intervalo com elas | ✅ Resolvido |
| PA-01-04 | B — Edge Case | 🟡 Importante | `Bind` roda uma vez por jogador: `LocalMotion`, `LocalMc` e o `Breath` ficam velhos depois de trocar de PWA ou de raid | ✅ Resolvido |
| PA-01-05 | A — Gap | 🟡 Importante | Os logs que os critérios exigem (stamina real × efetiva, desvio, teto, multiplicador, atraso) são só comentários | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 Menor | "Nadando" não existe no EFT 0.16.x: o TODO vira exclusão desnecessária | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟢 Menor | Dois desvios da spec funcional aguardam decisão: giro do corpo e "ADS 100%" | ✅ Resolvido |
| PA-01-08 | A — Gap | 🟢 Menor | Dependências cruzadas (`PlayerGate` do 034, `ConcussionBotShock` do 033) e risco de colisão da causa 1003 | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador — ✅ Resolvido em 2026-11-11

**A entrada de andar é digital (`Math.Sign`): o desvio contínuo vira um passo lateral inteiro**

**Problema:** O Prefix de `Player.Move` da §5 faz `direction.x += dev` (com `|dev| ≤ 0,3`) e depois normaliza. Mas o estado de movimento em pé quantiza o comando antes de usá-lo: `IdleStateClass.Move` faz `direction.x = Math.Sign(direction.x); direction.y = Math.Sign(direction.y);` e só então `MovementDirection = direction * 0.01f` (`IdleStateClass.cs:92-98`). O eixo `y` é "para frente" (`EnableSprint(… direction.y > 0.1f)`, `Player.IsForwardInputDirection => InputDirection.y > 0`, `Player.cs:24649`). Logo, com `x = 0` e `dev = +0,1`, o jogo lê `x = +1`: o personagem **dispara um strafe completo** em vez de derrapar 10%.

**Por que importa:** o "desvio de até 30% do passo" não existe; o efeito seria um zigue-zague binário, forte e imprevisível, e o critério "desvio entre 0 e o máximo" não se sustenta.

**Sugestão:** tratar o comando como **digital** e modular por **tempo**: a onda `W(t)` (≤ 0,5 Hz) decide o sentido; o strafe é **ligado** quando `|W| ≥ θ`, com `θ = sin((1 − f)·π/2)` e `f = clamp01(A / 0,7)` (`A = MaxLateral × nível × fatorPose`), de modo que a fração do tempo com strafe é ~`f` e o deslocamento lateral médio fica em torno de `A` do passo (com a diagonal a 45°: `f × 0,71`). O Prefix faz `direction.x = Mathf.Clamp(direction.x + sinal, -1f, 1f)` (sem somar valores fracionários e sem normalizar), só com `|direction| ≥ 0,01` (sem comando, sem movimento). O log informa a **fração do tempo com desvio** e o **deslocamento lateral médio** (% do passo) por segundo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Desvio por pulsos de strafe (`StrafeSign`, `θ = sin((1−f)·π/2)`, `f = A/0,7`), `direction.x = Clamp(x + sinal)` sem frações e sem normalizar; log de fração e lateral médio. Spec técnica §0, §1.1, §5; spec funcional alinhada.

---

### PA-01-02 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**A retenção dos bots só é solta dentro do `Tick` do jogador, que sai cedo; a tecla de teste de bot pode não mostrar o tropeço**

**Problema:** `ConcussionMove.Tick` chama `ConcussionBotShock.TickAll(now)` **depois** do retorno antecipado (`!PlayerGate.IsActive(me)` ou modo desligado). Com o jogador desmaiado, caído ou o movimento desligado, os bots em retenção nunca são soltos (ficam deitados). Além disso, `TestKey` aplica `Apply(bot, 1f, 8f, Test)` com 35% de chance de tropeço: o critério "o bot passa pela progressão completa" pode não mostrar o tropeço.

**Por que importa:** bot preso no chão até o fim da raid; teste de bot não confiável.

**Sugestão:** chamar `ConcussionBotShock.TickAll(now)` no **topo** do `Tick` (e também quando `me == null`); `Apply(..., bool forceStumble = false)` com `forceStumble = (kind == Test)` (chance 100% no teste, mantendo o limiar e as guardas).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `ConcussionBotShock.TickAll` no topo do `Tick`; `forceStumble` no teste de bot. Spec técnica §1.6 e §5.

---

### PA-01-03 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**O tropeção ignora o ciclo de queda das pernas (004) e quedas pendentes, e não divide o intervalo com elas**

**Problema:** A spec funcional (corner case "Pernas quebradas…") exige que o tropeção "respeite o mesmo intervalo da queda das pernas e nunca dispare duas quedas ao mesmo tempo". `TryStumble` só chama `CanForcePose`; não consulta `TraumaFallCycleConsumer.IsCycleEngaged(p)` (que a queda do 003/004 usa em `AbsorbIfCycleEngaged`, `TraumaPose.cs:64`) nem a fila de adiados/prone pendente (`MarkPronePending`).

**Por que importa:** dupla queda, ou o tropeço forçando prone no meio da janela de bloqueio do 004.

**Sugestão:** em `TryStumble`: descartar com log `ABSORB (ciclo 004)` se `IsCycleEngaged(me)` ou se houver prone/queda pendente do jogador; registrar **uma marca comum** `TraumaPose.NoteForcedFall(p)` (chamada por `ExecuteFall`, `ExecuteProneOnce` e `StumbleDown`) e exigir `now − TraumaPose.LastForcedFallAt(p) ≥ Stumble Min Interval`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Guarda `IsCycleEngaged`/queda pendente e marca comum `NoteForcedFall`/`LastForcedFallAt` com o intervalo compartilhado. Spec técnica §1.3 e §5.

---

### PA-01-04 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**`Bind` roda uma vez por jogador: `LocalMotion`, `LocalMc` e o `Breath` ficam velhos depois de trocar de PWA ou de raid**

**Problema:** O stub resolve `_me`, `_mc`, `_breath` e `LocalMotion` num `Bind` "1× por jogador". Se o `ProceduralWeaponAnimation` for recriado (nova raid, respawn do controlador) ou o `Player` mudar, `ReferenceEquals(__instance, LocalMotion)` deixa de casar e o atraso/sprint param **sem erro**, ou (pior) o `LocalMc` velho de um objeto destruído é comparado no `CanSprint`.

**Por que importa:** efeitos que somem em silêncio na 2ª raid; só o teste de "3 raids seguidas" revelaria.

**Sugestão:** `Bind(me)` **todo `Tick`** (barato): se `me != _me` ou `me.ProceduralWeaponAnimation != _pwa` ou `me.MovementContext != _mc`, re-resolve e loga uma linha; `ResetState` nula as quatro referências. O dono do `Breath` já é checado na leitura (`Physical`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `Bind(me)` a cada `Tick` (re-resolve `_me`/`_pwa`/`_mc`/`LocalMotion` e loga); `ResetState` nula as referências. Spec técnica §5.

---

### PA-01-05 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Os logs que os critérios exigem são só comentários**

**Problema:** `LogSecond` é um comentário. Os critérios da spec funcional pedem no log: desvio e fração do tempo, teto de velocidade, bloqueio de sprint, **stamina real dos braços antes/depois** e **stamina efetiva vista pelo balanço**, e o atraso da arma. Nada define de onde ler cada valor.

**Por que importa:** os testes 1–3 ficam não verificáveis.

**Sugestão:** especificar o log por segundo (só com `nível > 0`): `nivel`, `fracao-strafe`, `lateral-medio%`, `teto=MaxSpeed×…`, `sprint-cut`, `mao-real=Physical.HandsStamina.NormalValue`, `mao-efetiva=Breath.StaminaLevel.Value`, `lag-mult=LagMultiplier()`, `rot-vel=|MotionReact.RotationVelocity|` (máx. do segundo, graus/s) e `sway=MotionReact.SwayFactors` efetivo. O "atraso angular" do critério é validado por **vídeo + `rot-vel`** (não há leitura direta do atraso da arma no jogo); o critério passa a pedir esse par de evidências.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `LogSecond` especificado (nível, fração do strafe, lateral médio, teto, sprint, `mao-real`, `mao-efetiva`, `lag-mult`, `rot-vel`); o atraso angular é validado por vídeo + `rot-vel`. Spec técnica §5 e §8.

---

### PA-01-06 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**"Nadando" não existe no EFT 0.16.x: o TODO vira exclusão desnecessária**

**Problema:** A §5 deixa `/* TODO confirmar: nadando */` em `Suspended`. Busca em `MovementContext.cs` e `Player.cs` não acha nado nem nível de água; a água do jogo é visual (`WaterController.cs`, `WaterSettings.cs`).

**Por que importa:** exclusão sem alvo e critério da spec funcional ("água") impossível de testar.

**Sugestão:** remover "nadando/água" da exclusão (§1.7, `Suspended`, §8) e da spec funcional (exceções e critério de reduções).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** "Nadando/água" removido da exclusão e da spec funcional. Spec técnica §1.7, §5 e §8.

---

### PA-01-07 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**Dois desvios da spec funcional aguardam decisão: giro do corpo e "ADS 100%"**

**Problema:** A §7 declara (a) que o "giro do corpo: desvio mínimo" não é implementado (qualquer yaw extra muda a direção da câmera e viola "a mira com o mouse nunca é alterada") e (b) que o "ADS 100%" é o mesmo **multiplicador** do quadril (a força absoluta em ADS segue menor, pois o jogo já a reduz). A spec funcional ainda diz o contrário nos dois pontos.

**Por que importa:** o `/code-review` compararia o código com um texto desatualizado.

**Sugestão:** atualizar a spec funcional: remover o item "Giro do corpo" e acrescentar a nota do multiplicador em ADS (e o novo texto do desvio por pulsos de strafe, PA-01-01).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** **Decisão delegada ao assistente:** giro do corpo removido da spec funcional; ADS = mesmo multiplicador do quadril (registrado nas duas specs).

---

### PA-01-08 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**Dependências cruzadas e risco de colisão da causa 1003**

**Problema:** `ConcussionMove.Tick` usa `PlayerGate.IsActive` (criado na spec do 034) e `ConcussionBotShock` (spec do 033); a §4 não lista essas dependências. A causa `(Player.ESpeedLimit)1003` é livre **no ICM**, mas outro mod poderia usá-la.

**Por que importa:** ordem de implementação e uma colisão silenciosa de limite de velocidade.

**Sugestão:** listar as dependências no cabeçalho e no checklist (implementar 033 → 034 → 032) e registrar no log de início de raid a causa em uso; se o limite com a causa 1003 já existir de outro dono (`SpeedLimits.ContainsKey(1003)` antes do primeiro `Add`), logar aviso e usar 1004.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Ordem 033 → 034 → 032 e dependências no cabeçalho; causa 1004 de reserva se a 1003 tiver outro dono. Spec técnica §1/§5.
