# 035 — Reação direcional ao impacto · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [035-reacao-direcional-impacto-01-spec.md](035-reacao-direcional-impacto-01-spec.md)
**Spec técnica:** [035-reacao-direcional-impacto-02-spec-tech.md](035-reacao-direcional-impacto-02-spec-tech.md)
**Última review técnica:** [035-reacao-direcional-impacto-03-spec-tech-review-01.md](035-reacao-direcional-impacto-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-12 (ICM 1.22.0, provisório até o usuário validar em jogo)

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando diverge da spec técnica, este documento ganha.

## Arquivos alterados (build inicial)

Todos em `mods/TRL-ImmersiveCombatMedicine/modded-V5/` (fonte; `modded-V5` não está versionado no git).

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `Patches/Trauma/ImpactReactionCfg.cs` | Seção 19 do F12 (25 opções) + cache por SettingChanged filtrado por seção |
| CRIADO | `Patches/Trauma/ImpactTiers.cs` | Tipo de munição por `SourceId` (comum/pesada ≥ 3000 J/balote/chumbo; cache) e classe de blindagem pelo `BlockedBy` (cache por Id) |
| CRIADO | `Patches/Trauma/ImpactReaction.cs` | Núcleo: nível (região × munição − blindagem), direção do empurrão (lateral/longitudinal), pausa por alvo, contagem de chumbos por disparo + atirador, explosões, log de custo e diagnóstico |
| CRIADO | `Patches/Trauma/ImpactReactionPatch.cs` | Postfix de `Player.ApplyDamageInfo` (portões baratos) + log limitado de falhas |
| CRIADO | `Patches/Trauma/ImpactLookPatch.cs` | Postfix de `Player.Look`: roll aditivo da câmera no `_headRotationVec` |
| CRIADO | `Patches/Trauma/ImpactPlayerDriver.cs` | Máquina de fases do jogador local: Hit → Turn → Steps/Dive → Return; giro por `Player.Rotation` absoluto; trava `IsAxesIgnored` com teto; só câmera+lean com mãos/escada |
| CRIADO | `Patches/Trauma/ImpactBotLayer.cs` | Reação de bot (host): camada BigBrain prio 91 + dirigente (giro por `BotSteering`, passos por `BotMover.GoToPoint`, mergulho por `TraumaPose.BotStumbleDown`) |
| MODIFICADO | `Patches/Trauma/ConcussionMovePatches.cs` | Prefix de `Player.Move`: passos do nível fraco somam ao comando; cambaleio também sem comando (`Stagger Without Input`); guarda `InOwnCall` |
| MODIFICADO | `Patches/Trauma/ConcussionMoveCfg.cs` | `Stagger Without Input` e `Stagger Idle Min Level` (seção 16) |
| MODIFICADO | `Patches/Trauma/ConcussionMove.cs` | `Level`, `IsSuspendedFor`; o sorteio de tropeção é pulado se há reação do 035 em curso |
| MODIFICADO | `Patches/Trauma/ConcussionBotShock.cs` | `IsHeld`; sem tropeço de bot durante reação do 035 |
| MODIFICADO | `Patches/Trauma/ConcussionExplosionPatch.cs` | Chama `ImpactReaction.OnExplosion` pelo nível da zona (parede derruba um nível) |
| MODIFICADO | `Patches/Trauma/TraumaBotFall.cs` | `HasLayerFor` e registro da camada `TraumaImpactLayer` (prio 91) no `RegisterLayerCore` |
| MODIFICADO | `Patches/Trauma/TraumaState.cs` | `ResetAll` chama `ImpactReaction.ResetAll()` |
| MODIFICADO | `TRLImmersiveCombatMedicinePlugin.cs` | `ImpactReactionCfg.Init(Config)`, `ImpactPlayerDriver.Tick` e `ImpactBotLayer.Sweep` no `Update`; versão 1.22.0 |
| MODIFICADO | `TRL-ImmersiveCombatMedicine.csproj` | Versão 1.22.0; referência `UnityEngine.AIModule` (NavMesh dos passos de bot) |
| MODIFICADO | `PROPRIEDADES.md` | Seção 19 nova e 2 entradas na seção 16 |

## Diferenças em relação à spec técnica

- **Mergulho vem desligado** (`Dive Enabled = false`) até o usuário validar em jogo, como a spec funcional pede.
- **Só tiro (`EDamageType.Bullet`) reage.** Faca e fragmento de granada não entram (a explosão usa a zona da concussão, item 033).
- **Cache de blindagem simplificado:** por Id do item (`BlockedBy`), sem TTL de 10 s; uma travessia do equipamento só na 1ª vez de cada Id.
- **Direção:** `HitPoint − MasterOrigin`, com reserva para `DamageInfoStruct.Direction` se a origem vier zerada (cliente FIKA). O log `[Impacto-diag]` imprime os dois para o usuário comparar.
- **Camada de bot:** prioridade 91 registrada ao lado da 90 no `RegisterLayerCore`; ativa só se o bot não está retido pelo desmaio/queda/tropeço.
- **Sinal da inclinação da câmera** não foi comprovado (convenção do Unity): padrão = câmera inclina para o lado do empurrão; se estiver invertida, ligar `Camera Tilt Flip` (F12 avançado).
- **Mergulho no jogador:** `CanForcePose` + `CanProne`; sem espaço, o corpo recua até ~1 s; sem espaço nem assim, só gira (log `[Impacto] sem espaço para deitar`).

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | Chumbos contados por disparo (+ atirador); 1º chumbo = fraco; cortes por `Pellets For Medium/Strong`; balote/≥ 3000 J = forte direto |
| PA-01-02 | C · 🟡 | Giro por `Player.Rotation` absoluto (`MoveTowardsAngle`), sem depender do mouse |
| PA-01-03 | C · 🟡 | Sem corrida/sprint/estamina; sequência Hit → Turn → Dive |
| PA-01-04 | A · 🟡 | Classe de blindagem por `BlockedBy` com cache por Id |
| PA-01-05 | A · 🟡 | `Lateral Step Seconds` e `WantsStep` implementados; passos do médio chamam `Move` com a trava |
| PA-01-06 | A · 🟡 | `Reaction Intensity`, `Level Cut Medium/Strong` no F12 avançado |
| PA-01-07 | B · 🟡 | Uma reação por vez (driver, camada de bot, tropeço 032); camada de bot 91 cede ao desmaio |
| PA-01-08 | B · 🟡 | Sem plano B: recuo do corpo até `CanProne` (≤ ~1 s), sem espaço só gira |
| PA-01-09 | A · 🟡 | `UsingMeds`/`IsRedirectingHeal`/sem arma nas mãos → só câmera e lean |
| PA-01-10 | C · 🟢 | Stubs corrigidos (`_cameraOnly`, `ReleaseAxes(me, …)`, `LocalValid`, atirador na chave) |
| PA-01-11 | A · 🟢 | Passo 0: log `[Impacto-diag]` + resumo de custo; demais conferências dependem do log do usuário |

## Mudanças posteriores

- **1.22.1 (2026-11-12, pedido do usuário):** tecla de teste que simula um tiro recebido. `Test Key Simulate Hit` (padrão `=`) + opções `Test Shot Target/Region/Ammo/Pellets/Armor Class/Angle Degrees` (seção 19). Passa pelo mesmo `ImpactReaction.Core` do tiro real (pausa, chumbos, nível, direção). `ImpactReaction.OnHit` foi dividido em `OnHit` (portões/leitura do golpe) + `Core`; `ConcussionBotShock.PickBotTarget` extraído para escolher o bot. A tecla `=` também é o padrão de `Test Key Concuss Nearest Bot` (032): quando iguais, só o tiro simulado roda.

- **1.22.2 (2026-11-12):** (1) **Mergulho:** a 1.22.1 girava o corpo antes e o estado do animador deixava de ser o de partida aceito pelo mergulho (log: estado `-31136456`, "não leva ao sprint; deita normal"). Agora o mergulho começa ~0,08 s depois do tiro, ainda em pé, e o giro roda DURANTE ele. (2) **Tudo junto:** lean, câmera, mergulho/giro e passos rodam em paralelo (os passos do médio começam no meio do giro); o plano é decidido 0,08 s depois do tiro (junta os chumbos do mesmo disparo). (3) **Mola:** lean/câmera e giro seguem molas amortecidas (`Spring Frequency Hz`, `Spring Damping Ratio`) em vez de `MoveTowards`; variação aleatória (`Reaction Variation Percent`). (4) Bots: mesmo paralelismo (mergulho logo, giro durante ele). `ImpactPlayerDriver` e `ImpactBotLayer` reescritos (fases exclusivas viraram componentes paralelos).
- **1.22.3 (2026-11-13):** (1) empurrão vertical da câmera (mola própria no `_headRotationVec.x`): tiro de frente sobe, de trás (nuca) desce, e volta (`Camera Pitch Degrees`, `Camera Pitch Flip`); (2) passos de reação em **arrancada**: `MovementContext.SetCharacterMovementSpeed` vai da velocidade atual até `MaxSpeed` e desacelera durante os passos, devolvendo a velocidade original no fim (`Step Burst Percent`; fraco usa 40%). Sprint real NÃO foi usado (estamina, corte de sprint da concussão, API de sprint).
- **1.23.0 (2026-11-13):** conflito com o tropeço da concussão (032): depois de um tiro com reação ou golpe na cabeça, `ConcussionMove.TryStumble` não sorteia por `Stumble Block After Hit Seconds` (padrão 4 s; não consome o sorteio; passada a janela volta ao normal). Em BOT, golpe na cabeça (`EShockKind.Impact`) não sorteia tropeço (o mergulho é o da reação; bots sorteiam uma vez só, então o bloqueio vale para sempre). Mergulho do tiro é sempre na direção do impacto.
- **1.24.2 (2026-11-13) — bug de direção no FIKA (relato real: o amigo andava sempre para a mesma parede, de frente ou de costas):** no cliente da vítima o FIKA reconstrói o golpe (`FikaPlayer.HandleDamagePacket`, `DamagePacket`) só com `Direction`, `HitPoint`, `HitNormal`, `DamageType`, `PenetrationPower`, `BlockedBy`, `DeflectedBy`, `ArmorDamage`, `SourceId` e `Player`; **`MasterOrigin` e `FireIndex` chegam zerados**. A conta `HitPoint − MasterOrigin` virava "da origem (0,0,0) do mapa até o impacto" (direção fixa no mundo). Agora a direção do empurrão é `DamageInfoStruct.Direction` (vale no host e no cliente); `HitPoint − MasterOrigin` só como reserva, se a origem existir. Consequência conhecida: com `FireIndex` sempre 0 no cliente, a contagem de chumbos agrupa por atirador + janela de 0,15 s (dois disparos de escopeta seguidos dentro de 0,15 s contariam juntos; improvável).
- **1.24.3 (2026-11-13) — rajada/pistola não faz andar (relato real: 1 tiro de pistola no peito deu passos):** (1) nível **fraco = só câmera e lean**, sem passos (sai `Steps Weak`); bots não reagem no fraco; (2) **trava de movimento** (`Movement Reaction Lockout Seconds`, 3 s): depois de uma reação médio/forte que mexe o corpo, os tiros seguintes do mesmo alvo só dão susto de câmera (jogador) ou nada (bot); (3) **tiros em sequência** (≤ 1,5 s) dão susto cada vez menor (`1/(1+0,6·n)`) e o peito dá 60% do susto da cabeça. Análise do 9x19 tracer (≈ 500 J, dano 58): sempre nível fraco; sem proteção na cabeça o tiro mata (sem reação). A regra "peso pelo dano" ficou para depois do teste com 5.56/7.62.
- **1.24.4 (2026-11-13) — andar bêbado × inércia:** o desvio lateral do cambaleio (032, `ConcussionMovePatch`, inclusive `Stagger Without Input`) e o teto de velocidade (`UpdateSpeedCap`, que cortava a arrancada dos passos) ficam suspensos enquanto `ImpactPlayerDriver.Active` e por 0,4 s depois (`ConcussionMove._impactUntil`); mãos, atraso da arma e corte de sprint seguem. Bot: `TraumaBotDaze.SuppressIdle` não faz o `MovementPause` do anda-e-para enquanto `ImpactBotLayer.IsBusy`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-12 | Build concluído via `/code-mod` (ICM 1.22.0, compilado 0 erros/0 avisos; não instalado no jogo) |
| 2026-11-12 | Tecla de teste do tiro recebido (ICM 1.22.1) |
| 2026-11-12 | Reação em paralelo + mola + correção do mergulho (ICM 1.22.2) |
| 2026-11-13 | Empurrão vertical da câmera + passos em arrancada (ICM 1.22.3) |
| 2026-11-13 | Bloqueio do tropeço 032 depois de um tiro (ICM 1.23.0) |
| 2026-11-13 | Direção do empurrão passa a usar `Direction` (FIKA zera `MasterOrigin`) — ICM 1.24.2 |
| 2026-11-13 | Fraco sem passos + trava de movimento + susto que se acostuma (ICM 1.24.3) |
| 2026-11-13 | Cambaleio da concussão suspenso durante a reação ao impacto (ICM 1.24.4) |
