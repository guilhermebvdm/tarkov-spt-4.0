---
title: SAIN — S04 — Visão e luz
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S04 — Visão e luz

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S04-lista-arquivos.txt`](S04-lista-arquivos.txt). Inventário: [`S04-inventario-membros.md`](S04-inventario-membros.md) (23 arquivos, 3608 linhas, 39 tipos, 14 patches). A divisão foi ajustada ao abrir este bloco: a visão por inimigo veio do S06, e a audição foi para o S05 ([00b](00b-divisao-blocos.md), seção final).
> Contexto vanilla: EFT núcleo [N04a](../EFT-NUCLEO/N04a-visao-e-sentidos.md) (sensor de visão) e [N06a](../EFT-NUCLEO/N06a-percepcao-do-inimigo.md) (`EnemyInfo`, medidor de visão).

## 1. Resumo em linguagem simples

- **O SAIN não substitui a visão do jogo. Ele a pilota e a ajusta.** Para os bots dele, o SAIN:
  - desliga o agendamento vanilla do sensor de visão e chama a checagem vanilla (`CheckLookEnemy`) por conta própria, metade dos bots por passo de física (S02 §8.3);
  - troca o cone de visão vanilla pelo próprio teste de ângulo + raios em lote;
  - multiplica a **velocidade do medidor de visão** (quanto tempo o bot leva para "te enxergar") por uma dúzia de fatores: hora, clima, luz, movimento, postura, altura, ângulo, partes do corpo visíveis, roupa, terceiro inimigo, e se você atirou nele;
  - soma uma **distância de visão** extra ou negativa por inimigo: ângulo, movimento, roupa, clarão do disparo, mira telescópica.
- **O que mais pesa:**
  - **Visão periférica:** fora do cone frontal, a distância cai e pode chegar a **zero** nas bordas do campo de visão;
  - **Mira telescópica** dá **3×** de distância num cone de 15° à frente;
  - **De noite**, sem lanterna, o tempo para ver cresce com a distância;
  - **Visto há pouco no mesmo lugar** (a menos de 1 m de onde sumiu): o bot re-enxerga **até 100× mais rápido**;
  - **Atirou no bot:** você é visto 2× mais rápido.
- **Patches globais, que afetam até os bots que o SAIN não comanda:**
  - "o inimigo está olhando para mim?" (`IsEnemyLookingAtMe`) passa a responder **sempre "não"** (`NoAIESPPatch`). Isso cega três coisas do vanilla: a cobertura que reage a quem mira nela, o medidor de "estou sendo olhado" e o aviso do Rogue/raider;
  - a configuração global de visão força "checar cabeça a qualquer distância" e "atirar na cabeça a média distância".
- **Defeitos encontrados:**
  1. Ofuscamento por lanterna: a fórmula de distância sempre dá o valor mínimo, então **o efeito não diminui com a distância**.
  2. "Usando luz" e "usando laser" só ficam verdadeiros com **as duas** luzes (branca e IR) ligadas. Sem efeito hoje, porque nada lê essas duas flags.
  3. A comparação de caminhos da API (`ArePathsDifferent`) usa **divisão inteira**: quase sempre diz "diferentes", e lança exceção com caminho vazio.
  4. O estado da lanterna só é relido quando o jogador liga ou desliga uma luz. Ao trocar de arma, pode ficar velho (hipótese).
- **Mira em partes do corpo:** por padrão, o bot do SAIN mira **tronco e pernas**. A cabeça e os braços só entram com a chance de "mirar na cabeça", que está **desligada** para quase todos os papéis no preset padrão (S01 §6.2).
- **Fork:** acrescenta um cache por frame do ganho de visão e muitas proteções contra nulo (✅/🔧). Também passa a **bloquear o tiro quando há qualquer obstáculo de cenário na linha do cano**, inclusive para bot sozinho (⚠️: pode cortar a supressão contra cobertura; a conferir no S10).

## 2. Patches de visão (`SAIN/Patches/VisionPatches.cs`)

Todos ligados sempre (S01 §2). "Bot do SAIN" = bot com `BotComponent`; os outros seguem o vanilla, salvo indicação.

### 2.1 Sensor e cone — `DisableLookUpdatePatch`, `IsPointInVisibleSectorCallerPatch` e `IsPointInVisibleSectorPatch`

- `DisableLookUpdatePatch` (`SAIN/Patches/VisionPatches.cs:178-196`): `GetTargetMethod` → `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.Activate))`. `Patch` (prefixo): para bot do SAIN, só calcula a distância (`method_2`) e **não registra a visão no agendador vanilla** (N04a: `RegisterRegularTask`). A visão passa a ser dirigida pelo SAIN (§3.2).
- `IsPointInVisibleSectorCallerPatch` (`:332-365`): `GetTargetMethod` → `AccessTools.Method(typeof(GClass542), nameof(GClass542.method_4))`. É o teste de uma parte do corpo por bot, que lança o raio vanilla (N06a §1.6). `PatchPrefix`: se o ângulo do SAIN (`Angles.CanBeSeen`) **e** as partes do SAIN (`EnemyParts.CanBeSeen`, raios em lote) dizem "pode ser visto", deixa o vanilla seguir; senão zera a linha de visão e **pula o raio vanilla**.
- `IsPointInVisibleSectorPatch` (`:367-387`): `GetTargetMethod` → `AccessTools.Method(typeof(LookSensor), nameof(LookSensor.IsPointInVisibleSector))`. `PatchPrefix`: para bot do SAIN, sempre "dentro do cone", porque o teste já foi feito acima.
- **Efeito:** o cone vanilla (N04a C5) é trocado pelo ângulo do SAIN, que usa a direção de olhar do controle de movimento e o `VisibleAngle` do preset. O raio vanilla só roda quando os raios em lote do SAIN já viram a parte. **É uma economia real**: o raio caro do vanilla deixa de rodar para inimigos fora de vista.

### 2.2 Medidor e distância — `VisionSpeedPatch`, `VisionDistancePatch` e `WeatherVisionPatch`

- `VisionSpeedPatch` (`:288-310`): `GetTargetMethod` → `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_9))` (velocidade do medidor, N06a §1.4). `PatchPostfix`: divide o resultado pelo modificador do SAIN (§4.4) e o guarda em `LastGainSightResult`. ⚠️ Cria o inimigo do SAIN se ainda não existe (`CheckAddEnemy`), **dentro de um cálculo de visão**.
- `VisionDistancePatch` (`:389-408`): `GetTargetMethod` → `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_4))` (distância extra de visão, N06a §1.3). O método do patch se chama `PatchPrefix`, mas é marcado como posfixo. **Soma** a distância extra do SAIN (§4.3).
- `WeatherVisionPatch` (`:312-330`): `GetTargetMethod` → `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_11))` (clima vanilla). `PatchPrefix`: para bot do SAIN, o fator vanilla vira 1, porque o clima entra pelo SAIN (§4.4).

### 2.3 Configuração global e "olhando para mim" — `GlobalLookSettingsPatch` e `NoAIESPPatch`

- `GlobalLookSettingsPatch` (`:198-212`): `GetTargetMethod` → `AccessTools.Method(typeof(BotGlobalLookData), nameof(BotGlobalLookData.Update))`. `Patch` (posfixo) força `CHECK_HEAD_ANY_DIST = true`, `MIDDLE_DIST_CAN_SHOOT_HEAD = true` e `SHOOT_FROM_EYES = false`. **Vale para todos os bots**, inclusive os vanilla.
- `NoAIESPPatch` (`:214-233`): `GetTargetMethod` → `typeof(BotOwner).GetMethod(` com `IsEnemyLookingAtMe(IPlayer)`. `PatchPrefix`: **sempre `false`**, para **todos** os bots.
  - O teste vanilla é só geométrico: o cano do inimigo aponta para o bot, num cone de ~15° (`EFT/BotOwner.cs:891-896`). Não é trapaça.
  - Quem fica cego (il-index):
    - a cobertura vanilla (`BotCurrentCoverInfoClass.method_1`, sair da cobertura que está sendo mirada);
    - o medidor "estou sendo olhado" (`BotEnemyLookData.DoCheck`, N06a);
    - o aviso do jogador (`GClass428` = PlayerWarnData, `method_4`).
  - **O SAIN tem um "inimigo olhando para mim" próprio** (`EnemyLookingAtMe`, usado no avanço do S03 §3.1), então só os bots vanilla perdem essa informação de vez.

### 2.4 Lanterna e visão noturna — `UpdateLightEnablePatch`, `UpdateLightEnablePatch2`, `ToggleNightVisionPatch`, `BotLightTurnOnPatch` e `CheckFlashlightPatch`

- `UpdateLightEnablePatch` (`:15-105`): `GetTargetMethod` → `AccessTools.Method(typeof(BotLight), nameof(BotLight.UpdateLightEnable))`. `PatchPrefix` substitui o vanilla:
  - liga a lanterna em paz quando a luz do dia cai abaixo de `LightOnRatio`;
  - desliga acima de `LightOffRatio`;
  - com luz branca, ou IR com visão noturna, a distância de visão nunca fica abaixo de `VISIBLE_DISNACE_WITH_LIGHT`.
  
  Em build de depuração chama `TurnOff` duas vezes (o fork corrige).
- `UpdateLightEnablePatch2` (`:107-130`): `GetTargetMethod` → `AccessTools.Method(typeof(BotLight), nameof(BotLight.method_0))`. `PatchPrefix`: só desliga pela hora.
- `ToggleNightVisionPatch` (`:132-173`): `GetTargetMethod` → `AccessTools.Method(typeof(BotNightVisionData), nameof(BotNightVisionData.method_0))`. `PatchPrefix`: liga ou desliga a visão noturna pela hora (`NightVisionOnRatio`/`NightVisionOffRatio`), em vez da regra vanilla.
- `BotLightTurnOnPatch` (`:235-286`): `GetTargetMethod` → `AccessTools.Method(typeof(BotLight), nameof(BotLight.TurnOn))`. `PatchPrefix`:
  - sem inimigo e fora de prédio escuro, **apaga a luz** conforme o tipo (`ShallTurnLightOff`, `:261-285`: Scav, PMC, Goons, boss, seguidor, raider/rogue, pelo preset);
  - "prédio escuro" pode ser ignorado pelo preset.
- `CheckFlashlightPatch` (`:410-440`): `GetTargetMethod` → `AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetLightsState))`. `PatchPostfix`: quando qualquer jogador liga ou desliga uma luz da arma:
  - **faz um som de equipamento** de 35 m para a IA;
  - relê os dispositivos (`CheckDevice`, §5.2);
  - sem luz branca nem laser, zera o `UsingLight` do jogo.

### 2.5 Parte do corpo a mirar — `BodyPartToShootPatch`

`SAIN/Patches/Aim/BodyPartToShootPatch.cs:11-68`: `GetTargetMethod` → `AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.method_8))` (parte alvo do tiro).
- `Patch` (prefixo, para bot do SAIN):
  - com lança-granadas sob o cano, mira a posição;
  - senão define as partes ativas como **tronco e pernas** (`_nonHeadshotBodyPartTypes`). Com a chance de cabeça sorteada **e** `AimForHead` ligado, troca por **cabeça, braços e tronco** (`_upperBodyPartTypes`);
  - chama a escolha vanilla (`method_16`) e mira o ponto com deslocamento.
- **Efeito:** sem `AimForHead`, que vem desligado para quase todos os papéis no preset padrão (S01 §6.2: só Goons e Gifter), **o bot nunca mira cabeça nem braços**, e as pernas entram no sorteio.
- As duas listas são estáticas e compartilhadas por todos os bots. Ninguém as altera, então é seguro.

## 3. Visão do bot — `SAINVisionClass`, `SAINBotLookClass` e `FlashLightDazzleClass`

### 3.1 `SAINVisionClass`

`SAIN/Classes/Bot/Sense/SAINVisionClass.cs:9-89`. Tick "fora de espera" (S02 §6.1), todo frame. Tem `FlashLightDazzle` e `BotLook`, com `Init` e `Dispose`.
- `UpdateVisionDistance` (`:43-86`): a cada 5 s, ou 0,5 s se atordoado por flash (`VISIONDISTANCE_UPDATE_FREQ`, `VISIONDISTANCE_UPDATE_FREQ_FLASHED`, `_nextUpdateVisibleDist`):
  - distância de visão = distância atual do vanilla × clima (com mínimo em metros) × hora;
  - grava a hora no sensor e passa pela visão noturna e pela lanterna do vanilla (já com os patches do §2.4).
  
  Chama `UpdateStrope` da lanterna **todo frame**.
- `ManualUpdate` também checa o ofuscamento (§3.3) todo frame.

### 3.2 `SAINBotLookClass`

`SAIN/Classes/Bot/Sense/SAINBotLookClass.cs:11-84`. É a cópia do laço do `LookSensor` vanilla. O comentário avisa: "conferir a cada versão do Tarkov".
- `UpdateLook` (`:23-33`), chamado pelo job de visão em metades (S02 §8.3):
  - `UpdateLookForEnemies` (`:56-83`) atualiza os pontos do sensor (cano, cabeça, posição de tiro) e chama `CheckLookEnemy` do vanilla para cada inimigo que pede (`ShallCheckLook`, S06);
  - `UpdateLookData` (`:35-54`) repassa ao grupo os inimigos vistos e marca a hora da última visão.
- ⚠️ `ShallRecalcGoal` → `CalcGoal` está **comentado** (`:48-51`): o bot não recalcula o alvo vanilla ao ver alguém. O alvo é escolhido pelo SAIN (S06).
- `LookData` é um `LookAllData` próprio.

### 3.3 Ofuscamento por lanterna e laser — `FlashLightDazzleClass`

`SAIN/Classes/Bot/Sense/FlashLightDazzleClass.cs:9-159`, com `Modifiers`.
- `CheckIfDazzleApplied` (`:16-41`): com o inimigo visível e a luz dele (branca, ou IR com visão noturna) apontada para o bot:
  - `EnemyWithFlashlight` (`:43-67`): a menos de 80 m, cone de ~12°;
  - `EnemyWithLaser` (`:72-95`): a menos de 100 m, cone de ~8°.
  
  O cone é testado por `FlashlightVisionCheck`, `LaserVisionCheck` e `EnemyLookAtMe`. Um `Physics.Raycast` **síncrono** confirma, e `ApplyDazzle` (`:107-116`) piora precisão, mira e dispersão por 0,1 s.
- ⚠️ **Defeito em `GetDazzleModifier` (`:138-158`):** para distâncias abaixo do alcance máximo (`MaxDazzleRange`, a única situação em que a função é chamada), a razão fica entre −1 e 1. `InverseLerp(1, 2, razão)` dá **0**. Depois o `Clamp(…, 1, 5)` do `ApplyDazzle` sobe para 1. **O ofuscamento é sempre o mínimo vezes `Effectiveness`**, sem crescer quando o inimigo chega perto. A fórmula pretendia um gradiente.
- Custo: um raio síncrono por frame por bot ofuscado. Raro.

## 4. Visão por inimigo (`SAIN/Classes/Bot/EnemyClasses/Vision/`)

### 4.1 Estado visível — `EnemyVisionClass`

`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionClass.cs:6-174`, um por inimigo por bot.
- `TickEnemy` (`:84-90`): ângulos (§4.2), partes (§4.5), evento de linha de visão e `UpdateVisibleState`.
- `UpdateVisibleState` (`:100-170`):
  - "visível" = o vanilla diz visível **e** alguma parte do SAIN pode ser vista. Se as partes do SAIN dizem não, **força o vanilla a "não visível"**;
  - registra o primeiro contato (`FirstContactOccured`, `TimeFirstSeen`, `Seen`, evento `EnemyFirstSeen`), o recontato após 12 s sumido (`ShallReportRepeatContact`, `_repeatContactMinSeenTime`) e a perda de contato após 12 s, avisada no máximo a cada 20 s (`ShallReportLostVisual`, `_lostContactMinSeenTime`, `_nextReportLostVisualTime`);
  - atualiza a posição atual ou a última vista;
  - também `IsVisible`, `VisibleStartTime`, `TimeLastSeen` e `LastChangeVisionTime`. `OnEnemyKnownChanged` (`:92-98`) apaga a visão quando o inimigo deixa de ser conhecido.
- Limite IA × IA (`AIVisionRangeLimit`, `CheckMaxVisionRangeAI`, `GetMaxVisionRange`, `:45-82`): com o limite ligado no preset, um bot longe de humanos vê outra IA só até `MaxVisionRanges` da faixa (S02 §6.4), salvo o alvo atual.
- `Angles`, `EnemyParts`, `_visionDistance`, `LastGainSightResult` e `EnemyVelocity` são os dados de apoio.

### 4.2 Ângulos — `EnemyAnglesClass`

`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyAnglesClass.cs:6-82`.
- `CalcAngles` (`:22-59`), com intervalo `_calcAngleTime`:
  - humano: 15 Hz (`CALC_ANGLE_FREQ`), ou 30 Hz se conhecido (`CALC_ANGLE_FREQ_KNOWN`);
  - IA: 4 Hz (`CALC_ANGLE_FREQ_AI`), ou 15 Hz se conhecido (`CALC_ANGLE_FREQ_KNOWN_AI`);
  - o alvo atual roda 2× mais rápido (`CALC_ANGLE_CURRENT_COEF`).
  
  `MaxVisionAngle` = metade do `VisibleAngle` do preset. `CanBeSeen` = ângulo até o inimigo ≤ esse limite, medido com a **direção de olhar do controle de movimento do SAIN** (S08).
- `AngleToEnemy`, `AngleToEnemyHorizontal`, `AngleToEnemyHorizontalSigned`, `AngleToEnemyVertical` e `AngleToEnemyVerticalSigned`, por `CalcVerticalAngle` (`:61-71`) e `CalcHorizontalAngle` (`:73-79`).

### 4.3 Distância extra — `EnemyVisionDistanceClass`

`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyVisionDistanceClass.cs:7-155`. O construtor `EnemyVisionDistanceClass` liga ao inimigo. `Value` é recalculado a cada 0,05 s por inimigo (`_calcFreq`, `_nextCalcTime`, `_visionDist`).
- `IsEnemyAlwaysInVisibleDistance` (`:25-36`): inimigo a menos de 30° da frente, a menos de 3 m da última posição conhecida e com dia claro (> 0,5) → **1000 m**, sempre ao alcance.
- `CalcVisionDistance` (`:38-70`): resultado = distância vanilla × (movimento × ângulo × clarão × clarão posicional × "atirou em mim") ÷ roupa − distância vanilla. Esse valor é **somado** pelo patch (§2.2).
  - `CalcMovementMod` (`:72-84`): de 0,9 parado a `MovementDistanceModifier` correndo.
  - `CalcAngleMod` (`:91-122`):
    - até 15° da frente, **1,5×**, ou **3×** com mira telescópica;
    - a menos de 10 m, 1×;
    - depois cai de ~0,6 até **0** na borda do campo de visão (`InverseLerp(0,25; 1,5; razão)`).
    
    ⚠️ Há um salto de 1,5× para ~0,6× logo depois dos 15°, e **a borda vale zero**: o bot pode não ver nada no canto do olho, mesmo perto, se estiver entre 10 m e o alcance.
  - `CalcGearStealthMod` (`:124-127`) usa a roupa (§5.3). `GetFlare` (`:129-150`) aplica o clarão do disparo: 1,25×, ou 1,1× com supressor.

### 4.4 Velocidade do medidor — `EnemyGainSightClass`

`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyGainSightClass.cs:8-616`, estático. `GetGainSightModifier` (`:10-13`) = `CalcModifier` × `CalcRepeatSeenCoef`. **Maior = mais lento para ver** (o patch divide a velocidade vanilla).

| Fator | Função | Regra | Constantes |
|---|---|---|---|
| Partes visíveis (só humano, a mais de 12,5 m) | `CalcPartsMod`, `GetRatioPartsVisible` (`:415-464`) | ≤ 2 partes → máximo do preset; ≥ 6 → mínimo | `PARTS_VISIBLE_MIN_DIST`, `PARTS_VISIBLE_MAX_PARTS`, `PARTS_VISIBLE_MIN_PARTS`, `PARTS_VISIBLE_MAX_COEF`, `PARTS_VISIBLE_MIN_COEF` |
| Roupa | `AIGearModifierClass.StealthModifier` | §5.3 | — |
| Atirou em mim | `CalcModifier` (`:108-178`) | 0,5 (2× mais rápido) | `UNDER_FIRE_FROM_ME_COEF` |
| Clima | `CalcWeatherMod`, `BaseWeatherMod` (`:349-397`) | de 1 (30 m) até 1 + base (200 m); 1 com lanterna do inimigo ou clarão a < 100 m | — |
| Hora | `CalcTimeModifier`, `BaseTimeModifier`, `EnemyUsingLight`, `EnemyInRangeOfLight` (`:252-406`) | de noite, de 1 (10 m, ou 65 m com visão noturna) até 1 + base (200/250 m); parado soma +1; com luz branca do inimigo 0,75, laser 0,95, IR 0,7/0,85 (com NVG); dentro do alcance da lanterna do bot, 1 | `TIME_MAX_DIST_CLAMP`, `TIME_MAX_DIST_CLAMP_NVGS`, `TIME_MIN_DIST_CLAMP`, `TIME_MIN_DIST_CLAMP_NVGS`, `ENEMYLIGHT_WHITELIGHT_MOD`, `ENEMYLIGHT_LASER_MOD`, `ENEMYLIGHT_NVGS_IR_LASER_MOD`, `ENEMYLIGHT_NVGS_IR_LIGHT_MOD` |
| Movimento | `CalcMoveModifier` (`:466-473`) | de 1 parado até `MOVEMENT_VISION_MULTIPLIER` correndo | — |
| Altura | `CalcElevationModifier`, `IsLastKnownAtSameElev` (`:475-524`) | acima ou abaixo de 5°, até o coeficiente de alto/baixo do preset; igual se a última posição estava na mesma altura (1,5 m) | `ELEVATION_LASTKNOWN_MAX_DIST`, `ELEVATION_MIN_ANGLE` |
| Terceiro inimigo | `CalcThirdPartyMod` (`:526-575`) | inimigo fora da direção do alvo atual vê-se mais devagar, até `THIRDPARTY_VISION_MAX_COEF` | `THIRDPARTY_VISION_START_ANGLE`, `THIRDPARTY_VISION_MAX_DIST_LASTKNOWN` |
| Ângulo (periferia) | `CalcAngleMod` (`:577-615`) | < 3° 0,66; < 6° 0,8; < 5 m 0,8; < 10 m 0,9; depois, do início da periferia até a borda, até `PERIPHERAL_VISION_MAX_REDUCTION_COEF` | `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_ANGLE`, `PERIPHERAL_VISION_SPEED_DIRECT_FRONT_MOD`, `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_ANGLE`, `PERIPHERAL_VISION_SPEED_CLOSE_FRONT_MOD`, `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_DIST`, `PERIPHERAL_VISION_SPEED_ENEMY_CLOSE_MOD`, `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_DIST`, `PERIPHERAL_VISION_SPEED_ENEMY_VERYCLOSE_MOD`, `PERIPHERAL_VISION_START_ANGLE`, `PERIPHERAL_VISION_MAX_REDUCTION_COEF` |
| Postura | `PoseModifier` (`:180-196`) | deitado e agachado pelo preset | `PRONE_VISION_SPEED_COEF`, `DUCK_VISION_SPEED_COEF` |
| Jogador não olhando (só humano) | `SAINNotLooking.GetVisionSpeedDecrease` (S02 §6.6) | — | — |
| Desconhecido com outro alvo | `CalcUnknownMod` (`:95-106`) | 1,5 | `UNKNOWN_ENEMY_HAS_ENEMY_COEF` |
| Visto/ouvido perto de onde sumiu | `CalcRepeatSeenCoef`, `CalcVisionSpeedPositional` (`:198-250`, enum `SeenSpeedCheck`) | a ≤ 1 m da última posição vista: **0,01 (100× mais rápido)**, até 1 a 25 m; ouvida: 0,2 até 1 a 20 m | `DIST_SEEN_MIN_COEF`, `DIST_SEEN_MIN_DIST`, `DIST_SEEN_MAX_DIST`, `DIST_HEARD_MIN_COEF`, `DIST_HEARD_MIN_DIST`, `DIST_HEARD_MAX_DIST` |

A propriedade `Settings` lê os valores do preset (S14).
- **Custo:** a função roda dentro do posfixo de `method_9`, uma vez por checagem de visão por inimigo, e percorre as 7 partes. O fork guarda o resultado por frame (§7).

### 4.5 Partes do corpo do inimigo — `EnemyPartsClass`, `EnemyPartDataClass` e `RaycastResult`

- `EnemyPartsClass` (`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartsClass.cs:6-57`): o construtor `EnemyPartsClass` monta um `EnemyPartDataClass` por parte do jogador alvo (`CreatePartDatas`, guardados em `Parts` e `PartsArray`). `Update` junta `CanBeSeen`, `LineOfSight` e `CanShoot` de todas as partes.
- `EnemyPartDataClass` (`SAIN/Classes/Bot/EnemyClasses/Vision/EnemyPartDataClass.cs:9-128`), uma parte:
  - `RaycastResults` guarda três resultados (linha de visão, visão IA e tiro), gravados pelo job de visão (`SetLineOfSight`, `:66-69`, S02 §8.3);
  - `Update` (`:40-65`): cada sinal vale por 0,25 s depois do último sucesso (`SUCCESS_PERIOD`). "Pode ser visto" exige linha de visão **e** visão IA. `TimeSeen` marca desde quando;
  - `GetRaycast` (`:71-81`): o próximo colisor da parte, em rodízio (`GetCollider`, `_index`, `_indexMax`), e um ponto aleatório dentro dele (`GetCastPoint`, `GetColliderMinSize`). `ClosestPoint` é uma chamada de física por raio;
  - `BodyPart`, `Colliders`, `Transform` e `_colliderDictionary` guardam a estrutura da parte.
- `RaycastResult` (`SAIN/Classes/Bot/EnemyClasses/Vision/RaycastResult.cs:5-30`): `TimeLastChecked`, `TimeLastSuccess`, `LastRaycastHit`, `LastSuccessBodyPart` e `LastSuccessPoint`, atualizados por `Update`.

## 5. O que o jogador mostra — `BodyPartsClass`, `PartToBoneTypes`, `PartDictionary`, `FlashLightClass`, `DeviceMode`, `LightDetectionClass`, equipamento

### 5.1 Partes do corpo — `BodyPartsClass`, `PartToBoneTypes` e `PartDictionary`

- `BodyPartsClass` (`SAIN/Classes/Player/BodyPartsClass.cs:9-139`): uma por jogador. O construtor `BodyPartsClass` monta as 7 partes (`Parts`, `PartsArray`) a partir dos ossos e colisores do jogo (`createParts`, `getTransform`, `createPart`, `getColliders`).
- `PartToBoneTypes` (`:140-199`): mapa parte → colisores em `PartsToCollidersTypes`.
  - Cabeça (`_headParts`): nuca, mandíbula, cabeça comum e pescoço. O topo da cabeça está comentado e os olhos não entram.
  - Tórax (`_upperBodyParts`), abdômen (`_lowerBodyParts`), braços (`_leftArmParts`, `_rightArmParts`) e pernas (`_leftLegParts`, `_rightLegParts`).
- `PartDictionary` (`SAIN/Classes/Player/PartDictionary.cs:6`): dicionário parte → `SAINBodyPart`.

### 5.2 Lanterna e laser — `FlashLightClass`, `DeviceMode` e `LightDetectionClass`

- `DeviceMode` (`SAIN/Classes/Player/DeviceMode.cs:6-13`): flags `WhiteLight`, `VisibleLaser`, `IRLight` e `IRLaser`.
- `FlashLightClass` (`SAIN/Classes/Player/FlashLightClass.cs:11-183`), por jogador:
  - `CheckDevice` (`:56-73`) e `CheckUsingLightModes` (`:75-172`) acham os dispositivos ativos da arma em mãos (`TacticalDevices`, `GetComponentsInChildren`) e leem os modos ativos pelo nome do objeto filho (`light_0`, `vis_0`, `il_0`, `ir_0`), por reflexão no campo `list_0` (`_tacticalModesField`). O resultado vai para `ActiveModes`;
  - `WhiteLight`, `Laser`, `IRLight`, `IRLaser`, `DeviceActive` e `LaserOnly` leem as flags;
  - `Update` é vazio. A releitura só acontece no patch de ligar e desligar luz (§2.4). ⚠️ HIPÓTESE: ao trocar para uma arma com a luz já ligada, os modos ficam os da arma anterior até a próxima troca de luz;
  - ⚠️ `UsingLight` e `UsingLaser` (`:61`, `:68`) exigem as duas flags (`== (A | B)`), em vez de qualquer uma. Os eventos `OnLightToggle`/`OnLaserToggle` quase nunca disparam, mas nada os lê nem os assina.
  - `LightDetection` é a peça de detecção de luz.
- `LightDetectionClass` (`SAIN/Classes/Player/LightDetectionClass.cs:8-56`):
  - `LightPoints` guarda os pontos iluminados pelo job de lanterna (S02 §8.7);
  - `CheckIsBeamVisible` (`:12-24`): a luz é visível para este bot (luz branca ou laser, ou IR com NVG);
  - `TryToInvestigate` (`:26-45`): manda o grupo procurar perto do dono da luz, com a posição estimada por `EstimatePosition` (erro de até 5 m).

### 5.3 Equipamento — `SAINEquipmentClass`, `GearInfo`, `AIGearModifierClass`, `WeaponInfo`, `EModType` e `OpticAIConfig`

- `SAINEquipmentClass` (`SAIN/Classes/Player/Equipment/EquipmentClass.cs:10-178`), por jogador:
  - `EquipmentClass` é o equipamento do jogo. `WeaponInfos` guarda uma `WeaponInfo` por arma em `_weaponSlots` (principal, secundária, coldre), lidas por `getAllWeapons`;
  - `Init` assina a troca de arma (`OnWeaponEquiped`), e `Dispose` cancela;
  - `GetCurrentWeaponInfo`, `SetCurrentWeaponInfo` e `CurrentWeaponInfo` dizem qual arma está em uso. `Update` acerta a arma atual se ficou nula;
  - `WeaponModified` refaz a informação da arma. `ReCalcPowerOfEquipment` e `OnPowerRecalced` recalculam o "poder" do equipamento (S14);
  - `GetWeaponInfo`, `PrimaryWeapon`, `SecondaryWeapon`, `HolsterWeapon` e `WeaponInInventory` são atalhos. `GearInfo` é a peça descrita logo abaixo.
- `GearInfo` (`SAIN/Classes/Player/Equipment/GearInfo.cs:9-160`):
  - `GearUpdateLoop` (`:49-124`) é uma corrotina por jogador a cada 2 s (`GEAR_UPDATE_FREQ`), espalhada em frames;
  - lê `HasEarPiece`, `HasFaceShield`, `HelmetArmorClass`, `HasHeavyHelmet` e `BodyArmorClass`, com listas reaproveitadas (`_faceShieldComponents`, `_armorList`, `findMaxAC`). `Equipment` liga ao equipamento e `GetItem` lê um slot;
  - `HasHelmet` e `HasArmor` saem dessas classes.
- `AIGearModifierClass` (`SAIN/Classes/Player/Equipment/AIGearModifierClass.cs:9-257`), o modificador de furtividade da roupa:
  - `StealthModifier` → `getSightMod` (`:159-181`): 1 até 30 m, cresce até o valor da roupa aos 60 m;
  - o valor (`_gearStealthModifier`, cache de 1 s em `_calcGearTime`) vem da tabela do preset por item (`calcGearEffects`, `calcEffect`): capacete, mochila (**sem mochila 1,1**), máscara (1,05 se não está na tabela), colete, armadura, óculos;
  - em caso de erro, uma tabela fixa: `getBackpackMod` (Pilgrim 0,875, Raid 0,925, sem mochila 1,15), `getHeadWearMod` (bonés 1,2, capacetes Ulach bege 0,925 e UNTAR 0,9) e `getFaceCoverMod`. As constantes são `backpack_pilgrim`, `backpack_raid`, `boonie_MILTEC`, `boonie_CHIMERA`, `boonie_DOORKICKER`, `boonie_JACK_PYKE`, `helmet_TAN_ULACH` e `helmet_UNTAR_BLUE`. `_nextLogTime` só existe em depuração.
- `WeaponInfo` (`SAIN/Classes/Player/Equipment/WeaponInfo.cs:12-293`), por arma:
  - `WeaponClass` e `AmmoCaliber`, por `TryGetWeaponClass`/`TryGetAmmoCaliber`;
  - `EngagementDistance` e `BaseAudibleRange` vêm do preset (`UpdateSettings`, que assina o evento do preset; `Dispose` cancela);
  - `Update`/`UpdateWeaponData`, chamados ao equipar ou modificar (`WeaponEquiped`, `WeaponModified`):
    - `FindModType` e `CheckItemType`/`CheckTemplateType` acham `RedDot`, `Optic`, `FlashHider` e `Suppressor` pelo tipo de template (`_flashHiderTypeId`, `_suppressorTypeId`, `_opticTypes`, `_redDotTypes`) ou por listas de exceção (`_suppressedWeapons`, `_suppressorMods`);
    - `BulletSpeed`;
    - `CalculatedAudibleRange` = base + `MuzzleLoudness`, reduzida com `HasSuppressor` (`SuppressorModifier`, subsônico abaixo de `SuperSonicSpeed` = 343,2 m/s).
  - `Weapon` é a arma do jogo. `Log` é texto de depuração.
- `EModType` (`:295-302`) lista os tipos de acessório. `OpticAIConfig` (`:304-314`), com `Name`, `TypeId`, `FarDistanceScaleStart`, `FarDistanceScaleEnd`, `FarMultiplier`, `CloseDistanceScaleStart`, `CloseDistanceScaleEnd` e `CloseMultiplier`, é **sem uso**.

## 6. Outras peças do sentido — `SAINFriendlyFireClass` e `SAINBotSpaceAwareness`

- `SAINFriendlyFireClass` (`SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs:7-119`). Tick "combate".
  - `ClearShot` e `FriendlyFireStatus` dão o estado da linha de tiro.
  - `UpdateFriendlyFireStatus` (duas sobrecargas, `:31-41`) e `CheckFriendlyFireStatus` (duas, `:43-71`): com esquadrão de mais de 1, `CheckFriendlyFire` (`:73-112`) faz um `SphereCastAll` de 0,2 m de raio (`SphereCastAll`, `sphereCastRadius`) na direção do cano. Qualquer jogador **não inimigo** no caminho bloqueia o tiro. `SphereCastAll` **aloca um array por chamada**.
  - `ManualUpdate` (`:22-29`) encerra o tiro vanilla em curso se está bloqueado. Quem chama a checagem é o S10.
- `SAINBotSpaceAwareness` (`SAIN/Classes/Bot/Sense/SAINBotSpaceAwareness.cs:7-40`), `CanEverTick = false`:
  - `ArePathsDifferent` (`:15-39`) é usada só pela API externa (`IsPathTowardEnemy`, S01 §7.1);
  - ⚠️ `sameCount / path1Length` é **divisão inteira** (`:36`): a razão é 0, salvo quando todos os nós coincidem. Quase sempre responde "diferentes", e **lança `DivideByZeroException` com caminho vazio**. O fork não mexe.

## 7. Diferenças do fork multithread

| Arquivo | Original | Fork | Origem | Veredito |
|---|---|---|---|---|
| `EnemyGainSightClass.cs` + `EnemyVisionClass.cs` (fork, linhas 12 a 26 e 41 a 43) | Recalcula o ganho de visão a cada chamada | Cache por frame por inimigo (`LastGainSightFrame`, `CachedGainSightModifier`) | `AUD-09-06` | ✅ Otimização (mesmo frame, mesmo valor) |
| `SAINFriendlyFireClass.cs` | Só checa amigo na linha, só em esquadrão | Acrescenta `ObstructedBlock`: **raio de cenário do cano até o alvo antes de tudo, também para bot sozinho**. Bloqueia e encerra o tiro se houver obstáculo. `SphereCastNonAlloc` com buffer estático | `CR-02-01`, `AUD-02-03`, "pista técnica #2" | ✅ no `NonAlloc`. ⚠️ **no bloqueio por cenário**: se a supressão (atirar na cobertura de onde o inimigo sumiu) passa por esta checagem, o bot deixa de suprimir. Isso vai na direção da passividade. Conferir no S10 quem chama |
| `EnemyVisionClass.cs` (fork, linhas 76 a 84) | `MaxVisionRanges[...]` direto | `TryGetValue` | `AUD-14-01` | 🔧 defensiva |
| `FlashLightDazzleClass.cs` | Normaliza e mede o vetor duas vezes; NVG sem teste de nulo | Reaproveita o vetor; testa nulo | `AUD-02-04`, `AUD-08-01` | ✅ + 🔧. ⚠️ O defeito da fórmula (§3.3) continua |
| `SAINBotLookClass.cs`, `SAINVisionClass.cs`, `EnemyPartsClass.cs`, `EnemyVisionDistanceClass.cs`, `EnemyGainSightClass.cs` (outras linhas) | Sem testes de nulo | `?.` em `BotsGroup`, `Memory`, `LookSensor`, `NightVision`, `BotLight`, `BodyParts`, `TimeVision`, `LoadedPreset` | `AUD-26-01`, `AUD-02-03`, `AUD-26-02`, `AUD-20-02`, `AUD-14-02/03` | 🔧 defensivas |
| `VisionPatches.cs` (fork, linhas 56 a 69 e 91) | `TurnOff` duplo em build de depuração | Uma chamada; teste de nulo na NVG | `AUD-02-05` | ➖ (build de release não muda) |

O fork **não** corrige:
- a resposta "sempre não" do `NoAIESPPatch`;
- a fórmula do ofuscamento;
- as flags de luz;
- a divisão inteira dos caminhos;
- a borda zero da visão periférica.

## 8. Respostas às perguntas do S04

1. **Como o SAIN muda a visão vanilla e quanto custa.**
   - O SAIN pilota o `LookSensor` (sem agendador), troca o cone pelo ângulo próprio e só deixa o raio vanilla rodar depois que os raios em lote veem a parte (§2.1). Por cima, ajusta a velocidade e a distância com os fatores do §4.
   - Custo:
     - a checagem vanilla por inimigo continua (metade dos bots por passo de física);
     - o ganho de visão é uma função pesada por chamada (o fork guarda em cache);
     - a distância extra é recalculada a 20 Hz por inimigo;
     - os ângulos rodam a 4 a 30 Hz;
     - os raios em lote estão no S02 §8.3.
   - Nada disso é medido pelo BotMeter (S02 §10).
2. **Luz, lanterna, vegetação e equipamento.**
   - Luz: hora do dia, lanterna e laser do inimigo (mais fácil de ver), lanterna do bot (alcance mínimo garantido), ofuscamento (§3.3) e visão noturna pela hora (§2.4).
   - Equipamento: roupa e mochila a partir de 30 m (§5.3); mira telescópica (3× de distância no cone frontal); supressor (menos clarão).
   - Vegetação: o SAIN trata a **folhagem como parede** no raio de linha de visão (`_losParams`, ver a Errata); a grama não bloqueia. Por cima disso fica o vanilla (o "pressente verde" e o bot dentro da moita enxergando 5× mais devagar, N06a).

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S4-C1 | Pilotar a visão vanilla em vez de reescrever: o medidor, a memória e o grupo do jogo continuam funcionando. | **Copiar** a abordagem: o Cortex dirige o `CheckLookEnemy` com orçamento próprio (agendador, S2-C2) e corta o raio vanilla com raios em lote. |
| S4-C2 | Fatores de percepção ricos (hora, clima, luz, movimento, postura, altura, periferia, roupa, terceiro inimigo). | **Copiar a ideia**, com fórmulas revistas: sem a borda zero (§4.3), ofuscamento com gradiente de verdade (§3.3), e valores no preset documentados (S14). |
| S4-C3 | `NoAIESPPatch` cega o vanilla para "inimigo mirando em mim", que é informação legítima. | **Não copiar.** No Cortex, "o inimigo está mirando em mim" é uma entrada tática (sair da cobertura mirada, recuar), como o próprio SAIN usa internamente. |
| S4-C4 | Mira padrão em tronco e pernas, cabeça só por opção. | Decidir por papel e personalidade no S10/S14; documentar o padrão. |
| S4-C5 | Bloqueio de tiro por cenário no fork. | **Medir** antes de adotar; supressão contra cobertura é tática do Cortex (doutrina). |
| S4-C6 | Estado de lanterna relido só na troca de luz. | No Cortex, reler também na troca de arma (evento de mãos). |

## Checklist de cobertura (S04)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Patches/VisionPatches.cs` | `DisableLookUpdatePatch`, `IsPointInVisibleSectorCallerPatch`, `IsPointInVisibleSectorPatch`, `VisionSpeedPatch`, `VisionDistancePatch`, `WeatherVisionPatch`, `GlobalLookSettingsPatch`, `NoAIESPPatch`, `UpdateLightEnablePatch`, `UpdateLightEnablePatch2`, `ToggleNightVisionPatch`, `BotLightTurnOnPatch`, `CheckFlashlightPatch` | §2 |
| `SAIN/Patches/Aim/BodyPartToShootPatch.cs` | `BodyPartToShootPatch` | §2.5 |
| `SAIN/Classes/Bot/Sense/*` (menos audição) | `SAINVisionClass`, `SAINBotLookClass`, `FlashLightDazzleClass`, `SAINFriendlyFireClass`, `SAINBotSpaceAwareness` | §3, §6 |
| `SAIN/Classes/Bot/EnemyClasses/Vision/*` (7) | `EnemyVisionClass`, `EnemyAnglesClass`, `EnemyVisionDistanceClass`, `EnemyGainSightClass`, `SeenSpeedCheck`, `EnemyPartsClass`, `EnemyPartDataClass`, `RaycastResult` | §4 |
| `SAIN/Classes/Player/*` (corpo, luz, equipamento) | `BodyPartsClass`, `PartToBoneTypes`, `PartDictionary`, `FlashLightClass`, `DeviceMode`, `LightDetectionClass`, `SAINEquipmentClass`, `GearInfo`, `AIGearModifierClass`, `WeaponInfo`, `EModType`, `OpticAIConfig` | §5 |

