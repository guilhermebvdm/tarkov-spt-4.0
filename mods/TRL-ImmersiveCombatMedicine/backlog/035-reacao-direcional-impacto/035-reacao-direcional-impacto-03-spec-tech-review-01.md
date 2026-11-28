# 035 — Reação direcional ao impacto · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [035-reacao-direcional-impacto-02-spec-tech.md](035-reacao-direcional-impacto-02-spec-tech.md)
**Data:** 2026-11-12

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot de 2026-09-12 (Sessão 13) do `memory/sessions.md`; pendências que afetam: nenhuma aberta de concussão; a lição P-13.3 (mãos do ICM frágeis) foi usada no PA-01-09. **Docs técnicos:** `spt-antipatterns.md` (AP-01 a AP-11 conferidos contra a §9). **Leituras novas no Assembly nesta review:** `BallisticsCalculator.cs:161-170`, `IdleStateClass.cs:137-143`, `Player.cs:24595-24603,26000-26011`, `MovementContext.cs:1181-1232`, `DamageInfoStruct.cs:9-60,97-140`; e o log do usuário (calibração de `Rotate`).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 11 · Total: 11

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | O nível "forte" dispara com UM chumbo de escopeta | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🟡 Importante | O giro por `Player.Rotate` tem unidade desconhecida (o log mostra que não são graus) | ✅ Resolvido |
| PA-01-03 | C — Erro de Lógica | 🟡 Importante | Sprint forçado por API não canônica (`MovementContext.EnableSprint` em vez de `Player.EnableSprint`) | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | A classe de blindagem não tem fonte definida (placa × colete) nem cache seguro | ✅ Resolvido |
| PA-01-05 | A — Gap | 🟡 Importante | Os passos laterais do nível fraco não têm duração nem implementação definidas | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟡 Importante | O F12 da spec técnica não cobre o que a spec funcional exige | ✅ Resolvido |
| PA-01-07 | B — Edge Case | 🟡 Importante | Desmaio no mesmo golpe e empate de camadas BigBrain no bot | ✅ Resolvido |
| PA-01-08 | B — Edge Case | 🟡 Importante | O mergulho pode ser recusado silenciosamente (`CanProne`) no fim da corrida | ✅ Resolvido |
| PA-01-09 | A — Gap | 🟡 Importante | "Sequência de mãos do ICM" é um TODO sem dono; há um sinal canônico para cura vanilla | ✅ Resolvido |
| PA-01-10 | C — Erro de Lógica | 🟢 Menor | Linha citada errada e erros nos stubs | ✅ Resolvido |
| PA-01-11 | A — Gap | 🟢 Menor | Verificações de FIKA client e de custo que devem virar passos do checklist | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-11-12

**O nível "forte" dispara com UM chumbo de escopeta**

