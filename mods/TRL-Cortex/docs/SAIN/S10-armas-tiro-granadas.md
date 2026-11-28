---
title: SAIN — S10 — Armas, tiro e granadas
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S10 — Armas, tiro e granadas

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S10-lista-arquivos.txt`](S10-lista-arquivos.txt). Inventário: [`S10-inventario-membros.md`](S10-inventario-membros.md) (22 arquivos, 3976 linhas, 35 tipos, 14 patches).
> Contexto vanilla: EFT núcleo [N04b](../EFT-NUCLEO/N04b-mira-e-tiro.md) (mira e tiro) e [N11](../EFT-NUCLEO/N11-subsistemas-combate.md). Liga com S04 (visão e fogo amigo), S06 (alvo de supressão), S08 (patch "atira em qualquer estado"), S09 (decisões).

## 1. Resumo em linguagem simples

- **Como o bot atira.**
  1. Escolhe um inimigo visível e atirável. Mira no ponto do corpo do jogo, puxado para a altura do tronco se a opção estiver ligada.
  2. **Compensa a queda da bala e o movimento do alvo** (avanço pela velocidade do inimigo).
  3. Passa pelo teste de fogo amigo e só dispara com a mira pronta e o olhar a menos de ~32° do ponto.
- **O SAIN troca o "quando apertar o gatilho" do jogo:**
  - em semiautomático, o intervalo entre tiros cresce com a distância (de 0,1 a 4 s);
  - em automático, a rajada vai de 2 s a menos de 10 m até tiro único além de 50 m;
  - o modo de tiro muda pela distância: único de longe, automático de perto.
- **O tempo de mira** é recalculado pelo SAIN: curvas do jogo por ângulo e distância, cobertura, movimento, luneta, "reação rápida de perto" e o fator do equipamento do inimigo (S06: fixo em 1,25, mira ~20% mais rápida).
- **Dispersão:** em combate, o SAIN **tira** a dispersão de "tiro ruim" e o recuo do jogo do ponto de mira, e aplica **o próprio recuo** no olhar.
- **Supressão.**
  - **Dar:** atira no ponto visível do caminho do inimigo que sumiu, se ele foi visto ou atirou há pouco (tempos da personalidade), com pente acima de 33%.
  - **Receber:** cada bala que passa a menos de ~10 m soma pontos pelo calibre, menos a resistência. Em quatro níveis, piora precisão, visão e audição. Cai 1 ponto por segundo.
  - **Pendência do S04 respondida:** o bloqueio por obstáculo do fork **quase não atrapalha** a supressão. O alvo é um ponto que o bot vê, e o raio do fork só bate em terreno e paredes. Ele barra o tiro quando o cano está atrás da própria cobertura, o que é correto.
- **Granadas.**
  - **Arremesso:** só contra inimigo **não visto** há 3 s ou mais, entre 8 e 75 m, nenhum colega a menos de 8 m do alvo; ângulos baixos dentro de prédio. Mira a última posição conhecida ou a esquina por onde o inimigo some; erra mais de longe. **Quem lança é o decisor**, no momento da decisão (o S03 já tinha visto que a ação da camada não lança).
  - **Reação:** o bot "vê" a granada a menos de 10 m, quando ouve o quique, ou por um teste de visão que **só olha o primeiro metro** e enxerga granadas através de paredes. Depois do tempo de reação, avisa o grupo e entrega o perigo ao **sistema de fuga do jogo**.
  - **Explosão:** todo bot a até 200 m que já conhece o lançador recebe a **posição atual do lançador** (com erro de 10% da distância), não a do estouro.
- **Defeitos:**
  1. **Recuo zerado em ~1 tiro a cada 4.** O teste de "recuo acabou" não usa valor absoluto. Quando o sorteio dá os dois ângulos negativos, o recuo some no frame seguinte. **O fork corrige** (🔧).
  2. **O tiro do SAIN pula efeitos do jogo.** O patch de tiro substitui o do jogo e deixa de disparar o evento "gatilho apertado". Quem escuta esse evento para de funcionar com bot do SAIN: a supressão vanilla, os dados de corpo, a camada do Zryachiy, a dos sectários e a escolha de inimigo do BigPipe. Também deixa de contar os tiros da cobertura, que o jogo usa para decidir sair dela.
  3. **Atirar em qualquer estado do corpo** (S08) se confirma: o tiro mirado do SAIN só para quando o bot corre. Pulando, abrindo porta, escalando ou deitando, ele continua.
  4. Código morto:
     - o detector de "mãos travadas" (as chamadas estão comentadas);
     - o reabastecimento de pentes;
     - o rastreador de velocidade de granada;
     - o ponto de perigo de granada do SAIN (nunca preenchido).
- **Fork:**
  - corrige o recuo 🔧;
  - espalha a supressão (3°; 22° no "tiro desesperado" contra quem não foi visto) 🔧;
  - suprime também com a posição relatada pelo grupo 🔧;
  - passa a respeitar o fogo amigo no tiro à mão 🔧;
  - faz a mira deslizar entre alvos em vez de pular 🔧;
  - troca o `StringBuilder` da depuração (➖: o original já não alocava).

## 2. O tiro mirado — `SAINShootData`, `AimClass`, `Shoot` e o modo e a cadência (`Firemode`, `Firerate`)

### 2.1 Escolher e atirar — `SAINShootData`

`SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs:10-358`. Tick "em combate". O construtor `SAINShootData` só liga ao bot. `Init` e `Dispose` assinam a remoção de inimigo (`CheckClearEnemy`).
- `ShootAnyVisibleEnemies` (`:99-116`), chamado pelas ações (S03): nada durante a recarga, nem correndo. Senão, `GetEnemyToShoot` (`:81-97`):
  - o inimigo prioritário;
  - depois o primeiro visível há mais de 0,33 s (`CheckEnemiesForShootableTargets`);
  - em cada caso atualiza a luneta (`UpdateADS`, §3).
- `AimAndShootAtEnemy` (`:136-182`):
  - com arma, bala e sem recarga;
  - pode mirar (§2.2);
  - ponto (`GetAimTarget`, `:298-315`): o ponto do corpo do jogo, com a parte do corpo a menos de 6 m (`GetEnemyPartToShoot`), puxado para baixo até o tronco se a opção global liga (`FindCenterMassPoint`, `CheckYValue`);
  - liga a lanterna (§3.2), mira (`AimAtTarget`) e, com a mira pronta, aperta o gatilho (`ShootWhenAimComplete`, `LastShotEnemy`, `_shooting`).
- `CheckEndShoot` (`ManualUpdate`): solta o gatilho sem bala, recarregando, com o alvo morto ou quando o jogo já parou. `EndShoot`.
- Troca de arma (`SelectWeapon`, `FindOptimalWeaponForDistance`, `:242-291`, `TryChangeWeapon`, `IsWeaponDurableEnough`, `optimalSlot`, `_nextCheckOptimalTime`, `_nextChangeWeaponTime`):
  - só roda **na pistola, sem bala, sem conseguir voltar à principal**;
  - a conta `Mathf.Abs(distance - primaryEngageDist ?? 0)` vira 0 quando a principal não serve, e então ela "ganha" sempre. Caso raro.

### 2.2 Mirar — `AimClass`

`SAIN/Classes/Bot/WeaponFunction/AimClass.cs:10-159`. Tick "fora de espera". O construtor `AimClass` só liga ao bot.
- `AimAtTarget` (`:55-111`):
  1. sem bala ou recarregando, larga;
  2. soma a **queda da bala e o avanço** pela velocidade do inimigo (`PlayerMovementController.Util.CalculateBallisticOffset`, S08 §4);
  3. passa por um suavizador por inimigo, que pula quando muda o alvo (`_lastAimEnemy`);
  4. entrega o ponto à mira do jogo;
  5. **fogo amigo** (S04: o original só olha colegas na linha) → se bloqueia, larga;
  6. aponta o olhar (`LookToPoint`). Pronto = a mira do jogo terminou **e** o bot olha a menos de ~32° (produto escalar 0,85) ou já está atirando.
- `CanAim` (`checkCanAim`, `canAim`, `:125-140`, `OnAimAllowedOrBlocked`): só bloqueia **correndo**; os outros bloqueios estão comentados.
- `CheckLoseTarget` e `LoseAimTarget`; `AimStatus` lê e escreve o estado da mira do jogo; `LastAimTime` vem do patch do tempo (§6).

### 2.3 Gatilho, rajada e modo — `Shoot`, `Firemode` e `Firerate`

- O patch de tiro (§6) chama:
  - `FullAutoBurstLength` (`SAIN/Helpers/ShootHelpers.cs:8-40`, classe `Shoot`): rajada = `1 − distância/50`, ÷ modificador da arma, × multiplicador do preset; 2 s a menos de 10 m, quase zero além de 50 m. A metralhadora suprimindo dá 0,75 s; a arma fixa, 1,5 s;
  - `CalcFirerateInterval` (`SAIN/Classes/Bot/WeaponFunction/Firerate.cs:15-23`) → `SemiAutoROF` (`:47-61`): `distância ÷ (espera por metro ÷ modificador)`, limitado entre `MIN_FIRE_RATE_INTERVAL` e `MAX_FIRE_RATE_INTERVAL` (0,1 e 4 s). No automático × `MAX_FIRE_RATE_COEF_FULLAUTO`, com sorteio de ±25% (`FIRERATE_RANDOMIZATION_COEF`; o comentário fala em 15%). `GetPerMeter` (`PERMETER_SETTINGS`, padrão 80) e `UpdateSettings` vêm do preset (construtor estático `Firerate`, `WeaponInfo`).
- `InverseScaleWithLogisticFunction` (`ShootHelpers.cs:42-46`) sem uso.
- `Firemode` (`SAIN/Classes/Bot/WeaponFunction/Firemode.cs:13-137`), a cada 0,5 s (`_swapFreq`, `_nextSwapTime`):
  - `CheckSwapFireMode` só fora de recarga, interação, tiro e arma fixa;
  - `GetModeToSwap` (`:47-96`): metralhadora e "trapaceiro" sempre no automático; além de `SwapToSemiDist` (ou com a opção "só semi"), único; abaixo de `SwapToAutoDist`, automático, rajada ou dupla ação. Entre os dois, não troca;
  - `SetFireMode` e `CanSetMode`;
  - sem inimigo, `TryCheckWeapon` (`CheckMagTimer`, `CheckChamberTimer`, `NextCheckTimer`) faz o bot **conferir o pente ou a câmara** a cada 3 a 9 min (animação do jogo).

## 3. Luneta e lanterna — `AimDownSightsController` e `BotLightController`

### 3.1 Luneta — `AimDownSightsController`

`SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs:9-210`. Tick "em combate". O construtor `AimDownSightsController` só liga ao bot. `ManualUpdate` (`:19-27`) baixa a luneta ao correr e aplica.
- `UpdateADSstatus` (`:29-53`, `_timeLastCheckedStatus`): a personalidade "sorrateira" não mexe na luneta com o inimigo a menos de 40 m e invisível, para não fazer barulho.
- `GetADSStatus` (`:144-194`) e `ShallAimDownSights` (`:59-118`), com `CurrentADSstatus` e `LastADSstatus`:
  - nunca recarregando, correndo ou em porta;
  - de pé atirando, atirando de longe ou suprimindo para o grupo → sempre;
  - inimigo visível, visto ou ouvido há menos de 5 s, luta próxima ou indo para a cobertura → se a última posição está a mais de 10 m (fica até 5 m);
  - na cobertura, depois de 3 s, 60% de chance ou a mais de 10 m.
- `SetADS` (`:120-137`, `ADS_UPDATE_COOLDOWN` 0,2 s, `_timeLastADSUpdate`, `AimingDownSights`): escreve a mira "forçada" do jogo e chama `SetAim`. Os estados ficam no enum `EAimDownSightsStatus`.

### 3.2 Lanterna — `BotLightController`

`SAIN/Classes/Bot/WeaponFunction/BotLightController.cs:8-153`. Tick "fora de espera". O construtor `BotLightController` só liga ao bot.
- `updateLightToggle` (`:26-33`): com camada do SAIN ou inimigo, troca no máximo a cada ~1 s (`_changelightFreq`, `_nextLightChangeTime`, `setLight`, `ToggleLight`, `wantLightOn`).
- `HandleLightForEnemy` (`:87-133`): fora da busca e sem atirar.
  - Liga com o inimigo **visto** a até 36 m que não está olhando, ou visível há 0,75 s a até 36 m. Desliga além de 40 m, ou sumido há 1,5 a 6 s (`randomizedTurnOffTime`, `_nextRandomTime`, `_randomFreq`, `_randomTime`, `_minRandom`, `_maxRandom`).
  - **Não olha a hora do dia**: liga de dia também (o efeito da lanterna na visão é do S04).
- `HandleLightForSearch` (`:70-83`, `DISTANCE_TO_CORNER_TURN_LIGHT_ON` 15 m, `TURN_LIGHT_OFF_AFTER`, `_timeWithinDistanceSearch`): liga perto de cada esquina durante a busca (S11). `ToggleLaser` é vazio.

## 4. Supressão — `SAINBotSuppressClass`, `SuppressionConfig`, `SuppressionHelpers` e `ManualShootClass`

### 4.1 Dar supressão — `SAINBotSuppressClass` e `ManualShootClass`

`SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:14-532`. Tick "fora de espera". O construtor `SAINBotSuppressClass` só liga ao bot. O `ManualUpdate` roda o estado, o decaimento e o fim da supressão (§4.2). `Init` e `Dispose` assinam a remoção de inimigo (`EnemyRemoved`).
- `TrySuppressAnyEnemy` (`:101-209`), chamado pelas ações de cobertura, troca de cobertura, avanço, busca e grupo (S03):
  - desligado pelo preset global ou da personalidade, recarregando, ou correndo → não;
  - pente ≥ 33% e ≥ 2 balas (`CalcAmmoRatio`);
  - continua o atual enquanto vale (`SuppressingTarget`, `_suppressTime`, `CheckEndSuppression`, `UpdateSuppressionVector`);
  - tenta o prioritário, depois o último suprimido (`LastSuppressedEnemy`);
  - troca de alvo no máximo a cada 0,5 s (`CHANGE_SUPP_TARGET_FREQ`, `_nextChangeSuppTargetTime`), **reordenando a lista compartilhada** de inimigos pelo ponto visível (o mesmo problema do S09 §7).
- `TrySuppressEnemy` (`:248-263`) e `CanSuppressEnemy` (`:265-281`): só inimigo **invisível**, não zumbi, visto há pouco ou que atirou no bot ou acertou o bot há pouco (`TimeSinceSeenToSuppress`, `TimeSinceShotAtToSuppress`, `TimeSinceShotToSuppress`, da personalidade).
- O alvo é o `SuppressionTarget` (o ponto **visível** do caminho do inimigo, S06).
- `SuppressPosition` (`:283-302`): `ManualShoot.TryShoot`; marca o inimigo como suprimido (`EnemyBeingSuppressed`); segura 0,25 s (0,1 s na metralhadora). `ResetSuppressing` desfaz.
- ⚠️ `EnemyRemoved` (`:515-522`) compara o inimigo removido com **quem suprimiu o bot** (`LastSuppressByEnemy`) e então cancela **a supressão que o bot está dando**. Mistura os dois lados; efeito pequeno.

`ManualShootClass` (`SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs:9-144`), o tiro à mão (supressão e tiro às cegas, S08 §6). Tick "fora de espera". O construtor `ManualShootClass` só liga ao bot.
- `TryShoot` (`:68-101`): pode atirar (`CanShoot`, `:108-137`), olhar a até 10° do ponto, fogo amigo livre → aperta o gatilho e guarda `ShootPosition`, `Reason` e `ManualShootEnemy` (`_timeStartManualShoot`).
- `CheckReset` (a cada frame, pelo `ManualUpdate`): solta após 2 s, sem bala ou com o alvo morto (`Reset`, `CheckClearEnemy`).
- Em `CanShoot`, o teste "tiro limpo" está comentado (`:110-114`); o fork o liga (§8).

**Pendência do S04 (bloqueio por obstáculo do fork):**
- a supressão passa por `TryShoot` → `UpdateFriendlyFireStatus`;
- no fork, esse teste lança um raio do cano até a distância do alvo na máscara de terreno e paredes (`HighPolyWithTerrainMask`, `EFT: LayerMaskClass.cs:102`, **sem folhagem**);
- como o alvo é um ponto que o bot **vê**, o raio quase sempre passa. Bloqueia quando o cano está atrás da própria cobertura (atiraria na parede);
- **veredito ajustado:** de ⚠️ para "efeito pequeno, a medir em raid". Ver §8.

### 4.2 Receber supressão — `SuppressionConfig` e `SuppressionHelpers`

- `CheckAddSuppression` (`SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs:325-351`), chamado pela audição quando uma bala passa perto (S05, `SAINHearingSensorClass.cs:103`):
  - pontos pelo calibre do inimigo (`getSuppNum`, `defaultNum` 2);
  - distância (`scaleSuppDist`, `:353-364`): ×1,5 a menos de 0,5 m; cheio até 4 m; cai a zero entre 4 e 10 m;
  - resistência = média entre a do bot e a da personalidade (`getResistance`, `calcResistance`; com 100%, imune);
  - teto 30; cai 0,25 a cada 0,25 s (`decaySuppression`, `clampAndUpdateSuppression`, `_decayTime`).
- Estado (`checkState`, `:425-447`, a cada 0,5 s, `_tickTime`): `SuppressionHelpers.FindActiveState` (`SAIN/Classes/Bot/WeaponFunction/SuppressionHelpers.cs:9-38`) escolhe extremo, pesado, médio ou leve pelo limite (`SuppressionConfig.IsActive`, `Threshold`, `SAIN/Classes/Bot/WeaponFunction/SuppressionConfig.cs:3-23`).
  - `applyNewState` (`SAINBotSuppressClass.cs:463-477`) aplica modificadores temporários ao bot (`createMods`, `_temporaryStatModifiers`, `clearModifiers`): `PrecisionSpeedCoef`, `AccuracySpeedCoef`, `GainSightCoef`, `ScatteringCoef`, `VisibleDistCoef` e `HearingDistCoef`, × o multiplicador global (a dispersão entra duas vezes, normal e prioritária). Dispara `OnSuppressionStateChanged`.
- `IsSuppressed` (médio ou mais) e `IsHeavySuppressed` (pesado ou mais) travam inclinação, avanço e troca de cobertura (S08, S09). `CurrentState`, `LastState` e `SuppressionNumber`.
- ⚠️ `calcResistance` devolve 1 sem aplicar resistência quando o valor é exatamente 1. Caso de borda.

## 5. Granadas — `BotGrenadeManager`, `GrenadeThrowDecider`, `GrenadeReactionClass`, `GrenadeTrackerClass`, `GrenadeVelocityTracker` e `GrenadeController`

### 5.1 Lançar — `GrenadeThrowDecider` e `BotGrenadeManager`

`BotGrenadeManager` (`SAIN/Classes/Bot/WeaponFunction/Grenades/BotGrenadeManager.cs:6-45`): tick "fora de espera". O construtor `BotGrenadeManager` cria `GrenadeThrowDecider` e `GrenadeReactionClass`; `Init`, `ManualUpdate` e `Dispose` repassam. `MyGrenade` é escrito pelos patches (§6) e não é lido.

`GrenadeThrowDecider` (`SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeThrowDecider.cs:9-441`). O construtor `GrenadeThrowDecider` desliga o tick. `UpdatePresetSettings` (`:51-69`) lê do preset:
- `_grenadesEnabled`, `_canThrowGrenades`, `_canThrowAtVisEnemies`, `_canThrowWhileSprint`;
- distâncias: `_minEnemyDistToThrow`, `_minFriendlyDistToThrow`, `_minFriendlyDistToThrow_SQR`, `_minThrowDistPercent`, `_blindCornerDistToThrow`, `_blindCornerDistToLastKnown_Max_SQR`, `_checkThrowPos_HeightOffset`;
- frequência: `_throwGrenadeFreq`, `_throwGrenadeFreqMax`.

Fixos: `_timeSinceSeenBeforeThrow` 3 s, `_maxTimeSinceUpdatedCanThrow` 120 s, `_maxEnemyDistToCheckThrow` 75 m, `_friendlyCloseRecheckTime`, `_sayNeedGrenadeFreq`, `_sayNeedGrenadeChance` (`_nextSayNeedGrenadeTime`).
- `GetDecision` (`:90-138`), chamado pela decisão (S09 §4.1):
  - IA × IA só se o preset deixa;
  - já lançando → "sim";
  - `CheckCanThrow` (`:140-174`): não trocando de arma, recarregando, correndo (padrão) ou com as mãos ocupadas; respeita o intervalo (`_nextPossibleAttempt`);
  - `CanThrowAtEnemy` (`:176-214`): o inimigo **não** visível nem em linha de visão, visto há 3 s ou mais, notícia há menos de 120 s, a última posição entre 8 e 75 m;
  - sem granada → pede uma ao grupo (5%, a cada 10 s);
  - `FindThrowTarget` (`:216-237`) + `TryThrowGrenade` (`:321-340`) → **lança aqui** (`DoThrow` do jogo).
- Alvo:
  - a última posição (`TryThrowToPos`, `:263-273`), com os ângulos de prédio (5° e 15°, `_indoorAngles`) ou de fora (15° a 45°, `_outdoorAngles`);
  - senão, a esquina visível a até 5 m dela (`CheckCanThrowBlindCorner`, `:239-261`), a 5°.
- Erro de mira:
  - `GetThrowDispersion` (`:275-293`): 0,5 m até 10 m, 5 m a 50 m (`MIN_THROW_DISPERSION`, `MAX_THROW_DISPERSION`, `MIN_THROW_DISTANCE_DISPERSION`, `MAX_THROW_DISTANCE_DISPERSION`);
  - `Randomize`: o erro de profundidade é o dobro do lateral;
  - `GetHeightJitter`: altura, menor dentro de prédio e com mais dificuldade.
- `CanThrowAGrenade` (`:342-416`, `_validThrowsBuffer` fixo de 6, `_maxPower`):
  - testa cada ângulo no verificador de arremesso do jogo (`GClass577`, alias `GrenadeThrowChecker` no próprio arquivo);
  - escolhe o de menor força com 60 a 80% de chance (`GetThrowBestRange`, pela dificuldade), senão um válido ao acaso.
- `CheckFriendlyDistances` (`:418-435`): nenhum membro a menos de 8 m do alvo.

### 5.2 Reagir — `GrenadeReactionClass`, `GrenadeTrackerClass` e `GrenadeVelocityTracker`

`GrenadeReactionClass` (`SAIN/Classes/Bot/WeaponFunction/Grenades/GrenadeReactionClass.cs:68-168`). O construtor `GrenadeReactionClass` só liga ao gerente. `Init` e `Dispose` (`:81-116`) assinam os eventos do controlador de granadas (§5.3) e limpam `EnemyGrenadesList`.
- `EnemyGrenadeThrown` (`:118-132`): granada de um inimigo **ativo** a até 125 m (`MAX_ENEMY_GRENADE_DIST_TOCARE`) → cria um rastreador com tempo de reação (`GetReactionTime`, `:161-167`: 0,25 s ÷ dificuldade, ±25%, entre 0,2 e 1 s). Granada de outro → **direto ao sistema de fuga do jogo** (`BewareGrenade.AddGrenadeDanger`).
- `ManualUpdate` atualiza os rastreadores; `GrenadeCollision`, `GrenadeDangerUpdated` e `RemoveGrenade` repassam e limpam.
- `DangerGrenade` e `GrenadeDangerPoint` **nunca são preenchidos** (o ponto de perigo do SAIN é sempre nulo).

`GrenadeTrackerClass` (`SAIN/Classes/Bot/GrenadeTrackerClass.cs:7-137`):
- "vista" (`Spotted`, `SetSpotted`, `TimeSpotted`):
  - ao nascer a menos de 10 m;
  - ao quicar a menos de 75% do alcance do som (`CheckHeardGrenadeCollision`);
  - a menos de 3 m (`GrenadeDistance`);
  - ou pelo teste de visão a 20 Hz (`CheckVisibility`, `:95-107`, `_nextCheckRaycastTime`).
- ⚠️ O raio de `CheckVisibility` tem **1 m** (`:106`), não a distância até a granada. Com o olhar a menos de ~75° dela, o bot "vê" granadas **através de paredes**.
- Passado o tempo de reação (`CanReact`, `_reactionTime`, `_sentToBot`), fala "granada!" (ou "olha!" para não-explosiva) e entrega o ponto de perigo ao jogo. `UpdateGrenadeDanger` (`_updated`) atualiza o ponto uma vez. `Grenade`, `DangerPoint`, `TimeSinceSpotted`, `_bot`.

**A fuga real é a do jogo** (`BewareGrenade`). A decisão "desviar de granada" do SAIN não existe (S09 §4.3). A camada de ameaça do S03 reage ao estado vanilla.

`GrenadeVelocityTracker` (`GrenadeReactionClass.cs:12-66`, `Velocity`, `VelocityMagnitude`, `GRENADE_UPDATE_FREQUENCY`, `Awake`, `Update`, `GrenadeDestroyed`, `_rigidBody`, `_grenade`, `_rigidBodyField`, `_nextUpdateTime`): componente que **nada adiciona** a objeto algum. Sem uso.

### 5.3 O controlador do mundo — `GrenadeController`

`SAIN/Components/GrenadeController.cs:16-214`, no gerente (S02). `Subscribe` e `UnSubscribe` ligam aos eventos de granada do jogo. `Init`, `Update` e `Dispose` são vazios.
- `GrenadeThrown` (`:125-160`):
  - calcula o ponto de perigo, toca um som de 20 m e avisa os bots (`OnGrenadeThrown`);
  - cria uma **lista nova** por granada e guarda em `ActiveGrenades` (limpa em `grenadeDestroyed`);
  - abre uma **corrotina por granada** (`GrenadeTracker`, `:169-206`) que, a cada frame, lê a velocidade e lança um raio para prever onde ela cai (`OnGrenadeDangerUpdated`).
- `GrenadeCollided` vem do patch de audição (S05, `OnGrenadeCollision`).
- `GrenadeExplosion` (`:47-87`) → `RegisterGrenadeExplosionForSAINBots` (`:89-123`):
  - toca um som de **tiro** de 200 m (fragmentação) ou 50 m (fumaça) para todos os bots do jogo;
  - ⚠️ todo bot do SAIN a até esse alcance que já conhece o lançador como inimigo ativo recebe um "ouviu" na **posição atual do lançador**, com erro de 10% da distância. O comentário diz que é para o bot não confundir o estouro com o inimigo, mas o efeito é **revelar onde o lançador está agora**, segundos depois do arremesso;
  - fumaça: adiciona a nuvem a **todos** os grupos de bots do jogo.

## 6. Patches de tiro e mira — `BotShootPatch`, `AimTimePatch`, `AimOffsetPatch`, `BotAimSteerPatch`, `HardAimDisablePatch1`, `HardAimDisablePatch2`, `SmoothTurnPatch`, `BotSteeringPitchLimitPatch`, `PlayerHitReactionDisablePatch`, `HitAffectApplyPatch`, `DoHitAffectPatch`, `SetGrenadePatch`, `ResetGrenadePatch` e `DisableGrenadesPatch`

Todos ligados sempre (S01 §2). "Em combate" = camada do SAIN ativa (S01).

| Patch | Alvo (`GetTargetMethod`) | Método | O que faz | Para quem |
|---|---|---|---|---|
| `BotShootPatch` (`SAIN/Patches/Shoot/RateofFirePatch.cs:12-66`) | `ShootData.Shoot` | `PatchPrefix` | Troca o "apertar o gatilho" do jogo: rajada e intervalo do SAIN (§2.3) | bot do SAIN |
| `AimTimePatch` (`SAIN/Patches/Shoot/AimDataPatches.cs:200-387`) | `BotAimingClass.method_7` (tempo de mira) | `PatchPrefix` | `CalculateAim`: base × cobertura (`CalcCoverMod`) + curvas de ângulo e distância × precisão (`CalcCurveOutput`, `CalcAimTime`) × pânico (`CalcPanic`) + atraso; × movimento (`CalcMoveModifier`), × luneta (`CalcADSModifier`), "reação rápida de perto" (`CalcFasterCQB`), ÷ fator do equipamento do inimigo (`CalcAttachmentMod`, S06), limite (`ClampAimTime`) | bot do SAIN |
| `AimOffsetPatch` (`:162-198`) | `BotAimingClass.method_13` | `PatchPrefix` | Ponto final = alvo + erro de mira × melhora pelo tempo. **Tira a dispersão de "tiro ruim" e o recuo do jogo** | em combate |
| `BotAimSteerPatch` (`:22-39`) | `BotAimingClass.method_11` | `Patch` | Desliga o giro que a mira do jogo faria (o SAIN gira, S08 §8) | em combate |
| `HardAimDisablePatch1` (`:45-62`) | `BotAimingClass.LoseTarget` | `Patch` | Perde o alvo sem mexer na luneta | em combate |
| `HardAimDisablePatch2` (`:68-97`) | setter `BotAimingClass.Status` | `Patch` | Muda o estado sem mexer na luneta; ignora bot inativo | em combate |
| `SmoothTurnPatch` (`:389-425`) | `BotSteering.Steering` | `Patch` | Troca o giro do jogo pelo do SAIN (S08 §4); fora da camada, sincroniza a direção | bot do SAIN |
| `BotSteeringPitchLimitPatch` (`:427-439`) | `BotSteering.SetYAngle` | `Patch` | Olhar para baixo limitado a −65° | **todos os bots** |
| `PlayerHitReactionDisablePatch` (`:99-115`) | `HitReaction.Hit` | `Patch` | Com a opção ligada, desliga o tranco do impacto | **todos os jogadores**, humanos inclusive |
| `HitAffectApplyPatch` (`:117-138`) | `BotHitAffectClass.Affect` | `Patch` | Com a opção, o desvio da mira ao levar tiro passa a ser o do SAIN (S12) | bot do SAIN |
| `DoHitAffectPatch` (`:140-160`) | `BotHitAffectClass.DoAffection` | `Patch` | Com a opção, pula o efeito vanilla | bot do SAIN |
| `SetGrenadePatch` (`SAIN/Patches/Shoot/GrenadePatches.cs:9-30`) | `BotGrenadeController.method_3` | `Patch` (posfixo) | Guarda a granada escolhida (`MyGrenade`, sem leitor) | bot do SAIN |
| `ResetGrenadePatch` (`:32-48`) | `BotGrenadeController.method_2` | `Patch` (posfixo) | Idem | bot do SAIN |
| `DisableGrenadesPatch` (`:50-93`) | getter `BotGrenadeController.HaveGrenade` | `Patch` (posfixo) | "Sem granada" se o preset desliga; para bot do SAIN, também sem inimigo alvo e, se o preset pede, contra IA | todos / bot do SAIN |

Notas:
- **O patch de tiro pula efeitos do jogo** (o `Shoot` vanilla, `EFT: ShootData.cs:164-227`):
  - a recarga automática sem bala;
  - o registro de perigo (`DangerData.ShootDone`);
  - **o contador de tiros da cobertura** (`ShootsFromCover`), que o jogo usa para decidir sair da cobertura (`BotCurrentCoverInfoClass.cs:247`);
  - o tempo de segurar o gatilho em semi;
  - **o evento `OnTriggerPressed`**, que alimenta a supressão vanilla (`BotSuppressShoot.cs:62`), os dados de corpo (`DeadBodyData.cs:20`) e três sistemas de chefes e eventos (Zryachiy, sectários, BigPipe).
  
  Para bot do SAIN, esses sistemas param de ouvir os próprios tiros.
- **`PlayerHitReactionDisablePatch`** vem desligado (`HIT_REACTION_TOGGLE = false`, `SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs:10`). Ligado, tira o tranco **do jogador humano também** (`EFT/Player.cs:26522`).
- **Atirar em qualquer estado (S08 §11):**
  - com `CanShootByState` sempre verdadeiro, o tiro mirado do SAIN só respeita "correndo" (`ShootAnyVisibleEnemies` e `CanAim`);
  - pulando, abrindo porta, escalando, deitando ou levantando, ele continua;
  - o jogo também deixaria de soltar o gatilho nessas transições.
  
  Para o Cortex: regra explícita por estado.

## 7. Mãos, pentes e recuo — `BotBusyHandsDetector`, `BotMagazineWeapon` e `Recoil`

- `BotBusyHandsDetector` (`SAIN/Classes/Bot/BotBusyHandsDetector.cs:11-200`): tick "fora de espera". O construtor `BotBusyHandsDetector` só liga ao bot.
  - Detectaria mãos presas numa ação por tempo demais e as destravaria (`ResetHandsController`, `:124-194`, `FastForwardCurrentState`, ideia do mod "Hands are Not Busy");
  - **mas as duas chamadas de `CheckShallFix` estão comentadas** (`:34-42`). Ficam sem efeito: `CheckBusyHands`, `CheckBusyTooLong`, `BotHasBusyHands`, `ResetHands`, os tempos (`CHECK_FREQ`, `TIME_TO_RESET_GENERIC`, `TIME_TO_RESET_HEAL_FIRSTAID`, `TIME_TO_RESET_HEAL_STIMS`, `TIME_TO_RESET_HEAL_SURGERY`, `TIME_TO_RESET_WEAPONS_RELOAD`, `TIME_TO_RESET_WEAPONS_SWAP`, `TIME_TO_RESET_WEAPONS_GRENADE`) e os campos `_ongoingEvents`, `_eventsToRemove`, `_events`, `_timeStartInteraction`, `_isInInteraction`, `_isInInteractionStrictCheck`, `_nextCheckTime`.
  - O `ManualUpdate` só chama o `CheckShallFix` vazio.
  - Interesse do repositório: o SAIN **não interfere** nas mãos travadas que o ICM e o LoadAmmo investigam.
- `BotMagazineWeapon` (`SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs:6-101`): `RefillMags` (`:10-74`, `_preAllocMagList`, `CheckMag`) encheria os pentes do bot pela rotina do jogo; `GetAmmoRatio`. **Nada chama** (as chamadas estão comentadas no S09 §5.1).
- `Recoil` (`SAIN/Classes/Bot/WeaponFunction/Recoil.cs:11-195`). `Init` e `Dispose` assinam o tiro do jogador (`WeaponShot`).
  - Cada tiro **substitui** o recuo, sem acumular: `calculateRecoil` (`:85-115`), com recuo da arma ÷ base do preset (ou a do Realism, `calcRecoilNum`, `shootModClamped`) × modificadores (`calcRecoilMod`, `:140-167`: deitado 0,7, agachado 0,9, luneta 0,9, parado 0,85, braços feridos `calcModFromInjury`). Os ângulos são sorteados com sinal (`randomSign`, `_currentRecoilHorizAngle`, `_currentRecoilVertAngle`).
  - `ApplyRecoil` (`:80-83`) gira o olhar (S08 §4).
  - `CalcRecoilDecay` (`:51-65`, `_recoilFinished`) decai a cada frame usando `fixedDeltaTime`, então **decai mais rápido com mais FPS**.
  - ⚠️ **Defeito:** o fim do recuo testa `_currentRecoilHorizAngle <= 0.001f && _currentRecoilVertAngle < 0.001f` (`:58`), sem valor absoluto. Com os dois ângulos negativos (1 em 4 tiros), o recuo zera no frame seguinte. Com só um negativo, esse eixo é zerado quando o outro acaba. **O fork corrige** com `Mathf.Abs` (🔧).
  - `ArmInjuryModifier` e `WeaponShot` (o "trapaceiro" não tem recuo).

## 8. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `Recoil.cs` | Fim do recuo com `Mathf.Abs` (fork, linha 59) | `AUD-05-01` | 🔧 corrige o recuo zerado em 1 de 4 tiros |
| `SAINBotSuppressClass.cs` | Espalha o ponto da supressão (fork, linhas 95 a 120): 3° normal, **22°** no "tiro desesperado" contra ameaça pessoal não vista; recalcula a cada 1,5 s | item de comportamento do fork ("01-spec"), `CR-02-02` | 🔧 supressão deixa de ser tiro de precisão disfarçado. ⚠️ 22° é muito: a 50 m, ±20 m, quase só barulho e munição gasta |
| `SAINBotSuppressClass.cs` | Pode suprimir também com a posição **relatada pelo grupo** há até 5 s (fork, linha 328) | mesmo item | 🔧 mais fogo de apoio |
| `ManualShootClass.cs` | Liga o teste "tiro limpo" que estava comentado (fork, linha 115) e roda o fogo amigo antes | `CR-01-03` | 🔧. Com o bloqueio por obstáculo do fork (S04), o tiro à mão para quando o cano está obstruído. Efeito na supressão pequeno (§4.1); no tiro às cegas, a medir (o cano sobe na animação) |
| `AimClass.cs` | O suavizador não pula ao trocar de alvo; a mira **desliza** do alvo antigo ao novo (fork, linha 83) | `AUD-05-02` | 🔧 troca de alvo mais lenta e humana |
| `AimDataPatches.cs` | `StringBuilder` só com depuração | `AUD-05-04` | ➖ o original já não alocava: com `?.`, o argumento interpolado não é avaliado quando o alvo é nulo |
| demais (`AimDownSightsController.cs`, `BotLightController.cs`, `Firerate.cs`, `GrenadePatches.cs`, `RateofFirePatch.cs`, o resto de `AimClass.cs`) | Checagens de nulo e fallback de velocidade da bala (500 m/s) | `AUD-11-01`, `AUD-11-02`, `AUD-23-01`, `AUD-23-02`, `AUD-05-03`, `AUD-05-05`, `AUD-17-01`, `AUD-17-02`, `AUD-29-01`, `AUD-29-02` | ➖ |

O fork **não** corrige:
- o tiro que pula os efeitos do jogo;
- o teste de visão de granada de 1 m;
- a posição do lançador revelada na explosão;
- a lanterna de dia;
- o atirar em qualquer estado do corpo.

## 9. Respostas às perguntas do S10

1. **Como o SAIN mira, atira, recarrega e suprime, e o que muda do vanilla.**
   - **Mira:** o tempo é do SAIN; o ponto fica sem a dispersão de "tiro ruim" vanilla e com recuo próprio; tem queda da bala e avanço.
   - **Gatilho:** rajada e intervalo do SAIN, com efeitos vanilla pulados (§6).
   - **Recarga:** decidida no S09 §5.1.
   - **Supressão:** dar (§4.1) e receber (§4.2), com modificadores no bot.
2. **Granadas.** Lança contra inimigo sumido, com dispersão pela distância; reage pela fuga do jogo; explosão revela o lançador (§5).
3. **Pendência do S04.** A supressão passa pelo bloqueio por obstáculo do fork, mas o efeito é pequeno (§4.1).

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S10-C1 | Queda da bala, avanço, tempo de mira por curvas: bom modelo. | **Copiar**, com o fator do equipamento corrigido (S06). |
| S10-C2 | Tiro substitui o do jogo e cala os eventos vanilla. | Se o Cortex trocar o gatilho, **disparar os mesmos efeitos** do jogo (evento, contadores), ou não trocar. |
| S10-C3 | Supressão por ponto visível do caminho, com níveis de supressão recebida. | **Copiar**; somar supressão **coordenada pelo grupo** (quem suprime, quem avança) e espalhamento moderado. |
| S10-C4 | Atira em qualquer estado do corpo. | Regra explícita: sem tiro mirado escalando, abrindo porta ou na transição de deitar. |
| S10-C5 | Granada: boa escolha de alvo (última posição, esquina) e dispersão; percepção de granada generosa. | Copiar o arremesso; percepção de granada pelo mesmo canal de visão e audição do resto, sem atalho por parede. |
| S10-C6 | Explosão revela o lançador. | Não repetir: a explosão é um som **no estouro**; achar o lançador é trabalho da busca. |

## Checklist de cobertura (S10)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/WeaponFunction/SAINShootData.cs`, `AimClass.cs`, `Firemode.cs`, `Firerate.cs`, `SAIN/Helpers/ShootHelpers.cs` | `SAINShootData`, `AimClass`, `Firemode`, `Firerate`, `Shoot` | §2 |
| `SAIN/Classes/Bot/WeaponFunction/AimDownSightsController.cs`, `BotLightController.cs` | `AimDownSightsController`, `BotLightController` | §3 |
| `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs`, `SuppressionConfig.cs`, `SuppressionHelpers.cs`, `ManualShootClass.cs` | `SAINBotSuppressClass`, `SuppressionConfig`, `SuppressionHelpers`, `ManualShootClass` | §4 |
| `SAIN/Classes/Bot/WeaponFunction/Grenades/*`, `SAIN/Classes/Bot/GrenadeTrackerClass.cs`, `SAIN/Components/GrenadeController.cs` | `BotGrenadeManager`, `GrenadeThrowDecider`, `GrenadeReactionClass`, `GrenadeVelocityTracker`, `GrenadeTrackerClass`, `GrenadeController` | §5 |
| `SAIN/Patches/Shoot/*` | 14 patches | §6 |
| `SAIN/Classes/Bot/BotBusyHandsDetector.cs`, `SAIN/Classes/Bot/WeaponFunction/BotMagazineWeapon.cs`, `Recoil.cs` | `BotBusyHandsDetector`, `BotMagazineWeapon`, `Recoil` | §7 |

## Errata

- **2026-11-01 (achado no S12):** o §7 lista os braços feridos (`calcModFromInjury`) entre os modificadores do recuo. Na prática, nunca valem: `ArmInjuryModifier` lê `LeftArmInjury` e `RightArmInjury` de `SAINBotHitReaction`, que nunca são escritos (quem os atualiza é `BodyPartHitEffectClass`). O braço ferido não aumenta o recuo. Detalhe no [S12 §3.1](S12-medicina-extracao-ambiente.md).
