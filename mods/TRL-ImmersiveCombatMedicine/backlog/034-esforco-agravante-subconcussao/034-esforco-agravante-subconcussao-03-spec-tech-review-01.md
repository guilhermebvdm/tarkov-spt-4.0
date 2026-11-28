# 034 — Esforço, agravante e sub-concussão · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [034-esforco-agravante-subconcussao-02-spec-tech.md](034-esforco-agravante-subconcussao-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 10 · Total: 10

**Conferido e correto na spec (não vira ponto):** `Player.Rotate(Vector2, bool ignoreClamp)` virtual e **sem override em `Player`** (`Player.cs:25861`; os `override void Rotate` achados são de classes de estado de movimento); o mouse humano entra por `Class1728.cs:48` e bots por `BotSteering.cs:81,175`; `Player.Look` é a olhada livre (`Player.cs:25877-25952`); `IsSprintEnabled` (`:24651`), `CurrentStateName` (`:25173`), `EPlayerState.Jump`, `Velocity` (`:24613`), `Pose` (`:24575`, `EPlayerPose.Duck`), `IsInPronePose` (`:24609`); `AddWorkTime` estende o efeito em `Started` (`ActiveHealthController.cs:636-660`); `HealthPatches.cs:78-122` (bloco do desmaio) e `Plugin.cs:689`; `ConcussionShaderView.Tick` com um único `k` (`:70-117`); a contagem de 41 linhas/45 `ConfigEntry` bate com a spec funcional. Conformidade §9: evidências conferidas.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | `BaseLevel` fica velho quando o medidor sai cedo: o episódio nunca termina | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🟡 Importante | O desmaio é detectado com atraso: a sub-concussão começa durante o desmaio | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟡 Importante | "Pico do episódio" usa o nível atenuado (remédio/headset) e pode impedir a sub-concussão | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | O contador de concussões só zera na recuperação: pode ficar preso | ✅ Resolvido |
| PA-01-05 | B — Edge Case | 🟡 Importante | Cada pulso liga/desliga o visual (alocação, guarda de 0,4 s e entrada de 0,3 s) e distorce pulsos curtos | ✅ Resolvido |
| PA-01-06 | B — Edge Case | 🟡 Importante | Jogador **caído** (FIKA) não é tratado como desmaiado | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟡 Importante | Logs exigidos pela spec funcional, teclas de teste e guarda de inventário ausentes dos stubs | ✅ Resolvido |
| PA-01-08 | B — Edge Case | 🟡 Importante | Fim antecipado do efeito nativo derruba a fonte estendida pelo acúmulo | ✅ Resolvido |
| PA-01-09 | A — Gap | 🟢 Menor | `ConcussionMeds.IsProtected` não existe na spec do 033; apagão pendente vaza com o desmaio desligado | ✅ Resolvido |
| PA-01-10 | A — Gap | 🟢 Menor | Detecção da "3ª recém-contada" por igualdade de `float` é frágil | ✅ Resolvido |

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

**`BaseLevel` fica velho quando o medidor sai cedo: o episódio nunca termina**

**Problema:** A §5 acrescenta ao medidor do 033 `BaseLevel = MaxOf(1−v, 1−h, 1−m)` "depois do cálculo do total". Mas o `Tick` do 033 tem um **retorno antecipado** (`if (_sources.Count == 0 && _tickets.Count == 0) { VisualLevel = … = 0f; return; }`) que zera só os quatro níveis. Quando a última fonte sai **fora do Tick** — `Remove(native)` no evento residual, `OnFaintStarted` ou `ResetAll` — o `Tick` seguinte cai nesse retorno e `BaseLevel` fica com o último valor (> 0). Em `ConcussionEffort.Tick` (`if (_episode && baseLevel <= 0.001f && LiveSourceCount == 0)`) o episódio **nunca encerra**: a sub-concussão não começa, `Extra` e o agravante seguem ligados e o desmaio por esforço continua armado.

**Por que importa:** quebra o fluxo central do item (concussão → sub-concussão) no caminho mais comum (a fonte some pelo evento residual do próprio jogo).