**Problema:** a §1 item 2 marca `Strong = shotgun || energia ≥ 3000 J` para **toda** munição de escopeta, inclusive chumbo (`ammoType=="buckshot"`). No stub `ImpactReaction.Score`, `tier.Strong` dá `baseScore = 3.0f` (= nível forte, corte 2,0) **para cada golpe**. Mas a spec funcional diz que, nos **chumbos**, o nível vem de **quantos chumbos acertaram** (de longe poucos → fraco). O jogo cria os chumbos como uma lista com o mesmo `fireIndex` (`BallisticsCalculator.CreateMultiProjectileShot`, [BallisticsCalculator.cs:161-170](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Ballistics/BallisticsCalculator.cs#L161): `int fireIndex = int_0++;` e um `CreateShot` por chumbo). Como a reação do **primeiro** chumbo já usa o score 3,0, o contador de chumbos nunca baixa o nível: um único chumbo a 100 m já derruba (mergulho).

**Por que importa:** é o comportamento oposto ao decidido pelo usuário ("a distância afeta só os chumbos"; "contar os chumbos") e o pior caso de frustração em PvP (qualquer chumbo perdido derruba). Se o stub for implementado como está, o bug é garantido.

**Sugestão:** separar três caminhos em `ImpactTiers`/`Score`: (a) **chumbo** (`Pellet`): `score = 0,8 + 0,6 × (chumbos do mesmo FireIndex − 1)`, teto 3,0, e **nunca** usar `Strong` (escopeta) como base; o primeiro chumbo começa em 0,8 (fraco) e os seguintes só elevam (`Upgrade`); os cortes de chumbos vêm de `Pellets For Medium/Strong` (§3) em vez de números soltos no código; (b) **balote/bala única de escopeta** e **energia ≥ 3000 J**: `Strong` = 3,0; (c) demais: tabela região × munição. Trocar `AmmoTier { Strong, Pellet }` por `AmmoKind { Common, Heavy, Slug, Pellet }` e escrever o stub de `Score` com `switch (kind)`. Remover o termo morto `(firstScore - 0.8f) * 0f` de `PelletScore`.

**Decisão:** `[x]` Aceitar sugestão — usuário aprovou ("vamos testar").

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") em 2026-11-12.

---

### PA-01-02 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-12

**O giro por `Player.Rotate` tem unidade desconhecida (o log mostra que não são graus)**

**Problema:** a §5 faz o giro com "`me.Rotate(delta, true)`" e a spec funcional exige giro de **até 90° proporcional**. O próprio log do 034 mede o giro comandado (soma dos deltas de `Rotate`) ao lado da rotação real do jogador: `giro=68°/s (Rotation=29°/s)`, `41°/s (Rotation=12°/s)`, `105°/s (Rotation=39°/s)` (log do usuário, sessão 1.20.x). A razão fica entre ~0,3 e ~0,43 e **varia** (depende da sensibilidade/estado), então o delta de `Rotate` **não é em graus** e não é estável (e `EffortRotatePatch.cs:25` já registra "unidade a confirmar"). Um giro por `Rotate` não termina no ângulo pedido.

**Por que importa:** o corpo não ficaria "de frente para a direção do empurrão" (critério central da sequência), e o erro varia por jogador.

**Sugestão:** girar escrevendo a **rotação** diretamente: `Player.Rotation` tem setter canônico ([Player.cs:24595-24603](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24595) → `MovementContext.Rotation = value`). No `Tick` da fase `Turn`: `Vector2 r = me.Rotation; r.x = Mathf.MoveTowardsAngle(r.x, targetYaw, TurnSpeed * dt); me.Rotation = r;` com `targetYaw` calculado **uma vez** no `Begin` a partir da direção da inércia (`atan2` do vetor `push` em relação ao norte do jogo) e limitado a ±90° do yaw inicial. **TODO confirmar** o eixo (`Rotation.x` = yaw) lendo `MovementContext.Rotation`/`Yaw` na implementação. Atualizar o stub da §5 e remover "me.Rotate(delta, true)"; o reentry-guard do `Rotate` (AP-07) deixa de ser necessário para o giro.

**Decisão:** `[x]` Caminho alternativo — usuário: o giro não pode depender da sensibilidade do mouse; resolvido com `Player.Rotation` absoluto (yaw em graus), sem delta de mouse.

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-03 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-12

**Sprint forçado por API não canônica (`MovementContext.EnableSprint` em vez de `Player.EnableSprint`)**

**Problema:** a §0/§5 liga o sprint com `MovementContext.EnableSprint(true)` ([MovementContext.cs:2783](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2783)). O caminho de entrada do jogo é outro: `Player.EnableSprint(bool)` ([Player.cs:26000-26004](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26000)) → `CurrentManagedState.EnableSprint(enable)` → `IdleStateClass.EnableSprint` ([IdleStateClass.cs:137-143](../../../../references/eft-decompiled/Assembly-CSharp/IdleStateClass.cs#L137): `Bool_0 = enable && MovementContext.CanSprint`). É o **flag do estado** (`Bool_0`) que a lógica de movimento lê; ligar só o `Physical.Sprint` por fora pode ser desfeito no quadro seguinte. O `ConcussionMove` do 032 usa `MovementContext.EnableSprint(false)` só para **cortar** (sentido seguro), não para ligar.

**Por que importa:** a corrida pode "piscar" (liga/desliga) ou não ligar, e sem sprint real o mergulho natural (`Sprint→Run0_Prone`) não acontece (AP-04: API canônica).

**Sugestão:** na fase `Run`, chamar `me.EnableSprint(true)` (público, [Player.cs:26000](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26000)) **a cada quadro** (idempotente) e conferir `mc.IsSprintEnabled` ([MovementContext.cs:1167](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1167)); se ficar falso por 2 quadros seguidos (estamina/`CanSprint`), registrar `[Impacto] corrida recusada` e cair no nível médio sem mergulho. Ao fim, `me.EnableSprint(false)`. Ajustar o fluxo §6[F1] e a linha da tabela §2.

**Decisão:** `[x]` Caminho alternativo — usuário: **descartar o sprint**; usar só o mergulho já aprendido ("girou, mergulhou"). A fase `Run`, a estamina e o `CanSprintPatch` saem da spec.

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-04 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-12

**A classe de blindagem não tem fonte definida (placa × colete) nem cache seguro**

**Problema:** o stub chama `ImpactTiers.ArmorClassFor(p, part)` sem corpo, com o comentário "cache por jogador". Faltam: (1) **de onde** vem a classe — o `ArmorComponent` do colete ou da **placa** que absorveu o golpe (a placa é o principal amortecedor do tronco e é outro componente; `ApplyShot` recebe `EArmorPlateCollider`, [Player.cs:30404](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30404)); o `DamageInfoStruct` traz `BlockedBy`, `DeflectedBy` e `ArmorDamage` ([DamageInfoStruct.cs:33,45,47](../../../../references/eft-decompiled/Assembly-CSharp/DamageInfoStruct.cs#L33)); (2) **quando invalidar** o cache (trocar capacete/colete, placa destruída — AP-08).

**Por que importa:** ler os slots de equipamento a cada golpe contradiz o requisito de desempenho (sem alocação, uma consulta), e um cache sem invalidação mantém a classe do equipamento antigo por toda a raid.

**Sugestão:** definir em `ImpactTiers`: (a) se `damageInfo.ArmorDamage > 0` ou `BlockedBy.HasValue`, resolver o item pelo `MongoID` (uma vez, `Dictionary<MongoID,int>` de classe) e usar a classe dele; (b) senão (sem absorção) fator 0; (c) o jogador sem cache faz a travessia dos slots **no máximo uma vez a cada 10 s** (carimbo de tempo no registro do alvo), nunca por golpe. **TODO confirmar** o campo exato do item (`ArmorComponent.ArmorClass`, [ArmorComponent.cs:138](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ArmorComponent.cs#L138)) para placas. Atualizar a §1 item 3 e o stub.

**Decisão:** `[x]` Aceitar sugestão — aprovado.

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-05 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-12

**Os passos laterais do nível fraco não têm duração nem implementação definidas**

**Problema:** o F12 tem `Steps Weak` (1 a 4) mas não há como converter "passos" em tempo/distância para o fraco (só existe `Run Seconds Per Step` para a corrida). O Prefix mostra `ImpactPlayerDriver.WantsLateralStep(out sign)` sem corpo. `Move` é digital (±1 por eixo, o jogo faz `Math.Sign`), então o passo lateral é um pulso de duração fixa na velocidade de andar, sujeita aos limites de velocidade do ICM (032).

**Por que importa:** o passo lateral é a parte central do fraco (o nível mais frequente); sem definição o dev inventa os tempos, e o fraco pode ficar imperceptível ou escorregadio.

**Sugestão:** adicionar `Lateral Step Seconds` (padrão 0,30, faixa 0,15 a 0,6) à seção 19; duração total do pulso = `Steps Weak × Lateral Step Seconds`, com `direction.x = ±1` somado ao comando do jogador (clamp), enquanto `Phase.Hit` dura; a fase termina junto com o fim dos passos (a volta da câmera e do lean acompanha, como a spec funcional pede). Escrever o corpo de `WantsLateralStep` (lê `_phase == Hit && _level == Weak && now < _stepUntil`).

**Decisão:** `[x]` Aceitar sugestão — aprovado.

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-06 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-12

**O F12 da spec técnica não cobre o que a spec funcional exige**

**Problema:** o critério de aceite F12 da spec funcional pede "uma opção geral e uma por parte, **mais intensidade**, a quantidade de passos e **os cortes de nível e da curva de distância**". A §3 da spec técnica não tem intensidade geral nem cortes de nível (fixos no código, "decisão do usuário"), e a "curva de distância" saiu (a decisão final foi contar chumbos). A fixação dos cortes valeu para os limiares de energia e a tabela, não para os cortes de nível, que o usuário quer calibrar.

**Por que importa:** inconsistência entre spec funcional e técnica: o `/code-review` vai marcar o critério como não atendido, ou o dev implementa uma das duas ao acaso.

**Sugestão:** acrescentar na seção 19 (avançadas): `Reaction Intensity` (0 a 2, padrão 1; multiplica tranco, lean e giro), `Level Cut Medium` (1,2) e `Level Cut Strong` (2,0) e tirar "cortes de nível" da lista de fixos da §3. Corrigir o critério da spec funcional para "sem curva de distância (só contagem de chumbos)". Os fatores de blindagem (0,25 × classe) e os 3000 J continuam fixos.

**Decisão:** `[x]` Aceitar sugestão — aprovado (`Reaction Intensity` e cortes de nível no F12 avançado).

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-07 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-12

**Desmaio no mesmo golpe e empate de camadas BigBrain no bot**

**Problema:** (1) `ImpactReactionPatch` e os Postfix de desmaio/golpe na cabeça têm a mesma prioridade (`VeryLow`); o desmaio pode ser decidido **depois** da reação começar no mesmo golpe. O `ConcussionHeadHitPatch` protege com `LastFaintAt` (< 0,05 s) e `BlackoutTimers` ([ConcussionHeadHitPatch.cs:17-18](../../modded-V5/Patches/Trauma/ConcussionHeadHitPatch.cs#L17)); o stub de `OnHit` não tem essa guarda. (2) A camada nova `TraumaImpact` e a `TraumaDownedLayer` são ambas de prioridade 90; a §7 diz "o desmaio prevalece" mas `IsActive` da camada de impacto não verifica isso. Com empate de prioridade o BigBrain escolhe por ordem de registro.

**Por que importa:** o jogador desmaiado poderia ainda correr e mergulhar no primeiro quadro; o bot desmaiado poderia sair do hold e correr (o mesmo bug de "bot rastejando" corrigido na 1.21.3).

**Sugestão:** em `OnHit`, sair se `TraumaState.BlackoutTimers.ContainsKey(id) || TraumaState.FaintedPlayerIds.Contains(id)` ou se `now - LastFaintAt < 0,1`; no `Tick` o driver já aborta por `IsFainted` (ok). Na camada: `IsActive() => ImpactBotLayer.IsActive(id) && !TraumaState.BlackoutTimers.ContainsKey(id) && !TraumaBotFall.IsHeld(id)`; registrar a camada de impacto com prioridade **91** (acima do hold), e o `Stop` dela não solta o `BotLay` se o bot estiver em hold/desmaio.

**Decisão:** `[x]` Aceitar sugestão — aprovado + proteção nova pedida pelo usuário: **uma reação por vez** (nenhuma nova tentativa enquanto uma estiver em andamento, inclusive tropeço 032 e cambaleio sem comando).

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-08 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-12

**O mergulho pode ser recusado silenciosamente (`CanProne`) no fim da corrida**

**Problema:** `IsInPronePose = true` só é aceito se `MovementContext.CanProne` passar: [MovementContext.cs:1181-1232](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1181) recusa por ladeira > 30°, `UsingMeds`, e — o que importa aqui — por **espaço**: SphereCast à frente precisa de `≥ 0,5 + deslocamento do animador × 3`, e frente + trás ≥ 1,7 m. Depois de 2 passos de corrida o personagem pode estar perto de uma parede. O setter recusa em silêncio (o `TraumaPose` já trata isso com `FALLBACK-CROUCH`, `TraumaPose.cs:204-213`). A spec só diz "mergulho só acontece se houver espaço" sem o que fazer quando não há.

**Por que importa:** a trava de mira ficaria ligada até o teto de 2,5 s com o personagem em pé, parado, depois de uma corrida: pior experiência do pacote.

**Sugestão:** (1) checar `TraumaPose.CanForcePose` (que já existe) no **`Begin`**, antes de começar a corrida; sem espaço, o nível forte vira médio (sem corrida longa nem mergulho). (2) No fim da corrida, ler o readback de `IsInPronePose`; se recusou, `SetPoseLevel(0f)` (agachar, como `ExecuteFall`) e soltar a trava na hora. Acrescentar o caso à §7 e à fase `Dive` do stub.

**Decisão:** `[x]` Caminho alternativo — usuário: **sem plano B**; se não há espaço, o corpo se arrasta para trás até ter espaço e então mergulha.

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") e na spec funcional em 2026-11-12.

---

### PA-01-09 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-12

**"Sequência de mãos do ICM" é um TODO sem dono; há um sinal canônico para cura vanilla**

**Problema:** `HealSequenceActive(p) => false; // TODO confirmar` no stub deixa **sem proteção** o caso que a spec funcional exige (sem corrida/mergulho durante cura, cirurgia e drop de emergência) e que a lição P-13.3 mostra ser frágil (mãos travadas). Existe um sinal do jogo: `MovementContext.PhysicalConditionIs(EPhysicalCondition.UsingMeds)` ([MovementContext.cs:1193,1248,1276](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1193), o próprio `CanProne` o usa) para uso de item médico pelo jogador.

**Por que importa:** forçar corrida e prone durante `SetInHands`/uso de medicamento pode reabrir exatamente o travamento de mãos do item 024/025.

**Sugestão:** `HealSequenceActive` = `mc.PhysicalConditionIs(EPhysicalCondition.UsingMeds)` **ou** `p.HandsController` não é `IFirearmHandsController` **ou** o ICM está com sequência de cura de aliado (procurar o flag em `BandAidController`/`MedicHealPatch`; **TODO confirmar** nome). Nesses casos só câmera e lean; sem `EnableSprint`, sem prone, sem `IsAxesIgnored`. Fechar o TODO antes do `/code-mod`.

**Decisão:** `[x]` Aceitar sugestão — usuário aprovou ("vamos testar").

**Resolução:** aplicada na spec técnica (seção "Atualização 2026-11-12") em 2026-11-12.

---

### PA-01-10 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-11-12

**Linha citada errada e erros nos stubs**

**Problema:** (1) a §0 cita `DamageInfoStruct.cs:121` para `SourceId = shot.Ammo.TemplateId`; no arquivo a atribuição está em `:116` (o construtor começa em `:97`). (2) Stub `Begin`: define `_phase = Hit; _level = Weak` quando `!ImpactSafe` e logo depois sobrescreve `_level = lvl`, anulando o rebaixamento; `Mathf.Sign(lateral) * Mathf.Abs(lateral)` é só `lateral`. (3) `ReleaseAxes`: `PlayerGate.IsDowned(null)` deveria receber o jogador (`IsDowned(me)`). (4) `LocalPosition` começa em zero: antes do primeiro `Tick` os bots a ≤ 80 m são calculados a partir da origem do mapa (`Vector3.zero`); falta um flag de validade. (5) Chave do registro por `ProfileId` + `FireIndex` não inclui o atirador; o contador de multiprojétil é global do calculador (`int_0++`, [BallisticsCalculator.cs:163](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Ballistics/BallisticsCalculator.cs#L163)), mas tiros únicos usam o `fireIndex` da arma, então dois atiradores diferentes podem coincidir em 0,15 s (improvável).

**Por que importa:** são erros de projeto de baixo impacto, mas o dev copia os stubs.

**Sugestão:** corrigir a linha para `:116`; reordenar `Begin` (`_level = ImpactSafe(p) ? lvl : Min(lvl, Weak)`); `lateral` direto; passar `me`; adicionar `LocalValid` (só usa o portão de bots quando `true`); incluir `di.Player?.iPlayer?.ProfileId` hash no teste de chumbos.

**Decisão:** `[x]` Aceitar sugestão — usuário aprovou ("sim").

**Resolução:** aplicada na spec técnica (stubs corrigidos; Passo 0 na §8) em 2026-11-12.

---

### PA-01-11 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-12

**Verificações de FIKA client e de custo que devem virar passos do checklist**

**Problema:** a §7 lista "TODO confirmar" (direção/origem/número do disparo no **client**; custo do `Stopwatch`; indexador `ItemTemplates[MongoID]`; getter `CanSprint`) mas a §8 não tem passos para fechá-los; ficam soltos e viram surpresa no teste.

**Por que importa:** o `/code-mod` segue o checklist; sem passos, os TODOs não são fechados antes de codar a parte que depende deles.

**Sugestão:** acrescentar à §8, **antes** da parte 1: (a) log temporário `[Impacto-diag]` com `Direction`, `MasterOrigin`, `FireIndex`, `SourceId` do primeiro golpe recebido como host **e** como client; (b) confirmar o indexador de template (`ItemFactoryClass.ItemTemplates`, [ItemFactoryClass.cs:281,332](../../../../references/eft-decompiled/Assembly-CSharp/ItemFactoryClass.cs#L281)) com um `SourceId` real; (c) medir 1000 golpes com e sem `Stopwatch`; (d) ler o getter `MovementContext.CanSprint` e o `Rotation`/`Yaw` (PA-01-02).

**Decisão:** `[x]` Aceitar sugestão — usuário aprovou ("sim"). (item do `CanSprint` removido do passo 0: sem corrida)

**Resolução:** aplicada na spec técnica (stubs corrigidos; Passo 0 na §8) em 2026-11-12.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-12 | Decisões do usuário nos PA-01-02 a 08 aplicadas na spec técnica e na funcional; PA-01-09 aguardando; PA-01-01, 10 e 11 sem resposta |
| 2026-11-12 | PA-01-01 e PA-01-09 aprovados e aplicados; nível médio ganhou 2 passos freando (`Steps Medium`); PA-01-10 e 11 resumidos ao usuário, aguardando decisão |
| 2026-11-12 | PA-01-10 e 11 aprovados e aplicados; review 01 sem pontos abertos |
