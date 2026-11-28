---
title: SAIN — S15 — Editor de presets (F6)
mod: SAIN 4.4.3 (original)
date: 2026-11-04
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-04)
executor: Claude
---

# SAIN — S15 — Editor de presets (F6)

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S15-lista-arquivos.txt`](S15-lista-arquivos.txt). Inventário: [`S15-inventario-membros.md`](S15-inventario-membros.md) (28 arquivos, 5882 linhas, 62 tipos).
> Formato enxuto, por ser só interface ([00b](00b-divisao-blocos.md)). A pergunta do bloco é o que o editor muda em tempo de jogo e se custa algo em raid.

## 1. Resumo em linguagem simples

- **O que é.** A janela do F6, feita com a interface antiga do Unity. Ela **se monta sozinha** a partir dos atributos de cada campo de configuração. Ninguém escreveu uma tela por opção.
- **Mudar um valor não chega na hora a todos os bots.** O valor muda na memória do preset assim que você mexe. O que é lido direto do preset já vale; o que cada bot copiou para si só muda ao salvar. O próprio editor avisa: "Click Save to export changes, and send changes to bots if in-game".
- **Salvar num preset padrão cria uma cópia** com " [Modified]" no nome e passa a usá-la. O preset padrão não é alterado.
- **Custo em raid.** Fechado, é desprezível: uma checagem de tecla. Aberto, o jogo **não pausa** e a entrada do seu personagem é zerada: seu boneco fica parado enquanto os bots seguem jogando. Salvar grava arquivos e avisa todos os bots de uma vez, então pode dar uma travadinha, só no clique.
- **Armadilha.** Por se montar sozinho, o editor mostra qualquer campo que não esteja escondido, **mesmo os que não fazem nada** (S14). É por isso que "Global Aggression Multiplier" aparece e engana.
- **Modo de depuração.** Traz dois painéis úteis: forçar decisão e forçar fala em todos os bots.
- **Fork multithread:** só proteções contra nulo, sem mudar comportamento.

## 2. O que o editor faz em tempo de jogo

### 2.1 Editar e aplicar

1. `AttributesGUI` grava o valor no objeto do preset com `SetConfigValue` (`SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1298`) e anota a mudança em `ConfigEditingTracker`. Isso é só memória: nenhum aviso sai para os bots.
2. Os botões de salvar chamam `ExportAll` (`SAIN/Preset/SAINPresetClass.cs:84`), que grava os arquivos e termina em `UpdateExistingBots` (`SAIN/Preset/SAINPresetClass.cs:108`).
3. `UpdateExistingBots` dispara `OnPresetUpdated` (`SAIN/Plugin/PresetHandler.cs:153`), e bots, inimigos, esquadrões e armas relêem o que copiaram.

O aviso ao usuário, "Click Save to export changes", está em `SAIN/Preset/Editor/GUITabs.cs:84`.

`SettingChangedThisFrame`, de `ConfigEditingTracker`, é escrito e ninguém o lê (`SAIN/Plugin/ConfigEditingTracker.cs:15`).

### 2.2 Salvar e trocar preset

- **Preset padrão:** `ExportAll` acrescenta " [Modified]" ao `Name` (`SAIN/Preset/SAINPresetClass.cs:92`) e carrega a cópia com `InitPresetFromDefinition` (`SAIN/Preset/SAINPresetClass.cs:98`). A cópia passa por `CopyPreset` (`SAIN/Preset/SAINPresetClass.cs:32`), que exporta o preset em memória, então as edições são preservadas. Essa rota avisa os bots **três vezes** por salvamento, contra uma vez num preset próprio.
- **Trocar de preset:** `PresetSelectionMenu` chama `InitPresetFromDefinition` (`SAIN/Preset/Editor/PresetSelection.cs:47`), que recarrega do disco e avisa os bots (`SAIN/Plugin/PresetHandler.cs:93`). Funciona em raid.
- **Apagar:** carrega o padrão e remove o preset com `DeletePreset` (`SAIN/Preset/Editor/PresetSelection.cs:244`).

### 2.3 Painéis de depuração

Só aparecem com `DebugMode` ligado (`SAIN/Preset/Editor/GUITabs.cs:183`):

- `ForceDecisions` (`SAIN/Preset/Editor/GUITabs.cs:106`) escreve `ForceSoloDecision`, `ForceSquadDecision` e `ForceSelfDecision`, que o gestor de decisão aplica a todos os bots (`SAIN/Classes/Bot/Decision/BotDecisionManager.cs:186`).
- `ForceTalk` (`SAIN/Preset/Editor/GUITabs.cs:193`) manda todos os bots dizerem uma frase.

## 3. Custo em raid

| Situação | O que roda | Custo |
|---|---|---|
| Fechado | `ManualUpdate` (`SAIN/Preset/Editor/SAINEditor.cs:57`) a cada frame; `CheckKeyLimiter` limita as teclas a 10 vezes por segundo (`SAIN/Preset/Editor/SAINEditor.cs:49`) | Desprezível |
| Aberto | `OnGUI` (`SAIN/Preset/Editor/SAINEditor.cs:88`) redesenha a janela a cada evento de interface, lendo os campos por reflexão | Só enquanto aberto; não medido |
| Aberto | `ResetInputAxes` (`SAIN/Preset/Editor/SAINEditor.cs:104`) zera a entrada do jogador; nenhum arquivo do editor mexe em escala de tempo | O jogo segue sem pausa |
| Primeira abertura | `CacheCreated` libera a criação de cores, texturas e estilos (`SAIN/Preset/Editor/SAINEditor.cs:94`) | Uma vez |
| Salvar ou trocar | Arquivos gravados na hora, mais aviso a todos os inscritos | Só no clique; pode travar um instante com muitos bots |

Os custos de "aberto" e "salvar" vêm da leitura do código, não de medição.

## 4. Diferenças do fork multithread

Só 4 arquivos do editor mudam (`SAINEditor`, `BotSelectionClass`, `BotSettingsEditor`, `PresetSelection`), mais `PresetHandler` e `ConfigEditingTracker` fora do bloco.

| Mudança | Veredito |
|---|---|
| Proteções contra nulo em preset, configurações e tecla de abertura (F6 como reserva) | ✅ Inofensivo |
| `ConfigEditingTracker.Update` sai do `OnGUI` e passa ao `ManualUpdate`, uma vez por frame | ✅ Inofensivo; o campo que ele limpa não tem leitor |
| Dica do botão de salvar sem o nome do preset | ➖ Só texto |

## 5. Conclusões para o Cortex

1. **Copiar a ideia:** configuração descrita por atributos, com a interface gerada a partir deles. Uma opção nova não exige tela nova.
2. **Corrigir o defeito dela:** cada opção visível precisa de um leitor real. Vale um teste automático que reprove opção sem uso, para não repetir as 24 opções mortas do S14.
3. **Manter editar em memória e aplicar com um botão.** A aplicação é explícita e o aviso aos bots é um evento só.
4. **Avisar uma vez por salvamento**, não três.
5. **Manter um painel de depuração** de forçar decisão e fala: é barato e acelera muito o teste de comportamento.
6. **Editar em raid pede cuidado:** ou pausa, ou deixa claro que o jogador fica parado.

### Anotação do usuário (2026-11-04)

O painel do SAIN tem opções demais e é confuso. Para o usuário final do Cortex, a ideia é algo bem mais simples e genérico, que altere poucas coisas no bot, como dificuldade, precisão, tempo de resposta (reflexo) e desempenho. Ainda vamos discutir o que é importante num painel, ou se é viável nem ter painel.

Isso limita as conclusões 1 e 5: a geração por atributos e o painel de depuração valem para quem desenvolve, não como a tela do usuário final. Ver [perguntas para depois, §7](../perguntas-para-depois.md).

## 6. Catálogo por tipo

Formato enxuto: apelido, descrição, frequência e veredito por tipo; os membros ficam só listados.

Quando a linha de frequência não aparece, valem os padrões: **atributos de marcação** são lidos uma vez por campo, e os **demais tipos** rodam só com o editor aberto. Nos dois casos, o veredito para o Cortex é "só referência".

### `AttributesGUI` — Desenhista de campos

`SAIN/Preset/Editor/Attributes/AttributesGUI.cs`. Lê os atributos de cada campo por reflexão, desenha o controle certo (barra, caixa, lista, dicionário) e grava o valor no objeto do preset. É o coração do editor: nenhuma tela é escrita à mão por opção.
- **Frequência:** A cada evento de interface, só com o editor aberto. **Para o Cortex:** Conceito a copiar.
- **Membros:** `GetAttributeInfo` · `AddAttributesToDictionary` · `EditValue` · `CheckEditValue` · `CheckEditDictionary` · `EditGenericStructDictionary` · `EditSuppressionDict` · `DisplayString` · `FindListTypeAndEdit` · `CreatePersonalityDict` · `openedSelections` · `_tempBossPersDict` · `SelectPersonality` · `gridOptionHeight` · `personalities_strings` · `CreateLabelStyle` · `StartConfigEntry` · `EditFloatBoolInt` · `EditAllStealthValues` · `EditStealthValueList` · `GetDefault` · `EditStealthValue` · `ExpandableList` · `EditBoolDictionary` · `EditDispersionDictionary` · `EditLocationDict` · `EditAILimitDictionary` · `EditDispStruct` · `ResetButton` · `Slider` · `EditFloatDictionary` · `EditAllValuesInObj` · `GetIndentValue` · `defaultIndent` · `DisplayCategory` · `DrawCategory` · `DisplayOptionsByCategory` · `GetCategories` · `DisplayConfigGUI` · `GetConfigValue` · `SetConfigValue` · `GetAllAttributeInfos` · `SkipForSearch` · `_listOpen` · `_failedAdds` · `_defaultEntryConfig` · `_labelStyle` · `_attributeClasses`

### `ConfigParams` — Parâmetros de um campo

`SAIN/Preset/Editor/Attributes/AttributesGUI.cs`. Estrutura auxiliar usada para desenhar uma entrada.
- **Membros:** `SettingsObject` · `Search` · `EntryConfig` · `ListDepth` · `Name`

### `NameAndDescriptionAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Base com nome e descrição exibidos.
- **Membros:** `NameAndDescriptionAttribute` · `Name` · `Description`

