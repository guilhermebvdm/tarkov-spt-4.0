---
title: TRL-Cortex — Análise de Engenharia Reversa do DrakiaXYZ-Waypoints
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Análise de Engenharia Reversa do DrakiaXYZ-Waypoints

Este documento apresenta a análise aprofundada de engenharia reversa do mod **DrakiaXYZ-Waypoints** (`xyz.drakia.waypoints`, versão 1.8.2), examinando cada classe, método, atributo e patch, bem como a avaliação estratégica para o **TRL-Cortex**.

---

## 1. Visão Geral e Propósito do Waypoints

No jogo base (Escape From Tarkov vanilla), a inteligência artificial da Battlestate Games (BSG) é artificialmente enjaulada:
* A malha de navegação (*NavMesh*) nativa da BSG é fatiada e restrita a pequenas "bolhas" ao redor de zonas pré-compiladas de patrulha de Scavs (`BotZone`).
* As rotinas internas de cálculo de rotas (`BotPathFinderClass.FindPath`) bloqueiam ativamente caminhos que cruzem fronteiras de zonas não atribuídas ao bot.
* Portas interativas (`Door`) frequentemente não possuem conexões de NavMesh configuradas (`NavMeshDoorLink`), fazendo com que bots tratem portas fechadas como paredes intransponíveis, ou tentem atravessar portões de ferro trancados.

O **DrakiaXYZ-Waypoints** resolve essa infraestrutura física substituindo a NavMesh capada da BSG por malhas contínuas pré-compiladas (*baked*) de cada mapa e consertando a navegação de portas e obstáculos em tempo de execução.

---

## 2. Anatomia de Arquivos e Componentes

O mod divide-se em duas partes fundamentais:
1. **Dados Geométricos (`navmesh/*.bundle`):** Mais de 50 MB de malhas pré-bakeadas (`NavMeshData`) para Customs (`bigmap`), Factory, Interchange, The Lab, Labyrinth, Lighthouse, Reserve (`rezervbase`), Ground Zero (`sandbox`), Shoreline, Streets of Tarkov e Woods.
2. **Binário C# (`DrakiaXYZ-Waypoints.dll`):** Plugin BepInEx leve (~29 KB) que aplica 7 patches cirúrgicos no cliente do jogo.

---

## 3. Análise Detalhada de Classes, Métodos e Atributos

### 3.1 `WaypointsPlugin` (`WaypointsPlugin.cs`)
* **Herança:** `BaseUnityPlugin`
* **Metadados:** `[BepInPlugin("xyz.drakia.waypoints", "DrakiaXYZ-Waypoints", "1.8.2")]`, `[BepInDependency("com.SPT.core", "4.0.0")]`.
* **Propriedades Estáticas:**
  * `PluginFolder` (`string`): Diretório onde o assembly do plugin está instalado.
  * `MeshFolder`, `PointsFolder`, `NavMeshFolder` (`string`): Caminhos absolutos para as pastas `mesh/`, `points/` e `navmesh/`.
* **Método `Awake()` (`WaypointsPlugin.cs:63-89`):**
  * Valida a versão do EFT (`TarkovVersion.CheckEftVersion`).
  * Valida dependências necessárias (`DependencyChecker.ValidateDependencies`).
  * Inicializa configurações BepInEx (`Settings.Init`).
  * Ativa e injeta sequencialmente os 7 patches:
    * `DebugPatch`
    * `WaypointPatch`
    * `DoorLinkPatch`
    * `DoorLinkStateChangePatch`
    * `SwitchDoorBlockerPatch`
    * `ExfilDoorBlockerPatch`
    * `FindPathPatch`
* **Classe Aninhada `PerfTimingPatch` (`WaypointsPlugin.cs:21-53`):**
  * Hook de instrumentação em `BotOwner.method_10` para medir o tempo de ativação de cada bot via `Stopwatch` (usado internamente em desenvolvimento/debug).