**Sugestão:** zerar `BaseLevel` **junto** com os outros níveis em todo caminho: no retorno antecipado do `Tick`, em `OnFaintStarted` e em `ResetAll` (stub da §5, bloco "acréscimos do 034"). Para não depender de ordem, derivar o fim do episódio **só** de `LiveSourceCount == 0` (a contagem de fontes), e usar `BaseLevel` apenas para o pico (ver PA-01-03).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `BaseLevel` zerado no retorno antecipado, no cálculo normal, em `OnFaintStarted` e em `ResetAll`; o fim do episódio passa a vir de `LiveSourceCount == 0`. Spec técnica §1.5 e §5 (medidor).

---

### PA-01-02 · C — Erro de Lógica · 🟡 Importante — ✅ Resolvido em 2026-11-11

**O desmaio é detectado com atraso: a sub-concussão começa durante o desmaio**

**Problema:** `ConcussionEffort.Tick` detecta o desmaio pela **borda** de `TraumaState.IsFainted` (`if (fainted && !_wasFainted) OnFaintStarted()`), e só aí marca `_clearedByFaint`. Mas `TraumaFaint.Start` chama `ConcussionShockMeter.OnFaintStarted()` (033), que **limpa as fontes na hora**; `IsFainted` é uma flag que o `Plugin` atualiza no seu laço (`Plugin.cs:~700-770`), ou seja, pode demorar quadros. No `Tick` seguinte o episódio já vê `LiveSourceCount == 0`, `_clearedByFaint` ainda é `false`, e a sub-concussão **começa** (contra o critério "não começa quando o desmaio limpa o choque"). Pior: `_faintProtUntil = float.MaxValue` só é desarmado na borda de volta; se essa borda for perdida, o desmaio por esforço e o apagão ficam bloqueados até o fim da raid.

**Por que importa:** pulsos e recaída durante o desmaio e depois do despertar; proteção infinita.

**Sugestão:** chamar `ConcussionEffort.OnFaintStarted()` **diretamente** de `TraumaFaint.Start` (e de `ConcussionShockMeter.OnFaintStarted`), antes de limpar as fontes; manter a borda de `IsFainted` só para o **despertar** (`_faintProtUntil = now + FaintProtectionSeconds`). Em vez de `float.MaxValue`, usar `_faintProtUntil = now + 3600f` enquanto desmaiado (limite de segurança) e o `ResetAll` zera.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `TraumaFaint.Start` → `Meter.OnFaintStarted` → `ConcussionEffort.OnFaintStarted()` antes de limpar as fontes; proteção limitada a 1 h enquanto desmaiado e desarmada no acordar. Spec técnica §1.4 e §5.

---

### PA-01-03 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**"Pico do episódio" usa o nível atenuado (remédio/headset) e pode impedir a sub-concussão**

**Problema:** A §1.5 e o stub usam `_episodePeak = max(_episodePeak, BaseLevel)`. `BaseLevel` já inclui a **máscara de estimulante** (−60%), a atenuação de analgésico (−28%/−25%) e a redução do headset (o maior dos canais, mas ainda com máscara). A spec funcional manda comparar o **pico da concussão** (≥ 0,3). Uma concussão forte (pico 0,6) sob estimulante rende `BaseLevel ≈ 0,24` e **não** inicia a sub-concussão, o oposto do que a regra de remédios pretende (o remédio protege *durante* a contagem, não a impede de existir).

**Por que importa:** estimulante antes de uma granada eliminaria a sub-concussão e o acúmulo.

**Sugestão:** o medidor guarda `EpisodePeak = max(Source.Peak)` das fontes **antes** de máscara/atenuação (acumulado no `Adopt` e zerado quando o episódio acaba); `ConcussionEffort` usa esse valor para o corte de 0,3 e para a duração. `BaseLevel` continua só para o limiar do desmaio por esforço (o que o jogador sente).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `EpisodePeak` = maior `Source.Peak` antes de máscara/atenuação/multiplicadores (`TakeEpisodePeak`); `BaseLevel` só para o limiar do desmaio. Spec técnica §1.5 e §5.

---

### PA-01-04 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**O contador de concussões só zera na recuperação: pode ficar preso**

**Problema:** `ConcussionAccumulation.Count` volta a 0 apenas em `Recovered()`, chamado no fim da contagem da sub-concussão. Se a sub-concussão **não começa** (desmaio que limpou o choque e concussão de despertar com pico < 0,3; `Subconcussion Enabled` desligado; concussão com pico < 0,3 depois de uma contada), nenhum caminho zera o contador: a próxima concussão da raid conta como 2ª ou 3ª sem ter havido "tempo sem esforço".