### `StringAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Base para atributos de texto.
- **Membros:** `StringAttribute` · `Value`

### `NameAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Nome exibido da opção.
- **Membros:** `NameAttribute`

### `DescriptionAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Descrição exibida como dica.
- **Membros:** `DescriptionAttribute`

### `CategoryAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Agrupa a opção numa categoria.
- **Membros:** `CategoryAttribute`

### `SectionAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Agrupa a opção numa seção.
- **Membros:** `SectionAttribute`

### `DefaultFloatAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Valor padrão numérico.
- **Membros:** `DefaultFloatAttribute` · `Value`

### `MinMaxAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Limites e arredondamento da barra.
- **Membros:** `MinMaxAttribute`

### `DifficultyModAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Marca a opção como afetada pela dificuldade.
- **Membros:** `DifficultyModAttribute`

### `PercentageAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Exibe como porcentagem.
- **Membros:** `PercentageAttribute`

### `Percentage0to1Attribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Faixa de 0 a 1.
- **Membros:** `Percentage0to1Attribute`

### `Percentage01to99Attribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Faixa de 0,01 a 0,99.
- **Membros:** `Percentage01to99Attribute`

### `GUIValuesAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Junta padrão, mínimo, máximo e arredondamento.
- **Membros:** `GUIValuesAttribute` · `Clamp` · `Round` · `Min` · `Max` · `Rounding`