---

### 3.2 `WaypointPatch` (`WaypointPatch.cs:14-81`) — Injeção de NavMesh Customizada
* **Classe:** `WaypointPatch : ModulePatch`
* **Alvo de Patch (`GetTargetMethod`):** `BotsController.Init(BotZone[] botZones)`
* **Método `PatchPrefix` (`WaypointPatch.cs:21-33`):**
  * Captura o `Singleton<GameWorld>.Instance`.
  * Se `Settings.EnableCustomNavmesh.Value` estiver ativo, invoca `InjectNavmesh(instance)`.
* **Método `InjectNavmesh` (`WaypointPatch.cs:35-80`):**
  * Mapeia o ID do mapa atual (`gameWorld.LocationId.ToLower()`), normalizando variações (`factory4`, `sandbox`).
  * Localiza o bundle correspondente em `NavMeshFolder` (ex: `tarkovstreets-navmesh.bundle`).
  * Carrega o asset bundle via `AssetBundle.LoadFromFile(bundlePath)`.
  * Extrai o primeiro asset do tipo `NavMeshData`:
    ```csharp
    NavMesh.RemoveAllNavMeshData();
    NavMesh.AddNavMeshData(val2);
    val.Unload(false);
    ```
  * **Efeito:** Limpa completamente a malha deficiente da BSG e injeta a NavMesh expandida do DrakiaXYZ. Custo na CPU: executado **uma única vez** no carregamento da raid (0 overhead contínuo durante o tiroteio).

---

### 3.3 `FindPathPatch` (`FindPathPatch.cs:8-37`) — Desbloqueio do Pathfinding Global
* **Classe:** `FindPathPatch : ModulePatch`
* **Alvo de Patch (`GetTargetMethod`):** `BotPathFinderClass.FindPath(Vector3 f, Vector3 t, out Vector3[] corners)`
* **Método `PatchPrefix` (`FindPathPatch.cs:15-36`):**
  * **Intercepção Crítica:**
    ```csharp
    NavMeshPath val = new NavMeshPath();
    if (NavMesh.CalculatePath(f, t, -1, val) && (int)val.status != 2) // NavMeshPathStatus.PathInvalid
    {
        corners = val.corners;
        __result = true;
    }
    else
    {
        corners = null;
        __result = false;
    }
    return false; // Cancela a execução do método original da BSG
    ```
  * **Função Técnica:** O método original da BSG verificava permissões de zonas de scav e abortava cálculos de caminho fora dos limites da área local do bot. O patch cancela a lógica original da BSG (`return false`) e consulta diretamente a API de `NavMesh.CalculatePath` da Unity.
  * **Resultado:** Permite que qualquer bot navegue de qualquer ponto A até qualquer ponto B do mapa inteiro.

---

### 3.4 `DoorLinkPatch` (`DoorLinkPatch.cs:13-231`) — Geração Dinâmica de Links de Porta
* **Classe:** `DoorLinkPatch : ModulePatch`
* **Alvo de Patch:** `BotsController.Init(BotZone[] botZones)` (Postfix)
* **Problema Resolvido:** No EFT vanilla, centenas de portas não possuem componentes `NavMeshDoorLink`, impedindo que os bots saibam que ali existe uma passagem que pode ser aberta.
* **Método `PatchPostfix` (`DoorLinkPatch.cs:20-137`):**
  * Localiza o `AIDoorsHolder` e `BotDoorsController.CreateOrFind(false)`.
  * Varre todas as instâncias de `Door` do mapa (`Object.FindObjectsOfType<Door>()`).
  * Para cada porta válida (`IsValidDoor`):
    * Calcula matematicamente os vetores de abertura e arrombamento:
      * `Close1` / `Open1`: Posição base do batente da porta.
      * `Close2_Normal`: Posição calculada a partir de `GetAngle(EDoorState.Shut)`.
      * `Close2_Breach`: Posição calculada para estado de arrombamento (`EDoorState.Breaching`).
      * `Open2`: Posição calculada para porta aberta (`EDoorState.Open`).
      * `MidOpen` / `MidClose`: Pontos médios de passagem.
    * Cria um `GameObject` dedicado (`DoorLink_Custom_{num}`) com o componente Unity `NavMeshDoorLink`.
    * Vincula a porta física ao link (`val5.SetDoor(door, true)`).
    * Adiciona aos voxels espaciais de cobertura da BSG (`AddToCells(__instance.CoversData, door, doorLink)`).
    * Configura o carving de obstáculo: se a porta estiver trancada (`DoorState == EDoorState.Locked`), ativa `Carver_Closed.carving = true` para o NavMesh contornar a porta trancada em vez de bater nela.