**Por que importa:** com a sub-concussão desligada, o acúmulo vira permanente na raid (cada concussão fica mais forte para sempre).

**Sugestão:** o acúmulo tem **timer próprio de recuperação**: ao fim de cada episódio (qualquer causa) arma `RecoveryAt = now + SubSeconds()`; o timer é cancelado e rearmado a cada novo episódio contado e **zera `Count`** quando vence sem recaída, valha ou não a sub-concussão. A sub-concussão e o timer usam o mesmo prazo (o "recuperado" da spec funcional é esse evento).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Timer de recuperação no acúmulo (`ArmRecovery`/`CancelRecovery`/`Tick`) independente de a sub-concussão existir. Spec técnica §1.5 e §5.

---

### PA-01-05 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Cada pulso liga/desliga o visual (alocação, guarda de 0,4 s e entrada de 0,3 s) e distorce pulsos curtos**

**Problema:** O stub do protótipo faz `View.Tick` só quando `k + pulseK + warn > 0` e `View.End()` caso contrário (`ConcussionPrototype.cs:~98-113`). Um pulso de 1 s causa `Begin()` (aloca material e buffer) e `End()`. Além disso, o `Attach` aplica `_fadeInStart` e `FadeInSeconds` (0,3 s) ao `k` (`ConcussionShaderView.cs:~99`) e a guarda de transição (0,4 s) pode suspender o visual; com pulso de 1 s, sobra ~0,6 s de efeito e a entrada do pulso (0,33 s) soma à do view.

**Por que importa:** pulsos mais curtos e mais fracos que o configurado (o critério pede duração de 1 a 5 s), alocação a cada ~40–120 s e risco de piscada na primeira renderização.

**Sugestão:** o `ConcussionEffort` expõe `NextPulseAt` e o protótipo **pré-anexa** o view 0,6 s antes do pulso e só desanexa 1 s depois do fim (reusa o mesmo material); `pulseK` **não** passa pela entrada de 0,3 s do view (tem envelope próprio) — aplicar o `FadeIn` somente a `k`. A guarda de transição continua valendo (pulso suspenso = pulso perdido, sem fila).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** O 030 pré-anexa o view 0,6 s antes do pulso e o desanexa 1 s depois (`NextPulseAt`/`PulseEndAt`); o FadeIn de 0,3 s vale só para `k`. Spec técnica §1.5 e §5.

---

### PA-01-06 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Jogador caído (FIKA) não é tratado como desmaiado**

**Problema:** A spec funcional trata "desmaio, queda real (FIKA) ou morte" como encerramento. A §1/§5 só testa `TraumaState.IsFainted` e `IsAlive`. O `ConcussionPrototype` já considera `FikaPlayer.Downed` em `CanRun` (`ConcussionPrototype.cs:207-210`, propriedade `Downed`), mas o `ConcussionEffort` não.

**Por que importa:** caído, a barra sobe, o desmaio por esforço/apagão podem chamar `TraumaFaint.Start` num jogador já caído e os pulsos aparecem na tela de "caído".

**Sugestão:** usar o mesmo critério `ConcussionPrototype.CanRun(me)` (extraído para helper público, `PlayerState.IsActive(me)`) no começo de `Tick`: caído = igual a desmaiado (chama `OnFaintStarted`, sem sub nova, barra 0, sem `TraumaFaint.Start`). No acordar/levantar a proteção de 60 s vale do mesmo modo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `PlayerGate.IsActive` (vivo, não desmaiado, não caído) extraído de `ConcussionPrototype.CanRun` e usado no `Tick`; caído = desmaiado. Spec técnica §1.4, §4 e §5.

---

### PA-01-07 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Logs exigidos pela spec funcional, teclas de teste e guarda de inventário ausentes dos stubs**