### `DefaultDictionaryAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Dicionário com os valores padrão.
- **Membros:** `DefaultDictionaryAttribute`

### `DefaultListAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Lista com os valores padrão.
- **Membros:** `DefaultListAttribute`

### `AdvancedAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Só aparece com "Advanced Settings" ligado.
- **Membros:** `AdvancedAttribute`

### `DeveloperOptionAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Só aparece no modo de desenvolvedor.
- **Membros:** `DeveloperOptionAttribute`

### `SimpleValueAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Valor simples, sem controle especial.
- **Membros:** `SimpleValueAttribute`

### `DebugAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Marca opção de depuração.
- **Membros:** `DebugAttribute`

### `ExperimentalAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Marca opção experimental.
- **Membros:** `ExperimentalAttribute`

### `HiddenAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Esconde a opção do editor, como acontece com a agressividade global (S14a).
- **Membros:** `HiddenAttribute`

### `CopyValueAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Marca o valor para cópia entre presets.
- **Membros:** `CopyValueAttribute`

### `BoolAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Base de atributos ligado ou desligado.
- **Membros:** `BoolAttribute` · `Value`

### `BaseAttribute` — Atributo de marcação

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Base comum dos atributos.

### `EListType` — Tipo de lista

`SAIN/Preset/Editor/Attributes/ConfigAttributes.cs`. Enumeração do tipo de lista editada.

