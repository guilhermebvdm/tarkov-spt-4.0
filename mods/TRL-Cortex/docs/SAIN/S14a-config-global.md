---
title: SAIN — S14a — Configuração global
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# SAIN — S14a — Configuração global

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S14a-lista-arquivos.txt`](S14a-lista-arquivos.txt). Inventário: [`S14a-inventario-membros.md`](S14a-inventario-membros.md) (36 arquivos, 3884 linhas, 45 tipos, 586 membros).
> Primeira metade do S14 (divisão no [00b, ajuste ao abrir o S14](00b-divisao-blocos.md)). A segunda, [S14b](S14b-config-bot-personalidades.md), cobre a configuração por bot, as personalidades e a dificuldade.
> Os valores citados são os **padrões do código**. O preset em uso no jogo (arquivos JSON na pasta do SAIN) pode ter outros valores.

## 1. Resumo em linguagem simples

- **O que é.** É a configuração que vale para **todos** os bots do SAIN, organizada em categorias: dificuldade, geral, mira, audição, mapa, visão, mente, movimento, tiro, fala, fala de grupo, cálculo de poder e giro. Fica num arquivo por preset e é editada no F6 (S15).
- **Pergunta 1 do S14 (o que deixa o bot passivo ou agressivo), metade global.** Os valores globais que mais pesam:
  1. **Supressão** (mente): a "pesada" começa em 15 pontos e trava avanço, granada e busca (S09). Cada bala que passa a até 4 m soma de 1 a 5 pontos pelo calibre (5,45 = 2,1; 7,62×39 = 2,5; 12 ga = 3; .50 = 5), e a conta cai 1 por segundo. Uns 7 tiros de fuzil perto, em poucos segundos, deixam o bot "pesado".
  2. **Alcance por classe de arma** (tiro): escopeta e pistola 50 m, submetralhadora 70 m, carabina e metralhadora 125 m, fuzil 150 m, DMR 175 m, sniper 300 m. Decide o "ficar e atirar" (até 1,25 × isso, S09).
  3. **Troca de cobertura** (geral, cobertura): só depois de 6 s na decisão e com o inimigo sumido há 30 s.
  4. **Prioridade das camadas**: combate solo 20, grupo 22, extração 24 (S03).
  5. **Agressividade global** (`GlobalAggression`): ⚠️ **não faz nada**. Está escondida no editor e nenhum código a lê. A agressividade que vale é a da **dificuldade** (global × bot × personalidade × mapa), no S14b.
  6. **IA × IA longe do jogador** (limite de IA): bots a mais de 150, 250 e 400 m do humano mais perto enxergam outros bots só até 200, 100 e 50 m e ouvem até 100, 60 e 25 m.
- **Percepção.** Visão (velocidade por elevação, periferia, terceiro inimigo, partes visíveis, movimento, postura), hora e clima, "não está olhando para mim", lanterna e visão noturna. Audição: alcance por calibre, oclusão, dispersão, fones e chuva. Detalhe de uso no S04 e no S05; aqui ficam os valores.
- **Precisão.** Mira no tronco ligada, multiplicadores por tipo de mira (luneta, red dot, mira de ferro) e distância, reação rápida de perto, luneta 0,7 × o tempo, recuo do bot a 0,5 × o calculado.
- **Poder do equipamento** (`PowerCalc`): o SAIN **substitui** o "poder" do jogo por uma conta própria, para **todos os jogadores**, humanos inclusive:
  - PMC +20, Scav −20;
  - submetralhadora +75, carabina +60, metralhadora +55, fuzil +45, escopeta +40, DMR +10, pistola −10, sniper −30;
  - red dot +30, luneta −20, supressor +20;
  - armadura × 30 por classe; capacete 30 (pesado 60); viseira e protetor de ouvido 20 cada.
  
  Esse número escolhe o líder do grupo, a personalidade (S14b) e a **busca na hora contra inimigo fraco** (com menos da metade do poder do bot, S11). Um humano com pistola e sem armadura é "fraco" para quase todo PMC.
- **Opções que não fazem nada:** 24, mais 12 de depuração, mais a categoria inteira de fala de grupo (lista no §7). Entre elas:
  - a agressividade global;
  - **toda a fala de grupo** (`SquadTalkSettings`): a cópia para o bot (`GroupTalk.updateConfigSettings`) nunca é chamada, e a fala usa os valores fixos do código;
  - **todo o atraso de reação ao ouvir** (base e por tipo de som), porque `GetDelaySettings` nunca é chamado;
  - "sem animação de porta" e "inverter portas";
  - o tempo de recálculo de travado (o código usa 2 s fixos, S08);
  - quatro ajustes de corrida.
- **Fork:** acrescenta cinco opções do LOD (distâncias e intervalos, S02, ✅).

## 2. Como o preset global funciona — `GlobalSettingsClass`, `SAINSettingsBase`, `ISAINSettings`, `CloneSettingsClass` e `LocationSettingsClass`

- `GlobalSettingsClass` (`SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs:10-87`):
  - o construtor `GlobalSettingsClass` grava a instância estática `Instance` (o acesso rápido usado por todo o SAIN);
  - `ImportGlobalSettings` (`:21-32`) lê o arquivo do preset ou cria um com os padrões;
  - `Init` → `InitList` (`:69-86`, junta as categorias em `SettingsList`), `CreateDefaults` e `Update`;
  - as categorias: `Difficulty` (S14b), `General`, `Aiming`, `Hearing`, `Location`, `Look`, `Mind`, `Move`, `Steering`, `Shoot`, `Talk`, `SquadTalk` e `PowerCalc`.
- `SAINSettingsBase` (`SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs:8-34`) e `ISAINSettings` (`SAIN/Preset/GlobalSettings/Categories/ISAINSettings.cs:5-14`):
  - cada categoria tem `Update`, `Apply` (passa valores às configurações do jogo do bot) e `Init`;
  - guarda uma cópia dos padrões (`Defaults`, `CreateDefault`, `GetDefaults`, `UpdateDefaults`).
- `CloneSettingsClass` (`SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs:6-27`, `CopyFields`): copia os campos por reflexão. ⚠️ A cópia é **rasa**: dicionários e objetos passam por referência. Mexer num dicionário do preset ativo também mexe no "padrão" guardado, então "voltar ao padrão" no editor não volta esses campos.
- `LocationSettingsClass` (`SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs:9-63`):
  - `LocationSettings`: uma dificuldade por mapa (S14b), criada para cada mapa, exceto Terminal e Town;
  - `Current` devolve a do mapa atual.

## 3. O que pesa na decisão — `MindSettings`, `CoverSettings`, `LayerSettings` e `ShootSettings` (parte)

- **Supressão** (`SAIN/Preset/GlobalSettings/Categories/MindSettings.cs`):

  | Nível | A partir de | Precisão | Mira | Ganho de visão | Dispersão | Alcance de visão | Alcance de audição |
  |---|---|---|---|---|---|---|---|
  | leve | 1 | 0,8 | 1,2 | 0,9 | 1,35 | 0,85 | 0,8 |
  | médio | 6 | 0,75 | 1,5 | 0,75 | 1,75 | 0,6 | 0,6 |
  | pesado | 15 | 0,5 | 2 | 0,65 | 2,5 | 0,5 | 0,4 |
  | extremo | 25 | — | — | — | — | — | — |

  (`SUPPRESSION_STATES`, `:130`; pontos por bala em `SUPP_AMOUNTS`, `:231`; distância, decaimento e teto nos campos `SUPP_*` e `SUP_*`; uso no S10 §4.2.)
  - **"pesado" trava a agressividade** (S09 §4.1). É o limite mais importante para quem achar o bot passivo sob fogo.
- **Mente, outros:**
  - `TARGET_SUPPRESS_TOGGLE` liga o "dar supressão";
  - `SneakyBots`, `OnlySneakyPersonalitiesSneaky` e `MaximumDistanceToBeSneaky` controlam a busca sorrateira (S11);
  - `MaxUnderFireDistance` 2 m: bala a essa distância conta como "sob fogo";
  - `ForcePersonality` (`:22`) e `PERS_BOSSES` (`:38`: Killa, Tagilla e Kolontay Wreckless; Knight e BigPipe GigaChad; BirdEye e Gluhar SnappingTurtle; Kojaniy e Partisan Rat; Bully, Sanitar e Boar Coward), usados no S13 §5;
  - ⚠️ **`GlobalAggression` (`:61`)**: a descrição diz "maior = mais agressivo, metade da espera", mas está escondida no editor e **nada a lê**.
- **Cobertura** (`CoverSettings`, S07 e S09):
  - `MaxCoverPathLength` 60 m, `CoverMinHeight` 0,75 m, `CoverMinEnemyDistance` 8 m;
  - troca de cobertura com `ShiftCoverChangeDecisionTime` 6 s, `ShiftCoverTimeSinceSeen` e `ShiftCoverTimeSinceEnemyCreated` 30 s, e `ShiftCoverNoEnemyResetTime`, `ShiftCoverNewCoverTime` e `ShiftCoverResetTime` 10 s.
- **Camadas** (`LayerSettings`): `SAINCombatSoloLayerPriority` 20, `SAINCombatSquadLayerPriority` 22, `SAINExtractLayerPriority` 24 (escondido no editor). Valem frente às camadas de outros mods (S03).
- **Tiro, o que decide** (`SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs`): `EngagementDistance` (`:341`, alcance por classe, §1); `ONLY_SEMIAUTO_TOGGLE`.

## 4. Percepção — `LookSettings`, `VisionSpeedSettings`, `ElevationVisionSettings`, `PeripheralVisionSettings`, `ThirdPartySettings`, `PartsVisibilitySettings`, `MovementVisibilitySettings`, `PoseVisibilitySettings`, `VisionDistanceSettings`, `TimeSettings`, `NotLookingSettings`, `LightNVGSettings`, `AILimitSettings`, `HearingSettings` e `HearingDelaySettings`

- **Velocidade de visão** (S04 §4.4):
  - elevação: alvo muito acima (até 60°) é visto 2,5× mais rápido; abaixo (até 30°), 0,75×;
  - periferia: começa a cair a 30° do centro, até 2× mais lento;
  - terceiro inimigo: a partir de 30°, até 1,5×;
  - partes do corpo visíveis: de 0,9 a 2×;
  - alvo parado: 0,5 (`MOVEMENT_VISION_MULTIPLIER`);
  - postura do alvo: deitado 1,75, agachado 1,25.
- **Distância de visão:** alvo em movimento é visto 1,5× mais longe (`MovementDistanceModifier`).
- **Hora e clima** (`TimeSettings`, S12 §7):
  - noite 0,2 da visão (0,35 com neve); "ganho de visão" até 3× mais lento no escuro;
  - amanhecer das 6 às 8 h, anoitecer das 20 às 22 h;
  - neblina até 0,4; chuva por faixas de 0,9 a 0,4; nuvens 0,8 e 0,7.
- **"Não está olhando para mim"** (`NotLookingSettings`): até 4 s depois de o bot começar a ver, num cone de 45°, ele é 1,1× mais rápido e 0,33 mais preciso contra quem não olha (S04).
- **Lanterna e visão noturna** (`LightNVGSettings`): liga a lanterna e a visão noturna com 0,33 de visibilidade, desliga com 0,66.
- **Limite de IA** (`AILimitSettings`, S02 §3):
  - faixas pela distância ao humano mais perto: `AILimitRanges` (`SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs:24`) 150, 250 e 400 m;
  - entre IAs: `MaxVisionRanges` (`:36`) 200, 100 e 50 m e `MaxHearingRanges` (`:48`) 100, 60 e 25 m (`LimitAIvsAIGlobal`, `LimitAIvsAIVision`, `LimitAIvsAIHearing`, a cada 3 s);
  - o fork acrescenta as distâncias e os intervalos do LOD (§9).
- **Audição** (`SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs`, S05):
  - alcance do tiro por calibre (`HearingDistances`, `:548`), × 0,6 com supressor e × 0,33 subsônico;
  - passos até 70 m (50 m sem fone);
  - oclusão (tiro 0,8, com supressor 0,65, passo 0,6, correndo 0,8) e ambiente (tiro 0,65, passo 0,7);
  - quem ouve: sem fone 0,6, capacete pesado 0,8, morrendo 0,8, correndo 0,85, ofegante 0,65;
  - dispersão do lugar ouvido (até 50 m) e chances com e sem fone;
  - chuva 0,5 fora e 0,75 dentro;
  - porta aberta 40 m, chutada 65 m; alcance dos sons de ação (saque, pino de granada, cura, recarga, cirurgia, comer: 30 a 55 m);
  - repassar ação ao grupo sem fone: até 50 m (S11).
- ⚠️ **Atraso de reação ao ouvir:** `BaseHearingDelaySettings` (`:497`: paz 0,5 s, inimigo ativo 0,1 s, outro conhecido 0,25 s, desconhecido 0,66 s), `HEARINGDELAY_SETTINGS` (`:504`, por tipo de som) e o struct `HearingDelaySettings` só são lidos por `GetDelaySettings` (`:511-518`), que **ninguém chama**. A audição usa o tempo de viagem do som e um atraso fixo (S05). **A categoria inteira não tem efeito.**

## 5. Precisão, tiro e poder — `AimSettings`, `HitEffectSettings`, `ShootSettings` e `PowerCalcSettings`

- **Mira** (`AimSettings`, S10 §2):
  - `AimCenterMassGlobal` ligado (mira no tronco, `CenterMassVal` 0,3);
  - velocidade do alvo: de 0,8 a 1,2; alvo correndo: dispersão 0,66;
  - postura (1,2), deitado (1,3) e partes visíveis (1,25) mudam a dispersão;
  - por tipo de mira e distância: luneta 1,2× de longe (100 m) e 0,8× de perto (75 m); red dot 0,85× de longe e 1,15× de perto (50 m); mira de ferro 0,7× de 40 a 75 m;
  - `FasterCQBReactionsGlobal` ligado; luneta 0,7 × o tempo; `MinAimTime` 0.
- **Reação a tiro** (`HitEffectSettings`, S10 §6 e S12 §3.2): `HIT_REACTION_TOGGLE` **desligado**; com ele, o desvio de 7 a 10° pela força do dano (base 50, de 0,2 a 3×).
- **Tiro** (`ShootSettings`, S10 §2.3 e §7):
  - intervalo de 0,1 a 4 s; automático × 0,25; sorteio ±25%;
  - recuo do bot `BOT_RECOIL_COEF` 0,5 (o recuo calculado vale pela metade), decaimento 0,3, base 100 (125 com o Realism);
  - `WeaponPerMeter` (`:300`, quanto o intervalo cresce com a distância): metralhadora 180, submetralhadora 160, carabina 150, fuzil 140, escopeta 80, DMR 85, pistola 75, sniper 60;
  - `WeaponClassShootability` (`:255`) e `AmmoCaliberShootability` (`:91`) entram no modificador da arma (com as escalas `WeaponClassScaling`, `RecoilScaling`, `ErgoScaling`, `AmmoCaliberScaling`, `WeaponProficiencyScaling` e `DifficultyScaling`);
  - `AmmoCaliberFullAutoMaxDistances` (`:171`): até onde cada calibre usa automático.
- **Poder** (`SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs`):
  - `CalcPower` (`:135-158`) = arma (`WeaponPower`, `:173`: classe, red dot, luneta, supressor) + papel (`RolePower`, `:160`) + armadura (`ArmorPower`, `:237`);
  - grava em `AIData.PowerOfEquipment` do jogo, para **todos os jogadores** (chamado pelo equipamento, S04 §5). Valores no §1.

## 6. Movimento, portas, luz e o resto — `MoveSettings`, `SteeringSettings`, `GeneralSettings`, `DoorSettings`, `ExtractSettings`, `FlashlightSettings`, `LootingBotsSettings`, `VanillaBotSettings`, `PerformanceSettings`, `JokeSettings`, `TalkSettings`, `SquadTalkSettings`, `DebugSettings`, `DebugLogSettings`, `DebugGizmoSettings`, `DebugOverlaySettings`, `BotBrains` e `AIBrains`

- **Movimento** (`MoveSettings`, S08): liga e desliga inclinar, inclinar na cobertura, pular, abaixar sozinho, deitar, deitar sob supressão, escalar e escalar para destravar (este só desliga a classe morta, S08 §7.2). Tempos de travado (escalar 0,5 s, pular 1 s) e alcance de esquina (correndo 0,3 m, andando 0,1 m).
- **Giro** (`SteeringSettings`, S08 §4): `SMOOTHING_BY_STATE` (suavização e velocidade máxima de giro: olhar ao acaso 120°/s, paz 240°/s, combate 300°/s, inimigo visível e mirando 360°/s); balanço aleatório (`RANDOMSWAY_*`); olhar para baixo até −65°; caminho visível até 75 m.
- **Geral** (`GeneralSettings`):
  - `BotsUseGrenades`, `BotVsBotGrenade`;
  - `BOT_INERTIA_TOGGLE` (o peso que zera, S12 §5);
  - as subcategorias: bots vanilla (`VanillaBotSettings`: deixar Scav, chefe, seguidor, Goons, Bloodhound, Rogue ou sectário com o vanilla), desempenho (`PerformanceSettings`, `PerformanceMode`), limite de IA, cobertura, portas, extração, lanterna, LootingBots, piadas, depuração e camadas.
- **Portas** (`DoorSettings`): `DisableAllDoors` (S08 §9.2). ⚠️ `NoDoorAnimations` e `InvertDoors` (ligados) **não têm efeito**.
- **Extração** (`ExtractSettings`): `SAIN_EXTRACT_TOGGLE` **desligado de fábrica** (a camada de extração do S03 depende dele).
- **Lanterna** (`FlashlightSettings`, S04 §3.3 e S10 §3.2): ofuscamento 3×, até 40 m; acender em prédio escuro; apagar sem inimigo por tipo (PMC e Goons sim; os outros não).
- **LootingBots** (`LootingBotsSettings`): extrair depois de saquear valor ≥ 500 mil (PMC), 200 mil (Scav), 350 mil (outros); 1,5 milhão como exceção.
- **Piadas** (`JokeSettings`): trapaceiros aleatórios (desligado, 1%); PMC na árvore de Natal (ligado, S13 §3).
- **Fala** (`TalkSettings`, S11 §5): quem é "tagarela" (Scav, Raider, Rogue e chefe sim; PMC e Goons não), resposta a amigo (85%, IA 80%, até 65 e 35 m), e `DisableBotTalkPatching`.
- **Fala de grupo** (`SquadTalkSettings`): as chances e intervalos da fala de grupo (S11 §5.2). ⚠️ **Sem efeito:** a cópia para o bot (`updateConfigSettings` em `SAIN/Classes/Bot/Talk/GroupTalk.cs:1059`) nunca é chamada. Valem os valores fixos de `GroupTalk`, que diferem em alguns pontos (o preset pede som ouvido a cada 30 s com 50%; o código usa 1 s com 40%).
- **Cérebros** (`BotBrains` e `AIBrains`, com o enum `EBrain`): as listas de cérebros por grupo (PMC, Scav, Goons, especiais) usadas na inscrição das camadas (S01 §2). `AllBrainsList` e `Special` não são usados.
- **Depuração** (`DebugSettings`, `DebugLogSettings`, `DebugGizmoSettings`, `DebugOverlaySettings`): só valem com a depuração ligada. 12 delas não têm efeito (§7).

## 7. Opções sem efeito

Contagem mecânica: cada campo do S14a procurado em todo o código do SAIN, sem o editor e sem comentários. Zero leituras fora do próprio arquivo = sem efeito. O método pode **deixar passar** casos de nome repetido em outra classe (conta como "usado"), mas não acusa à toa. Conferido à mão nos casos importantes.

| Categoria | Opções sem efeito |
|---|---|
| Mente | `GlobalAggression` |
| Audição | todo o atraso de reação (`BaseHearingDelaySettings`, `HEARINGDELAY_SETTINGS` e os campos de `HearingDelaySettings`: `ActiveEnemy`, `OtherEnemy_Known`, `OtherEnemy_Unknown`, `RandomizationMin`, `RandomizationMax`), `JUMP_SOUND_RANGE`, `JUMP_SOUND_INTERVAL`, `HEAR_DISPERSION_BULLET_FELT_MOD`, `HEAR_DISPERSION_MIN`, `HEAR_DISPERSION_MIN_DISTANCE_THRESH`, `HEAR_MODIFIER_MAX_AFFECT_DIST`, `BaseSoundRange_MovementTurnSkid`, `MaxSoundRange_FallLanding` |
| Movimento | `BOT_NOMOVE_RECALC_TIME`, `EditSprintSpeed`, `BotSprintNotMovingThreshold`, `BotSprintNotMovingCheckFreq`, `BotSprintCurrentCornerAngleMax` |
| Portas | `NoDoorAnimations`, `InvertDoors` |
| Lanterna | `SillyMode` |
| Fala de grupo | **a categoria inteira** (`SquadTalkSettings`): achado à mão, porque os nomes dos campos se repetem em `GroupTalk` e o contador os vê como "usados" |
| Cérebros | `AllBrainsList`, `Special` |
| Depuração | `DrawLightGizmos`, `DrawDoorLinks`, `DebugDrawRecoilGizmos`, `DebugDrawBlindCorner`, `DebugDrawProjectionPoints`, `DebugSearchGizmos`, `DebugDrawSafePaths`, `DebugEnablePathTester`, `DebugMovementPlan`, `DebugHearing`, `CollectBotLayerBrainInfo` |

**Atenção para quem ajusta o preset:** mexer nessas opções no F6 não muda nada no jogo. Para mais ou menos agressividade, o caminho é a dificuldade (`AggressionCoef`) e a personalidade (S14b).

## 8. Respostas às perguntas do S14 (metade global)

1. **Mapa dos valores de agressividade, percepção e precisão, com o padrão.** §3, §4, §5 e o apêndice A.
   - Para a passividade, os globais que contam: o limite da supressão pesada (15), o alcance por classe de arma, os tempos de troca de cobertura e o poder do equipamento (busca contra "fraco").
   - A "agressividade global" não conta.
   - O resto está na dificuldade e na personalidade (S14b).
2. **Personalidades:** no S14b.

## 9. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `AILimitSettings.cs` | Cinco opções do LOD, antes fixas no código: distância perto (50 m), média (150 m), margem (10 m), intervalo médio (0,04 s) e distante (0,12 s) | `AUD-01-03` | ✅ deixa ajustar o LOD (S02) pelo F6 |

Os outros 35 arquivos são iguais. O fork **não** remove nem liga as opções sem efeito.

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S14a-C1 | 24 opções globais sem efeito, algumas com nome importante (agressividade global, atraso de reação). | Toda opção do Cortex precisa ter leitor; um teste automático (como o deste bloco) roda no build. |
| S14a-C2 | A agressividade fica espalhada (dificuldade em quatro níveis, personalidade, supressão, alcance de arma). | **Um** eixo de agressividade documentado, com efeito previsível em cada decisão. |
| S14a-C3 | Poder do equipamento reescrito para todos, decide a "busca na hora". | Avaliar a ameaça por percepção (o que o bot viu do inimigo), não por um número global do equipamento. |
| S14a-C4 | Cópia rasa dos padrões. | Padrões imutáveis e cópia profunda no editor. |
| S14a-C5 | Supressão em níveis com efeito em precisão, visão e audição. | **Copiar** a ideia, com o limite que trava a agressividade como valor da doutrina (e não fixo). |

## Apêndice A — valores padrão por classe

Gerado a partir do inventário e do código (valor da declaração; `new()` = objeto ou subcategoria; ⚠️ = sem efeito pelo §7). Os dicionários aparecem só pelo nome; os valores deles estão no texto acima.

### `AimSettings`

`SAIN/Preset/GlobalSettings/Categories/AimSettings.cs`.
- `HitEffects` = new() · `AimCenterMassGlobal` = true · `EnemyVelocityMaxBuff` = 1,2 · `EnemyVelocityMaxDebuff` = 0,8 · `EnemySprintingScatterMulti` = 0,66 · `ScatterMulti_PoseLevel` = 1,2 · `ScatterMulti_Prone` = 1,3 · `ScatterMulti_PartVis` = 1,25 · `OpticFarMulti` = 1,2 · `OpticFarDistance` = 100 · `OpticCloseMulti` = 0,8 · `OpticCloseDistance` = 75 · `RedDotFarMulti` = 0,85 · `RedDotFarDistance` = 100 · `RedDotCloseMulti` = 1,15 · `RedDotCloseDistance` = 50 · `IronSightFarMulti` = 0,7 · `IronSightScaleDistanceStart` = 40 · `IronSightScaleDistanceEnd` = 75 · `CenterMassVal` = 0,3 · `MinAimTime` = 0 · `FasterCQBReactionsGlobal` = true · `AimDownSightsAimTimeMultiplier` = 0,7 · `Init`

### `BotBrains`

`SAIN/Preset/GlobalSettings/Categories/BigBrain/BotBrains.cs`.
- `Parse` · `Parse` · `AllBrains` = Enum.GetValues(typeof(EBrain)).Cast<E... · `AllBrainsList` = AllBrains.ToList() ⚠️ sem efeito · `Bosses` · `Followers` · `Goons` = [EBrain.Knight, EBrain.BigPipe, EBrai... · `Special` = [EBrain.BossTest, EBrain.Obdolbs, EBr... ⚠️ sem efeito

### `AIBrains`

`SAIN/Preset/GlobalSettings/Categories/BigBrain/EBrain.cs`.
- `_allowedPlayerScavBrains` · `_allowedPMCBrains` · `_allowedScavBrains` · `PMCs` = [EBrain.PmcBear, EBrain.PmcUsec] · `Scavs` = [EBrain.CursAssault, EBrain.Assault] · `Goons` = [EBrain.Knight, EBrain.BirdEye, EBrai... · `Others` = [EBrain.Obdolbs] · `Bosses` · `Followers`

### `CloneSettingsClass`

`SAIN/Preset/GlobalSettings/Categories/CloneSettingsClass.cs`.
- `CopyFields`

### `AILimitSettings`

`SAIN/Preset/GlobalSettings/Categories/General/AILimitSettings.cs`.
- `LimitAIvsAIGlobal` = true · `AILimitUpdateFrequency` = 3 · `AILimitRanges` · `LimitAIvsAIVision` = true · `MaxVisionRanges` · `LimitAIvsAIHearing` = true · `MaxHearingRanges`

### `CoverSettings`

`SAIN/Preset/GlobalSettings/Categories/General/CoverSettings.cs`.
- `MaxCoverPathLength` = 60 · `ShiftCoverChangeDecisionTime` = 6 · `ShiftCoverTimeSinceSeen` = 30 · `ShiftCoverTimeSinceEnemyCreated` = 30 · `ShiftCoverNoEnemyResetTime` = 10 · `ShiftCoverNewCoverTime` = 10 · `ShiftCoverResetTime` = 10 · `CoverMinHeight` = 0,75 · `CoverMinEnemyDistance` = 8 · `DebugCoverFinder` = false

### `DebugOverlaySettings`

`SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs`.
- `Overlay_Info` = true · `Overlay_Info_Expanded` = false · `Overlay_Search` = true · `Overlay_EnemyLists` = false · `Overlay_EnemyInfo` = true · `Overlay_EnemyInfo_Expanded` = false · `Overlay_Decisions` = false · `OverLay_AimInfo` = false · `OverLay_AlwaysShowClosestHumanInfo` = false · `OverLay_AlwaysShowMainPlayerInfo` = false

### `DebugGizmoSettings`

`SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs`.
- `DrawDebugGizmos` · `DrawTransformGizmos` · `DrawNavMeshSamplingGizmos` ⚠️ sem efeito · `DrawLineOfSightGizmos` · `DrawLightGizmos` ⚠️ sem efeito · `DrawDoorLinks` ⚠️ sem efeito · `DebugDrawRecoilGizmos` = false ⚠️ sem efeito · `DebugDrawAimGizmos` = false · `DebugDrawBlindCorner` = false ⚠️ sem efeito · `DebugDrawProjectionPoints` = false ⚠️ sem efeito · `DebugSearchGizmos` = false ⚠️ sem efeito · `DebugDrawSafePaths` = false ⚠️ sem efeito · `DebugEnablePathTester` = false ⚠️ sem efeito · `DebugMovementPlan` = false ⚠️ sem efeito

### `DebugLogSettings`

`SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs`.
- `GlobalDebugMode` · `GlobalProfilingToggle` · `ForceBotsToRunAround` · `ForceBotsToTryCrawl` · `TestGrenadeThrow` · `DrawDebugLabels` · `DebugExternal` · `DebugRecoilCalculations` = false · `DebugAimCalculations` = false · `DebugHearing` = false ⚠️ sem efeito · `DebugExtract` = false · `CollectBotLayerBrainInfo` = false ⚠️ sem efeito

### `DebugSettings`

`SAIN/Preset/GlobalSettings/Categories/General/DebugSettings.cs`.
- `DebugSettings` · `Instance` · `Logs` = new() · `Gizmos` = new() · `Overlay` = new() · `Init`

### `DoorSettings`

`SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs`.
- `NoDoorAnimations` = true ⚠️ sem efeito · `InvertDoors` = true ⚠️ sem efeito · `DisableAllDoors` = false

### `ExtractSettings`

`SAIN/Preset/GlobalSettings/Categories/General/ExtractSettings.cs`.
- `SAIN_EXTRACT_TOGGLE` = false

### `FlashlightSettings`

`SAIN/Preset/GlobalSettings/Categories/General/FlashlightSettings.cs`.
- `DazzleEffectiveness` = 3 · `MaxDazzleRange` = 40 · `AllowLightOnForDarkBuildings` = true · `TurnLightOffNoEnemyPMC` = true · `TurnLightOffNoEnemySCAV` = false · `TurnLightOffNoEnemyGOONS` = true · `TurnLightOffNoEnemyBOSS` = false · `TurnLightOffNoEnemyFOLLOWER` = false · `TurnLightOffNoEnemyRAIDERROGUE` = false · `DebugFlash` = false · `SillyMode` = false ⚠️ sem efeito

### `GeneralSettings`

`SAIN/Preset/GlobalSettings/Categories/General/GeneralSettings.cs`.
- `BotsUseGrenades` = true · `BotVsBotGrenade` = true · `BOT_INERTIA_TOGGLE` = true · `VanillaBots` = new() · `Performance` = new() · `AILimit` = new() · `Cover` = new() · `Doors` = new() · `Extract` = new() · `Flashlight` = new() · `LootingBots` = new() · `Jokes` = new() · `Debug` = new() · `Layers` = new() · `Init`

### `JokeSettings`

`SAIN/Preset/GlobalSettings/Categories/General/JokeSettings.cs`.
- `RandomCheaters` = false · `RandomCheaterChance` = 1 · `EnableKhorovodPMCs` = true

### `LayerSettings`

`SAIN/Preset/GlobalSettings/Categories/General/LayerSettings.cs`.
- `SAINCombatSquadLayerPriority` = 22 · `SAINExtractLayerPriority` = 24 · `SAINCombatSoloLayerPriority` = 20

### `LootingBotsSettings`

`SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs`.
- `ExtractFromLoot` = true · `MinLootValPMC` = 500000 · `MinLootValSCAV` = 200000 · `MinLootValOther` = 350000 · `MinLootValException` = 1500000

### `PerformanceSettings`

`SAIN/Preset/GlobalSettings/Categories/General/PerformanceSettings.cs`.
- `PerformanceMode` = false

### `VanillaBotSettings`

`SAIN/Preset/GlobalSettings/Categories/General/VanillaBotSettings.cs`.
- `VanillaScavs` = false · `VanillaBosses` = false · `VanillaFollowers` = false · `VanillaGoons` = false · `VanillaBloodHounds` = false · `VanillaRogues` = false · `VanillaCultists` = false

### `HearingDelaySettings`

`SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs`.
- `HearingDelaySettings` · `AtPeace` = PeaceDelay · `ActiveEnemy` = ActiveEnemyDelay ⚠️ sem efeito · `OtherEnemy_Known` = OtherEnemyDelay ⚠️ sem efeito · `OtherEnemy_Unknown` = UnknownEnemyDelay ⚠️ sem efeito · `RandomizationMin` = InRandomizationMin ⚠️ sem efeito · `RandomizationMax` = InRandomizationMax ⚠️ sem efeito

### `HearingSettings`

`SAIN/Preset/GlobalSettings/Categories/HearingSettings.cs`.
- `HearingSettings` · `defaultDispersion` · `defaultDistance` · `DOOR_OPEN_SOUND_RANGE` = 40 · `DOOR_KICK_SOUND_RANGE` = 65 · `JUMP_SOUND_RANGE` = 65 ⚠️ sem efeito · `JUMP_SOUND_INTERVAL` = 0,5 ⚠️ sem efeito · `RAIN_SOUND_COEF_OUTSIDE` = 0,5 · `RAIN_SOUND_COEF_INSIDE` = 0,75 · `MaxFootstepAudioDistance` = 70 · `MaxFootstepAudioDistanceNoHeadphones` = 50 · `HEAR_DISPERSION_VALUES` · `HEAR_DISPERSION_VALUES_Defaults` · `HEAR_DISPERSION_BULLET_FELT_MOD` = 2 ⚠️ sem efeito · `HEAR_DISPERSION_MIN` = 0,5 ⚠️ sem efeito · `HEAR_DISPERSION_MIN_DISTANCE_THRESH` = 10 ⚠️ sem efeito · `HEAR_DISPERSION_MAX_DISPERSION` = 50 · `HEAR_DISPERSION_ANGLE_MULTI_MAX` = 1,5 · `HEAR_DISPERSION_ANGLE_MULTI_MIN` = 0,5 · `BUNKER_REDUCTION_COEF` = 0,2 · `BUNKER_ELEV_DIFF_COEF` = 0,66 · `GUNSHOT_OCCLUSION_MOD` = 0,8 · `GUNSHOT_OCCLUSION_MOD_SUPP` = 0,65 · `FOOTSTEP_OCCLUSION_MOD` = 0,6 · `FOOTSTEP_OCCLUSION_MOD_SPRINT` = 0,8 · `OTHER_OCCLUSION_MOD` = 0,6 · `GUNSHOT_ENVIR_MOD` = 0,65 · `FOOTSTEP_ENVIR_MOD` = 0,7 · `MIN_ENVIRONMENT_MOD` = 0,05 · `HEAR_MODIFIER_NO_EARS` = 0,6 · `HEAR_MODIFIER_HEAVY_HELMET` = 0,8 · `HEAR_MODIFIER_DYING` = 0,8 · `HEAR_MODIFIER_SPRINT` = 0,85 · `HEAR_MODIFIER_HEAVYBREATH` = 0,65 · `HEAR_MODIFIER_MIN_CLAMP` = 0,01 · `HEAR_MODIFIER_MAX_CLAMP` = 5 · `HEAR_MODIFIER_MAX_AFFECT_DIST` = 3 ⚠️ sem efeito · `HEAR_CHANCE_MIN_DIST` = 0,25 · `HEAR_CHANCE_MIN_DIST_HEADPHONES` = 1 · `HEAR_CHANCE_MIDRANGE_COEF` = 0,66 · `HEAR_CHANCE_MIDRANGE_MINCHANCE_HEADPHONES` = 3 · `HEAR_CHANCE_LONGRANGE_MINCHANCE_HEADPHONES` = 1 · `HEAR_CHANCE_NOTMOVING_VELOCITY` = 0,05 · `HEAR_CHANCE_NOTMOVING_MINCHANCE` = 2 · `HEAR_CHANCE_NOTMOVING_MINCHANCE_HEADPHONES` = 4 · `HEAR_CHANCE_HEADPHONES_OTHERSOUNDS` = 3 · `HEAR_CHANCE_CURRENTENEMY_MINCHANCE` = 2 · `HEAR_CHANCE_CURRENTENEMY_MINCHANCE_HEADPHONES` = 3 · `BaseSoundRange_Looting` = 40 · `BaseSoundRange_MovementTurnSkid` = 30 ⚠️ sem efeito · `BaseSoundRange_GrenadePinDraw` = 35 · `BaseSoundRange_Footstep` = 70 · `BaseSoundRange_Sprint` = 70 · `BaseSoundRange_Jump` = 70 · `BaseSoundRange_Prone` = 50 · `BaseSoundRange_Healing` = 40 · `BaseSoundRange_Reload` = 30 · `BaseSoundRange_Surgery` = 55 · `BaseSoundRange_DryFire` = 10 · `MaxSoundRange_FallLanding` = 70 ⚠️ sem efeito · `BaseSoundRange_AimingandGearRattle` = 35 · `BaseSoundRange_EatDrink` = 40 · `MaxRangeToReportEnemyActionNoHeadset` = 50 · `BaseHearingDelaySettings` = new(0.5f, 0.1f, 0.25f, 0.66f) · `HEARINGDELAY_SETTINGS` · `GetDelaySettings` · `GunshotAudioMultiplier` = 1 · `FootstepAudioMultiplier` = 1 · `SuppressorModifier` = 0,6 · `SubsonicModifier` = 0,33 · `HearingDistances` · `HearingDistancesDefaults` · `Init` · `_dispersion_descr` · `_hear_angle_descr`

### `HitEffectSettings`

`SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs`.
- `HIT_REACTION_TOGGLE` = false · `DAMAGE_MANUAL_MODIFIER` = 1 · `USE_HIT_POINT_DIRECTION` = true · `HIT_POINT_DIRECTION_BASE_DISTANCE` = 0,5 · `DAMAGE_BASE_MIN_ANGLE` = 7 · `DAMAGE_BASE_MAX_ANGLE` = 10 · `DAMAGE_RECEIVED_BASELINE` = 50 · `DAMAGE_MIN_MOD` = 0,2 · `DAMAGE_MAX_MOD` = 3 · `Init`

### `LocationSettingsClass`

`SAIN/Preset/GlobalSettings/Categories/LocationSettingsClass.cs`.
- `LocationSettingsClass` · `addNewLocations` · `Current` · `LocationSettings` = new() · `Init`

### `LightNVGSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/LightNVGSettings.cs`.
- `LightOnRatio` = 0,33 · `LightOffRatio` = 0,66 · `NightVisionOnRatio` = 0,33 · `NightVisionOffRatio` = 0,66

### `LookSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/LookSettings.cs`.
- `VisionSpeed` = new() · `VisionDistance` = new() · `Time` = new() · `Light` = new() · `NotLooking` = new() · `Init`

### `NotLookingSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/NotLookingSettings.cs`.
- `NotLookingToggle` = true · `NotLookingTimeLimit` = 4 · `NotLookingAngle` = 45 · `NotLookingVisionSpeedModifier` = 1,1 · `NotLookingAccuracyAmount` = 0,33

### `TimeSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/TimeSettings.cs`.
- `NightTimeVisionModifier` = 0,2 · `NightTimeVisionModifierSnow` = 0,35 · `TIME_GAIN_SIGHT_SCALE_MAX` = 3 · `VISION_WEATHER_MIN_COEF` = 0,33 · `VISION_WEATHER_MIN_DIST_METERS` = 30 · `VISION_WEATHER_FOG_MAXCOEF` = 0,4 · `VISION_WEATHER_RAIN_SRINKLE_THRESH` = 0,1 · `VISION_WEATHER_RAIN_SRINKLE_COEF` = 0,9 · `VISION_WEATHER_RAIN_LIGHT_THRESH` = 0,35 · `VISION_WEATHER_RAIN_LIGHT_COEF` = 0,65 · `VISION_WEATHER_RAIN_NORMAL_THRESH` = 0,5 · `VISION_WEATHER_RAIN_NORMAL_COEF` = 0,5 · `VISION_WEATHER_RAIN_HEAVY_THRESH` = 0,75 · `VISION_WEATHER_RAIN_HEAVY_COEF` = 0,45 · `VISION_WEATHER_RAIN_DOWNPOUR_COEF` = 0,4 · `VISION_WEATHER_NOCLOUDS_THRESH` = 0,33 · `VISION_WEATHER_CLOUDY_THRESH` = 0,7 · `VISION_WEATHER_CLOUDY_COEF` = 0,8 · `VISION_WEATHER_OVERCAST_COEF` = 0,7 · `HourDawnStart` = 6 · `HourDawnEnd` = 8 · `HourDuskStart` = 20 · `HourDuskEnd` = 22

### `VisionDistanceSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionDistance/VisionDistanceSettings.cs`.
- `MovementDistanceModifier` = 1,5

### `ElevationVisionSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/ElevationVisionSettings.cs`.
- `Enabled` = true · `HighElevationMaxAngle` = 60 · `HighElevationVisionModifier` = 2,5 · `LowElevationMaxAngle` = 30 · `LowElevationVisionModifier` = 0,75

### `VisionSpeedSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Elevation` = new() · `Movement` = new() · `PartsVisibility` = new() · `Peripheral` = new() · `Pose` = new() · `ThirdParty` = new() · `Init`

### `PeripheralVisionSettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Description` · `Enabled` = true · `PERIPHERAL_VISION_START_ANGLE` = 30 · `PERIPHERAL_VISION_MAX_REDUCTION_COEF` = 2

### `ThirdPartySettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Description` · `Enabled` = true · `THIRDPARTY_VISION_START_ANGLE` = 30 · `THIRDPARTY_VISION_MAX_COEF` = 1,5

### `PartsVisibilitySettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Description` · `Enabled` = true · `PARTS_VISIBLE_MAX_COEF` = 2 · `PARTS_VISIBLE_MIN_COEF` = 0,9

### `MovementVisibilitySettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Description` · `Enabled` = true · `MOVEMENT_VISION_MULTIPLIER` = 0,5

### `PoseVisibilitySettings`

`SAIN/Preset/GlobalSettings/Categories/Look/VisionSpeed/VisionSpeedSettings.cs`.
- `Description` = "Scales vision speed based on the pos... · `Enabled` = true · `PRONE_VISION_SPEED_COEF` = 1,75 · `DUCK_VISION_SPEED_COEF` = 1,25

### `MindSettings`

`SAIN/Preset/GlobalSettings/Categories/MindSettings.cs`.
- `Update` · `TARGET_SUPPRESS_TOGGLE` = true · `ForcePersonality` · `PERS_BOSSES` · `GlobalAggression` = 1 ⚠️ sem efeito · `SneakyBots` = true · `OnlySneakyPersonalitiesSneaky` = true · `MaximumDistanceToBeSneaky` = 80 · `SUPP_TOGGLE` = true · `SUPP_DISTANCE_SCALE_START` = 4 · `SUPP_DISTANCE_SCALE_END` = 10 · `SUPP_DISTANCE_AMP_DIST` = 0,5 · `SUPP_DISTANCE_AMP_AMOUNT` = 1,5 · `MaxUnderFireDistance` = 2 · `SUPPRESSION_STATES` · `SUPP_AMOUNT_MULTI` = 1 · `SUPP_STRENGTH_MULTI` = 1 · `SUP_DECAY_AMOUNT` = 0,25 · `SUP_DECAY_FREQ` = 0,25 · `SUP_CHECK_FREQ` = 0,5 · `SUPP_AMOUNTS` · `SUPP_AMOUNTS_DEFAULT` · `SUPP_MAX_NUM` = 30 · `Init`

### `MoveSettings`

`SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs`.
- `LEAN_TOGGLE` = true · `LEAN_INCOVER_TOGGLE` = true · `JUMP_TOGGLE` = true · `AUTOCROUCH_TOGGLE` = true · `PRONE_TOGGLE` = true · `PRONE_SUPPRESS_TOGGLE` = true · `VAULT_TOGGLE` = true · `VAULT_UNSTUCK_TOGGLE` = true · `EditSprintSpeed` = false ⚠️ sem efeito · `BotSprintNotMovingThreshold` = 0,5 ⚠️ sem efeito · `BotSprintNotMovingCheckFreq` = 0,5 ⚠️ sem efeito · `BOT_NOMOVE_TRYVAULT_TIME` = 0,5 · `BOT_NOMOVE_TRYJUMP_TIME` = 1 · `BOT_NOMOVE_RECALC_TIME` = 3 ⚠️ sem efeito · `BotSprintCornerReachDist` = 0,3 · `BotWalkCornerReachDist` = 0,1 · `BotSprintCurrentCornerAngleMax` = 25 ⚠️ sem efeito · `Init`

### `PowerCalcSettings`

`SAIN/Preset/GlobalSettings/Categories/PowerCalcSettings.cs`.
- `PMC_POWER` = 20 · `SCAV_POWER` = -20 · `SHOTGUN_POWER` = 40 · `SMG_POWER` = 75 · `ASSAULT_CARBINE_POWER` = 60 · `ASSAULT_RIFLE_POWER` = 45 · `MG_POWER` = 55 · `SNIPE_POWER` = -30 · `MARKSMAN_RIFLE_POWER` = 10 · `PISTOL_POWER` = -10 · `RED_DOT_POWER` = 30 · `OPTIC_POWER` = -20 · `SUPPRESSOR_POWER` = 20 · `ARMOR_CLASS_COEF` = 30 · `ARMOR_CLASS_COEF_REALISM` = 20 · `HELMET_POWER` = 30 · `HELMET_HEAVY_POWER` = 60 · `FACESHIELD_POWER` = 20 · `EARPRO_POWER` = 20 · `Init` · `CalcPower` · `RolePower` · `WeaponPower` · `ArmorPower` · `FindHighestArmorClass` · `armorComponents` · `_PMCS` · `_SCAVS`

### `SAINSettingsBase`

`SAIN/Preset/GlobalSettings/Categories/SAINSettingsBase.cs`.
- `Update` · `Apply` · `GetDefaults` · `CreateDefault` · `UpdateDefaults` · `Defaults` · `Init`

### `ShootSettings`

`SAIN/Preset/GlobalSettings/Categories/ShootSettings.cs`.
- `MIN_FIRE_RATE_INTERVAL` = 0,1 · `MAX_FIRE_RATE_INTERVAL` = 4 · `MAX_FIRE_RATE_COEF_FULLAUTO` = 0,25 · `FIRERATE_RANDOMIZATION_COEF` = 0,25 · `ONLY_SEMIAUTO_TOGGLE` = false · `BOT_RECOIL_COEF` = 0,5 · `BOT_RECOIL_ADD` = 0 · `BOT_RECOIL_DECAY_COEF` = 0,3 · `BOT_RECOIL_BASELINE` = 100 · `BOT_RECOIL_BASELINE_REALISM` = 125 · `AmmoCaliberShootability` · `AmmoCaliberShootabilityDefaults` · `AmmoCaliberFullAutoMaxDistances` · `AmmoCaliberFullAutoMaxDistancesDefaults` · `WeaponClassShootability` · `WeaponClassShootabilityDefaults` · `WeaponPerMeter` · `WeaponPerMeterDefaults` · `EngagementDistance` · `EngagementDistanceDefaults` · `Shootability` · `Scaling` · `WeaponClassScaling` = 0,25 · `RecoilScaling` = 0,35 · `ErgoScaling` = 0,08 · `AmmoCaliberScaling` = 0,3 · `WeaponProficiencyScaling` = 0,3 · `DifficultyScaling` = 0,3 · `Init`

### `SquadTalkSettings`

`SAIN/Preset/GlobalSettings/Categories/SquadTalkSettings.cs`.
- `_reportReloadingChance` = 33 · `_reportReloadingFreq` = 4 · `_reportLostVisualChance` = 40 · `_reportRatChance` = 33 · `_reportRatTimeSinceSeen` = 60 · `_reportEnemyConversationChance` = 10 · `_reportEnemyMaxDist` = 70 · `_reportEnemyHealthChance` = 40 · `_reportEnemyHealthFreq` = 8 · `_reportEnemyKilledChance` = 60 · `_reportEnemyKilledSquadLeadChance` = 60 · `_reportEnemyKilledToxicSquadLeader` = false · `_friendCloseDist` = 40 · `_reportFriendKilledChance` = 60 · `_talkRetreatChance` = 60 · `_talkRetreatFreq` = 10 · `_talkRetreatTrigger` = EPhraseTrigger.CoverMe · `_talkRetreatMask` = ETagStatus.Combat · `_talkRetreatGroupDelay` = true · `_underFireNeedHelpChance` = 45 · `_underFireNeedHelpTrigger` = EPhraseTrigger.NeedHelp · `_underFireNeedHelpMask` = ETagStatus.Combat · `_underFireNeedHelpGroupDelay` = true · `_underFireNeedHelpFreq` = 1 · `_enemyNeedHelpChance` = 40 · `_hearNoiseChance` = 50 · `_hearNoiseMaxDist` = 70 · `_hearNoiseFreq` = 30 · `_enemyLocationTalkChance` = 70 · `_enemyLocationTalkTimeSinceSeen` = 3 · `_enemyLocationTalkFreq` = 1 · `_enemyLocationBehindAngle` = 90 · `_enemyLocationSideAngle` = 45 · `_enemyLocationFrontAngle` = 90 · `Init`

### `SteeringSettings`

`SAIN/Preset/GlobalSettings/Categories/SteeringSettings.cs`.
- `MaxPathLengthPathVision` = 75,0 · `characterHeight` = 1,5 · `startHeight` = 0,25 · `GeneratePointStackHeight` = 4 · `DistanceBetweenPoints` = 0,66 · `RANDOMSWAY_TOGGLE` = true · `RANDOMSWAY_CIRCLE_RADIUS` = 0,02 · `RANDOMSWAY_LOOP_DURATION` = 4 · `RANDOMSWAY_CIRCLE_SCALE` = 0,015 · `MIN_STEERING_PITCH` = -65 · `STEER_LASTSEEN_TO_LASTKNOWN_DISTANCE` = 2,5 · `SMOOTHING_BY_STATE` · `ConvergenceBoost` = 1,1 · `PathVisionMinCommandsPerJob` = 256 · `Init`

### `TalkSettings`

`SAIN/Preset/GlobalSettings/Categories/TalkSettings.cs`.
- `TalkativeScavs` = true · `TalkativePMCs` = false · `TalkativeRaidersRogues` = true · `TalkativeBosses` = true · `TalkativeGoons` = false · `FriendlyReponseChance` = 85 · `FriendlyReponseChanceAI` = 80 · `FriendlyReponseDistance` = 65 · `FriendlyReponseDistanceAI` = 35 · `FriendlyResponseFrequencyLimit` = 1 · `FriendlyResponseMinRandomDelay` = 0,33 · `FriendlyResponseMaxRandomDelay` = 0,75 · `DisableBotTalkPatching` = false · `Init`

### `GlobalSettingsClass`

`SAIN/Preset/GlobalSettings/GlobalSettingsClass.cs`.
- `Instance` · `GlobalSettingsClass` · `ImportGlobalSettings` · `Init` · `Difficulty` = new() · `General` = new() · `Aiming` = new() · `Hearing` = new() · `Location` = new() · `Look` = new() · `Mind` = new() · `Move` = new() · `Steering` = new() · `Shoot` = new() · `Talk` = new() · `SquadTalk` = new() · `PowerCalc` = new() · `InitList`

