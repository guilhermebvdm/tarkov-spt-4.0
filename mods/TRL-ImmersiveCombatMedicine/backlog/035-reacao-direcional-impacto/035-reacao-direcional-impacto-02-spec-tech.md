# 035 — Reação direcional ao impacto · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [035-reacao-direcional-impacto-01-spec.md](035-reacao-direcional-impacto-01-spec.md)
**Criado:** 2026-11-12

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) e [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/). Toda referência cita `arquivo.cs:linha`. Fork de trabalho: `modded-V5`. Itens marcados **TODO confirmar** são pendências de leitura/jogo, não afirmações.

**Memória consultada:** snapshot de 2026-09-12 (Sessão 13) do `memory/sessions.md`; pendências que afetam: nenhuma aberta de concussão; a lição P-13.3 (mãos do ICM frágeis, `TrySetLastEquippedWeapon` assíncrono) vira restrição aqui (§7). **Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre) e `spt4-items-inventory-hideout.md` (o item lê o template de munição); `fika-packet-desync-prevention-plan.md` **não** se aplica (nenhum pacote novo).

## Atualização 2026-11-12 — decisões da review técnica 01 (**prevalecem sobre o texto abaixo**)

- **PA-01-02 (giro):** o giro escreve a rotação **absoluta** pelo `Player.Rotation` (setter canônico, [Player.cs:24595-24603](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24595)) com `Mathf.MoveTowardsAngle` até o `targetYaw` calculado uma vez no `Begin` (limite ±90° do yaw inicial). Não usa `Player.Rotate` nem delta de mouse, então **não depende da sensibilidade** do mouse (o valor escrito é yaw em graus). **TODO confirmar** o eixo (`Rotation.x` = yaw) e a unidade na 1ª implementação.
- **PA-01-03 (sem corrida):** removidos a fase `Run`, `EnableSprint`, a estamina guardada/devolvida, o ajuste do `CanSprintPatch` e as entradas F12 `Forced Run Enabled`, `Steps Strong Run`, `Run Seconds Per Step`. Sequência: **Hit → Turn → Dive**. O mergulho é o que já existe (`TraumaPose.PlayDive` / `DiveSprintFake`, v1.20.4), acionado logo após o giro, com o personagem parado (Idle_Aim) ou andando (MOVE), que são os estados de partida aceitos pelo `DiveSprintFake`.
- **PA-01-04 (blindagem):** classe pelo item que absorveu o golpe (`BlockedBy`/`ArmorDamage`) com `Dictionary<MongoID,int>`; sem absorção = fator 0; travessia de slots no máximo a cada 10 s por alvo.
- **PA-01-05 (passos laterais):** `Lateral Step Seconds` (0,30; 0,15 a 0,6); duração = `Steps Weak × Lateral Step Seconds`; `WantsLateralStep` = fase `Hit`, nível fraco e `now < _stepUntil`.
- **PA-01-06 (F12):** acrescentar (avançadas) `Reaction Intensity` (0 a 2, padrão 1), `Level Cut Medium` (1,2) e `Level Cut Strong` (2,0); tirar "cortes de nível" dos fixos; a curva de distância não existe (só contagem de chumbos).
- **PA-01-07 (proteção "uma reação por vez"):** `InertiaGate` global por alvo (jogador e cada bot): enquanto **qualquer** movimento de inércia do ICM estiver em andamento (reação do 035, tropeço do 032 — `TraumaPose.StumbleDown`/`ConcussionBotShock.Apply` —, cambaleio sem comando), `TryBegin` devolve falso e a nova tentativa é descartada; chumbos do mesmo `FireIndex` (≤ 0,15 s) ainda elevam a reação em curso (só nas etapas Hit/Turn). Desmaio no mesmo golpe: `OnHit` sai se há `BlackoutTimers`/`LastFaintAt < 0,1 s`; camada do bot com **prioridade 91** e `IsActive` falso se o bot estiver em hold/desmaio.
- **PA-01-08 (espaço):** sem plano B de agachar. Antes do mergulho, se `mc.CanProne` ([MovementContext.cs:1181-1232](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1181)) for falso por falta de espaço, o corpo **recua**: passos para trás (`Player.Move(0,-1)` com `IsAxesIgnored` ligado) até `CanProne` passar, no máximo ~1,2 m / 1 s; depois `IsInPronePose = true` + mergulho. Sem espaço nem assim: não mergulha, solta a trava, loga `[Impacto] sem espaço para deitar`.
- **PA-01-01 (chumbos) — aprovado pelo usuário:** três caminhos em `ImpactTiers`/`Score`, com `AmmoKind { Common, Heavy, Slug, Pellet }` e `switch (kind)`: (a) **Pellet:** `score = 0,8 + 0,6 × (chumbos do mesmo FireIndex − 1)`, teto 3,0, nunca usa a base `Strong`; o 1º chumbo começa fraco e os seguintes só elevam (`Upgrade`); cortes por `Pellets For Medium/Strong` (§3); (b) **balote/bala única de escopeta** e **energia ≥ 3000 J:** `Strong` = 3,0; (c) demais: tabela região × munição. Remover o termo morto `(firstScore - 0.8f) * 0f`. A distância não tem curva: só o número de chumbos que acertam.
- **PA-01-09 (mãos) — aprovado pelo usuário:** `HealSequenceActive` = `mc.PhysicalConditionIs(EPhysicalCondition.UsingMeds)` ou `HandsController` não é `IFirearmHandsController` ou flag de cura de aliado do ICM (**TODO confirmar** o nome em `BandAidController`/`MedicHealPatch`). Nesses casos só câmera e lean; sem giro, sem prone, sem `IsAxesIgnored`. Fechar o TODO antes do `/code-mod`.
- **Nível médio (decisão do usuário):** câmera + lean + giro + **2 passos curtos para a frente** (freando a inércia). Novo F12 `Steps Medium` (int, 2, faixa 0 a 4) ao lado de `Steps Weak`; duração = `Steps Medium × Lateral Step Seconds`; o `Move` do passo vai na direção da frente do corpo já girado (`direction.y = +1`, somado ao comando do jogador); a fase `Hit` termina no fim dos passos e então lean e câmera voltam ao neutro. `Steps Strong Run` fica removido (já declarado acima).
- **PA-01-10 e PA-01-11 — aprovados pelo usuário ("sim"):** stubs corrigidos (linha `:116`; `Begin` com `_cameraOnly` em vez de sobrescrever o nível; `lateral` direto; `ReleaseAxes(me, mc)`; `LocalValid`; atirador na chave dos chumbos) e o **Passo 0** acrescentado ao início da §8 (sem o item do sprint). Nenhum ponto aberto na review 01.