### `ConfigInfoClass` — Ficha do campo

`SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs`. Guarda o membro refletido e os atributos lidos dele, e lê e grava o valor.
- **Frequência:** Criada uma vez por campo, usada com o editor aberto. **Para o Cortex:** Conceito a copiar.
- **Membros:** `ConfigInfoClass` · `MemberInfo` · `GetValue` · `SetValue` · `Clamp` · `GetInfo` · `Get` · `DictionaryString` · `Name` · `Description` · `Category` · `Min` · `Max` · `Rounding` · `Hidden` · `AdvancedOption` · `DeveloperOption` · `Debug` · `SimpleValueEdit` · `DefaultFloatValue` · `CopyValue` · `EListType` · `ListType` · `SecondaryListType` · `MenuOpen` · `GetDefault`

### `GUIEntryConfig` — Medidas de uma entrada

`SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs`. Tamanhos usados ao desenhar uma linha de opção.
- **Membros:** `TARGT_WIDTH_SCALE` · `Params`

### `BotPersonalityEditor` — Aba de personalidades

`SAIN/Preset/Editor/BotPersonalityEditor.cs`. Tela das personalidades, com botão de salvar.
- **Frequência:** Com o editor aberto nessa aba. **Para o Cortex:** Só referência.
- **Membros:** `PersonalityMenu` · `SelectPersonality` · `_selected` · `_options` · `OpenPersMenus`

### `BotSelectionClass` — Aba de tipos de bot

`SAIN/Preset/Editor/BotSelectionClass.cs`. Seleciona tipo de bot e dificuldade e edita em lote.
- **Frequência:** Com o editor aberto nessa aba. **Para o Cortex:** Só referência.
- **Membros:** `BotSelectionClass` · `botTypeSectionStyle` · `SectionOpens` · `Menu` · `Sections` · `SelectedBotTypes` · `BotDifficultyOptions` · `SelectedDifficulties` · `BotSettingsWereEdited` · `entryConfig` · `SelectProperties`

### `BotSettingsEditor` — Tela de uma categoria

`SAIN/Preset/Editor/BotSettingsEditor.cs`. Desenha categorias expansíveis, busca e o botão "Save and Export".
- **Membros:** `_stringBuilder` · `ShowAllSettingsGUI` · `CheckIfOpen` · `WasEdited` · `CategoryOpenable` · `EntryConfig`

### `Category` — Categoria refletida

`SAIN/Preset/Editor/Category.cs`. Lista os campos visíveis de uma categoria.
- **Frequência:** Criada uma vez por tipo. **Para o Cortex:** Só referência.
- **Membros:** `Category` · `GetValue` · `SetValue` · `CategoryInfo` · `FieldAttributesList` · `SelectedList` · `Open` · `Scroll` · `OptionCount`

### `EditTabsClass` — Barra de abas

`SAIN/Preset/Editor/EditTabsClass.cs`. Desenha as abas e a área de rolagem.
- **Membros:** `EditTabsClass` · `TabMenuHeight` · `TabMenuVerticalMargin` · `TabSelectMenu` · `TabRects` · `TabMenuRect` · `BeginScrollView` · `EndScrollView` · `IsTabSelected` · `SelectedTab` · `Tabs` · `TabTooltips` · `TabClasses`

### `TabClass` — Dados de uma aba

`SAIN/Preset/Editor/EditTabsClass.cs`. Nome e descrição da aba.
- **Membros:** `Name` · `ToolTip` · `Scroll`

### `EEditorTab` — Lista de abas

`SAIN/Preset/Editor/EditTabsClass.cs`. Home, BotSettings, Personalities, EquipmentStealth e Advanced.

### `GUITabs` — Conteúdo das abas