**Problema:** A spec funcional exige log **por segundo** (barra, entradas, acréscimo, estado, próximo pulso), log do aviso (cruzar 70%), da taxa de subida e da velocidade média de giro; o stub só registra início da sub-concussão, recaída e recuperado. As teclas de teste (`TestFillBar`, `TestStartSub`) existem como métodos, mas **nenhum** código as liga ao `Plugin.Update` (`IsDown()` + `GUIUtility.keyboardControl`, como a tecla do 029). A spec funcional diz que com inventário/menu aberto o giro não conta, e o stub não tem a guarda (`Player.IsInventoryOpened`, `Player.cs:24940`).

**Por que importa:** os critérios 1, 3, 4, 5 e "Teclas de teste" são verificados pelo log e pela tecla; sem eles ficam não verificáveis.

**Sugestão:** acrescentar um `LogSecond(now)` (uma vez por segundo, só com algo ativo) com os campos citados e `LogOnce` para o cruzamento de 70%, e ligar as duas teclas em `Plugin.Update` junto com a tecla do 029 (`ConfigEntry<KeyboardShortcut>`; inertes sem tecla). No `Postfix` de `Rotate`, descartar o delta se `__instance.IsInventoryOpened`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `LogSecond`, log do aviso, `PollTestKeys` e guarda `IsInventoryOpened` no Postfix de `Rotate`. Spec técnica §5 e §8.

---

### PA-01-08 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Fim antecipado do efeito nativo derruba a fonte estendida pelo acúmulo**

**Problema:** O 033 (`RemoveContusionPatch`) remove a fonte quando o efeito nativo entra em **residual** (`EffectResidualEvent`, `Player.cs:28661`). Com acúmulo, a fonte dura ×2, e a spec estende o efeito nativo com `AddWorkTime` — mas só vale com estado `Started`; se a extensão falhar (estado anterior, `GClass3008` não alcançável por mudança de versão), o evento residual chega no tempo **original** e a fonte desaparece pela metade. A §7 só cita isso como TODO.

**Por que importa:** a 2ª/3ª concussão voltaria ao tamanho da 1ª sem aviso, e o log do 033 pareceria correto.

**Sugestão:** em `ConcussionShockMeter.Remove(native)`: se `Source.Start + Duration − Time.time > 1 s` **e** a remoção não foi pedida por nós nem por remédio vanilla (flag `ForceResidueByUs`/`MedRemoval`), registrar um aviso único (`[033] efeito nativo terminou antes da fonte`) e **manter** a fonte com `Native = null` até o fim do tempo dela. Incluir esse caso no teste 5 do 034.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `Remove` mantém a fonte quando o efeito nativo termina antes (flags `RemovalByUs` e `VanillaRemoval`), com aviso único; aplicado também na spec técnica do 033. Spec técnica §7.

---

### PA-01-09 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**`ConcussionMeds.IsProtected` não existe na spec do 033; apagão pendente vaza com o desmaio desligado**

**Problema:** O 034 chama `ConcussionMeds.IsProtected(now)`; a spec técnica do 033 só descreve `ProtectedUntil` em prosa. Além disso, em `TryFaint`, `PendingBlackout &= now >= _faintProtUntil` não limpa a flag quando `ConfigBlackoutEnabled` está desligado (proteção vencida): ligar a opção depois dispararia um apagão antigo.

**Por que importa:** só manutenção, mas o `/code-mod` do 033 não criaria o membro.

**Sugestão:** acrescentar à lista de membros de `ConcussionMeds` (033 §5) `static bool IsProtected(float now)` e `static float ProtectedUntil`, e em `TryFaint` limpar `PendingBlackout` sempre que o desmaio estiver bloqueado por qualquer motivo (config, desmaiado, caído, proteção).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `ConcussionMeds.IsProtected`/`ProtectedUntil` registrados na spec do 033; `TryFaint` limpa `PendingBlackout` em qualquer bloqueio.

---

### PA-01-10 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**Detecção da "3ª recém-contada" por igualdade de `float` é frágil**

**Problema:** `ConcussionAccumulation.OnNewSource` usa `now == _lastCountedAt` para saber se **esta** fonte acabou de virar a 3ª (apagão uma vez por concussão).

**Por que importa:** funciona por coincidência de atribuição, mas qualquer refatoração (ex.: ler `Time.time` de novo) quebra o sorteio único.

**Sugestão:** usar uma variável local `bool newlyCounted` definida no mesmo `if` que incrementa `Count`, e testar `newlyCounted && Count == 3`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `newlyCounted` local no lugar da igualdade de `float`.
