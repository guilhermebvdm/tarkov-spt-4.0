# Inventário — SAIN 4.4.3 — S15

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/SAIN/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **28** · Linhas: **5882**
- Tipos: **62**
- Ocorrências de patch (atributos + alvos): **4**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs` | 1377 | AttributesGUI, ConfigParam| S15 | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs` | 189 | NameAndDescriptionAttribute, StringAttribute, NameAttribute, DescriptionAttribute, CategoryAttribute, SectionAttribute, DefaultFloatAttribute, MinMaxAttribute, DifficultyModAttribute, PercentageAttribute, Percentage0to1Attribute, Percentage01to99Attribute, GUIValuesAttribute, DefaultDictionaryAttribute, DefaultListAttribute, AdvancedAttribute, DeveloperOptionAttribute, SimpleValueAttribute, DebugAttribute, ExperimentalAttribute, HiddenAttribute, CopyValueAttribute, BoolAttribute, BaseAttribute, EListTyp| S15 | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs` | 183 | ConfigInfoClas| S15 | S15 §doc |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs` | 59 | GUIEntryConfi| S15 | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs` | 52 | BotPersonalityEdito| S15 | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs` | 230 | BotSelectionClas| S15 | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs` | 122 | BotSettingsEdito| S15 | S15 §doc |
| `SAIN/Preset/Editor/Category.cs` | 55 | Categor| S15 | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs` | 133 | EditTabsClass, TabClass, EEditorTa| S15 | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs` | 254 | GUITab| S15 | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs` | 92 | PresetEditorDefault| S15 | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs` | 276 | PresetSelectio| S15 | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs` | 219 | SAINEdito| S15 | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs` | 386 | SAINLayou| S15 | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs` | 40 | SettingsContaine| S15 | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainers.cs` | 18 | SettingsContainer| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs` | 247 | ApplyToStyl| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs` | 693 | BuilderClass, SearchParams, GUIParams, EGUIConfi| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs` | 36 | ButtonsClas| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs` | 125 | EGraynessLevel, ColorsClas| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs` | 85 | CursorSetting| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/EditorEnum.cs` | 51 | ColorNames, Styl| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs` | 243 | ModifyList| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs` | 127 | MouseFunctions, MouseDragClas| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs` | 45 | RectLayou| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs` | 65 | Sound| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs` | 321 | StylesClass, DynamicStyl| S15 | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs` | 159 | TexturesClas| S15 | S15 §doc |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:27` | class | `AttributesGUI` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1252` | struct | `ConfigParams` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:6` | class | `NameAndDescriptionAttribute` | public sealed | BaseAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:18` | class | `StringAttribute` | public abstract | BaseAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:28` | class | `NameAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:34` | class | `DescriptionAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:40` | class | `CategoryAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:46` | class | `SectionAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:52` | class | `DefaultFloatAttribute` | public sealed | BaseAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:62` | class | `MinMaxAttribute` | public | GUIValuesAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:68` | class | `DifficultyModAttribute` | public sealed | MinMaxAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:74` | class | `PercentageAttribute` | public sealed | GUIValuesAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:80` | class | `Percentage0to1Attribute` | public sealed | GUIValuesAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:86` | class | `Percentage01to99Attribute` | public sealed | GUIValuesAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:92` | class | `GUIValuesAttribute` | public abstract | BaseAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:116` | class | `DefaultDictionaryAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:122` | class | `DefaultListAttribute` | public sealed | StringAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:128` | class | `AdvancedAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:134` | class | `DeveloperOptionAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:140` | class | `SimpleValueAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:146` | class | `DebugAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:152` | class | `ExperimentalAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:158` | class | `HiddenAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:164` | class | `CopyValueAttribute` | public sealed | BoolAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:170` | class | `BoolAttribute` | public abstract | BaseAttribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:181` | class | `BaseAttribute` | public abstract | Attribute | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:183` | enum | `EListType` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:9` | class | `ConfigInfoClass` | public sealed |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:6` | class | `GUIEntryConfig` | public |  | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:10` | class | `BotPersonalityEditor` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:14` | class | `BotSelectionClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:10` | class | `BotSettingsEditor` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:8` | class | `Category` | public sealed |  | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:8` | class | `EditTabsClass` | internal |  | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:119` | class | `TabClass` | public sealed |  | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:126` | enum | `EEditorTab` | public |  | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:12` | class | `GUITabs` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:7` | class | `PresetEditorDefaults` | public | SAINSettingsBase<PresetEditorDefaults>, ISAINSettings | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:14` | class | `PresetSelection` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:16` | class | `SAINEditor` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:6` | class | `SAINLayout` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:9` | class | `SettingsContainer` | public sealed |  | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainers.cs:6` | class | `SettingsContainers` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:6` | class | `ApplyToStyle` | internal |  | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:13` | class | `BuilderClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:48` | class | `SearchParams` | public sealed | GUIParams | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:78` | class | `GUIParams` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:170` | enum | `EGUIConfig` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:6` | class | `ButtonsClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:6` | enum | `EGraynessLevel` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:19` | class | `ColorsClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:7` | class | `CursorSettings` | internal static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/EditorEnum.cs:3` | enum | `ColorNames` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Util/EditorEnum.cs:19` | enum | `Style` | public |  | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:13` | class | `ModifyLists` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:5` | class | `MouseFunctions` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:80` | class | `MouseDragClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:6` | class | `RectLayout` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:8` | class | `Sounds` | internal |  | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:10` | class | `StylesClass` | public static |  | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:316` | class | `DynamicStyle` | private sealed |  | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:7` | class | `TexturesClass` | public static |  | S15 §doc |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `SAIN/Preset/Editor/Util/CursorSettings.cs:55` | `CursorSettings` | alvo | `typeof(Screen).GetProperty("lockCursor", BindingFlags.Static \| BindingFlags.Public)` | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:56` | `CursorSettings` | alvo | `typeof(Screen).GetProperty("showCursor", BindingFlags.Static \| BindingFlags.Public)` | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:20` | `Sounds` | alvo | `AccessTools.Field(typeof(GUISounds), "uisoundsWrapper_0").GetValue(GUISounds) as UISoundsWrapper` | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:21` | `Sounds` | alvo | `AccessTools.Field(typeof(GUISounds), "audioSource_0").GetValue(GUISounds) as AudioSource` | S15 §doc |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:29` | `AttributesGUI` | método | `GetAttributeInfo` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:40` | `AttributesGUI` | método | `AddAttributesToDictionary` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:56` | `AttributesGUI` | método | `EditValue` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:81` | `AttributesGUI` | método | `CheckEditValue` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:138` | `AttributesGUI` | método | `CheckEditDictionary` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:149` | `AttributesGUI` | método | `EditGenericStructDictionary` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:200` | `AttributesGUI` | método | `EditSuppressionDict` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:216` | `AttributesGUI` | método | `DisplayString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:228` | `AttributesGUI` | método | `DisplayString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:246` | `AttributesGUI` | método | `FindListTypeAndEdit` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:347` | `AttributesGUI` | método | `CreatePersonalityDict` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:364` | `AttributesGUI` | método | `CreatePersonalityDict` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:397` | `AttributesGUI` | campo | `openedSelections` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:398` | `AttributesGUI` | campo | `_tempBossPersDict` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:400` | `AttributesGUI` | método | `SelectPersonality` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:402` | `AttributesGUI` | campo | `gridOptionHeight` | const | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:444` | `AttributesGUI` | campo | `personalities_strings` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:446` | `AttributesGUI` | método | `CreateLabelStyle` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:460` | `AttributesGUI` | método | `StartConfigEntry` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:492` | `AttributesGUI` | método | `EditFloatBoolInt` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:611` | `AttributesGUI` | método | `EditAllStealthValues` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:636` | `AttributesGUI` | método | `EditStealthValueList` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:653` | `AttributesGUI` | método | `GetDefault` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:670` | `AttributesGUI` | método | `EditStealthValue` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:693` | `AttributesGUI` | método | `ExpandableList` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:698` | `AttributesGUI` | método | `ExpandableList` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:714` | `AttributesGUI` | método | `EditBoolDictionary` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:771` | `AttributesGUI` | método | `EditDispersionDictionary` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:800` | `AttributesGUI` | método | `EditLocationDict` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:844` | `AttributesGUI` | método | `EditAILimitDictionary` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:889` | `AttributesGUI` | método | `EditDispStruct` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:992` | `AttributesGUI` | método | `ResetButton` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:997` | `AttributesGUI` | método | `Slider` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1005` | `AttributesGUI` | método | `EditFloatDictionary` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1066` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1084` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1099` | `AttributesGUI` | método | `GetIndentValue` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1101` | `AttributesGUI` | campo | `defaultIndent` | const | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1114` | `AttributesGUI` | método | `DisplayCategory` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1208` | `AttributesGUI` | método | `DrawCategory` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1220` | `AttributesGUI` | método | `DisplayOptionsByCategory` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1236` | `AttributesGUI` | método | `GetCategories` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1254` | `ConfigParams` | campo | `SettingsObject` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1255` | `ConfigParams` | campo | `Search` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1256` | `ConfigParams` | campo | `EntryConfig` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1257` | `ConfigParams` | campo | `ListDepth` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1258` | `ConfigParams` | campo | `Name` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1261` | `AttributesGUI` | método | `DisplayConfigGUI` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1282` | `AttributesGUI` | método | `GetConfigValue` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1298` | `AttributesGUI` | método | `SetConfigValue` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1315` | `AttributesGUI` | método | `GetAllAttributeInfos` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1330` | `AttributesGUI` | método | `EditAllValuesInObj` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1362` | `AttributesGUI` | método | `SkipForSearch` | public static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1372` | `AttributesGUI` | campo | `_listOpen` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1373` | `AttributesGUI` | campo | `_failedAdds` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1374` | `AttributesGUI` | campo | `_defaultEntryConfig` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1375` | `AttributesGUI` | campo | `_labelStyle` | private static | S15 §doc |
| `SAIN/Preset/Editor/Attributes/AttributesGUI.cs:1376` | `AttributesGUI` | campo | `_attributeClasses` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:8` | `NameAndDescriptionAttribute` | construtor | `NameAndDescriptionAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:14` | `NameAndDescriptionAttribute` | campo | `Name` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:15` | `NameAndDescriptionAttribute` | campo | `Description` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:20` | `StringAttribute` | construtor | `StringAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:25` | `StringAttribute` | campo | `Value` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:30` | `NameAttribute` | construtor | `NameAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:36` | `DescriptionAttribute` | construtor | `DescriptionAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:42` | `CategoryAttribute` | construtor | `CategoryAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:48` | `SectionAttribute` | construtor | `SectionAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:54` | `DefaultFloatAttribute` | construtor | `DefaultFloatAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:59` | `DefaultFloatAttribute` | campo | `Value` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:64` | `MinMaxAttribute` | construtor | `MinMaxAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:70` | `DifficultyModAttribute` | construtor | `DifficultyModAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:76` | `PercentageAttribute` | construtor | `PercentageAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:82` | `Percentage0to1Attribute` | construtor | `Percentage0to1Attribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:88` | `Percentage01to99Attribute` | construtor | `Percentage01to99Attribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:94` | `GUIValuesAttribute` | construtor | `GUIValuesAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:101` | `GUIValuesAttribute` | método | `Clamp` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:106` | `GUIValuesAttribute` | método | `Round` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:111` | `GUIValuesAttribute` | campo | `Min` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:112` | `GUIValuesAttribute` | campo | `Max` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:113` | `GUIValuesAttribute` | campo | `Rounding` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:118` | `DefaultDictionaryAttribute` | construtor | `DefaultDictionaryAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:124` | `DefaultListAttribute` | construtor | `DefaultListAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:130` | `AdvancedAttribute` | construtor | `AdvancedAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:136` | `DeveloperOptionAttribute` | construtor | `DeveloperOptionAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:142` | `SimpleValueAttribute` | construtor | `SimpleValueAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:148` | `DebugAttribute` | construtor | `DebugAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:154` | `ExperimentalAttribute` | construtor | `ExperimentalAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:160` | `HiddenAttribute` | construtor | `HiddenAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:166` | `CopyValueAttribute` | construtor | `CopyValueAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:172` | `BoolAttribute` | construtor | `BoolAttribute` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigAttributes.cs:177` | `BoolAttribute` | campo | `Value` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:11` | `ConfigInfoClass` | construtor | `ConfigInfoClass` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:17` | `ConfigInfoClass` | construtor | `ConfigInfoClass` |  | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:45` | `ConfigInfoClass` | campo | `MemberInfo` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:47` | `ConfigInfoClass` | método | `GetValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:67` | `ConfigInfoClass` | método | `SetValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:84` | `ConfigInfoClass` | método | `Clamp` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:89` | `ConfigInfoClass` | método | `GetInfo` | private | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:125` | `ConfigInfoClass` | método | `Get` | private | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:136` | `ConfigInfoClass` | campo | `DictionaryString` | private | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:138` | `ConfigInfoClass` | propriedade | `Name` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:139` | `ConfigInfoClass` | propriedade | `Description` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:140` | `ConfigInfoClass` | propriedade | `Category` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:141` | `ConfigInfoClass` | propriedade | `Min` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:142` | `ConfigInfoClass` | propriedade | `Max` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:143` | `ConfigInfoClass` | propriedade | `Rounding` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:144` | `ConfigInfoClass` | propriedade | `Hidden` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:145` | `ConfigInfoClass` | propriedade | `AdvancedOption` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:146` | `ConfigInfoClass` | propriedade | `DeveloperOption` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:147` | `ConfigInfoClass` | propriedade | `Debug` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:148` | `ConfigInfoClass` | propriedade | `SimpleValueEdit` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:149` | `ConfigInfoClass` | propriedade | `DefaultFloatValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:151` | `ConfigInfoClass` | propriedade | `CopyValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:163` | `ConfigInfoClass` | propriedade | `EListType` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:164` | `ConfigInfoClass` | propriedade | `ListType` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:165` | `ConfigInfoClass` | propriedade | `SecondaryListType` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:167` | `ConfigInfoClass` | campo | `MenuOpen` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/ConfigInfoClass.cs:169` | `ConfigInfoClass` | método | `GetDefault` | public | S15 §doc |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:8` | `GUIEntryConfig` | campo | `TARGT_WIDTH_SCALE` | private const | S15 §doc |
| `SAIN/Preset/Editor/Attributes/GUIEntryConfig.cs:55` | `GUIEntryConfig` | método | `Params` | private | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:12` | `BotPersonalityEditor` | método | `PersonalityMenu` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:34` | `BotPersonalityEditor` | método | `SelectPersonality` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:43` | `BotPersonalityEditor` | campo | `_selected` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:49` | `BotPersonalityEditor` | campo | `_options` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotPersonalityEditor.cs:51` | `BotPersonalityEditor` | campo | `OpenPersMenus` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:16` | `BotSelectionClass` | construtor | `BotSelectionClass` |  | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:31` | `BotSelectionClass` | campo | `botTypeSectionStyle` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:32` | `BotSelectionClass` | campo | `SectionOpens` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:34` | `BotSelectionClass` | método | `Menu` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:102` | `BotSelectionClass` | campo | `Sections` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:104` | `BotSelectionClass` | campo | `SelectedBotTypes` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:106` | `BotSelectionClass` | campo | `BotDifficultyOptions` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:113` | `BotSelectionClass` | campo | `SelectedDifficulties` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:115` | `BotSelectionClass` | campo | `BotSettingsWereEdited` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:117` | `BotSelectionClass` | campo | `entryConfig` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotSelectionClass.cs:119` | `BotSelectionClass` | método | `SelectProperties` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:12` | `BotSettingsEditor` | campo | `_stringBuilder` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:14` | `BotSettingsEditor` | método | `ShowAllSettingsGUI` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:59` | `BotSettingsEditor` | método | `CheckIfOpen` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:75` | `BotSettingsEditor` | campo | `WasEdited` | public static | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:77` | `BotSettingsEditor` | método | `CategoryOpenable` | private static | S15 §doc |
| `SAIN/Preset/Editor/BotSettingsEditor.cs:121` | `BotSettingsEditor` | campo | `EntryConfig` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:10` | `Category` | construtor | `Category` |  | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:23` | `Category` | método | `GetValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:28` | `Category` | método | `SetValue` | public | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:33` | `Category` | campo | `CategoryInfo` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:35` | `Category` | campo | `FieldAttributesList` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:36` | `Category` | campo | `SelectedList` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:38` | `Category` | campo | `Open` | public | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:39` | `Category` | campo | `Scroll` | public | S15 §doc |
| `SAIN/Preset/Editor/Category.cs:41` | `Category` | método | `OptionCount` | public | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:10` | `EditTabsClass` | construtor | `EditTabsClass` |  | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:61` | `EditTabsClass` | campo | `TabMenuHeight` | private const | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:62` | `EditTabsClass` | campo | `TabMenuVerticalMargin` | private const | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:64` | `EditTabsClass` | método | `TabSelectMenu` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:93` | `EditTabsClass` | campo | `TabRects` | private static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:94` | `EditTabsClass` | campo | `TabMenuRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:96` | `EditTabsClass` | método | `BeginScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:102` | `EditTabsClass` | método | `EndScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:108` | `EditTabsClass` | método | `IsTabSelected` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:113` | `EditTabsClass` | campo | `SelectedTab` | public static | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:114` | `EditTabsClass` | campo | `Tabs` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:115` | `EditTabsClass` | campo | `TabTooltips` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:116` | `EditTabsClass` | campo | `TabClasses` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:121` | `TabClass` | campo | `Name` | public | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:122` | `TabClass` | campo | `ToolTip` | public | S15 §doc |
| `SAIN/Preset/Editor/EditTabsClass.cs:123` | `TabClass` | campo | `Scroll` | public | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:14` | `GUITabs` | método | `CreateTabs` | public static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:45` | `GUITabs` | método | `Home` | public static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:66` | `GUITabs` | método | `BotSettings` | public static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:71` | `GUITabs` | método | `Personality` | public static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:76` | `GUITabs` | método | `Stealth` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:106` | `GUITabs` | método | `ForceDecisions` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:175` | `GUITabs` | método | `Advanced` | public static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:188` | `GUITabs` | campo | `spacing` | const | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:193` | `GUITabs` | método | `ForceTalk` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:246` | `GUITabs` | campo | `_withGroupDelay` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:247` | `GUITabs` | campo | `_forceTagStatusToggle` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:248` | `GUITabs` | campo | `_forcedTagStatus` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:249` | `GUITabs` | campo | `_forceTalkMenuOpen` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:250` | `GUITabs` | campo | `_forceDecisionMenuOpen` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:251` | `GUITabs` | campo | `ForceSoloOpen` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:252` | `GUITabs` | campo | `ForceSquadOpen` | private static | S15 §doc |
| `SAIN/Preset/Editor/GUITabs.cs:253` | `GUITabs` | campo | `ForceSelfOpen` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:9` | `PresetEditorDefaults` | construtor | `PresetEditorDefaults` |  | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:14` | `PresetEditorDefaults` | construtor | `PresetEditorDefaults` |  | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:23` | `PresetEditorDefaults` | campo | `AdvancedBotConfigs` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:28` | `PresetEditorDefaults` | campo | `DevBotConfigs` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:32` | `PresetEditorDefaults` | campo | `SelectedDefaultPreset` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:36` | `PresetEditorDefaults` | campo | `SelectedCustomPreset` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:40` | `PresetEditorDefaults` | campo | `DefaultPreset` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:46` | `PresetEditorDefaults` | campo | `ConfigScaling` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:50` | `PresetEditorDefaults` | campo | `SliderToggle` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:56` | `PresetEditorDefaults` | campo | `ConfigEntryHeight` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:63` | `PresetEditorDefaults` | campo | `ConfigSliderWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:70` | `PresetEditorDefaults` | campo | `ConfigResultsWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:77` | `PresetEditorDefaults` | campo | `ConfigResetWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:84` | `PresetEditorDefaults` | campo | `SubList_Indent_Vertical` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetEditorDefaults.cs:91` | `PresetEditorDefaults` | campo | `SubList_Indent_Horizontal` | public | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:16` | `PresetSelection` | campo | `defaultPresets` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:18` | `PresetSelection` | campo | `PRESET_LABEL_HEIGHT` | private const | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:19` | `PresetSelection` | campo | `PRESET_OPTION_HEIGHT` | private const | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:20` | `PresetSelection` | campo | `PRESET_OPTION_WIDTH` | private const | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:21` | `PresetSelection` | campo | `PRESET_BASE_OPTION_WIDTH` | private const | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:22` | `PresetSelection` | campo | `PRESET_ALERT_HEIGHT` | private const | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:24` | `PresetSelection` | método | `PresetSelectionMenu` | public static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:51` | `PresetSelection` | método | `checkCreateWarning` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:74` | `PresetSelection` | método | `baseSelectionOptions` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:102` | `PresetSelection` | método | `selectDefault` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:137` | `PresetSelection` | método | `selectCustom` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:171` | `PresetSelection` | método | `checkCreateNew` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:229` | `PresetSelection` | método | `checkDeletePreset` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:258` | `PresetSelection` | campo | `_deletePresetConfirmation1` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:259` | `PresetSelection` | campo | `_deletePresetConfirmation2` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:261` | `PresetSelection` | método | `LabeledTextField` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:271` | `PresetSelection` | campo | `_makeNewPresetMenuToggle` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:273` | `PresetSelection` | campo | `NewName` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:274` | `PresetSelection` | campo | `NewDescription` | private static | S15 §doc |
| `SAIN/Preset/Editor/PresetSelection.cs:275` | `PresetSelection` | campo | `NewCreator` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:18` | `SAINEditor` | construtor | `SAINEditor` |  | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:23` | `SAINEditor` | método | `Init` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:34` | `SAINEditor` | método | `ToggleGUI` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:39` | `SAINEditor` | campo | `CheckKeyLimiter` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:40` | `SAINEditor` | campo | `ShiftKeyPressed` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:41` | `SAINEditor` | campo | `CtrlKeyPressed` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:42` | `SAINEditor` | campo | `ToggleKeyPressed` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:43` | `SAINEditor` | campo | `EscapeKeyPressed` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:45` | `SAINEditor` | método | `CheckKeys` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:57` | `SAINEditor` | método | `ManualUpdate` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:80` | `SAINEditor` | método | `LateUpdate` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:88` | `SAINEditor` | método | `OnGUI` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:109` | `SAINEditor` | campo | `CacheCreated` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:111` | `SAINEditor` | método | `MainWindowFunc` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:130` | `SAINEditor` | método | `CreateDragBar` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:141` | `SAINEditor` | campo | `ExceptionString` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:143` | `SAINEditor` | campo | `SaveContent` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:148` | `SAINEditor` | método | `CreateTopBarOptions` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:180` | `SAINEditor` | método | `DrawTooltip` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:194` | `SAINEditor` | campo | `width` | const | S15 §doc |
| `SAIN/Preset/Editor/SAINEditor.cs:213` | `SAINEditor` | campo | `OpenTabRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:8` | `SAINLayout` | método | `Box` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:13` | `SAINLayout` | método | `Box` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:18` | `SAINLayout` | método | `Box` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:23` | `SAINLayout` | método | `Box` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:28` | `SAINLayout` | método | `Box` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:33` | `SAINLayout` | método | `BlankBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:38` | `SAINLayout` | método | `BlankBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:43` | `SAINLayout` | método | `ToolTip` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:48` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:53` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:58` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:63` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:72` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:81` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:86` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:91` | `SAINLayout` | método | `Label` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:96` | `SAINLayout` | método | `TextField` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:109` | `SAINLayout` | método | `TextArea` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:122` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:127` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:132` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:137` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:142` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:147` | `SAINLayout` | método | `Button` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:157` | `SAINLayout` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:162` | `SAINLayout` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:167` | `SAINLayout` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:179` | `SAINLayout` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:184` | `SAINLayout` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:197` | `SAINLayout` | método | `CompareValuePlaySound` | private static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:207` | `SAINLayout` | método | `HorizontalSlider` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:230` | `SAINLayout` | método | `BeginHorizontalSpace` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:236` | `SAINLayout` | método | `EndHorizontalSpace` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:242` | `SAINLayout` | método | `BeginHorizontal` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:251` | `SAINLayout` | método | `BeginHorizontal` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:260` | `SAINLayout` | método | `EndHorizontal` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:269` | `SAINLayout` | método | `EndHorizontal` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:278` | `SAINLayout` | método | `BeginVertical` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:287` | `SAINLayout` | método | `EndVertical` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:296` | `SAINLayout` | método | `BeginArea` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:301` | `SAINLayout` | método | `EndArea` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:306` | `SAINLayout` | método | `Space` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:314` | `SAINLayout` | método | `BeginGroup` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:319` | `SAINLayout` | método | `EndGroup` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:324` | `SAINLayout` | método | `ExpandHeight` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:329` | `SAINLayout` | método | `ExpandWidth` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:334` | `SAINLayout` | método | `FlexibleSpace` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:342` | `SAINLayout` | método | `BeginScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:347` | `SAINLayout` | método | `BeginScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:352` | `SAINLayout` | método | `BeginScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:357` | `SAINLayout` | método | `EndScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:362` | `SAINLayout` | método | `EndScrollView` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:367` | `SAINLayout` | método | `GetStyle` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:372` | `SAINLayout` | método | `Height` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:377` | `SAINLayout` | método | `Width` | public static | S15 §doc |
| `SAIN/Preset/Editor/SAINLayout.cs:382` | `SAINLayout` | método | `NewWindow` | public static | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:11` | `SettingsContainer` | construtor | `SettingsContainer` |  | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:29` | `SettingsContainer` | campo | `Name` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:31` | `SettingsContainer` | campo | `Categories` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:32` | `SettingsContainer` | campo | `SelectedCategories` | public readonly | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:34` | `SettingsContainer` | campo | `SearchPattern` | public | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:36` | `SettingsContainer` | campo | `Open` | public | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:37` | `SettingsContainer` | campo | `SecondOpen` | public | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:38` | `SettingsContainer` | campo | `Scroll` | public | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainer.cs:39` | `SettingsContainer` | campo | `SecondScroll` | public | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainers.cs:8` | `SettingsContainers` | campo | `Containers` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/SettingsContainers.cs:10` | `SettingsContainers` | método | `GetContainer` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:8` | `ApplyToStyle` | método | `BackgroundAllStates` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:14` | `ApplyToStyle` | método | `BackgroundAllStates` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:20` | `ApplyToStyle` | método | `BackgroundNotOn` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:28` | `ApplyToStyle` | método | `BackgroundOn` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:36` | `ApplyToStyle` | método | `BackgroundNormal` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:45` | `ApplyToStyle` | método | `BackgroundActive` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:54` | `ApplyToStyle` | método | `BackgroundFocused` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:63` | `ApplyToStyle` | método | `BackgroundHover` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:72` | `ApplyToStyle` | método | `BackgroundNormal` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:77` | `ApplyToStyle` | método | `BackgroundActive` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:82` | `ApplyToStyle` | método | `BackgroundFocused` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:87` | `ApplyToStyle` | método | `BackgroundHover` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:92` | `ApplyToStyle` | método | `Background` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:128` | `ApplyToStyle` | método | `TextColorAllStates` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:134` | `ApplyToStyle` | método | `TextColorAllStates` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:140` | `ApplyToStyle` | método | `TextColorNotOn` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:148` | `ApplyToStyle` | método | `TextColorOn` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:156` | `ApplyToStyle` | método | `TextColorNormal` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:165` | `ApplyToStyle` | método | `TextColorActive` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:174` | `ApplyToStyle` | método | `TextColorFocused` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:183` | `ApplyToStyle` | método | `TextColorHover` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:192` | `ApplyToStyle` | método | `TextColorNormal` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:197` | `ApplyToStyle` | método | `TextColorActive` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:202` | `ApplyToStyle` | método | `TextColorFocused` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:207` | `ApplyToStyle` | método | `TextColorHover` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ApplyToStyle.cs:212` | `ApplyToStyle` | método | `TextColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:20` | `BuilderClass` | método | `SearchBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:26` | `BuilderClass` | método | `SearchBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:50` | `SearchParams` | construtor | `SearchParams` |  | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:56` | `SearchParams` | campo | `labelWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:63` | `SearchParams` | campo | `textFieldWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:70` | `SearchParams` | campo | `clearWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:80` | `GUIParams` | construtor | `GUIParams` |  | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:85` | `GUIParams` | campo | `Options` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:87` | `GUIParams` | campo | `optionHeight` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:88` | `GUIParams` | campo | `optionSpacing` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:90` | `GUIParams` | método | `Spacing` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:125` | `GUIParams` | campo | `FixedSpaceWidth` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:127` | `GUIParams` | método | `Start` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:148` | `GUIParams` | método | `End` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:181` | `BuilderClass` | método | `SaveChanges` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:191` | `BuilderClass` | campo | `alertWidth` | const | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:213` | `BuilderClass` | método | `Alert` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:232` | `BuilderClass` | método | `Alert` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:251` | `BuilderClass` | método | `MinValueBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:261` | `BuilderClass` | método | `MaxValueBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:271` | `BuilderClass` | método | `ResultBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:282` | `BuilderClass` | método | `CleanString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:299` | `BuilderClass` | método | `CleanString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:308` | `BuilderClass` | método | `CleanString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:321` | `BuilderClass` | método | `CleanString` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:330` | `BuilderClass` | método | `SelectionGrid` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:346` | `BuilderClass` | método | `SelectionGrid` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:351` | `BuilderClass` | método | `SelectionGrid` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:356` | `BuilderClass` | método | `SelectionGrid` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:368` | `BuilderClass` | método | `SelectionGrid` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:380` | `BuilderClass` | método | `StartSelection` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:388` | `BuilderClass` | método | `HorizontalSpacing` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:400` | `BuilderClass` | campo | `SelectionSound` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:402` | `BuilderClass` | método | `CheckToggle` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:414` | `BuilderClass` | método | `SelectionGridExpandHeight` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:459` | `BuilderClass` | método | `StyleHandler` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:479` | `BuilderClass` | método | `SelectionGridExpandWidth` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:514` | `BuilderClass` | método | `SelectionGridExpandWidth` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:549` | `BuilderClass` | método | `VerticalGridRects` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:570` | `BuilderClass` | método | `HorizontalGridRects` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:591` | `BuilderClass` | método | `AnimateHeight` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:608` | `BuilderClass` | método | `AnimateWidth` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:625` | `BuilderClass` | método | `Animate` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:647` | `BuilderClass` | método | `ExpandableMenu` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:662` | `BuilderClass` | método | `CreateSlider` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:674` | `BuilderClass` | método | `CreateSlider` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/BuilderClass.cs:687` | `BuilderClass` | método | `Backgrounds` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:8` | `ButtonsClass` | campo | `InfoWidth` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:10` | `ButtonsClass` | método | `InfoBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:15` | `ButtonsClass` | método | `InfoBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:20` | `ButtonsClass` | método | `InfoBox` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:26` | `ButtonsClass` | método | `Toggle` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ButtonsClass.cs:31` | `ButtonsClass` | método | `SingleTextBool` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:21` | `ColorsClass` | método | `CreateCache` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:52` | `ColorsClass` | método | `GetRandomColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:61` | `ColorsClass` | método | `CreateRandom` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:72` | `ColorsClass` | campo | `RandomColors` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:74` | `ColorsClass` | campo | `SchemeName` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:76` | `ColorsClass` | campo | `ColorSchemeDictionary` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:77` | `ColorsClass` | campo | `GrayColorScheme` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:79` | `ColorsClass` | método | `GetColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:88` | `ColorsClass` | método | `GetColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:97` | `ColorsClass` | método | `AddColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:109` | `ColorsClass` | método | `AddColor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ColorsClass.cs:121` | `ColorsClass` | método | `Gray` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:9` | `CursorSettings` | campo | `_displayingWindow` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:44` | `CursorSettings` | método | `InitCursor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:60` | `CursorSettings` | método | `SetUnlockCursor` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:80` | `CursorSettings` | campo | `_curLockState` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:81` | `CursorSettings` | campo | `_curVisible` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:82` | `CursorSettings` | campo | `_previousCursorLockState` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:83` | `CursorSettings` | campo | `_previousCursorVisible` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/CursorSettings.cs:84` | `CursorSettings` | campo | `_obsoleteCursor` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:15` | `ModifyLists` | método | `EditDictionary` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:24` | `ModifyLists` | método | `AddOrRemove` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:44` | `ModifyLists` | método | `AddOrRemoveConfigOptions` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:98` | `ModifyLists` | método | `AddOrRemove` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:117` | `ModifyLists` | método | `AddOrRemove` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:138` | `ModifyLists` | método | `AddOrRemove` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:157` | `ModifyLists` | método | `AddOrRemove` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:176` | `ModifyLists` | método | `AddOrRemove` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:187` | `ModifyLists` | método | `AddOrRemove` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:215` | `ModifyLists` | método | `StartListEdit` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:225` | `ModifyLists` | método | `ListSpacing` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/ModifyLists.cs:238` | `ModifyLists` | método | `EndListEdit` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:7` | `MouseFunctions` | método | `Update` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:12` | `MouseFunctions` | método | `OnGUI` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:14` | `MouseFunctions` | método | `CheckMouseDrag` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:19` | `MouseFunctions` | método | `CheckMouseDrag` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:24` | `MouseFunctions` | método | `IsMouseInside` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:29` | `MouseFunctions` | campo | `MOUSE_FUNC_TIME` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:31` | `MouseFunctions` | campo | `_lastMousePos` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:33` | `MouseFunctions` | método | `checkMouseEvents` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:52` | `MouseFunctions` | campo | `_mouseMoveTime` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:54` | `MouseFunctions` | método | `IsMouseInside` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:59` | `MouseFunctions` | método | `IsNearMouse` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:64` | `MouseFunctions` | método | `IsNearMouse` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:82` | `MouseDragClass` | campo | `FullScreen` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:83` | `MouseDragClass` | campo | `BlankStyle` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:85` | `MouseDragClass` | campo | `DragRectangle` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:86` | `MouseDragClass` | campo | `DrawPosition` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:87` | `MouseDragClass` | campo | `color` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:88` | `MouseDragClass` | campo | `mousePositions` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:89` | `MouseDragClass` | campo | `mousePositions2D` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:90` | `MouseDragClass` | campo | `drawRect` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:92` | `MouseDragClass` | método | `OnGUI` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:104` | `MouseDragClass` | método | `EmptyWindowFunc` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/MouseFunctions.cs:109` | `MouseDragClass` | método | `DrawRectangle` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:23` | `RectLayout` | método | `GetScaling` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:29` | `RectLayout` | campo | `MainWindow` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:31` | `RectLayout` | campo | `RectHeight` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:32` | `RectLayout` | campo | `ExitWidth` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:33` | `RectLayout` | campo | `SaveAllWidth` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:34` | `RectLayout` | campo | `AdvWidth` | private const | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:36` | `RectLayout` | campo | `ExitStartX` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:37` | `RectLayout` | campo | `SaveAllStartX` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:38` | `RectLayout` | campo | `AdvRectStartX` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:39` | `RectLayout` | campo | `DragWidth` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:41` | `RectLayout` | campo | `ExitRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:42` | `RectLayout` | campo | `DragRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:43` | `RectLayout` | campo | `SaveAllRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/RectLayout.cs:44` | `RectLayout` | campo | `AdvRect` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:15` | `Sounds` | campo | `_soundsWrapper` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:16` | `Sounds` | campo | `_audioSource` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:18` | `Sounds` | método | `getWrapper` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:24` | `Sounds` | método | `PlaySound` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:38` | `Sounds` | método | `playSound` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/Sounds.cs:64` | `Sounds` | campo | `SoundLimiter` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:12` | `StylesClass` | método | `CreateCache` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:20` | `StylesClass` | campo | `Styles` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:22` | `StylesClass` | método | `GetStyle` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:31` | `StylesClass` | método | `GetFontStyleDynamic` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:50` | `StylesClass` | campo | `DynamicStyles` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:52` | `StylesClass` | método | `CreateStyles` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:318` | `DynamicStyle` | campo | `Normal` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/StylesClass.cs:319` | `DynamicStyle` | campo | `Active` | public | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:9` | `TexturesClass` | método | `CreateCache` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:31` | `TexturesClass` | método | `GetRandomGray` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:41` | `TexturesClass` | campo | `RandomColors` | private static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:43` | `TexturesClass` | método | `GetTexture` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:52` | `TexturesClass` | método | `GetCustom` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:61` | `TexturesClass` | campo | `ColorTextures` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:63` | `TexturesClass` | campo | `CustomTextures` | public static readonly | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:65` | `TexturesClass` | método | `NewTexture` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:78` | `TexturesClass` | método | `DrawSliderBackGrounds` | public static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:99` | `TexturesClass` | método | `drawSliderThumb` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:112` | `TexturesClass` | método | `getThumbColor` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:131` | `TexturesClass` | método | `color` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:136` | `TexturesClass` | método | `color` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:141` | `TexturesClass` | método | `drawTexture` | private static | S15 §doc |
| `SAIN/Preset/Editor/Util/TexturesClass.cs:155` | `TexturesClass` | método | `drawTexture` | private static | S15 §doc |