`SAIN/Preset/Editor/GUITabs.cs`. Monta cada aba e, em modo de depuração, os painéis de forçar decisão e fala (§2.3).
- **Frequência:** Com o editor aberto. **Para o Cortex:** Conceito a copiar.
- **Membros:** `CreateTabs` · `Home` · `BotSettings` · `Personality` · `Stealth` · `ForceDecisions` · `Advanced` · `spacing` · `ForceTalk` · `_withGroupDelay` · `_forceTagStatusToggle` · `_forcedTagStatus` · `_forceTalkMenuOpen` · `_forceDecisionMenuOpen` · `ForceSoloOpen` · `ForceSquadOpen` · `ForceSelfOpen`

### `PresetEditorDefaults` — Preferências do editor

`SAIN/Preset/Editor/PresetEditorDefaults.cs`. Preset selecionado e medidas da interface, salvos à parte do preset.
- **Frequência:** Lido ao iniciar, gravado ao mudar. **Para o Cortex:** Só referência.
- **Membros:** `PresetEditorDefaults` · `AdvancedBotConfigs` · `DevBotConfigs` · `SelectedDefaultPreset` · `SelectedCustomPreset` · `DefaultPreset` · `ConfigScaling` · `SliderToggle` · `ConfigEntryHeight` · `ConfigSliderWidth` · `ConfigResultsWidth` · `ConfigResetWidth` · `SubList_Indent_Vertical` · `SubList_Indent_Horizontal`

### `PresetSelection` — Seleção de preset

`SAIN/Preset/Editor/PresetSelection.cs`. Trocar, criar, renomear e apagar presets.
- **Frequência:** Com o editor aberto na aba Home. **Para o Cortex:** Só referência.
- **Membros:** `defaultPresets` · `PRESET_LABEL_HEIGHT` · `PRESET_OPTION_HEIGHT` · `PRESET_OPTION_WIDTH` · `PRESET_BASE_OPTION_WIDTH` · `PRESET_ALERT_HEIGHT` · `PresetSelectionMenu` · `checkCreateWarning` · `baseSelectionOptions` · `selectDefault` · `selectCustom` · `checkCreateNew` · `checkDeletePreset` · `_deletePresetConfirmation1` · `_deletePresetConfirmation2` · `LabeledTextField` · `_makeNewPresetMenuToggle` · `NewName` · `NewDescription` · `NewCreator`

### `SAINEditor` — Janela do editor

`SAIN/Preset/Editor/SAINEditor.cs`. Abre e fecha a janela, solta o cursor e desenha a barra superior. Também abre pelo comando de console saineditor.
- **Frequência:** Checagem todo frame; o resto só aberto. **Para o Cortex:** Só referência.
- **Membros:** `SAINEditor` · `Init` · `ToggleGUI` · `CheckKeyLimiter` · `ShiftKeyPressed` · `CtrlKeyPressed` · `ToggleKeyPressed` · `EscapeKeyPressed` · `CheckKeys` · `ManualUpdate` · `LateUpdate` · `OnGUI` · `CacheCreated` · `MainWindowFunc` · `CreateDragBar` · `ExceptionString` · `SaveContent` · `CreateTopBarOptions` · `DrawTooltip` · `width` · `OpenTabRect`

### `SAINLayout` — Atalhos de desenho

`SAIN/Preset/Editor/SAINLayout.cs`. Envolve as funções de layout do Unity com som e dica.
- **Membros:** `Box` · `BlankBox` · `ToolTip` · `Label` · `TextField` · `TextArea` · `Button` · `Toggle` · `CompareValuePlaySound` · `HorizontalSlider` · `BeginHorizontalSpace` · `EndHorizontalSpace` · `BeginHorizontal` · `EndHorizontal` · `BeginVertical` · `EndVertical` · `BeginArea` · `EndArea` · `Space` · `BeginGroup` · `EndGroup` · `ExpandHeight` · `ExpandWidth` · `FlexibleSpace` · `BeginScrollView` · `EndScrollView` · `GetStyle` · `Height` · `Width` · `NewWindow`

### `SettingsContainer` — Índice de um tipo

`SAIN/Preset/Editor/SettingsContainer.cs`. Lista as categorias de um tipo de configuração, com busca e rolagem.
- **Frequência:** Criado uma vez por tipo. **Para o Cortex:** Só referência.
- **Membros:** `SettingsContainer` · `Name` · `Categories` · `SelectedCategories` · `SearchPattern` · `Open` · `SecondOpen` · `Scroll` · `SecondScroll`

### `SettingsContainers` — Cache de índices