## 0. Evidências (o que o jogo e o mod já oferecem)

| Fato | Evidência |
|---|---|
| O golpe passa por `Player.ApplyDamageInfo(DamageInfoStruct, EBodyPart, EBodyPartColliderType, float absorbed)`, virtual, para jogador e bot; o ICM já faz Postfix nele (desmaio, golpe na cabeça) | [Player.cs:30463](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30463); `modded-V5/Patches/Trauma/ConcussionHeadHitPatch.cs:13`, `HealthPatches.cs:9` |
| `DamageInfoStruct` traz `Direction`, `HitPoint`, `MasterOrigin` (origem do disparo), `HitNormal`, `Weapon`, `FireIndex` (igual para todos os chumbos do mesmo tiro), `SourceId` (= `shot.Ammo.TemplateId`), `BodyPartColliderType`, `ArmorDamage`, `BlockedBy`, `DeflectedBy`, `Damage` | [DamageInfoStruct.cs:9-59](../../../../references/eft-decompiled/Assembly-CSharp/DamageInfoStruct.cs#L9), construtor [:97-140](../../../../references/eft-decompiled/Assembly-CSharp/DamageInfoStruct.cs#L97) (`SourceId = shot.Ammo.TemplateId` em `:121`) |
| Template da munição: `ProjectileCount`, `InitialSpeed`, `BulletMassGram`, `Caliber`, `ammoType` | [AmmoTemplate.cs:97](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/AmmoTemplate.cs#L97) (`ammoType`), `:133` (`ProjectileCount`), `:135` (`InitialSpeed`), `:155` (`Caliber`), `:207` (`BulletMassGram`) |
| Calibres de escopeta no banco de itens do servidor: `Caliber12g`, `Caliber20g`, `Caliber23x75` (`ammoType` `buckshot` ou `bullet` = balote); classe de arma literal `"shotgun"` existe | `references/spt-source/.../database/templates/items.json` (varredura de `Caliber`/`weapClass`) |
| Classe de blindagem: `ArmorComponent.ArmorClass => Template.ArmorClass`; slot de cabeça/colete via `Equipment.GetSlot(...)` (o mod já usa `GetItemComponent<ArmorComponent>()` no capacete) | [ArmorComponent.cs:138](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ArmorComponent.cs#L138); `ConcussionTriggers.cs:60-69` |
| **Lean:** `MovementContext.SetTilt(float tilt, bool force)` define o alvo (−5..5) e, com `force`, copia para `SmoothedTilt`; `SmoothedTilt` é gravável e envia o valor ao animador; o suavizador do jogo é `method_16` | [MovementContext.cs:2349-2360](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2349), [:826-840](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L826), [:2757-2765](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2757) |
| **Trava de entrada:** `MovementContext.IsAxesIgnored` faz o tratador de mouse/teclado **pular** `Move`, `Rotate` e `SlowLean` (mas não o `Look`); é o mesmo flag que o FIKA usa no estado de caído e o BTR | [Class1728.cs:38-49](../../../../references/eft-decompiled/Assembly-CSharp/Class1728.cs#L38), [MovementContext.cs:663](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L663), `FikaPlayer.cs:620-623` |
| `Player.Move(Vector2)` e `Player.Rotate(Vector2, bool ignoreClamp)` são públicos virtuais, chamados pelo tratador de entrada todo quadro (inclusive com direção zero); o ICM já faz Prefix em `Move` e Postfix em `Rotate` | [Player.cs:25756](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25756), [:25861](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25861); `ConcussionMovePatches.cs:17`, `EffortRotatePatch.cs:14` |
| **Sprint:** `MovementContext.EnableSprint(bool)` → `Physical.Sprint(enable)`; `PlayerPhysicalClass.CanSprint` exige estamina (`Stamina.CanAdd(...)`) e o `Sprint` só liga se `CanSprint` | [MovementContext.cs:2783-2795](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2783), [PlayerPhysicalClass.cs:467](../../../../references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs#L467), [:1066](../../../../references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs#L1066) |
| **Mergulho:** no controlador de animação, `Sprint → Run0_Prone` com `Prone=true` e `Direct_Y>0,5` (descoberto no 032/1.20.4); com sprint **real** o estado `Sprint` é alcançado sem o "sprint falso" | `memory/reference_fsr_pipeline_achados` e as-build 032; `DiveSprintFake.cs`, `TraumaPose.PlayDive` |
| Câmera: o ICM soma um vetor ao `_headRotationVec` do `ProceduralWeaponAnimation` num Postfix de `Player.Look` (1 patch, gate por bool estático) | `ConcussionLookPatch.cs:16-40`; [Player.cs:25877](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877) |
| Bots: `BotMover.MovementPause(float,bool)`, `Stop()`, `Sprint(bool,bool)`, `GoToPoint(Vector3,bool,float,bool,bool,bool,bool)`; o ICM já segura bots com camada BigBrain de prioridade 90 (acima do SAIN, ≤80) | [BotMover.cs:392,406,432,496](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L392); `TraumaBotFall.cs:90`, `TraumaDownedLayer` |
| FIKA: `ObservedPlayer` (espelho de peers) **sobrescreve** `ApplyDamageInfo`/`ApplyShot`; o jogador local e os bots do host usam o método base | [ObservedPlayer.cs:570,604](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L570), `BotPlayerBridge.cs:36-50` |
| O jogo já tem uma reação de corpo própria (`HitReaction`) para a animação do personagem | [Player.cs:23954](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L23954), `:26491-26522` |

## 1. Estratégia

Um subsistema novo, **`ImpactReaction`**, dividido em quatro camadas:

1. **Entrada barata (Postfix de `Player.ApplyDamageInfo`, classe separada `ImpactReactionPatch`, como o `ConcussionHeadHitPatch`).** Sequência de portões que descarta quase todo golpe sem cálculo: opção ligada → alvo vivo → região é cabeça ou tronco (um `switch` em `EBodyPart`) → alvo é o jogador local **ou** bot a ≤ `Bot Range` (distância ao quadrado) e abaixo do teto de bots reagindo → **uma consulta** à tabela da munição (`SourceId`). Força zero encerra. Sem LINQ, sem raio, sem alocação.
2. **Classificação (`ImpactTiers`).** Tabela `Dictionary<string, AmmoTier>` preenchida **sob demanda, uma vez por tipo de munição**: energia = ½·massa·velocidade² (massa em kg a partir de `BulletMassGram`), `forte = energia ≥ 3000 J ou calibre de escopeta (Caliber12g/20g/23x75)`, `chumbo = ammoType=="buckshot" ou ProjectileCount>1`. Escopeta é reconhecida **pela munição** (não precisa consultar a arma por golpe); a classe `"shotgun"` da arma fica só como reserva (TODO confirmar se algum calibre de escopeta aparece em arma não-escopeta).
3. **Nível (`ImpactLevel`).** `score` = base da tabela região × munição (cabeça/comum 1,5; tronco/comum 0,8; forte 3,0; chumbos: 0,8 + 0,6 × (chumbos do mesmo `FireIndex` que já acertaram − 1), teto 3,0) **menos** a redução de blindagem (0,25 × `ArmorClass`, **piso** 0,5 se o score antes da redução já passava de 0,5 — "nunca zera"). Cortes: fraco ≥ 0,5; médio ≥ 1,2; forte ≥ 2,0 (constantes calibráveis). Chumbos: o **primeiro** chumbo dispara a reação com o score-base e cada chumbo seguinte do **mesmo `FireIndex`** só **eleva** o score (contador no registro do alvo, sem espera).
4. **Executores.** (a) **Jogador local:** uma máquina de fases dirigida do `Plugin.Update` (padrão do `ConcussionMove`): câmera (roll aditivo no vetor da cabeça), **lean rápido** (escreve `SmoothedTilt` com velocidade alta), **giro** (`Player.Rotation` absoluto com `IsAxesIgnored=true`), **passos** (laterais no fraco, 2 para a frente no médio; injeção em `Player.Move`) e **mergulho** (`TraumaPose.PlayDive`/`DiveSprintFake`, logo após o giro; sem corrida — decisão do usuário). (b) **Bots (host):** camada BigBrain nova `TraumaImpactLayer` (prioridade 90, no mesmo `AddCustomLayer` do `TraumaDownedLayer`), com lógica que dá o giro/passos e deita (`BotLay`); o ICM **prevalece sobre a IA**.

**Alternativas descartadas.** (i) Girar a câmera pelo `_headRotationVec` para simular o giro do corpo: não gira o corpo nem o disparo. (ii) Teleportar/`CharacterController.Move` direto: contorna a animação e a colisão do jogo e dessincroniza a posição enviada. (iii) Esperar 1–2 quadros para juntar os chumbos: adiaria a reação; o contador incremental resolve sem espera. (iv) Verificar a arma por golpe: uma consulta extra por golpe; a munição basta.

**Cambaleio sem comando (032).** `ConcussionMovePatch.Prefix` hoje sai quando a direção é zero ([`ConcussionMovePatches.cs:22-23`]); ele passa a injetar o desvio também com direção zero (opção `Stagger Without Input`).

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`Player.cs:30463`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30463) `ApplyDamageInfo` | Postfix (novo) | Entrada do golpe (jogador local e bots). Patch na **base** + filtro (AP-02/AP-03: o único override relevante é `ObservedPlayer`, selado, só peers remotos) |
| [`Player.cs:25756`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25756) `Move` | Prefix (existente, MODIFICAR) | Passos laterais sem comando e corrida; cambaleio sem comando |
| [`Player.cs:25861`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25861) `Rotate` | Chamada própria (+ Postfix existente do 034 ignora `ignoreClamp`) | Giro do corpo do jogador; reentry-guard (AP-07) |
| [`Player.cs:25877`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25877) `Look` | Postfix (novo, `ImpactLookPatch`) | Roll aditivo da câmera (tranco da cabeça); gate por bool estático |
| [`MovementContext.cs:2349`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2349) `SetTilt` / [`:826`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L826) `SmoothedTilt` | Chamada | Lean rápido (alvo + suavizado escritos por nós) |
| [`MovementContext.cs:663`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L663) `IsAxesIgnored` | Escrita (contador de donos) | Trava de mira e de movimento do jogador durante giro/corrida/mergulho |
| [`BotMover.cs:392,432,496`](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L392) | Chamada | Passos, giro e pausa do bot |
| [`ObservedPlayer.cs:570`](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L570) | Não patcheado | Espelho de peer: o patch na base não o alcança (desejado); `IsYourPlayer`/`BotOwner` filtram |
| `ConcussionExplosionPatch.Postfix` (mod) | MODIFICAR | Chamar `ImpactReaction.OnExplosion` com o nível da zona (forte/média/fraca) |

**AP-03 (virtuais).** `ApplyDamageInfo`, `Move`, `Rotate`, `Look` são virtuais; os overrides achados são de classes de estado de movimento/`ObservedPlayer` (selado). O patch na base cobre `LocalPlayer`/`FikaPlayer` do jogador e dos bots; `IsYourPlayer`/`IsAI` filtram.

## 3. Novas propriedades F12 (BepInEx)

Seção nova **`19. Reação ao Impacto`** (visível no F12: o usuário vai calibrar passos e tempos). Estado neutro de cada liga/desliga: **desligado = comportamento de hoje** (AP-05).

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `19. Reação ao Impacto` | `Impact Reaction Enabled` | bool | `true` | — | — | Liga todo o sistema de reação ao impacto (tranco, lean, giro e mergulho). Desligado = o personagem não reage à direção do tiro. |
| `19. Reação ao Impacto` | `Camera Tilt Enabled` | bool | `true` | — | — | Inclinação rápida da câmera para o lado do empurrão. |
| `19. Reação ao Impacto` | `Fast Lean Enabled` | bool | `true` | — | — | Lean (inclinação do corpo) rápido junto com a câmera; volta quando a reação termina. |
| `19. Reação ao Impacto` | `Body Turn Enabled` | bool | `true` | — | — | Giro do corpo para a direção da inércia nos níveis médio e forte. Trava a mira durante a reação. |
| `19. Reação ao Impacto` | `Forced Run Enabled` | bool | `false` | — | — | Corrida curta forçada (2 passos) depois do giro. Desligado até validar em jogo. |
| `19. Reação ao Impacto` | `Dive Enabled` | bool | `false` | — | — | Mergulho no chão logo depois do giro no nível forte. Desligado até validar em jogo. |
| `19. Reação ao Impacto` | `Bots Enabled` | bool | `true` | — | — | Os bots também reagem (passos, giro e mergulho; sem câmera nem lean). |
| `19. Reação ao Impacto` | `Explosions Enabled` | bool | `true` | — | — | Explosões empurram pelo nível da zona da concussão. |
| `19. Reação ao Impacto` | `Steps Weak` | int | `1` | 0 a 4 | — | Passos laterais no nível fraco. |
| `19. Reação ao Impacto` | `Steps Medium` | int | `2` | 0 a 4 | — | Passos curtos para a frente no nível médio, freando a inércia (depois do giro). |
| `19. Reação ao Impacto` | `Max Turn Degrees` | float | `90` | 30 a 90 | — | Giro máximo do corpo (proporcional à força e ao ângulo do tiro). |
| `19. Reação ao Impacto` | `Turn Speed Degrees Per Second` | float | `300` | 120 a 720 | — | Velocidade do giro; define também a duração da volta do lean (o lean termina com o giro). |
| `19. Reação ao Impacto` | `Camera Tilt Degrees` | float | `6` | 0 a 15 | — | Inclinação máxima da câmera (roll) no tiro mais forte. |
| `19. Reação ao Impacto` | `Lean Rise Seconds` | float | `0.12` | 0,05 a 0,3 | — | Tempo para o lean chegar à inclinação máxima. |
| `19. Reação ao Impacto` | `Reaction Cooldown Seconds` | float | `0.4` | 0,1 a 2 | — | Pausa mínima entre reações do mesmo alvo. |
| `19. Reação ao Impacto` | `Dive Cooldown Seconds` | float | `3` | 1 a 15 | — | Pausa mínima entre mergulhos do mesmo alvo. |
| `19. Reação ao Impacto` | `Aim Lock Max Seconds` | float | `2.5` | 1 a 5 | — | Tempo máximo da trava de mira/movimento. Liberada antes se a reação acabar, o jogador morrer ou desmaiar. |
| `19. Reação ao Impacto` | `Bot Range Meters` | float | `80` | 20 a 150 | **sim** | Só bots a esta distância do jogador reagem (os outros são ignorados). |
| `19. Reação ao Impacto` | `Bot Max Reacting` | int | `4` | 1 a 10 | **sim** | Quantos bots podem estar reagindo ao mesmo tempo. |
| `19. Reação ao Impacto` | `Pellets For Medium` / `Pellets For Strong` | int | `2` / `4` | 1 a 12 | **sim** | Quantos chumbos do mesmo disparo precisam acertar para o nível médio e o forte. |
| `16. Concussão (Movimento)` | `Stagger Without Input` | bool | `true` | — | — | O andar bêbado da concussão também move o personagem parado, sem comando de andar. |
| `16. Concussão (Movimento)` | `Stagger Idle Min Level` | float | `0.5` | 0 a 1 | — | Nível de choque mínimo para o cambaleio agir sem comando. |

**Fixos no código (não vão ao F12, decisão do usuário):** limiar de calibre pesado = **3000 J**; tabela região × munição; fator de blindagem 0,25 × classe; cortes de nível (0,5 / 1,2 / 2,0). O ICM ainda tem `Concussion Enabled` como chave geral da concussão; a reação **não** depende dela (é independente).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ImpactReactionPatch.cs` | CRIAR | Postfix de `ApplyDamageInfo`: portões baratos → `ImpactReaction.OnHit` |
| `modded-V5/Patches/Trauma/ImpactTiers.cs` | CRIAR | Tabela por munição (energia, escopeta, chumbo) e fator de blindagem |
| `modded-V5/Patches/Trauma/ImpactReaction.cs` | CRIAR | Registro por alvo, nível, pausas, contador de chumbos, teto de bots, log de custo |
| `modded-V5/Patches/Trauma/ImpactPlayerDriver.cs` | CRIAR | Máquina de fases do jogador local (câmera, lean, giro, passos, mergulho, trava) |
| `modded-V5/Patches/Trauma/ImpactLookPatch.cs` | CRIAR | Postfix de `Look`: roll aditivo no vetor da cabeça |
| `modded-V5/Patches/Trauma/ImpactBotLayer.cs` | CRIAR | Camada BigBrain `TraumaImpact` (prioridade 90) + lógica do bot |
| `modded-V5/Patches/Trauma/ImpactReactionCfg.cs` | CRIAR | Seção 19 do F12 + cache (padrão `Concussion*Cfg`: SettingChanged filtrado por seção) |
| `modded-V5/Patches/Trauma/ConcussionMovePatches.cs` | MODIFICAR | Prefix de `Move`: injeção sem comando (cambaleio) e da reação |
| `modded-V5/Patches/Trauma/ConcussionMoveCfg.cs` | MODIFICAR | `Stagger Without Input`, `Stagger Idle Min Level` |
| `modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs` | MODIFICAR | Chama `ImpactReaction.OnExplosion` pela zona |
| `modded-V5/Patches/Trauma/TraumaBotFall.cs` | MODIFICAR | Registra a camada `TraumaImpact` junto de `TraumaDownedLayer` |
| `modded-V5/Patches/Trauma/TraumaState.cs` | MODIFICAR | `ResetAll` chama `ImpactReaction.ResetAll()` (início e fim de raid) |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | `Init` da seção 19; `ImpactPlayerDriver.Tick` no `Update`; bump de versão |
| `PROPRIEDADES.md` | MODIFICAR | Seção 19 + 2 entradas na 16 |

## 5. Stubs de código

> **Os blocos abaixo são esqueletos de projeto**, não código pronto para colar: citam helpers que ainda serão definidos na implementação (`ImpactTiers.ArmorClassFor`, `ImpactPlayerDriver.WantsLateralStep`/`InOwnCall`/`Upgrade`, `ConcussionMove.IsSuspendedFor`/`Level`, `ImpactReactionCfg.*`, `ImpactBotLayer.Begin`/`IsActive`) e deixam os corpos das fases como comentário com a referência do Assembly. Cada helper está no checklist da §8. Os trechos de leitura do jogo (`ApplyDamageInfo`, `DamageInfoStruct`, `AmmoTemplate`, `MovementContext`) usam só membros confirmados na §0.

```csharp
// modded-V5/Patches/Trauma/ImpactReactionPatch.cs
using EFT;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 035 — entrada do golpe. Portões baratos; nada alocado; nada por quadro.</summary>
    [HarmonyPatch(typeof(Player), "ApplyDamageInfo")] // ref: Assembly-CSharp/EFT/Player.cs:30463 (virtual; ObservedPlayer sobrescreve — só peers; patch na base, AP-03)
    internal static class ImpactReactionPatch
    {
        [HarmonyPriority(Priority.VeryLow)]
        static void Postfix(Player __instance, ref DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, float absorbed)
        {
            if (!ImpactReactionCfg.Enabled) return;                                             // 1) opção
            if (bodyPartType != EBodyPart.Head && bodyPartType != EBodyPart.Chest && bodyPartType != EBodyPart.Stomach) return; // 2) região (braço/perna: sem reação)
            if (__instance == null || __instance.HealthController == null || !__instance.HealthController.IsAlive) return; // golpe letal: sem reação (spec)
            ImpactReaction.OnHit(__instance, in damageInfo, bodyPartType, absorbed);             // 3-4) alvo e munição dentro (quase sempre sai aqui)
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ImpactTiers.cs
using System.Collections.Generic;
using Comfort.Common;
using EFT.InventoryLogic;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal readonly struct AmmoTier { internal readonly bool Strong, Pellet; internal readonly float EnergyJ; internal AmmoTier(bool s, bool p, float e) { Strong = s; Pellet = p; EnergyJ = e; } }

    /// <summary>Etiqueta de força por tipo de munição, calculada UMA vez (sob demanda) e guardada. Consulta por golpe = 1 TryGetValue.</summary>
    internal static class ImpactTiers
    {
        internal const float StrongJoules = 3000f; // decisão do usuário (fixo no código)
        private static readonly Dictionary<string, AmmoTier> _cache = new Dictionary<string, AmmoTier>(64);
        private static readonly AmmoTier None = new AmmoTier(false, false, 0f);

        internal static AmmoTier Of(string sourceId) // sourceId = DamageInfoStruct.SourceId (ammo TemplateId) — ref: DamageInfoStruct.cs:116
        {
            if (string.IsNullOrEmpty(sourceId)) return None;
            if (_cache.TryGetValue(sourceId, out AmmoTier t)) return t;
            t = Compute(sourceId);
            _cache[sourceId] = t;                       // inclusive "None": nunca recalcula
            return t;
        }

        private static AmmoTier Compute(string id)
        {
            try
            {
                // TODO confirmar: indexador de ItemTemplates por MongoID (ItemFactoryClass.cs:281,332 — KeyValuePair<MongoID, ItemTemplate>) e o construtor MongoID(string)
                var factory = Singleton<ItemFactoryClass>.Instance;
                if (factory == null || !factory.ItemTemplates.TryGetValue(new MongoID(id), out ItemTemplate tpl)) return None;
                var ammo = tpl as AmmoTemplate;                                   // ref: EFT.InventoryLogic/AmmoTemplate.cs
                if (ammo == null) return None;
                float kg = ammo.BulletMassGram / 1000f;                           // ref: AmmoTemplate.cs:207
                float energy = 0.5f * kg * ammo.InitialSpeed * ammo.InitialSpeed; // ref: AmmoTemplate.cs:135
                string cal = ammo.Caliber ?? "";                                  // ref: AmmoTemplate.cs:155
                bool shotgun = cal == "Caliber12g" || cal == "Caliber20g" || cal == "Caliber23x75"; // evidência: items.json (§0)
                bool pellet = ammo.ammoType == "buckshot" || ammo.ProjectileCount > 1; // ref: AmmoTemplate.cs:97,133
                return new AmmoTier(shotgun || energy >= StrongJoules, pellet, energy);
            }
            catch { return None; }
        }

        internal static void ResetAll() { _cache.Clear(); } // o cache é determinístico; limpar no reset só livra memória
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ImpactReaction.cs (núcleo: nível, direção, pausa, teto de bots, contador de chumbos)
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal enum EImpactLevel { None = 0, Weak = 1, Medium = 2, Strong = 3 }

    internal sealed class ImpactRecord          // reaproveitado por alvo; limpo no fim da raid e na morte
    {
        internal int FireIndex = -1; internal int Shooter; internal int Pellets; internal float Score; internal float FirstAt, NextAllowedAt, NextDiveAt;
        internal bool Active;
    }

    internal static class ImpactReaction
    {
        private static readonly Dictionary<string, ImpactRecord> _records = new Dictionary<string, ImpactRecord>(16);
        internal static int BotsReacting;
        internal static long Checked, Reacted; internal static double TotalMs; // log de fim de raid

        internal static void OnHit(Player p, in DamageInfoStruct di, EBodyPart part, float absorbed)
        {
            bool local = p.IsYourPlayer;
            if (!local)
            {
                if (!p.IsAI || !ImpactReactionCfg.BotsEnabled || p.AIData?.BotOwner == null) return;       // AP-02: bot só com BotOwner local (host); espelho FIKA não reage
                if (BotsReacting >= ImpactReactionCfg.BotMaxReacting) return;                                // teto de bots reagindo
                if (ImpactPlayerDriver.LocalValid && (p.Position - ImpactPlayerDriver.LocalPosition).sqrMagnitude > ImpactReactionCfg.BotRangeSqr) return; // alvo longe: ignora (distância ao quadrado); sem posição válida ainda, não filtra por distância
            }
            AmmoTier tier = ImpactTiers.Of(di.SourceId);                                                    // UMA consulta por golpe
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Checked++;
            float score = Score(part, tier, in di, p);                                                       // região × munição − blindagem
            if (!_records.TryGetValue(p.ProfileId, out ImpactRecord r)) _records[p.ProfileId] = r = new ImpactRecord();
            float now = Time.time;

            // chumbos do MESMO disparo: o primeiro dispara, os seguintes só elevam (sem espera)
            int shooter = di.Player?.iPlayer?.ProfileId?.GetHashCode() ?? 0;                                  // PA-01-10: o contador de multiprojétil é global; o atirador entra na chave
            if (tier.Pellet && r.Active && r.FireIndex == di.FireIndex && r.Shooter == shooter && now - r.FirstAt < 0.15f)
            {
                r.Pellets++; r.Score = Mathf.Max(r.Score, PelletScore(r.Pellets, score));
                ImpactPlayerDriver.Upgrade(p, ToLevel(r.Score));                                              // só eleva uma reação ainda nas etapas 1-2
                TotalMs += Elapsed(t0); return;
            }
            if (now < r.NextAllowedAt) { TotalMs += Elapsed(t0); return; }                                    // pausa por alvo
            EImpactLevel lvl = ToLevel(score);
            if (lvl == EImpactLevel.None) { TotalMs += Elapsed(t0); return; }
            r.FireIndex = di.FireIndex; r.Shooter = shooter; r.Pellets = 1; r.Score = score; r.FirstAt = now; r.Active = true;
            r.NextAllowedAt = now + ImpactReactionCfg.CooldownSeconds;
            Vector3 push = PushDirection(in di, p, out float lateral, out float longitudinal);               // horizontal; origem→impacto
            Reacted++;
            if (local) ImpactPlayerDriver.Begin(p, lvl, push, lateral, longitudinal, di.Damage, now);
            else ImpactBotLayer.Begin(p, lvl, push, lateral, now);
            TotalMs += Elapsed(t0);
        }

        // direção da inércia: origem do disparo → ponto do impacto, só a componente horizontal (spec: 5°/10°/15° = quase só recuo)
        internal static Vector3 PushDirection(in DamageInfoStruct di, Player p, out float lateral, out float longitudinal)
        {
            Vector3 v = di.HitPoint - di.MasterOrigin;               // ref: DamageInfoStruct.cs:19,21 (HitPoint, MasterOrigin)
            v.y = 0f;
            if (v.sqrMagnitude < 1e-4f) { lateral = longitudinal = 0f; return Vector3.zero; }
            v.Normalize();
            Vector3 fwd = p.Transform.forward; fwd.y = 0f; fwd.Normalize();
            Vector3 right = new Vector3(fwd.z, 0f, -fwd.x);
            lateral = Vector3.Dot(v, right);                         // >0 = o empurrão vai para a direita (tiro veio da esquerda)
            longitudinal = Vector3.Dot(v, fwd);                      // <0 = o empurrão vai para trás (tiro de frente)
            return v;
        }

        private static float Score(EBodyPart part, AmmoTier tier, in DamageInfoStruct di, Player p)
        {
            float baseScore = tier.Strong ? 3.0f : (part == EBodyPart.Head ? 1.5f : 0.8f);                    // tabela aprovada (spec §"Que nível cada golpe dá")
            if (baseScore < 0.5f) return 0f;
            float armor = 0.25f * ImpactTiers.ArmorClassFor(p, part);                                          // 0,25 × classe; ImpactTiers resolve capacete/colete (cache por jogador)
            return Mathf.Max(0.5f, baseScore - armor);                                                         // "nunca zera"
        }
        private static float PelletScore(int pellets, float firstScore) => Mathf.Min(3.0f, 0.8f + 0.6f * (pellets - 1) + (firstScore - 0.8f) * 0f);
        internal static EImpactLevel ToLevel(float s) => s >= 2.0f ? EImpactLevel.Strong : s >= 1.2f ? EImpactLevel.Medium : s >= 0.5f ? EImpactLevel.Weak : EImpactLevel.None;
        private static double Elapsed(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        internal static void ResetAll()      // início E fim de raid (TraumaState.ResetAll) — idempotente (AP-01)
        {
            if (Checked > 0) TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Impacto] resumo: golpes checados={Checked} reações={Reacted} custo total={TotalMs:0.0} ms");
            _records.Clear(); BotsReacting = 0; Checked = Reacted = 0; TotalMs = 0; ImpactTiers.ResetAll();
            ImpactPlayerDriver.ResetAll(); ImpactBotLayer.ResetAll();
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ImpactPlayerDriver.cs (jogador local — máquina de fases; Tick no Plugin.Update, antes do medidor)
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ImpactPlayerDriver
    {
        private enum Phase { Idle, Hit, Turn, Dive, Settle }   // PA-01-03: sem fase Run
        private static Phase _phase; private static EImpactLevel _level; private static Vector3 _push;
        private static float _tiltTarget, _turnLeft, _turnSign, _stepUntil, _lockUntil, _t0;
        private static bool _axesOwned, _inOwnCall, _cameraOnly;   // _cameraOnly: mãos/escada/etc. — só câmera e lean (PA-01-09)
        internal static Vector3 LocalPosition;           // lido pelo portão de bots (1 por quadro)
        internal static bool LocalValid;                 // PA-01-10: false até o 1º Tick com o jogador local
        internal static float RollNow;                   // lido pelo ImpactLookPatch (gate por bool estático: _phase != Idle)

        internal static void Begin(Player p, EImpactLevel lvl, Vector3 push, float lateral, float longitudinal, float damage, float now)
        {
            if (TraumaState.IsFainted || PlayerGate.IsDowned(p) || _phase != Phase.Idle) return;             // desmaiado/caído não reage; uma reação por vez
            if (p.HandsController is IFirearmHandsController fh) fh.SetAim(false);                           // ADS desfeito ANTES de agir (decisão do usuário)
            _cameraOnly = !ImpactSafe(p);                                                                    // PA-01-09/10: escada/pulo/mãos do ICM → só câmera e lean (sem giro, passos, prone nem IsAxesIgnored); NÃO sobrescreve o nível depois
            _level = lvl; _push = push; _t0 = now; _phase = Phase.Hit;
            _tiltTarget = lateral * 5f * ImpactReactionCfg.LeanScale;       // MovementContext.Tilt é -5..5 (MovementContext.cs:2352)
            // TODO confirmar na implementação: ângulo→giro = 90° × |lateral| (suprime < 10°); mergulho só se |lateral| > 0,5 ou tiro de trás (longitudinal > 0)
        }

        internal static void Tick(float now, Player me)  // chamado todo quadro; Idle = um switch
        {
            if (me != null) { LocalPosition = me.Position; LocalValid = true; }
            if (_phase == Phase.Idle) return;
            if (me == null || TraumaState.IsFainted || PlayerGate.IsDowned(me) || me.HealthController == null || !me.HealthController.IsAlive) { Abort(me, "estado do personagem"); return; }
            MovementContext mc = me.MovementContext;
            if (me.HandsController is IFirearmHandsController fh) fh.SetAim(false);                           // enquanto a trava dura, nada de ADS
            switch (_phase)
            {
                case Phase.Hit:   /* câmera (RollNow) + lean rápido: mc.SetTilt(alvo); mc.SmoothedTilt = MoveTowards(...) */ break;   // ref: MovementContext.cs:2349, :826
                case Phase.Turn:  /* me.Rotation = yaw absoluto (MoveTowardsAngle até targetYaw, ±90°) com IsAxesIgnored=true; no nível médio, depois do giro: 2 passos para a frente (Move 0,+1); lean volta com a duração do giro */ break;       // ref: Player.cs:24595-24603 (PA-01-02)
                case Phase.Dive:  /* lean já em 0; se !mc.CanProne → recua (PA-01-08); mc.IsInPronePose = true + TraumaPose.PlayDive (DiveSprintFake); fim = animador fora de Run0_Prone ou _lockUntil */ break;
                case Phase.Settle: Abort(me, "fim"); break;
            }
            if (now >= _lockUntil && _axesOwned) ReleaseAxes(me, mc);                                        // teto da trava (Aim Lock Max Seconds)
        }

        private static bool ImpactSafe(Player p) => !TraumaPose.IsOnLadder(p) && !ConcussionMove.IsSuspendedFor(p) /* escada, vault, mounted, BTR */ && !HealSequenceActive(p);
        private static bool HealSequenceActive(Player p) => p.MovementContext.PhysicalConditionIs(EPhysicalCondition.UsingMeds) || !(p.HandsController is IFirearmHandsController) /* || flag de cura de aliado do ICM — TODO confirmar o nome em BandAidController/MedicHealPatch */; // PA-01-09
        private static void ReleaseAxes(Player me, MovementContext mc) { if (_axesOwned) { _axesOwned = false; if (!TraumaState.IsFainted && !PlayerGate.IsDowned(me)) mc.IsAxesIgnored = false; } }   // PA-01-10: recebe o jogador // o FIKA também usa o flag (caído)
        internal static void Upgrade(Player p, EImpactLevel lvl) { if (_phase == Phase.Hit || _phase == Phase.Turn) { if (lvl > _level) _level = lvl; } }
        private static void Abort(Player me, string why) { /* restaura lean (SetTilt 0), solta eixos, volta Idle */ _phase = Phase.Idle; RollNow = 0f; }
        internal static void ResetAll() { _phase = Phase.Idle; RollNow = 0f; _axesOwned = false; _cameraOnly = false; LocalPosition = Vector3.zero; LocalValid = false; }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionMovePatches.cs (MODIFICAR) — injeção sem comando
[HarmonyPrefix]
static void Prefix(Player __instance, ref Vector2 direction)
{
    if (!__instance.IsYourPlayer) return;
    if (ImpactPlayerDriver.InOwnCall) return;                                    // AP-07: o driver chama Move; sem recursão/dupla contagem
    if (ImpactPlayerDriver.WantsLateralStep(out int sign)) { direction.x = Mathf.Clamp(direction.x + sign, -1f, 1f); return; } // passos laterais do nível fraco (somam ao comando)
    if (!ConcussionMove.Active) return;
    bool idle = direction.sqrMagnitude < 0.0001f;
    if (idle && !ConcussionMoveCfg.StaggerWithoutInput) return;                   // antes: sempre saía com direção zero (ConcussionMovePatches.cs:22-23)
    if (idle && ConcussionMove.Level < ConcussionMoveCfg.StaggerIdleMinLevel) return;
    int s = ConcussionMove.StrafeSign(Time.time);                                 // pulsos de strafe no tempo (digital): ConcussionMove.cs:66
    if (s != 0) direction.x = Mathf.Clamp(direction.x + s, -1f, 1f);
}
```

```csharp
// modded-V5/Patches/Trauma/ImpactBotLayer.cs (bot — host; ICM prevalece sobre a IA)
using DrakiaXYZ.BigBrain.Brains;
using EFT;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Camada BigBrain de prioridade 90 (acima do SAIN ≤80), registrada junto de TraumaDownedLayer (TraumaBotFall.cs:90). Só tipos BigBrain aqui.</summary>
    internal class TraumaImpactLayer : CustomLayer
    {
        public TraumaImpactLayer(BotOwner botOwner, int priority) : base(botOwner, priority) { }
        public override string GetName() => "TraumaImpact";
        public override bool IsActive() => ImpactBotLayer.IsActive(BotOwner != null ? BotOwner.ProfileId : null);
        public override Action GetNextAction() => new Action(typeof(ImpactBotLogic), "TraumaImpact");
        public override bool IsCurrentActionEnding() => false;
    }

    internal class ImpactBotLogic : CustomLogic
    {
        public ImpactBotLogic(BotOwner botOwner) : base(botOwner) { }
        public override void Update(CustomLayer.ActionData data)
        {
            // fases: passos laterais (fraco) | giro + 2 passos freando (médio) | giro + mergulho (forte) | BotLay.IsLay=true (mergulho)
            // ref: BotMover.cs:432 (Sprint), :496 (GoToPoint), :392 (MovementPause); BotLay.IsLay (BotLay.cs:34-72)
            // TODO confirmar: ponto de destino em NavMesh (SamplePosition 1× por reação) e liberar a IA no fim (Stop() devolve a camada)
        }
    }
}
```

## 6. Fluxo de dados

```
[A] bala acerta → Player.ApplyDamageInfo (EFT/Player.cs:30463) → Postfix ImpactReactionPatch
 [B] portões: opção → região (Head/Chest/Stomach) → alvo vivo → local OU bot ≤ range e < teto
 [C] ImpactTiers.Of(SourceId) (1 TryGetValue; Compute 1× por munição: AmmoTemplate.cs:135/155/207) → AmmoTier{Strong, Pellet}
 [D] Score = base(região, tier) − 0,25×ArmorClass (piso 0,5) → ToLevel (cortes 0,5/1,2/2,0); chumbos do mesmo FireIndex só elevam
 [E] PushDirection: (HitPoint − MasterOrigin) horizontal → lateral/longitudinal em relação à frente do alvo
 [F1] jogador local: ImpactPlayerDriver.Begin → Tick (Plugin.Update)
        Hit:  SetTilt/SmoothedTilt (MovementContext.cs:2349/826) + RollNow → ImpactLookPatch (Player.Look Postfix, _headRotationVec)
        Turn: IsAxesIgnored=true (Class1728.cs:42 bloqueia Move/Rotate/SlowLean) + Player.Rotation absoluto; lean volta com a duração do giro; médio: 2 passos para a frente
        Dive: corpo reto → (recuo se !CanProne) → IsInPronePose=true + DiveSprintFake/PlayDive; trava solta ao fim do mergulho ou em 2,5 s
 [F2] bot: ImpactBotLayer.Begin → camada BigBrain TraumaImpact (prio 90) → BotMover.GoToPoint/Sprint (BotMover.cs:496/432) → BotLay.IsLay
 [G] fim: restaura lean/eixos; ResetAll no início e no fim de raid (TraumaState.ResetAll)
```

Fluxo do cambaleio sem comando: `Class1728.TranslateAxes` → `Player.Move(0,0)` (todo quadro) → Prefix (`ConcussionMovePatches.cs`) agora injeta o strafe do `StrafeSign` mesmo com direção zero quando `Stagger Without Input` e nível ≥ `Stagger Idle Min Level`.

## 7. Riscos e dependências

- **Patches existentes que podem conflitar:** `ConcussionMovePatch.Prefix` (mesmo `Move`; o driver usa `InOwnCall`, AP-07); `EffortRotatePatch` (mede `Rotate`; ignora `ignoreClamp` — o giro próprio não usa `Rotate`); `ConcussionLookPatch` (também soma ao `_headRotationVec`; o novo patch é separado e aditivo — somar, nunca atribuir); `ConcussionBotShock`/`TraumaDownedLayer` (mesma prioridade 90 para bots: `IsActive` de uma só camada por vez — se o bot estiver desmaiado, o desmaio prevalece e a reação é descartada).
- **Mãos do ICM (lição P-13.3, item 024/025):** nenhuma chamada nova de mãos além de `SetAim(false)` (já usada pelo desmaio). Giro, passos e mergulho **não** são iniciados durante cura/cirurgia/EmergencyDrop; **TODO confirmar** o estado de "sequência de mãos do ICM" a consultar (`BandAidController`/`HealRoutine`).
- **`IsAxesIgnored` compartilhado com o FIKA** (caído) e o BTR: contagem de donos; só soltar se **nós** o ligamos e o jogador não está desmaiado/caído (`ImpactPlayerDriver.ReleaseAxes`). Entrada de teclas fica ignorada durante a reação (spec); o `Look` livre (alt) continua.
- **Lean de outros mods** (Stances/TarkovIRL): o lean próprio sobrescreve o deles enquanto durar a reação; ao fim o alvo volta a 0 e eles reassumem.
- **Mod SAIN/BigBrain:** a camada nova usa `AddCustomLayer` com prioridade 90 (SAIN ≤ 80); se o BigBrain faltar, o bot **não** reage (sem a camada não há hold; `TraumaBotFall._layerRegistered`), em vez de brigar com a IA.
- **FIKA:** nenhum pacote novo. O lean/giro/posição do jogador seguem a pose já enviada. **TODO confirmar em jogo:** `Direction`/`MasterOrigin`/`FireIndex` preenchidos para o jogador **client** (bala de outro jogador simulada localmente).
- **Desempenho (critério da spec):** portões → 1 `TryGetValue` por golpe; sem alocação; `Stopwatch` só para o log de fim de raid (2 chamadas por golpe checado; **TODO confirmar** custo — se relevante, amostrar 1 em 8). Ordem de inicialização: `ImpactReactionCfg.Init` antes do `Harmony.PatchAll`.

## 8. Checklist de implementação

- [x] **Passo 0 (PA-01-11), antes da parte 1:** (a) log temporário `[Impacto-diag]` com `Direction`, `MasterOrigin`, `FireIndex`, `SourceId` do primeiro golpe recebido como host **e** como client do FIKA; (b) confirmar o indexador de template (`ItemFactoryClass.ItemTemplates`, [ItemFactoryClass.cs:281,332](../../../../references/eft-decompiled/Assembly-CSharp/ItemFactoryClass.cs#L281)) com um `SourceId` real; (c) medir 1000 golpes com e sem `Stopwatch` (se relevante, amostrar 1 em 8); (d) confirmar `Player.Rotation` (eixo do yaw e unidade, PA-01-02); (e) confirmar o nome do flag de cura de aliado do ICM (PA-01-09). Remover o log temporário ao fechar. _(o log `[Impacto-diag]` está ligado por `Impact Diagnostics Log`; as conferências (b)-(e) dependem do log do usuário em jogo)_
- [x] `ImpactReactionCfg` (seção 19 + cache) e os 2 `ConfigEntry` novos da seção 16; atualizar `PROPRIEDADES.md`.
- [x] `ImpactTiers` com o cache por munição (energia, escopeta, chumbo) + `ArmorClassFor` (capacete/colete com cache por jogador).
- [x] `ImpactReactionPatch` + `ImpactReaction.OnHit` (portões, nível, pausa, contador de chumbos, teto de bots) + log de custo de fim de raid.
- [x] `ImpactLookPatch` (roll aditivo) e a **parte 1** do driver (câmera + lean rápido + volta pelo ângulo) — build intermediário para o usuário calibrar.
- [x] Passos do nível fraco (laterais) e do médio (2 para a frente, depois do giro) via `Move` Prefix, somando ao comando; `Stagger Without Input` no 032; trava global `InertiaGate` (uma reação por vez).
- [x] **Parte 2:** giro absoluto por `Player.Rotation` (independente da sensibilidade) com `IsAxesIgnored` (contador de donos), trava de mira com teto, ADS desfeito antes, `_cameraOnly` para mãos/escada.
- [x] **Parte 3:** mergulho logo após o giro (`TraumaPose.PlayDive`/`DiveSprintFake`), com o corpo reto, e recuo do corpo quando `CanProne` é falso (PA-01-08).
- [x] Explosões: `ConcussionExplosionPatch` → `OnExplosion` pelo nível da zona.
- [x] Bots: `TraumaImpactLayer` registrada com `TraumaDownedLayer`, teto de bots e range.
- [x] `ResetAll` em `TraumaState.ResetAll` (início e fim de raid) e abortar por morte/desmaio/estado de movimento.
- [~] Compilar (0 erros/0 avisos), testar em jogo por partes (câmera → passos → giro → mergulho → bots → explosão → rajada com 10 bots) e atualizar as-build. _(compilado em 2026-11-12: 0 erros/0 avisos, v1.22.0; teste em jogo pelo usuário pendente)_

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ImpactReaction.ResetAll` chamado em `TraumaState.ResetAll` (início e fim de raid) — §4, §6[G]; zera registros, bots reagindo, driver e cache |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `OnHit`: jogador local por `IsYourPlayer`; bot só com `IsAI` + `AIData.BotOwner != null` (host); espelho FIKA não reage — §5; `ObservedPlayer.cs:570` |
| 3 | Alvos virtuais resolvidos; TODOS os overrides auditados — AP-03 | ✅ | `ApplyDamageInfo`/`Move`/`Rotate`/`Look` virtuais; override relevante só em `ObservedPlayer` (selado); patch na base — §2 |
| 4 | Mudança de estado via API canônica; side-effects mapeados — AP-04 | ✅ | `SetTilt`/`SmoothedTilt`, `IsAxesIgnored` (mesmo usado pelo FIKA/BTR), `Player.Move/Rotate`, `BotMover`/`BotLay` — nada de teleporte; side-effects (lean de outros mods) em §7 |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA | ✅ | `ResetAll` no início e no fim; aborta por morte/desmaio no `Tick` — §5, §8 |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (estado neutro) — AP-05 | ✅ | §3: liga/desliga desligado = comportamento de hoje; padrão da corrida e do mergulho **desligados** até validar; faixas fechadas |
| 7 | Re-invocação de método patcheado com reentry-guard — AP-07 | ✅ | O driver chama `Player.Move`/`Rotate` (patcheados): `InOwnCall` no Prefix de `Move` e `ignoreClamp:true` no `Rotate` (o Postfix do 034 ignora) — §5, §7 |
| 8 | Flags/caches validados contra o contexto atual após troca — AP-08 | ✅ | Cache de munição é determinístico (limpo no reset); registro por alvo reaproveitado e limpo; a trava de eixos só é solta se for nossa e o jogador não estiver caído — §5, §7 |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido | ✅ | Linhas lidas neste ciclo: Player.cs:30463/25756/25861/25877, MovementContext.cs:2349/826/2783/663, Class1728.cs:38-49, PlayerPhysicalClass.cs:467, BotMover.cs:392/432/496, AmmoTemplate.cs:97/133/135/155/207, DamageInfoStruct.cs:9-59/97-140. **TODO confirmar** (marcados): indexador `ItemTemplates[MongoID]`, estado de sequência de mãos do ICM (o getter `CanSprint` deixou de ser necessário: sem corrida) |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | O item não usa skill do EFT como lever |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum `INetSerializable` nem pacote novo; a pose e a posição seguem o que o jogo/FIKA já enviam |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Spec técnica criada via `/create-technical-spec` |