* **Método `AddToCells` (`DoorLinkPatch.cs:139-172`):**
  * Converte a posição no mundo para as coordenadas de voxel `X, Y, Z` do `AICoversData`.
  * Registra o `NavMeshDoorLink` nos voxels vizinhos (bloco $3 \times 3 \times 3$), garantindo que qualquer bot pesquisando cobertura próxima à porta receba o ponteiro da conexão.

---

### 3.5 `DoorLinkStateChangePatch` (`DoorLinkStateChangePatch.cs:9-35`) — Reação a Portas Destrancadas
* **Classe:** `DoorLinkStateChangePatch : ModulePatch`
* **Alvo de Patch:** `NavMeshDoorLink.method_X(WorldInteractiveObject door, EDoorState prevstate, EDoorState nextstate)`
* **Método `PatchPrefix` (`DoorLinkStateChangePatch.cs:16-34`):**
  * Quando uma porta trancada (`(int)prevstate == 1` / `Locked`) é destrancada por chave ou arrombamento, executa:
    ```csharp
    __instance.Carver_Closed.carving = false;
    ```
  * Se for trancada novamente:
    ```csharp
    __instance.Carver_Closed.carving = true;
    ```
  * **Efeito:** A NavMesh recalcula instantaneamente o fluxo, reconhecendo que a sala agora é acessível sem que seja necessário reiniciar nada na partida.

---

### 3.6 `ExfilDoorBlockerPatch` e `SwitchDoorBlockerPatch` — Portões de Extração e Energia
* **`ExfilDoorBlockerPatch.cs:13-61`:**
  * Alvo: `GameWorld.OnGameStarted()`.
  * Problema: Portões de extração (bunkers herméticos em Reserve, portões de Labs, ZB-013 em Customs) tinham a NavMesh passando por dentro deles mesmo com os portões fechados.
  * Solução: Adiciona componentes `NavMeshObstacle` com `carving = true` em todos os colisores de `ExfiltrationDoor` enquanto a extração não estiver com status aberto (`door.OpenStatus.Contains(point.Status)`). Quando a alavanca é acionada e o exfil abre (`OnStatusChanged`), desativa o carving (`obstacle.carving = false`).
* **`SwitchDoorBlockerPatch.cs:13-63`:**
  * Alvo: `GameWorld.OnGameStarted()`.
  * Solução idêntica para alavancas e portas ativadas por eletricidade (`Switch`). Enquanto o interruptor estiver desligado (`DoorState == 2`), bloqueia o NavMesh com `NavMeshObstacle`; ao ligar a energia (`DoorState == 4`), remove o carving.

---

### 3.7 Componentes de Depuração e Visualização
* **`BotZoneDebugComponent.cs:12-128`:**
  * Instancia esferas coloridas primitivas para depuração visual:
    * 🟢 **Verde (`BushCovers`):** Coberturas de vegetação/moitas (`CoverType == 1`).
    * 🔵 **Azul (`WallCovers`):** Coberturas de parede física (`CoverType == 0`).
    * 🔷 **Ciano (`ShootCovers`):** Posições de tiro de esquina.
    * 🔴 **Vermelho (`AmbushCovers`):** Posições catalogadas de emboscada.
    * 🟦 **Azul Vertical:** Marcadores de pontos de spawn de jogadores e bots (`SpawnPointMarker`).