`SAIN/Preset/Editor/SettingsContainers.cs`. Dicionário de índices por tipo.
- **Membros:** `Containers` · `GetContainer`

### `ApplyToStyle` — Aplica fundo

`SAIN/Preset/Editor/Util/ApplyToStyle.cs`. Aplica texturas aos estados de um estilo.
- **Frequência:** Ao criar os estilos. **Para o Cortex:** Descartar.
- **Membros:** `BackgroundAllStates` · `BackgroundNotOn` · `BackgroundOn` · `BackgroundNormal` · `BackgroundActive` · `BackgroundFocused` · `BackgroundHover` · `Background` · `TextColorAllStates` · `TextColorNotOn` · `TextColorOn` · `TextColorNormal` · `TextColorActive` · `TextColorFocused` · `TextColorHover` · `TextColor`

### `BuilderClass` — Controles compostos

`SAIN/Preset/Editor/Util/BuilderClass.cs`. Barras, grades de seleção, menus expansíveis e alertas.
- **Membros:** `SearchBox` · `SaveChanges` · `alertWidth` · `Alert` · `MinValueBox` · `MaxValueBox` · `ResultBox` · `CleanString` · `SelectionGrid` · `StartSelection` · `HorizontalSpacing` · `SelectionSound` · `CheckToggle` · `SelectionGridExpandHeight` · `StyleHandler` · `SelectionGridExpandWidth` · `VerticalGridRects` · `HorizontalGridRects` · `AnimateHeight` · `AnimateWidth` · `Animate` · `ExpandableMenu` · `CreateSlider` · `Backgrounds`

### `SearchParams` — Dados da busca

`SAIN/Preset/Editor/Util/BuilderClass.cs`. Texto de busca de uma tela.
- **Membros:** `SearchParams` · `labelWidth` · `textFieldWidth` · `clearWidth`

### `GUIParams` — Opções de desenho

`SAIN/Preset/Editor/Util/BuilderClass.cs`. Altura e espaçamento de um bloco.
- **Membros:** `GUIParams` · `Options` · `optionHeight` · `optionSpacing` · `Spacing` · `FixedSpaceWidth` · `Start` · `End`

### `EGUIConfig` — Tipos de bloco

`SAIN/Preset/Editor/Util/BuilderClass.cs`. Enumeração de início e fim de bloco.

### `ButtonsClass` — Botões prontos

`SAIN/Preset/Editor/Util/ButtonsClass.cs`. Caixa de informação e botões auxiliares.
- **Membros:** `InfoWidth` · `InfoBox` · `Toggle` · `SingleTextBool`

### `EGraynessLevel` — Tons de cinza

`SAIN/Preset/Editor/Util/ColorsClass.cs`. Enumeração de tons.
- **Frequência:** Ao criar a paleta. **Para o Cortex:** Descartar.

### `ColorsClass` — Paleta

`SAIN/Preset/Editor/Util/ColorsClass.cs`. Cache de cores, criado na primeira abertura.
- **Frequência:** Uma vez. **Para o Cortex:** Descartar.
- **Membros:** `CreateCache` · `GetRandomColor` · `CreateRandom` · `RandomColors` · `SchemeName` · `ColorSchemeDictionary` · `GrayColorScheme` · `GetColor` · `AddColor` · `Gray`

### `CursorSettings` — Trava do cursor

`SAIN/Preset/Editor/Util/CursorSettings.cs`. Solta e devolve o cursor por reflexão. Alvos: `typeof(Screen).GetProperty("lockCursor", BindingFlags.Static | BindingFlags.Public)` e `typeof(Screen).GetProperty("showCursor", BindingFlags.Static | BindingFlags.Public)`, só para Unity 4.
- **Frequência:** Todo frame com o editor aberto. **Para o Cortex:** Descartar.
- **Membros:** `typeof(Screen).GetProperty("lockCursor", BindingFlags.Static \| BindingFlags.Public)` · `typeof(Screen).GetProperty("showCursor", BindingFlags.Static \| BindingFlags.Public)` · `_displayingWindow` · `InitCursor` · `SetUnlockCursor` · `_curLockState` · `_curVisible` · `_previousCursorLockState` · `_previousCursorVisible` · `_obsoleteCursor`

### `ColorNames` — Nomes de cor

