---
title: SAIN — S14b — Configuração por bot e personalidades
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# SAIN — S14b — Configuração por bot e personalidades

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S14b-lista-arquivos.txt`](S14b-lista-arquivos.txt). Inventário: [`S14b-inventario-membros.md`](S14b-inventario-membros.md) (35 arquivos, 3364 linhas, 37 tipos, 399 membros).
> Segunda metade do S14. A primeira, [S14a](S14a-config-global.md), cobre a configuração global. Os valores citados são os **padrões do código**; o preset em uso pode ter outros.

## 1. Resumo em linguagem simples

- **Três níveis de configuração**, do mais geral ao mais específico:
  1. **global** (S14a);
  2. **por tipo de bot e dificuldade** (Scav fácil, PMC difícil...): visão, mira, tiro, granada, movimento, mente;
  3. **por personalidade**: espera para buscar, tempo de segurar posição, avanço, troca de cobertura, provocação, busca sorrateira.
  
  A **dificuldade** (`DifficultySettings`, com agressividade, alcance de visão, ganho de visão, dispersão, audição e precisão) aparece nos quatro lugares (global, tipo de bot, personalidade, mapa), e os valores se **multiplicam** (S09 §8.3).
- **Pergunta 1 do S14 (o que deixa o bot passivo), resposta completa:**
  - **Das quatro "agressividades" que aparecem no editor, só uma funciona: o `AggressionCoef` da dificuldade.**
    - "Global Aggression" (global, S14a): sem efeito;
    - **"Global Aggression Multiplier" por tipo de bot** (`SAINMindSettings.Aggression`): **visível no editor, sem efeito**. A descrição promete "a rapidez com que o bot sai para buscar";
    - **"Aggression Multiplier" da personalidade** (`PersonalityGeneralSettings.AggressionMultiplier`): também sem efeito (só é escrito nos padrões).
    
    Se a config personalizada subiu essas três para deixar os bots mais agressivos, **nada mudou**.
  - O que **realmente** controla a agressividade:
    - `AggressionCoef` (dividindo o tempo de busca e o de paralisia, multiplicando o de segurar posição);
    - o **tempo antes da busca** da personalidade (`SearchBaseTime`);
    - **se a personalidade busca** (`WillSearchForEnemy`);
    - "ouviu da paz" (`HeardFromPeaceBehavior`);
    - avançar contra recarga e cura (`CanRushEnemyReloadHeal`);
    - trocar de cobertura (`CanShiftCoverPosition`);
    - o tempo de segurar posição (`HoldGroundBaseTime`);
    - no fork, o **`DisengageWithoutContactTime`** (20 s, S11 §2.1).
- **Saída imediata para o fork, sem código:** no F6, subir o `DisengageWithoutContactTime` de cada personalidade para **mais que o tempo de busca dela** (Normal 60 s → por exemplo 90 s; Timmy e SnappingTurtle 90 s → 120 s; Rat 240 s → 300 s). Isso devolve a busca, mantendo o desengajamento que o fork quis criar.
- **Pergunta 2 (o que cada personalidade muda):** tabela no §4.
  - **Coward não busca nunca** (`WillSearchForEnemy` = falso). Corrige o S11, que a listava com 40 s.
  - Timmy não busca por som.
  - Rat espera 240 s.
  - GigaChad e Wreckless buscam quase na hora, avançam contra recarga e cura, e provocam.
- **Dificuldade por tipo de bot** (`DifficultyModifier`, que entra no modificador da arma, no recuo e na granada, S09 §8.5 e S10): Scav 0,3; Scav amaldiçoado 0,35; seguidores 0,55; Raider e Rogue 0,66; sectário guerreiro 0,7; chefes 0,75; Knight, BigPipe, BirdEye, PMC e Gifter 1.
- **Opções por bot e por personalidade sem efeito:** 14 (§6). Entre elas, as duas "agressividades", a mira no tronco **por tipo de bot** (só a global vale), "tempo desde visto antes de lançar granada" (o código usa 3 s fixos, S10 §5.1), o "pulo de coelho" e o multiplicador de tempo da troca de cobertura.
- **Fork:** as quatro opções novas da personalidade (`TimeSinceSquadReportToSuppress`, `SuppressionSpreadAngle`, `BlindSuppressionSpreadAngle`, `DisengageWithoutContactTime`, S10 e S11) e uma limpeza ao recarregar as personalidades.

## 2. Montar o preset — `SAINPresetClass`, `BasePreset`, `SAINPresetDefinition`, `SettingsGroupBase` e `ISettingsGroup`

- `SAINPresetClass` (`SAIN/Preset/SAINPresetClass.cs:12-259`):
  - o construtor `SAINPresetClass` (de uma definição ou de uma dificuldade base) cria `GlobalSettings`, `BotSettings`, `PersonalityManager` e `GearStealthValuesClass` (`CreateSettings`, `CopyPreset`), com `Info`;
  - `Instance` estático; `Init` e `UpdateDefaults`;
  - exporta e importa os arquivos (`ExportAll`, `ExportDefinition`, `ExportGlobalSettings`, `ExportPersonalities`, `ExportBotSettings`, `Export`, `Import`, `LogExportError`).
- `BasePreset` (`:261-271`, `Preset`, `Info`): base das partes.
- `SAINPresetDefinition` (`SAIN/Preset/SAINPresetDefinition.cs:6-48`): `Name`, `Description`, `SAINVersion`, `SAINPresetVersion`, `BaseSAINDifficulty` (difícil), `IsCustom`, `Clone` e `CreateDefaultDefinition`. `Creator`, `DateCreated` e `CanEditName` não são lidos fora do editor.
- `SettingsGroupBase` (`SAIN/Preset/SettingsGroupBase.cs:8-66`, `SettingsList`, `InitList`, `Init`, `Update`, `CreateDefaults`, `UpdateDefaults`) e `ISettingsGroup`: o grupo de categorias (global, por bot, personalidade).

## 3. Configuração por tipo de bot — `SAINBotSettingsClass`, `SAINSettingsGroupClass`, `SAINSettingsClass`, `BotTypeDefinitions`, `BotType`, `DifficultySettings` e as categorias `SAINCoreSettings`, `SAINAimingSettings`, `SAINShootSettings`, `SAINScatterSettings`, `SAINGrenadeSettings`, `SAINLookSettings`, `SAINMindSettings`, `SAINMoveSettings`, `SAINBossSettings`, `SAINChangeSettings`, `SAINHearingSettings`, `SAINLaySettings` e `SAINPatrolSettings`

### 3.1 Como se monta

- `BotTypeDefinitions` (`SAIN/Preset/BotTypeDefinitions.cs`): os 47 tipos de bot (`BotType`: `Name`, `Description`, `Section` sem uso, `WildSpawnType`, `BaseBrain`), carregados de arquivo (`BotTypes`, `BotTypesList`, `BotTypesNames`).
- `SAINBotSettingsClass` (`SAIN/Preset/BotSettings/SAINBotSettingsClass.cs:13-339`):
  - para cada tipo, um `SAINSettingsGroupClass` (`SAINSettings`) com uma configuração por dificuldade (`LoadSAINSettings`, `:150-181`);
  - um preset novo copia os valores **do jogo** para os campos marcados para isso (`UpdateSAINSettingsToEFTDefault`, `:183-197`; `CopyValuesAtoB`; `ShallUseEFTBotDefault`), e guarda os originais do jogo em "Default Bot Config Values" (`LoadEFTSettings`, `:275-296`, `EFTSettings`);
  - `DefaultDifficultyModifier` (`:16`) dá o modificador de dificuldade por tipo (§1);
  - `AddBotTypeToSettings` (`:120-148`) acrescenta tipos de outros mods (MoreBotsAPI, S01) e usa `Dictionary.Add`: lança erro se o tipo já existir;
  - `GetSAINSettings` e `GetEFTSettings` respondem por tipo e dificuldade;
  - `Update`, `Init` e `UpdateDefaults`.
  - Em `LoadSAINSettings`, o teste da lista de exclusão tem corpo vazio (`{ }`).
- `SAINSettingsGroupClass` (`SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs:9-55`): `Name`, `WildSpawnType`, `DifficultyModifier` (padrão 0,5), `Settings` por dificuldade, `Init` e `UpdateDefaults`.
- `SAINSettingsClass` (`SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs:7-41`): as categorias abaixo e `InitList`. Cada categoria tem `Apply`, que **escreve** nos valores do jogo do bot (S09 §8.1, `SetConfigValues`).

### 3.2 As categorias

- **Núcleo** (`SAINCoreSettings`, `Apply` em `SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs:67-79`): cone de visão 160°, alcance 150 m, ganho de visão 0,2, velocidade de mira 0,3, dispersão por metro (0,08 longe, 0,12 perto), audição 1×, pode lançar granada. `CanRun` e `DamageCoeff` escondidos.
- **Mira** (`SAINAimingSettings`, S10):
  - `AimForHead` (desligado) e `AimForHeadChance` 33% (usados no patch de parte do corpo, S04);
  - `DistanceAimTimeMultiplier` e `AngleAimTimeMultiplier` 1;
  - reação rápida de perto (`FasterCQBReactions`, 30 m, mínimo 0,33);
  - tempo máximo de mira 2 s, × 1,5 andando;
  - desvio ao levar tiro (0,65 s);
  - ⚠️ `AimCenterMass` por tipo de bot **sem efeito** (vale só o global).
- **Tiro** (`SAINShootSettings`): `RecoilMultiplier` 1, `BurstMulti` 1,5, `FireratMulti` 1,5, `MaxPointFireDistance` 150 m (tiro a distância, S09). ⚠️ `AUTOMATIC_FIRE_SCATTERING_COEF` sem efeito.
- **Dispersão** (`SAINScatterSettings`): mão ferida 1,5×.
- **Granada** (`SAINGrenadeSettings`, S10 §5.1): frequência 5 a 10 s, inimigo e amigo a ≥ 8 m, `GrenadePrecision`. ⚠️ `TimeSinceSeenBeforeThrow` (4 s) sem efeito (o código usa 3 s); `CHANCE_TO_NOTIFY_ENEMY_GR_100` e `DELTA_NEXT_ATTEMPT` também.
- **Visão** (`SAINLookSettings`, S04): luz, ângulo com visão noturna (90°) e com lanterna (35°), alcance com luz 65 m, limite de distância da velocidade de visão 500 m, tempos de "ainda sente" (escondidos).
- **Mente** (`SAINMindSettings`):
  - `WeaponProficiency` 0,5 (modificador da arma, S10);
  - `SuppressionResistance` 0 (S10 §4.2);
  - fala (`TalkFrequency`, `CanTalk`, `BotTaunts`, `SquadTalk`, `SquadMemberTalkFreq`, `SquadLeadTalkFreq`);
  - extração (`EnableExtracts`, entre 5% e 30% da raid restante, S12);
  - ⚠️ **`Aggression` (`:14`, "Global Aggression Multiplier") sem efeito.**
- **Movimento** (`SAINMoveSettings`, S08): `STRAFE_SPEED` 0,5 (luta próxima) e os mesmos liga e desliga do global (inclinar, pular, abaixar, deitar, escalar). Cada um vale só se o global **e** o do tipo estão ligados.
- **Chefe** (`SAINBossSettings`): `SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY` (escondido).
- `SAINChangeSettings`, `SAINHearingSettings`, `SAINLaySettings` e `SAINPatrolSettings`: categorias **vazias** (só existem para o `Apply` da estrutura).
- **Dificuldade** (`DifficultySettings`, `SAIN/Preset/DifficultySettings.cs:6-49`): `VisibleDistCoef`, `GainSightCoef`, `ScatteringCoef`, `HearingDistanceCoef`, **`AggressionCoef`** (`:33`), `PRECISION_SPEED_COEF` e `ACCURACY_SPEED_COEF`, todos 1. Aparece por tipo de bot, por personalidade, no global e por mapa (S14a §2).

## 4. Personalidades — `PersonalitySettingsClass`, `PersonalityManagerClass`, `PersonalityDefaultsClass` e as categorias `PersonalityAssignmentSettings`, `PersonalityBehaviorSettings`, `PersonalityGeneralSettings`, `PersonalitySearchSettings`, `PersonalityRushSettings`, `PersonalityCoverSettings` e `PersonalityTalkSettings`

### 4.1 Estrutura

- `PersonalitySettingsClass` (`SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs:8-63`): `Name`, `Description` (`PersonalityDescriptions`), `Assignment`, `Behavior`, `Difficulty`, `Init` e `InitList`. O construtor `PersonalitySettingsClass` aplica os padrões.
- `PersonalityManagerClass` (`SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs:6-76`): `PersonalityDictionary` (S13 §5), `Init`, `Update`, `UpdateDefaults`, `import`, `ResetAllToDefaults` e `ResetToDefault`.
- `PersonalityBehaviorSettings`: `General`, `Search`, `Rush`, `Cover` e `Talk`.
- `PersonalityAssignmentSettings` (escolha, S13 §5): `Enabled`, `CanBeRandomlyAssigned`, `RandomlyAssignedChance`, `MinLevel`, `MaxLevel`, `PowerLevelMin`, `PowerLevelMax`, `PowerLevelScaleStart`, `PowerLevelScaleEnd`, `InverseScale`, `MaxChanceIfMeetRequirements` e `AllowedTypes`.

### 4.2 O que cada uma muda

Padrões de `PersonalityDefaultsClass` (`SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs`; os métodos começam nas linhas 52, 117, 186, 252, 319, 393, 470 e 526). Campos sem valor próprio ficam com o padrão da categoria.

| | Wreckless | GigaChad | Chad | Normal | SnappingTurtle | Timmy | Rat | Coward |
|---|---|---|---|---|---|---|---|---|
| Tempo antes da busca (`SearchBaseTime`) | 0,1 s | 6 s | 16 s | 60 s | 90 s | 90 s | 240 s | — |
| Busca (`WillSearchForEnemy`) / por som (`WillSearchFromAudio`) | sim / sim | sim / sim | sim / sim | sim / sim | sim / sim | sim / **não** | sim / sim | **não / não** |
| Ouviu da paz (`HeardFromPeaceBehavior`) | avança | busca na hora | paralisa | paralisa | paralisa | paralisa | paralisa | paralisa |
| Avança contra recarga e cura (`CanRushEnemyReloadHeal`) | sim | sim | sim | não | sim | não | não | não |
| Troca de cobertura (`CanShiftCoverPosition`) | sim | sim | sim | sim | sim | não | não | não |
| Segurar posição (`HoldGroundBaseTime`) | 2 s | 1,25 s | 1,5 s | 1 s | 1,5 s | 0,5 s | 1 s | 0,25 s |
| Suprime (`TARGET_SUPPRESS_TOGGLE`) | sim (até 30 s) | sim | sim | sim | **não** | sim | **não** | sim (2 s) |
| Chuta portas (`KickOpenAllDoors`) | sim | sim | — | — | — | — | — | — |
| Sorrateiro (`Sneaky`) | — | — | não | — | sim (33% de velocidade) | não | sim | — |
| Corre buscando (`SprintWhileSearchChance`) | 90% | 75% | 60% | 10% | 40% | 20% | 0% | — |
| Provoca (`CanTaunt`) | sim, sempre | sim, sempre | sim, frequente | — | sim | não | não | — |
| Implora (`CanBegForLife`) | — | — | — | — | — | sim | — | sim |
| Escolha | 1% ao acaso; 5% com poder 250+ | 3% ao acaso; até 80% com poder 250+ | 8% ao acaso; até 80% com poder 100+ | resto | 1%; até 30% com poder 150+ e nível 15+ | até 60% com poder até 150 e nível até 15 | 10%; até 60% com poder até 200 | 5%; até 30% com poder até 250 |

(— = padrão da categoria: não chuta portas, não sorrateiro, corre buscando 25%, não provoca, não implora.)

- **Leitura para a passividade:**
  - Normal, Timmy, SnappingTurtle e Rat, que juntas cobrem a maioria dos Scavs e boa parte dos PMCs fracos, esperam de 60 a 240 s para buscar e paralisam quando ouvem algo na paz. **Coward não busca.**
  - No fork, com o esquecimento de 20 s, nenhuma delas busca um inimigo calado (S11 §2.1).
  - Wreckless, GigaChad e Chad respondem rápido.
  - ⚠️ **Rat** é sorrateiro com `SneakySpeed` = 0 e `SneakyPose` = 0. Dentro de prédio, a busca usa justamente essa velocidade e essa postura (`GetIndoorsSpeedPose`, S11 §3.1): o Rat que finalmente busca, em interior, **fica parado agachado**. Fora, anda a 25%.
  - O peso de cada uma na raid depende do poder do equipamento (S14a §5) e da ordem do dicionário (S13 §5).
- As escolhas do jogador (por exemplo "todo bot GigaChad") passam por `ForcePersonality` (S14a §3).

### 4.3 As categorias de comportamento

- `PersonalityGeneralSettings`:
  - `KickOpenAllDoors` (só no caminho de chute, que nunca é chamado, S08 §9.1);
  - luta próxima (`DOGFIGHT_PATH_DIST_START` 10 m, `DOGFIGHT_TIMESINCESEEN_START` 1 s, `DOGFIGHT_PATH_DIST_END` 15 m, `DOGFIGHT_TIMESINCESEEN_END` 8 s, S09 §7);
  - segurar posição (`HoldGroundBaseTime`, `HoldGroundMinRandom`, `HoldGroundMaxRandom`);
  - supressão (`SuppressionResistance`, `TARGET_SUPPRESS_TOGGLE`, `TARGET_SUPPRESS_DIST` 3 m, `TARGET_SUPPRESS_DIST_MAX` 12 m, `MAX_TARGET_SUPPRESS_ANGLE` 45°, `TimeSinceSeenToSuppress` 3 s, `TimeSinceShotAtToSuppress` e `TimeSinceShotToSuppress` 12 s);
  - atirador de elite inimigo (`ENEMYSNIPER_ALWAYS_SPRINT_COVER`, `ENEMYSNIPER_ALWAYS_SPRINT_SEARCH`, `ENEMYSNIPER_DISTANCE` 85 m, `ENEMYSNIPER_DISTANCE_END` 75 m);
  - ⚠️ **`AggressionMultiplier` (`:11`) sem efeito** (o nome igual ao de `SAINBotInfoClass.AggressionMultiplier`, que vem da dificuldade, engana quem lê);
  - no fork, as quatro opções novas (§7).
- `PersonalitySearchSettings` (S11): `WillSearchForEnemy`, `WillSearchFromAudio`, `HeardFromPeaceBehavior`, `WillChaseDistantGunshots`, `AudioStraightDistanceToIgnore` 100 m, `SearchBaseTime` 40, `SearchWaitMultiplier`, `SprintWhileSearchChance` 25%, `Sneaky`, `SneakySpeed`, `SneakyPose` e `SlowAtCorners`.
- `PersonalityRushSettings`: `CanRushEnemyReloadHeal`, `CanJumpCorners` e `JumpCornerChance` (pulo na esquina, S03 §3.2), `BunnyHopChance`. ⚠️ `CanBunnyHop` sem efeito.
- `PersonalityCoverSettings`: `CanShiftCoverPosition`, velocidade e postura indo para a cobertura com e sem inimigo (`MoveToCoverHasEnemySpeed`, `MoveToCoverHasEnemyPose`, `MoveToCoverNoEnemySpeed`, `MoveToCoverNoEnemyPose`). ⚠️ `ShiftCoverTimeMultiplier` sem efeito.
- `PersonalityTalkSettings` (S11 §5.3): `CanTaunt`, `FrequentTaunt`, `ConstantTaunt`, `CanRespondToEnemyVoice`, `TauntFrequency`, `TauntChance`, `TauntMaxDistance`, `CanFakeDeathRare`, `FakeDeathChance` e `CanBegForLife`.

## 5. Discrição do equipamento — `GearStealthValuesClass`, `ItemStealthValue` e `EEquipmentType`

`SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs:7-151`: valores de "quanto o item chama atenção" por tipo de equipamento (`ItemStealthValues`, `Defaults`), lidos e exportados com o preset (`Export`), usados nos modificadores de visibilidade do equipamento (S04 §5.3). `ItemStealthValue`: `Name`, `ItemID`, `StealthValue` e `EquipmentType` (este não é lido; o tipo vem da chave do dicionário). `EEquipmentType` é o enum das categorias.

## 6. Opções sem efeito (por bot e personalidade)

Mesmo método do S14a §7, numa versão mais rigorosa: só conta **leituras** (não atribuições) e fora da pasta de presets. Os casos de nome repetido foram conferidos à mão.

| Onde | Opções sem efeito |
|---|---|
| Mente do tipo de bot | **`Aggression`** ("Global Aggression Multiplier") |
| Personalidade, geral | **`AggressionMultiplier`** ("Aggression Multiplier") |
| Personalidade, cobertura e avanço | `ShiftCoverTimeMultiplier`, `CanBunnyHop` |
| Mira do tipo de bot | `AimCenterMass` |
| Tiro do tipo de bot | `AUTOMATIC_FIRE_SCATTERING_COEF` |
| Granada do tipo de bot | `TimeSinceSeenBeforeThrow`, `CHANCE_TO_NOTIFY_ENEMY_GR_100`, `DELTA_NEXT_ATTEMPT` |
| Discrição | `ItemStealthValue.EquipmentType` |
| Definição do preset e tipos | `Creator`, `DateCreated`, `CanEditName`, `BotType.Section` (só o editor mostra) |

Somadas às do S14a: **três "agressividades" sem efeito**, o atraso de reação ao ouvir e a fala de grupo inteira.

## 7. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `PersonalityGeneralSettings.cs` | Quatro opções novas por personalidade: `TimeSinceSquadReportToSuppress` 5 s, `SuppressionSpreadAngle` 3°, `BlindSuppressionSpreadAngle` 22°, `DisengageWithoutContactTime` 20 s | item de comportamento do fork ("01-spec") | 🔧 ajustáveis no F6. O padrão de `DisengageWithoutContactTime` é o problema do S11 (❌ como está); **ajustar por personalidade acima do tempo de busca** resolve sem código (§1) |
| `PersonalityManagerClass.cs` | Limpa o dicionário inteiro ao recarregar, e `TryGetValue` ao copiar padrões | `AUD-06-04`, `AUD-18-01` | ✅ suporta personalidade nova sem erro |

Os outros 33 arquivos são iguais.

## 8. Respostas às perguntas do S14

1. **Mapa dos valores que controlam agressividade, percepção e precisão, com o padrão.**
   - Global no S14a; por tipo de bot e por personalidade aqui (§3, §4 e o apêndice B).
   - **Para a config personalizada passiva, conferir nesta ordem:**
     1. `DisengageWithoutContactTime` (fork) maior que `SearchBaseTime`, em cada personalidade;
     2. `AggressionCoef` (dificuldade global, por tipo, por personalidade e por mapa): é a **única** agressividade que funciona;
     3. `SearchBaseTime`, `WillSearchForEnemy` e `HeardFromPeaceBehavior` da personalidade;
     4. a supressão pesada (15 pontos) e a resistência à supressão;
     5. as três "agressividades" sem efeito não ajudam: não perder tempo com elas.
   - O teste em raid do protocolo (S02 §12) pode medir antes e depois.
2. **Personalidades: o que cada uma muda.** Tabela do §4.2.

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S14b-C1 | Quatro "agressividades" no editor, uma funciona. | Um eixo só, testado: o editor mostra o efeito esperado (por exemplo "busca em X s") ao lado do valor. |
| S14b-C2 | Personalidades decidem quase toda a agressividade (busca, paralisia, avanço), sem ligação com o grupo. | Personalidade do bot + doutrina do grupo; tempos de contato coerentes (S11-C2). |
| S14b-C3 | Dificuldade em quatro níveis que se multiplicam. | Mostrar o valor **final** por bot (o produto) na depuração e no BotMeter. |
| S14b-C4 | Categorias vazias e opções sem leitor. | Teste de "opção sem leitor" no build (S14a-C1). |
| S14b-C5 | Personalidade e papel por arma (perguntas §5) são independentes. | A personalidade modula **como** o bot cumpre o papel (Rat atirador espera mais, GigaChad ponta entra primeiro). |

## Apêndice B — valores padrão por classe

Gerado a partir do inventário e do código (valor da declaração; `new()` = objeto ou subcategoria; ⚠️ = sem efeito pelo §6). Os valores por personalidade estão no §4.2; os do `PersonalityDefaultsClass` aparecem lá, não aqui.

### `SAINBotSettingsClass`

`SAIN/Preset/BotSettings/SAINBotSettingsClass.cs`.
- `DefaultDifficultyModifier` · `SAINSettings` = [] · `EFTSettings` = [] · `SAINBotSettingsClass` · `Update` · `Init` · `UpdateDefaults` · `AddBotTypeToSettings` · `LoadSAINSettings` · `UpdateSAINSettingsToEFTDefault` · `CopyValuesAtoB` · `ShallUseEFTBotDefault` · `LoadEFTSettings` · `GetSAINSettings` · `GetEFTSettings`

### `SAINAimingSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINAimingSettings.cs`.
- `AimCenterMass` = true ⚠️ sem efeito · `AimForHead` = false · `AimForHeadChance` = 33 · `DistanceAimTimeMultiplier` = 1 · `AngleAimTimeMultiplier` = 1 · `FasterCQBReactions` = true · `FasterCQBReactionsDistance` = 30 · `FasterCQBReactionsMinimum` = 0,33 · `MAX_AIMING_UPGRADE_BY_TIME` = 0,25 · `DIST_TO_SHOOT_NO_OFFSET` = 3 · `COEF_IF_MOVE` = 1,5 · `TIME_COEF_IF_MOVE` = 1,5 · `MAX_AIM_TIME` = 2 · `AIMING_TYPE` = 1 · `DAMAGE_TO_DISCARD_AIM_0_100` = 100 · `BASE_HIT_AFFECTION_DELAY_SEC` = 0,65 · `MIN_TIME_DISCARD_AIM_SEC` = 0,5 · `MAX_TIME_DISCARD_AIM_SEC` = 1,5 · `ANY_PART_SHOOT_TIME` = 2 · `FIRST_CONTACT_ADD_SEC` = 0,2 · `FIRST_CONTACT_ADD_CHANCE_100` = 100 · `OFFSET_RECAL_ANYWAY_TIME` = 30 · `Apply`

### `SAINBossSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINBossSettings.cs`.
- `SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY` = false · `Apply`

### `SAINCoreSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINCoreSettings.cs`.
- `VisibleAngle` = 160 · `VisibleDistance` = 150 · `GainSightCoef` = 0,2 · `AccuratySpeed` = 0,3 · `ScatteringPerMeter` = 0,08 · `ScatteringClosePerMeter` = 0,12 · `HearingDistanceMulti` = 1 · `CanGrenade` = true · `CanRun` = true · `DamageCoeff` = 1 · `Apply`

### `SAINGrenadeSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINGrenadeSettings.cs`.
- `CanThrowWhileSprinting` = false · `CAN_THROW_STRAIGHT_CONTACT` = false · `TimeSinceSeenBeforeThrow` = 4 ⚠️ sem efeito · `ThrowGrenadeFrequency` = 5 · `ThrowGrenadeFrequency_MAX` = 10 · `MinFriendlyDistance` = 8 · `MinEnemyDistance` = 8 · `GrenadePrecision` = 0,25 · `MIN_THROW_DIST_PERCENT_0_1` = 0,5 · `CHANCE_TO_NOTIFY_ENEMY_GR_100` = 100 ⚠️ sem efeito · `DELTA_GRENADE_START_TIME` = 0,0 · `BEWARE_TYPE` = 2 · `DELTA_NEXT_ATTEMPT` = 4 ⚠️ sem efeito · `Apply`

### `SAINLookSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINLookSettings.cs`.
- `CAN_USE_LIGHT` = true · `FULL_SECTOR_VIEW` = false · `MAX_DIST_CLAMP_TO_SEEN_SPEED` = 500 · `VISIBLE_ANG_NIGHTVISION` = 90 · `VISIBLE_ANG_LIGHT` = 35 · `VISIBLE_DISNACE_WITH_LIGHT` = 65 · `VISIBLE_DISNACE_WITH_IR_LIGHT` = 65 · `GOAL_TO_FULL_DISSAPEAR` = 0,33 · `GOAL_TO_FULL_DISSAPEAR_GREEN` = 0,33 · `GOAL_TO_FULL_DISSAPEAR_SHOOT` = 0,15 · `SHOOT_FROM_EYES` = false · `COEF_REPEATED_SEEN` = 1 · `Apply`

### `SAINMindSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMindSettings.cs`.
- `Aggression` = 1 ⚠️ sem efeito · `WeaponProficiency` = 0,5 · `SuppressionResistance` = 0 · `TalkFrequency` = 1 · `CanTalk` = true · `BotTaunts` = true · `SquadTalk` = true · `SquadMemberTalkFreq` = 3 · `SquadLeadTalkFreq` = 3 · `EnableExtracts` = true · `MaxExtractPercentage` = 30 · `MinExtractPercentage` = 5 · `Apply`

### `SAINMoveSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINMoveSettings.cs`.
- `STRAFE_SPEED` = 0,5 · `LEAN_TOGGLE` = true · `LEAN_INCOVER_TOGGLE` = true · `JUMP_TOGGLE` = true · `AUTOCROUCH_TOGGLE` = true · `PRONE_TOGGLE` = true · `PRONE_SUPPRESS_TOGGLE` = true · `VAULT_TOGGLE` = true · `VAULT_UNSTUCK_TOGGLE` = true

### `SAINScatterSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINScatterSettings.cs`.
- `HandDamageScatteringMinMax` = 1,5 · `HandDamageAccuracySpeed` = 1,5 · `DIST_NOT_TO_SHOOT` = 0 · `FromShot` = 0,002 · `Apply`

### `SAINShootSettings`

`SAIN/Preset/BotSettings/SAINSettings/Categories/SAINShootSettings.cs`.
- `RecoilMultiplier` = 1 · `BurstMulti` = 1,5 · `FireratMulti` = 1,5 · `MaxPointFireDistance` = 150 · `AUTOMATIC_FIRE_SCATTERING_COEF` = 1,4 ⚠️ sem efeito · `Apply`

### `SAINSettingsClass`

`SAIN/Preset/BotSettings/SAINSettings/SAINSettingsClass.cs`.
- `Difficulty` = new() · `Core` = new() · `Aiming` = new() · `Boss` = new() · `Change` = new() · `Grenade` = new() · `Hearing` = new() · `Lay` = new() · `Look` = new() · `Mind` = new() · `Move` = new() · `Patrol` = new() · `Scattering` = new() · `Shoot` = new() · `InitList`

### `SAINSettingsGroupClass`

`SAIN/Preset/BotSettings/SAINSettings/SAINSettingsGroupClass.cs`.
- `SAINSettingsGroupClass` · `SAINSettingsGroupClass` · `Init` · `UpdateDefaults` · `Name` · `WildSpawnType` · `DifficultyModifier` = 0,5 · `Settings` = new()

### `BotType`

`SAIN/Preset/BotTypeDefinitions.cs`.
- `Name` · `Description` · `Section` ⚠️ sem efeito · `WildSpawnType` · `BaseBrain`

### `BotTypeDefinitions`

`SAIN/Preset/BotTypeDefinitions.cs`.
- `BotTypes` = [] · `BotTypesList` · `BotTypesNames` = [] · `BotTypeDefinitions` · `FileName` · `ImportBotTypes` · `CheckImportedList` · `removeExcluded` · `_typesToRemove` · `ExportBotTypes` · `GetBotType` · `AddBotType` · `CreateBotTypes`

### `DifficultySettings`

`SAIN/Preset/DifficultySettings.cs`.
- `VisibleDistCoef` = 1 · `GainSightCoef` = 1 · `ScatteringCoef` = 1 · `HearingDistanceCoef` = 1 · `AggressionCoef` = 1 · `PRECISION_SPEED_COEF` = 1 · `ACCURACY_SPEED_COEF` = 1 · `Init`

### `GearStealthValuesClass`

`SAIN/Preset/GearStealthValues/GearStealthValuesClass.cs`.
- `ItemStealthValues` = new() · `Defaults` = new() · `GearStealthValuesClass` · `import` · `Export` · `initDefaults` · `getList` · `addItem` · `doesItemExist` · `backpack_pilgrim` · `backpack_raid` · `boonie_MILTEC` · `boonie_CHIMERA` · `boonie_DOORKICKER` · `boonie_JACK_PYKE` · `helmet_TAN_ULACH` · `helmet_UNTAR_BLUE`

### `ItemStealthValue`

`SAIN/Preset/GearStealthValues/ItemStealthValue.cs`.
- `Name` · `EquipmentType` ⚠️ sem efeito · `ItemID` · `StealthValue`

### `PersonalityAssignmentSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityAssignmentSettings.cs`.
- `PowerLevelDescription` · `Enabled` = true · `CanBeRandomlyAssigned` = true · `RandomlyAssignedChance` = 3 · `MinLevel` = 0 · `MaxLevel` = 100 · `PowerLevelScaleStart` = 0 · `PowerLevelScaleEnd` = 500 · `InverseScale` = false · `PowerLevelMin` = 0 · `PowerLevelMax` = 800 · `MaxChanceIfMeetRequirements` = 50 · `AllowedTypes` = new()

### `PersonalityBehaviorSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityBehaviorSettings.cs`.
- `General` = new() · `Search` = new() · `Rush` = new() · `Cover` = new() · `Talk` = new() · `InitList`

### `PersonalityCoverSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityCoverSettings.cs`.
- `PersonalityCoverSettings` · `PersonalityCoverSettings` · `CanShiftCoverPosition` = true · `ShiftCoverTimeMultiplier` = 1 ⚠️ sem efeito · `MoveToCoverNoEnemySpeed` = 1 · `MoveToCoverNoEnemyPose` = 1 · `MoveToCoverHasEnemySpeed` = 1 · `MoveToCoverHasEnemyPose` = 1

### `PersonalityGeneralSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs`.
- `AggressionMultiplier` = 1 ⚠️ sem efeito · `KickOpenAllDoors` = false · `DOGFIGHT_PATH_DIST_START` = 10 · `DOGFIGHT_TIMESINCESEEN_START` = 1 · `DOGFIGHT_PATH_DIST_END` = 15 · `DOGFIGHT_TIMESINCESEEN_END` = 8 · `HoldGroundBaseTime` = 1 · `HoldGroundMinRandom` = 0,66 · `HoldGroundMaxRandom` = 1,5 · `SuppressionResistance` = 0 · `TARGET_SUPPRESS_TOGGLE` = true · `TARGET_SUPPRESS_DIST` = 3 · `TARGET_SUPPRESS_DIST_MAX` = 12 · `MAX_TARGET_SUPPRESS_ANGLE` = 45 · `TimeSinceSeenToSuppress` = 3 · `TimeSinceShotAtToSuppress` = 12 · `TimeSinceShotToSuppress` = 12 · `ENEMYSNIPER_ALWAYS_SPRINT_COVER` = true · `ENEMYSNIPER_ALWAYS_SPRINT_SEARCH` = true · `ENEMYSNIPER_DISTANCE` = 85 · `ENEMYSNIPER_DISTANCE_END` = 75

### `PersonalityRushSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityRushSettings.cs`.
- `CanRushEnemyReloadHeal` = false · `CanJumpCorners` = false · `JumpCornerChance` = 60 · `CanBunnyHop` = false ⚠️ sem efeito · `BunnyHopChance` = 5

### `PersonalitySearchSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalitySearchSettings.cs`.
- `WillSearchForEnemy` = true · `WillSearchFromAudio` = true · `HeardFromPeaceBehavior` = EHeardFromPeaceBehavior.Freeze · `WillChaseDistantGunshots` = true · `AudioStraightDistanceToIgnore` = 100 · `SearchBaseTime` = 40 · `SearchWaitMultiplier` = 1 · `SprintWhileSearchChance` = 25 · `Sneaky` = false · `SneakySpeed` = 1 · `SneakyPose` = 1 · `SlowAtCorners` = true

### `PersonalityTalkSettings`

`SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityTalkSettings.cs`.
- `CanTaunt` = false · `FrequentTaunt` = false · `ConstantTaunt` = false · `CanRespondToEnemyVoice` = true · `TauntFrequency` = 15 · `TauntChance` = 50 · `TauntMaxDistance` = 50 · `CanFakeDeathRare` = false · `FakeDeathChance` = 2 · `CanBegForLife` = false

### `PersonalityDefaultsClass`

`SAIN/Preset/Personalities/BasePersonality/PersonalityDefaultsClass.cs`.
- `InitDefaults` · `initGigaChad` · `initWreckless` · `initSnappingTurtle` · `initChad` · `initRat` · `initTimmy` · `initCoward` · `initNormal` · `addPMCs` · `addAllTypes`

### `PersonalityManagerClass`

`SAIN/Preset/Personalities/BasePersonality/PersonalityManagerClass.cs`.
- `PersonalityDictionary` = new() · `PersonalityManagerClass` · `Init` · `UpdateDefaults` · `Update` · `import` · `ResetAllToDefaults` · `ResetToDefault`

### `PersonalitySettingsClass`

`SAIN/Preset/Personalities/BasePersonality/PersonalitySettingsClass.cs`.
- `PersonalitySettingsClass` · `PersonalityDescriptions` · `PersonalitySettingsClass` · `Name` · `Description` · `Assignment` = new() · `Behavior` = new() · `Difficulty` = new() · `Init` · `InitList`

### `SAINPresetClass`

`SAIN/Preset/SAINPresetClass.cs`.
- `Instance` · `Info` · `GlobalSettings` · `BotSettings` · `PersonalityManager` · `GearStealthValuesClass` · `SAINPresetClass` · `CopyPreset` · `SAINPresetClass` · `CreateSettings` · `Init` · `UpdateDefaults` · `ExportAll` · `ExportDefinition` · `ExportGlobalSettings` · `ExportPersonalities` · `ExportBotSettings` · `Export` · `Import` · `Folders` · `LogExportError`

### `BasePreset`

`SAIN/Preset/SAINPresetClass.cs`.
- `BasePreset` · `Preset` · `Info`

### `SAINPresetDefinition`

`SAIN/Preset/SAINPresetDefinition.cs`.
- `Name` · `Description` · `Creator` ⚠️ sem efeito · `SAINVersion` · `SAINPresetVersion` · `DateCreated` ⚠️ sem efeito · `BaseSAINDifficulty` = SAINDifficulty.hard · `IsCustom` = true · `CanEditName` = true ⚠️ sem efeito · `Clone` · `CreateDefaultDefinition`

### `SettingsGroupBase`

`SAIN/Preset/SettingsGroupBase.cs`.
- `SettingsList` · `InitList` · `Init` · `Update` · `initialized` · `CreateDefaults` · `UpdateDefaults`

