---
title: Waypoints — W01 — Malha de navegação, caminho e ativação
fonte: references/SPT-Waypoints-1.8.2 (igual à 1.8.2 instalada) · EFT 0.16.9 (build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude (formato profundo)
---

# Waypoints — W01 — Malha de navegação, caminho e ativação

> Inventário do bloco: [`W01-inventario-membros.md`](W01-inventario-membros.md). Citações sem prefixo são do Waypoints; as do EFT estão em `references/eft-decompiled/Assembly-CSharp/`.

## 1. Resumo em linguagem simples

O Waypoints faz duas coisas que mudam como **todo** bot anda:

1. **Troca a malha de navegação do mapa** pela dele, a cada raid. A malha é a "planta" que diz onde um bot pode pisar. O mod apaga a malha do jogo e põe a sua, carregada de um arquivo do disco (`navmesh/<mapa>-navmesh.bundle`), antes de o controlador de bots montar a raid. Os pontos de cobertura e a grade de voxels do jogo **não** são refeitos: continuam os que vieram gravados na cena.
2. **Troca a busca de caminho básica** do jogo por uma cópia quase igual, com uma diferença: o jogo só aceita um caminho que **chega** ao destino; o Waypoints aceita também um caminho que **para no meio** (parcial). Isso afeta a cascata de buscas de caminho do vanilla (EFT núcleo D-05/T-19): a primeira tentativa "dá certo" mais vezes.

Não tem custo por frame próprio. O custo é **uma carga de arquivo por raid** no host (de 0,1 a 11,4 MB conforme o mapa), feita de forma síncrona durante o início da raid. O medidor de tempo de ativação (`PerfTimingPatch`) existe no código mas está **desligado**.

## 2. Ponto de entrada — `WaypointsPlugin`

- Plugin `xyz.drakia.waypoints` 1.8.2, depende de `com.SPT.core` 4.0.0 (`WaypointsPlugin.cs:17-18`).
- Campos estáticos de pasta (`WaypointsPlugin.cs:21-24`):
  - `PluginFolder`: pasta do DLL;
  - `MeshFolder` (`mesh`): destino da exportação de depuração da malha (`NavMeshDebugComponent`, W02);
  - `PointsFolder` (`points`): **sem nenhum uso** no código (resto de versões antigas);
  - `NavMeshFolder` (`navmesh`): onde ficam as malhas lidas pelo `WaypointPatch`.
- `Awake` (`WaypointsPlugin.cs:26-58`), na ordem:
  1. confere a versão do EFT (`TarkovVersion.CheckEftVersion`) e lança exceção se não bate (`:28-31`);
  2. confere se as dependências carregaram (`DependencyChecker.ValidateDependencies`) e lança exceção se não (`:33-36`);
  3. cria as configurações (`Settings.Init`, `:38`);
  4. liga sete patches: `DebugPatch`, `WaypointPatch`, `DoorLinkPatch`, `DoorLinkStateChangePatch`, `SwitchDoorBlockerPatch`, `ExfilDoorBlockerPatch`, `FindPathPatch` (`:42-48`). Os de porta e de depuração são do W02.
- Uma exceção ao ligar os patches é registrada e relançada (`:53-57`): o plugin falha inteiro em vez de ficar meio ligado.

### 2.1 `PerfTimingPatch` (medidor de tempo de ativação)

- `Enable` (`WaypointsPlugin.cs:64-89`) aplicaria um prefixo e um posfixo em `BotOwner.method_10`, a ativação do bot (`:84-87`: alvo `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))`, com `typeof(PerfTimingPatch).GetMethod("PatchPrefix"))` e `typeof(PerfTimingPatch).GetMethod("PatchPostfix"))`), e há um trecho comentado que mediria cada `Activate` dos subsistemas (`:68-80`).
- `PatchPrefix` (`:92-96`) cria e liga um `Stopwatch` por chamada; `PatchPostfix` (`:99-103`) para e registra em `LogDebug`.
- `Logger` (`:62`) é um `ManualLogSource` estático criado na primeira vez que a classe é usada.
- **Está desligado:** a linha que o ligaria está comentada (`WaypointsPlugin.cs:51`). Como nada usa a classe, nem o `Logger` estático chega a ser criado. **Sem custo em produção.**
- Para o Cortex: técnica útil para medir a ativação do bot, mas o BotMeter já mede `spawn_brain`.

## 3. Malha de navegação — `WaypointPatch`

### 3.1 O patch

- `GetTargetMethod` (`Patches/WaypointPatch.cs:15-18`): alvo `BotsController.Init`.
- `PatchPrefix` (`Patches/WaypointPatch.cs:24-37`): prefixo que **não cancela** o original (devolve `void`). Pega o `GameWorld`; se não existe, registra erro e sai. Se `Settings.EnableCustomNavmesh` está ligado (padrão `true`), chama `InjectNavmesh`.
- `InjectNavmesh` (`Patches/WaypointPatch.cs:39-91`):
  1. nome do mapa = `LocationId` em minúsculas; `factory4_day`/`factory4_night` viram `factory4` e `sandbox`/`sandbox_high` viram `sandbox` (`:42-53`);
  2. arquivo `navmesh/<mapa>-navmesh.bundle`; **se não existe, sai sem fazer nada** e a malha do jogo continua (`:55-60`);
  3. `AssetBundle.LoadFromFile` (síncrono) e `LoadAllAssets(typeof(NavMeshData))`; erros de carga são registrados e a malha do jogo continua (`:62-82`);
  4. **`NavMesh.RemoveAllNavMeshData()` e `NavMesh.AddNavMeshData(navMeshData)`** (`:84-85`): a malha do mod **substitui** a do jogo (responde a pergunta 1 do W01);
  5. `bundle.Unload(false)` (`:88`): fecha o arquivo e mantém os objetos carregados, para poder abrir o mesmo arquivo na próxima raid.

### 3.2 Quando roda e onde

- `BotsController.Init` é chamado **uma vez por raid**:
  - no SPT solo, por `LocalGame.vmethod_1`, dentro da sequência assíncrona de início (il-index: único chamador);
  - no FIKA, só pelo `HostGameController` (`mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:604`).
  
  Então **só o host** (ou o headless) troca a malha. Os clientes não carregam o arquivo, e não precisam: a IA roda no host.
- O prefixo roda **antes** de o `Init` restaurar os dados de cobertura gravados na cena (`AICoversData.CreateOrFind`, `RestoreData`, `CachePoints`, `EFT/BotsController.cs:170-172`). Esses dados **não** são recalculados a partir da malha: pontos de cobertura e voxels continuam os do jogo, sobre uma malha nova.

### 3.3 As malhas do mod

| Mapa (`LocationId`) | Arquivo | Tamanho |
|---|---|---|
| Customs (`bigmap`) | `bigmap-navmesh.bundle` | 3,3 MB |
| Factory (`factory4_*`) | `factory4-navmesh.bundle` | 0,4 MB |
| Interchange | `interchange-navmesh.bundle` | 3,8 MB |
| Labs (`laboratory`) | `laboratory-navmesh.bundle` | 0,5 MB |
| Labyrinth | `labyrinth-navmesh.bundle` | 0,1 MB |
| Lighthouse | `lighthouse-navmesh.bundle` | 10,8 MB |
| Reserve (`rezervbase`) | `rezervbase-navmesh.bundle` | 2,5 MB |
| Ground Zero (`sandbox*`) | `sandbox-navmesh.bundle` | 1,3 MB |
| Shoreline | `shoreline-navmesh.bundle` | 11,4 MB |
| Streets (`tarkovstreets`) | `tarkovstreets-navmesh.bundle` | 4,1 MB |
| Woods | `woods-navmesh.bundle` | 10,0 MB |

Tamanhos lidos da instalação do usuário (`E:\Tarkov Red Line\BepInEx\plugins\DrakiaXYZ-Waypoints\navmesh`, 2026-11-01). Mapa sem arquivo (por exemplo um mapa novo) fica com a malha do jogo (pergunta 4 do W01).

### 3.4 Custo e riscos

- **Por frame:** nenhum. O patch só roda no `Init`.
- **Por raid:** leitura síncrona de 0,1 a 11,4 MB na thread principal, durante o início da raid. ⚠️ HIPÓTESE: contribui para o travamento de ~4 s da fase de início que o BotMeter mediu em todas as variantes (protocolo de teste, §8). Medir com o medidor ligando e desligando `EnableCustomNavmesh`.
- **Memória:** cada raid carrega um `NavMeshData` novo. `RemoveAllNavMeshData` tira o anterior da navegação, e o objeto antigo só sai da memória quando a Unity descarrega recursos sem uso. ⚠️ HIPÓTESE: não acumula se o jogo chama `Resources.UnloadUnusedAssets` entre raids (não conferido).
- **Malha nova, dados de cobertura antigos:** os pontos de cobertura, os voxels e os pontos de patrulha vêm gravados na cena e foram feitos para a malha do jogo. ⚠️ HIPÓTESE de risco: ponto de cobertura fora da malha nova faz a busca de caminho até ele falhar ou ficar parcial (ver §4).
- **`RemoveAllNavMeshData` remove tudo**, inclusive malha que outro mod tenha adicionado antes do `Init`. Nenhum mod do repositório faz isso hoje.

## 4. Busca de caminho — `FindPathPatch`

- `GetTargetMethod` (`Patches/FindPathPatch.cs:10-13`): alvo `BotPathFinderClass.FindPath` (estático), por `typeof(BotPathFinderClass).GetMethod(nameof(BotPathFinderClass.FindPath))`.
- `PatchPrefix` (`Patches/FindPathPatch.cs:16-31`): **substitui** o original (devolve `false`). Cria um `NavMeshPath`, chama `NavMesh.CalculatePath` e aceita o caminho se o status **não é** `PathInvalid`; senão devolve `corners = null` e `false`.
- O original (`BotPathFinderClass.cs:458-468`) é igual, exceto que exige `PathComplete`. **A única mudança é aceitar caminho parcial (`PathPartial`)**. A alocação de um `NavMeshPath` por chamada é a mesma do vanilla (D-13).
- **Quem chama** (il-index): `BotPathFinderClass.CalculatePathFull` (17 chamadas nas duas sobrecargas, o coração da cascata de caminho, D-05/T-19), `GetClosestPoint` (2), `GetClosestPointWithWay` (3), `smethod_1`, `BotDeadBodyWork.method_4` (escolha do corpo para saquear, D-23) e `AIPlaceInfoHalloweenCircle.EditorCheck`.
- **Efeito (pergunta 2 do W01, X-08 do EFT núcleo):** com o Waypoints, um caminho que só chega perto do destino conta como sucesso. Na cascata do `CalculatePathFull`, a primeira tentativa passa mais vezes, então **cai menos no plano B e no teleporte** (T-19: teleporte sem caminho ou após 5 falhas). O preço: o bot pode receber um caminho que termina antes do destino e ficar parado no fim dele. ⚠️ HIPÓTESE quanto ao efeito em jogo; não medido.
- Para o Cortex: aceitar caminho parcial é uma escolha de desenho que o Cortex herda enquanto usar `FindPath`. Se o Cortex tiver busca de caminho própria, precisa decidir a mesma coisa e tratar o "parou no meio" (ex.: recalcular a partir do fim).

## 5. Configuração — `Settings`

Seções `GeneralSectionTitle` ("General"), `DebugSectionTitle` ("Debug") e `ExportSectionTitle` ("Export (Requires Debug)") (`Helpers/Settings.cs:10-12`). `Init` (`Helpers/Settings.cs:22-60`) cria cinco opções:

| Opção | Padrão | O que faz | Linha |
|---|---|---|---|
| `EnableCustomNavmesh` | `true` | Liga a troca de malha (§3) | `Helpers/Settings.cs:24-29` |
| `DebugEnabled` | `false` | Desenha os pontos das zonas de bot (W02) | `Helpers/Settings.cs:31-36` |
| `ShowNavMesh` | `false` | Desenha a malha no mundo (W02) | `Helpers/Settings.cs:38-43` |
| `NavMeshOffset` | `0,02` (0 a 2) | Altura do desenho da malha | `Helpers/Settings.cs:45-53` |
| `ExportNavMesh` | `false` | Exporta a malha em JSON na carga do mapa (só com `ShowNavMesh`, W02) | `Helpers/Settings.cs:55-59` |

- No código: `EnableCustomNavmesh = Config.Bind(`, `DebugEnabled = Config.Bind(`, `ShowNavMesh = Config.Bind(`, `NavMeshOffset = Config.Bind(` e `ExportNavMesh = Config.Bind(`.
- Três opções de depuração têm tratadores de mudança:
  - `DebugEnabled_SettingChanged` (`Helpers/Settings.cs:62-78`) liga ou desliga o `BotZoneDebugComponent` em tempo real, só se há um jogo (`Singleton<IBotGame>.Instantiated`);
  - `ShowNavMesh_SettingChanged` (`:80-96`) faz o mesmo com o `NavMeshDebugComponent`;
  - `NavMeshOffset_SettingChanged` (`:98-105`) recria o desenho da malha se ele estiver ligado.
- Os tratadores ficam inscritos para sempre, mas o publicador é a própria configuração do plugin: sem vazamento.
- `EnableCustomNavmesh` é lido em cada `Init`, então mudar a opção no F12 vale a partir da próxima raid.

## 6. Checagens de inicialização

### 6.1 `TarkovVersion`

- Atributo de assembly `[assembly: TarkovVersion(40087)]` (`VersionChecker/TarkovVersion.cs:11`): o build do EFT para o qual o DLL foi feito.
- `version` (`VersionChecker/TarkovVersion.cs:18`) guarda o número; os dois construtores `TarkovVersion()` e `TarkovVersion(int)` (`:19`, `:20-23`) o preenchem.
- `BuildVersion` (`:25-33`) lê o atributo do próprio assembly.
- `CheckEftVersion` (`:45-74`) compara com o `FilePrivatePart` do executável do jogo (`FileVersionInfo`, `:47`). Se difere, registra erro e cria uma entrada falsa no F12 com a mensagem em vermelho (`Config.Bind("", "TarkovVersion", "", new ConfigDescription(`, `:58-67`).
- `ErrorLabelDrawer` (`:76-95`) desenha essa mensagem.
- Mesma técnica do BigBrain (Bloco 01 do BigBrain, §1.2).

### 6.2 `DependencyChecker`

- `ValidateDependencies` (`Helpers/DependencyChecker.cs:21-69`): para cada `[BepInDependency]` do plugin, confere se o plugin carregou e está ligado (`Chainloader.PluginInfos`, `pluginInfo.Instance?.enabled`). Isso pega o caso de a dependência ter sido desligada depois da checagem do BepInEx, por versão errada do EFT, por exemplo. Se falta, registra erro, soma em `Chainloader.DependencyErrors` e cria a entrada falsa `MissingDeps` no F12 com `Config.Bind("", "MissingDeps", "", new ConfigDescription(` (`:44-62`).
- `ErrorLabelDrawer` (`Helpers/DependencyChecker.cs:71-90`): mesmo desenho da §6.1.
- Para o Cortex: técnica pronta para checar BigBrain e Waypoints na inicialização.

### 6.3 `ConfigurationManagerAttributes` (três cópias)

Modelo padrão do ConfigurationManager, copiado três vezes: `ConfigurationManagerAttributes.cs:28-149` (a cópia completa, com comentários), `Helpers/DependencyChecker.cs:93-111` e `VersionChecker/TarkovVersion.cs:98-116` (cópias internas). Serve só para personalizar como uma opção aparece no F12. Campos:
- `ShowRangeAsPercent`;
- `CustomDrawer` e `CustomHotkeyDrawer`, mais o delegate `CustomHotkeyDrawerFunc`;
- `Browsable`, `Category`, `DefaultValue`, `HideDefaultButton` e `HideSettingName`;
- `Description`, `DispName`, `Order`, `ReadOnly` e `IsAdvanced`;
- `ObjToStr` e `StrToObj`.

O plugin usa só `CustomDrawer`, `ReadOnly`, `HideDefaultButton`, `HideSettingName` e `Category` (§6.1, §6.2). **Sem lógica.**

## 7. Utilitário — `GameObjectHelper`

- `drawSphere` (`Helpers/GameObjectHelper.cs:7-16`) cria uma esfera primitiva colorida, sem colisor, numa posição. É usado só pelo `BotZoneDebugComponent` (W02) para desenhar pontos.
- Cada chamada cria um `GameObject`. A limpeza é da depuração (W02).

## 8. Respostas às perguntas do W01

1. **Substitui ou soma?** Substitui: `RemoveAllNavMeshData` + `AddNavMeshData` (`Patches/WaypointPatch.cs:84-85`), uma vez por raid, só no host. Custo: uma carga síncrona de 0,1 a 11,4 MB no início da raid.
2. **Caminho parcial (X-08)?** Sim: `FindPath` passa a aceitar `PathPartial`, porque testa só se o status é diferente de `PathInvalid` (`Patches/FindPathPatch.cs:19`). Na cascata do vanilla, a primeira tentativa passa mais vezes, o que tende a reduzir plano B e teleporte, com o risco de caminho que termina antes do destino.
3. **`PerfTimingPatch`?** Desligado (`WaypointsPlugin.cs:51` comentado); sem custo nem efeito.
4. **Mapa sem malha?** Fica com a malha do jogo (`Patches/WaypointPatch.cs:57-60`).

## 9. Conclusões para o Cortex

| # | Conclusão | Veredito |
|---|---|---|
| W1-C1 | Todo bot anda na malha do Waypoints (host), com pontos de cobertura e voxels do jogo. | **Usar** como está; o Cortex depende da malha do Waypoints nos 11 mapas. |
| W1-C2 | `FindPath` aceita caminho parcial. | **Assumir** no desenho: tratar "caminho terminou antes do destino". |
| W1-C3 | Carga síncrona da malha no início da raid. | **Medir** antes de concluir (hipótese do travamento de início). |
| W1-C4 | Checagem de versão e de dependências prontas. | **Copiar** a técnica (§6). |
| W1-C5 | Possível descasamento malha nova × cobertura antiga. | **Conferir em jogo** (pontos de cobertura fora da malha). |

## Checklist de cobertura (W01)

| Arquivo | Tipos e membros | Seção |
|---|---|---|
| `WaypointsPlugin.cs` | `WaypointsPlugin` (`PluginFolder`, `MeshFolder`, `PointsFolder`, `NavMeshFolder`, `Awake`) · `PerfTimingPatch` (`Logger`, `Enable`, `PatchPrefix`, `PatchPostfix`) | §2, §2.1 |
| `Patches/WaypointPatch.cs` | `WaypointPatch` (`GetTargetMethod`, `PatchPrefix`, `InjectNavmesh`) | §3 |
| `Patches/FindPathPatch.cs` | `FindPathPatch` (`GetTargetMethod`, `PatchPrefix`) | §4 |
| `Helpers/Settings.cs` | `Settings` (`GeneralSectionTitle`, `DebugSectionTitle`, `ExportSectionTitle`, `EnableCustomNavmesh`, `DebugEnabled`, `ShowNavMesh`, `NavMeshOffset`, `ExportNavMesh`, `Init`, `DebugEnabled_SettingChanged`, `ShowNavMesh_SettingChanged`, `NavMeshOffset_SettingChanged`) | §5 |
| `VersionChecker/TarkovVersion.cs` | `TarkovVersion` (`version`, construtores, `BuildVersion`, `CheckEftVersion`, `ErrorLabelDrawer`) · `ConfigurationManagerAttributes` | §6.1, §6.3 |
| `Helpers/DependencyChecker.cs` | `DependencyChecker` (`ValidateDependencies`, `ErrorLabelDrawer`) · `ConfigurationManagerAttributes` | §6.2, §6.3 |
| `ConfigurationManagerAttributes.cs` | `ConfigurationManagerAttributes` (16 membros) | §6.3 |
| `Helpers/GameObjectHelper.cs` | `GameObjectHelper` (`drawSphere`) | §7 |
| Patches | `BotsController.Init` (prefixo), `BotPathFinderClass.FindPath` (prefixo que substitui), `BotOwner.method_10` (desligado) | §3, §4, §2.1 |

### Patches e configuração, no texto do código

| Onde | Código | Seção |
|---|---|---|
| `WaypointsPlugin.cs:84-86` | `AccessTools.Method(typeof(BotOwner), nameof(BotOwner.method_10))`, `typeof(PerfTimingPatch).GetMethod("PatchPrefix"))`, `typeof(PerfTimingPatch).GetMethod("PatchPostfix"))` (desligado) | §2.1 |
| `Patches/WaypointPatch.cs:17` | `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))` | §3.1 |
| `Patches/FindPathPatch.cs:12` | `typeof(BotPathFinderClass).GetMethod(nameof(BotPathFinderClass.FindPath))` | §4 |
| `Helpers/Settings.cs:24-55` | `EnableCustomNavmesh = Config.Bind(`, `DebugEnabled = Config.Bind(`, `ShowNavMesh = Config.Bind(`, `NavMeshOffset = Config.Bind(`, `ExportNavMesh = Config.Bind(` | §5 |
| `Helpers/DependencyChecker.cs:52` | `Config.Bind("", "MissingDeps", "", new ConfigDescription(` (entrada falsa de erro) | §6.2 |
| `VersionChecker/TarkovVersion.cs:58` | `Config.Bind("", "TarkovVersion", "", new ConfigDescription(` (entrada falsa de erro) | §6.1 |
| `WaypointsPlugin.cs:17-18` | `[BepInPlugin("xyz.drakia.waypoints", "DrakiaXYZ-Waypoints", "1.8.2")]`, `[BepInDependency("com.SPT.core", "4.0.0")]` | §2 |