`SAIN/Preset/Editor/Util/EditorEnum.cs`. Enumeração da paleta.
- **Frequência:** Ao criar a paleta. **Para o Cortex:** Descartar.

### `Style` — Nomes de estilo

`SAIN/Preset/Editor/Util/EditorEnum.cs`. Enumeração dos estilos.
- **Frequência:** Com o editor aberto. **Para o Cortex:** Descartar.

### `ModifyLists` — Editor de listas

`SAIN/Preset/Editor/Util/ModifyLists.cs`. Adiciona e remove itens de listas de configuração.
- **Membros:** `EditDictionary` · `AddOrRemove` · `AddOrRemoveConfigOptions` · `StartListEdit` · `ListSpacing` · `EndListEdit`

### `MouseFunctions` — Eventos do mouse

`SAIN/Preset/Editor/Util/MouseFunctions.cs`. Detecta clique e arrasto para editar em lote.
- **Frequência:** Todo frame com o editor aberto. **Para o Cortex:** Descartar.
- **Membros:** `Update` · `OnGUI` · `CheckMouseDrag` · `IsMouseInside` · `MOUSE_FUNC_TIME` · `_lastMousePos` · `checkMouseEvents` · `_mouseMoveTime` · `IsNearMouse`

### `MouseDragClass` — Arrasto do mouse

`SAIN/Preset/Editor/Util/MouseFunctions.cs`. Retângulo de arrasto.
- **Frequência:** Todo frame com o editor aberto. **Para o Cortex:** Descartar.
- **Membros:** `FullScreen` · `BlankStyle` · `DragRectangle` · `DrawPosition` · `color` · `mousePositions` · `mousePositions2D` · `drawRect` · `OnGUI` · `EmptyWindowFunc` · `DrawRectangle`

### `RectLayout` — Medidas da janela

`SAIN/Preset/Editor/Util/RectLayout.cs`. Retângulos da janela e da barra, com escala.
- **Frequência:** Com o editor aberto. **Para o Cortex:** Descartar.
- **Membros:** `GetScaling` · `MainWindow` · `RectHeight` · `ExitWidth` · `SaveAllWidth` · `AdvWidth` · `ExitStartX` · `SaveAllStartX` · `AdvRectStartX` · `DragWidth` · `ExitRect` · `DragRect` · `SaveAllRect` · `AdvRect`

### `Sounds` — Sons da interface

`SAIN/Preset/Editor/Util/Sounds.cs`. Toca sons do jogo, com intervalo mínimo de 0,05 s. Alvos por reflexão: `AccessTools.Field(typeof(GUISounds), "uisoundsWrapper_0")` e `AccessTools.Field(typeof(GUISounds), "audioSource_0")`.
- **Frequência:** Ao clicar. **Para o Cortex:** Descartar.
- **Membros:** `AccessTools.Field(typeof(GUISounds), "uisoundsWrapper_0").GetValue(GUISounds) as UISoundsWrapper` · `AccessTools.Field(typeof(GUISounds), "audioSource_0").GetValue(GUISounds) as AudioSource` · `_soundsWrapper` · `_audioSource` · `getWrapper` · `PlaySound` · `playSound` · `SoundLimiter`

### `StylesClass` — Estilos

`SAIN/Preset/Editor/Util/StylesClass.cs`. Cache dos estilos, criado na primeira abertura.
- **Frequência:** Uma vez. **Para o Cortex:** Descartar.
- **Membros:** `CreateCache` · `Styles` · `GetStyle` · `GetFontStyleDynamic` · `DynamicStyles` · `CreateStyles`

### `DynamicStyle` — Estilo por tipo

`SAIN/Preset/Editor/Util/StylesClass.cs`. Guarda um estilo gerado.
- **Frequência:** Uma vez. **Para o Cortex:** Descartar.
- **Membros:** `Normal` · `Active`

### `TexturesClass` — Texturas

`SAIN/Preset/Editor/Util/TexturesClass.cs`. Cache de texturas de cor.
- **Frequência:** Uma vez. **Para o Cortex:** Descartar.
- **Membros:** `CreateCache` · `GetRandomGray` · `RandomColors` · `GetTexture` · `GetCustom` · `ColorTextures` · `CustomTextures` · `NewTexture` · `DrawSliderBackGrounds` · `drawSliderThumb` · `getThumbColor` · `color` · `drawTexture`