## Errata

- **2026-11-01 (relato do usuário durante o S07):** o §8 dizia que o SAIN não tem fator próprio para vegetação. Está errado.
  - O raio de linha de visão `_losParams` (`SAIN/Classes/BotManager/Jobs/VisionRaycastJob.cs:15`) usa a máscara `HighPolyWithTerrainNoGrassMask` (`LayerMaskClass.cs:104`: terreno, colisores e **folhagem**, sem grama). A folhagem **bloqueia** a visão por completo, enquanto no vanilla ela só atrasa.
  - Efeito bom: o bot não vê através da moita.
  - Efeito ruim: o bot **dentro** da moita fica cego, porque os raios saem do olho cercado de folhas. O vanilla ainda o deixa 5× mais lento para enxergar (`method_10`, `EnemyInfo.cs:815-822`).
  - O texto do §8 foi corrigido. A anotação e a ideia de regra estão em [perguntas para depois §4](../perguntas-para-depois.md).
- **2026-11-01 (respondido no S10):** a tabela do fork (§7) deixava em aberto se a supressão passa pelo bloqueio por obstáculo (`ObstructedBlock`). Passa, mas o efeito é pequeno: o alvo da supressão é um ponto **visível** do caminho do inimigo, e o raio do fork só bate em terreno e paredes (sem folhagem). Ele barra o tiro quando o cano está atrás da própria cobertura. O veredito vai de ⚠️ para "efeito pequeno, a medir em raid". Detalhe no [S10 §4.1](S10-armas-tiro-granadas.md).