* **`NavMeshDebugComponent.cs:15-98`:**
  * Extrai a malha geométrica com `NavMesh.CalculateTriangulation()` e a desenha em tempo real na tela do jogo (em magenta transparente). Permite exportar a malha inteira para arquivo JSON (`ExportNavMesh`).
* **`Settings.cs:8-78`:**
  * Registra toggles BepInEx F12 para ativar/desativar NavMesh customizada, exibição de malha e offsets visuais.

---

## 4. Matriz de Avaliação para o TRL-Cortex

| Componente do Waypoints | O que faz no jogo | Vale a pena reimplementar no Cortex? | Veredito Estratégico |
| :--- | :--- | :--- | :--- |
| **AssetBundles de NavMesh (`*.bundle`)** | Malhas pré-compiladas de 11 mapas cobrindo o mapa inteiro | ❌ **Não.** Exigiria semanas de bake manual no Unity Editor e geraria arquivos pesados e redundantes. | **Consumir do Waypoints** |
| **`FindPathPatch`** | Redireciona o pathfinding da BSG para `NavMesh.CalculatePath` | ❌ **Não.** O patch de 20 linhas do DrakiaXYZ já faz isso de forma perfeita. | **Consumir do Waypoints** |
| **`DoorLinkPatch` & `DoorLinkStateChangePatch`** | Cria links de portas fechadas e atualiza carving | ❌ **Não.** Resolve um problema de baixo nível da Unity/BSG com precisão cirúrgica. | **Consumir do Waypoints** |
| **`ExfilDoorBlockerPatch` / `SwitchDoorBlockerPatch`** | Impede bots de correr contra portões herméticos fechados | ❌ **Não.** Funcionalidade de infraestrutura estável. | **Consumir do Waypoints** |
| **Debug Components** | Visualização de coberturas e NavMesh na tela | 🟡 **Parcial.** Útil durante testes do TRL-Cortex, mas o Waypoints já possui. | **Opcional em Debug** |

---

## 5. Diretriz de Arquitetura e Decisão de Dependência

### Veredito: O DrakiaXYZ-Waypoints deve ser uma Dependência Externa (Soft ou Hard)

1. **Separação Limpa de Responsabilidades:**
   * O **DrakiaXYZ-Waypoints** é um mod de **Infraestrutura e Geometria Física** (ele fornece as estradas asfaltadas e abre as cancelas).
   * O **TRL-Cortex** é um mod de **Inteligência Tática e Governança de Decisão** (ele decide como o esquadrão se move pelas estradas, quem cobre quem, quando fatiar o canto e onde montar a emboscada).
2. **Desempenho Protegido:**
   * O Waypoints tem impacto praticamente nulo na CPU durante a partida porque roda 95% do seu código no momento do `Init` da raid. Ele não aloca memória no heap no combate.
3. **Consenso no Ecossistema:**
   * SAIN, QuestingBots, LootingBots e Orbit exigem o Waypoints como dependência obrigatória. Praticamente 100% da base de jogadores de SPT já tem o mod instalado.
4. **Benefício Direto para o TRL-Cortex:**
   * Ao confiar a malha física ao Waypoints, o **TRL-Cortex** pode consumir diretamente os `CoversData.Points` já desbloqueados e executar caminhos em `NavMesh.CalculatePath` sabendo que os bots nunca ficarão presos em portas ou barreiras invisíveis.

---

## 6. Próximos Passos
Com a infraestrutura do Waypoints compreendida e documentada, o próximo passo do ciclo de análise é dissecar o **BIGBRAIN** para entender como a árvore de decisão do cérebro do EFT é manipulada e se o Cortex deve injetar camadas de decisão via BigBrain ou assumir o controle direto do cérebro da IA.
