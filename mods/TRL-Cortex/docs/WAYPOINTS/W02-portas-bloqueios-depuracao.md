---
title: Waypoints — W02 — Portas, bloqueios e depuração
fonte: references/SPT-Waypoints-1.8.2 (igual à 1.8.2 instalada) · EFT 0.16.9 (build 40087)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude (formato profundo)
---

# Waypoints — W02 — Portas, bloqueios e depuração

> Inventário do bloco: [`W02-inventario-membros.md`](W02-inventario-membros.md). Citações sem prefixo são do Waypoints; as do EFT estão em `references/eft-decompiled/Assembly-CSharp/`. Achados de porta do EFT núcleo: P-01 a P-06 do [índice](../EFT-NUCLEO/91-indice-achados.md).

## 1. Resumo em linguagem simples

O Waypoints muda **como as portas aparecem para os bots**:

- **Portas trancadas passam a bloquear o caminho.** No vanilla, a malha trata porta fechada como passagem livre (P-01). O mod liga o "recorte de porta fechada" de todas as portas e o deixa ativo só enquanto a porta está trancada. Porta só fechada (sem tranca) continua passável, porque o bot pode abrir.
- **Portas que o jogo não ligava à malha ganham ligação própria:** trancadas com chave ou arrombáveis, as que tinham um obstáculo de malha (o mod apaga o obstáculo) e as que ficam fora da grade de voxels da IA. A ligação nova entra nos voxels em volta da porta, então o abridor de portas passa a enxergá-la (melhora P-02).
- **Portas de extração e portas de interruptor** ganham um obstáculo que bloqueia a malha enquanto estão fechadas e some quando abrem.

O resto dos defeitos de porta do vanilla (P-03 colisão e tempo fixo, P-04 lado de abertura, P-05 arrombamento) **não muda**. A depuração (desenho da malha e dos pontos) **só roda com as opções ligadas**; em produção custa uma checagem por raid.

## 2. Ligações de porta — `DoorLinkPatch`

### 2.1 O patch

- `GetTargetMethod` (`Patches/DoorLinkPatch.cs:14-17`): alvo `BotsController.Init`, por `AccessTools.Method(typeof(BotsController), nameof(BotsController.Init))`.
- `PatchPostfix` (`Patches/DoorLinkPatch.cs:20-95`): posfixo. Roda **depois** de o `Init` do jogo preparar as ligações vanilla (`BotDoorsController.CreateOrFind(doErrorMsg: false).RefreshData(this)`, `EFT/BotsController.cs:174`).
  1. Procura o `AIDoorsHolder` da cena e o `BotDoorsController` (`:22-23`). ⚠️ Não confere se o `AIDoorsHolder` existe: num mapa sem ele, a linha `:55` lança `NullReferenceException` dentro do `Init` (risco; nos 11 mapas suportados funciona).
  2. Para **cada `Door` da cena** (`Object.FindObjectsOfType<Door>()`, `:28`, uma vez por raid) que passa no `IsValidDoor` (§2.2), cria uma ligação nova (`:37-69`):
     - calcula as posições da dobradiça e da folha aberta, arrombada e fechada (`:38-41`);
     - cria um `GameObject` `DoorLink_Custom_<n>` com um `NavMeshDoorLink`, preenchendo `Close1`, `Open1`, `Close2_Normal`, `Close2_Breach`, `Open2`, `MidOpen` e `MidClose` (`:44-52`);
     - pendura no `AIDoorsHolder` (`:55-56`), cria os recortes de malha (`TryCreateCrave`, `:59`), liga a interação (`ShallTryInteract = true`), inicializa e liga à porta (`SetDoor(door, true)`, `:62-64`), o que assina `Door.OnDoorStateChanged` (`NavMeshDoorLink.cs:165`);
     - registra nos voxels em volta (`AddToCells`, §2.3) e na lista do controlador (`_navMeshDoorLinks.Add`, `:68`).
  3. Para **todas** as ligações (vanilla e novas, `:76-92`):
     - se `ShallTryInteract` estava desligado, liga, chama `SetDoor(Door, true)` (que agora assina o evento da porta) e `CheckAfterCreatedCarver` (`:78-83`). Não há assinatura dupla: as que já estavam ligadas foram assinadas pelo `RefreshData` e são puladas;
     - **liga o recorte de porta fechada** (`Carver_Closed.enabled = true`) e o faz recortar a malha **se a porta está trancada** (`carving = (DoorState == Locked)`, `:86-87`). É a correção do P-01 para portas trancadas.
  4. Registra a contagem de abertas, fechadas e trancadas em `LogDebug` (`:94`).

### 2.2 Quais portas ganham ligação — `IsValidDoor`

`IsValidDoor` (`Patches/DoorLinkPatch.cs:129-152`) aceita a porta se:
- está **fora da grade de voxels** da IA (`IsOutsideCells`, `:132-135`);
- ou tem um `NavMeshObstacle` filho. **O mod destrói esse obstáculo** (`Object.Destroy(obstacle)`, `:138-143`) e passa a usar a ligação no lugar dele;
- ou começa **trancada** e é arrombável ou tem chave (`InitialDoorState == Locked && (CanBeBreached || KeyId)`, `:146-149`).

As outras portas ficam só com a ligação vanilla, se tiverem.

### 2.3 Registro nos voxels — `AddToCells` e auxiliares

- `GetCellX`, `GetCellY` e `GetCellZ` (`Patches/DoorLinkPatch.cs:154-167`) convertem uma posição em índice de voxel (10 m em X e Z, 5 m em Y, a partir de `MinVoxelesValues`).
- `IsOutsideCells` (`:169-181`) diz se o índice passa do máximo da grade (`MaxX`, `MaxY`, `MaxZ`). Não testa índice negativo: uma porta antes do início da grade conta como "dentro".
- `AddToCells` (`:97-127`) põe a ligação em `DoorLinks`/`DoorLinksIds` dos **27 voxels em volta** da porta (3×3×3), criando a lista se faltar e sem repetir. Pula `x` ou `z` negativos. Usa `GetVoxelSafeByIndexes`, que **limita** os índices à grade (`AICoversData.cs:580-586`). Por isso, para uma porta fora da grade, a ligação vai para os voxels da borda mais próxima.
- ⚠️ HIPÓTESE: o abridor de portas só considera ligações registradas no voxel atual do bot (P-02). Para porta fora da grade, a ligação na borda pode não coincidir com o voxel em que o bot está quando chega perto dela.

### 2.4 Custo

- **Por raid:** um `FindObjectsOfType<Door>` e um `GameObject` com três recortes de malha por porta aceita, no início da raid.
- **Por frame:** o `BotDoorsController` chama `ManualUpdate` de cada ligação todo frame (`BotDoorsController.cs:102-111`). O `ManualUpdate` de uma ligação só testa um flag e dois recortes (`NavMeshDoorLink.cs:174-180`). Custo desprezível por ligação, e cresce com o número de portas novas.
- **Memória:** as ligações novas ficam penduradas no `AIDoorsHolder` da cena e as assinaturas são porta → ligação, ambas da cena: tudo some com o mapa. Sem vazamento entre raids.

## 3. Mudança de estado da porta — `DoorLinkStateChangePatch`

- `GetTargetMethod` (`Patches/DoorLinkStateChangePatch.cs:10-16`): o primeiro método de `NavMeshDoorLink` com três parâmetros e o primeiro do tipo `WorldInteractiveObject`, por `AccessTools.FirstMethod(typeof(NavMeshDoorLink), method =>`. É o `method_0(WorldInteractiveObject obj, EDoorState prevstate, EDoorState nextstate)` (`NavMeshDoorLink.cs:334`), o callback de `Door.OnDoorStateChanged`.
- `PatchPrefix` (`Patches/DoorLinkStateChangePatch.cs:19-33`): prefixo que **não cancela** o original. Só age se `ShallTryInteract`:
  - porta deixando de estar trancada → desliga o recorte de porta fechada;
  - porta ficando trancada → liga.
  
  O original segue cuidando dos recortes de porta aberta e arrombada (`NavMeshDoorLink.cs:336-347`).
- Resultado: o bloqueio de porta trancada acompanha a porta a raid inteira (destrancar com chave libera o caminho).

## 4. Bloqueios de extração e de interruptor

### 4.1 `ExfilDoorBlockerPatch`

- `GetTargetMethod` (`Patches/ExfilDoorBlockerPatch.cs:14-17`): `GameWorld.OnGameStarted`, por `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))`.
- `PatchPrefix` (`Patches/ExfilDoorBlockerPatch.cs:20-55`): para cada `ExfiltrationDoor` ligada, com ponto de extração (`Subscribee`) e **ainda não aberta**, ignorando as aninhadas em outra porta de extração (`:24-30`):
  - põe um `NavMeshObstacle` que recorta a malha em cada colisor da porta (`door.List_0`, `:33-40`);
  - assina `Subscribee.OnStatusChanged` com uma função que desliga os obstáculos quando o status da extração conta como "aberta" e os religa no caso contrário (`:43-53`).
- **Fica ativo a raid inteira** e acompanha o estado da extração (pergunta 2). Objetos e assinatura são da cena: sem vazamento.

### 4.2 `SwitchDoorBlockerPatch`

- `GetTargetMethod` (`Patches/SwitchDoorBlockerPatch.cs:13-16`): `GameWorld.OnGameStarted`, por `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))`.
- `PatchPrefix` (`Patches/SwitchDoorBlockerPatch.cs:19-53`): para cada `Switch` ligado e **fechado** (`:27`):
  - pega o primeiro colisor na camada `LowPolyColliderLayer` (`:30-32`) e põe nele um `NavMeshObstacle` que recorta a malha (`:35-37`);
  - assina `OnDoorStateChanged` para desligar o recorte quando a porta abre e religar quando fecha (`:40-51`).
- **Fica ativo a raid inteira**, acompanhando a porta. Sem vazamento (objetos da cena).

### 4.3 No FIKA

- `GameWorld.OnGameStarted` roda em toda máquina que entra na raid, então os dois bloqueios também são postos nos clientes. Prova: o BotMeter, que abre a fase de início nesse mesmo método, registrou essa fase no arquivo do convidado (`mode: client`) na raid coop de 2026-10-31 (protocolo de teste, §11).
- ⚠️ HIPÓTESE de custo desprezível: os clientes não usam a malha para IA. Não conferido no código do FIKA.

## 5. Depuração

### 5.1 `DebugPatch`

- `GetTargetMethod` (`Patches/DebugPatch.cs:10-13`): `GameWorld.OnGameStarted`, por `typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted))`.
- `PatchPrefix` (`Patches/DebugPatch.cs:16-20`): chama `BotZoneDebugComponent.Enable()` e `NavMeshDebugComponent.Enable()`. Os dois conferem a opção antes de criar algo (§5.2, §5.3).
- **Pergunta 3: em produção, nada roda.** O custo é a checagem de duas opções desligadas por raid.

### 5.2 `BotZoneDebugComponent`

- `Enable` (`Components/BotZoneDebugComponent.cs:128-135`): só com jogo e `Settings.DebugEnabled` ligado. Adiciona o componente ao `GameWorld` e o põe na lista estática `gameObjects`.
- `Disable` (`:137-144`): chama `Dispose` do componente.
- `Awake` (`:19-29`): guarda pontos de spawn e zonas (`CachePoints`), desenha os pontos de spawn (`createSpawnPointObjects`) e os pontos de cobertura (`createBotZoneObjects`).
- `createSpawnPointObjects` (`:40-57`): um cilindro azul por `SpawnPointMarker`.
- `createBotZoneObjects` (`:59-113`): uma esfera por ponto de cobertura (`GameObjectHelper.drawSphere`, W01 §7):
  - verde para folhagem;
  - azul para parede;
  - ciano para ponto de tiro;
  - vermelho para emboscada.
  
  A parte de patrulha está comentada.
- `CachePoints` (`:115-126`): `FindObjectsOfType<SpawnPointMarker>` e `LocationScene.GetAll<BotZone>`.
- `Dispose` (`:31-38`): destrói todos os objetos da lista estática e limpa `gameObjects`, `spawnPoints` e `botZones`.
- ⚠️ A lista `gameObjects` é **estática**. Com a depuração ligada, se a raid acaba sem `Disable`, a lista guarda referências a objetos já destruídos até o próximo `Dispose`. Só com a depuração ligada, e pequeno.

### 5.3 `NavMeshDebugComponent`

- `Enable` (`Components/NavMeshDebugComponent.cs:87-94`): só com jogo e `Settings.ShowNavMesh` ligado.
- `Disable` (`:96-103`): chama `Dispose`.
- `Awake` (`:26-85`):
  - lê a malha inteira (`NavMesh.CalculateTriangulation`, guardada em `meshData`, `:41`), sobe cada vértice por `NavMeshOffset` e desenha uma malha rosa semitransparente (`:44-65`);
  - com `ExportNavMesh` ligado, grava a triangulação em `mesh/<mapa>.json`, se o arquivo ainda não existe (`:68-84`).
- `Dispose` (`:19-24`): destrói os objetos da lista estática `gameObjects` e a limpa.
- Pesado (lê a malha inteira e aloca uma cópia dos vértices), mas só quando a opção é ligada.

## 6. Respostas às perguntas do W02

1. **Como as portas entram na malha e como isso conversa com os defeitos vanilla?**
   - Ligações novas para portas trancadas, arrombáveis, com obstáculo ou fora da grade (§2), registradas nos voxels em volta.
   - Recorte de porta fechada ligado só enquanto trancada, acompanhando a porta (§2.1, §3).
   - Corrige P-01 para portas trancadas e melhora P-02 (mais portas visíveis ao abridor).
   - P-03 (colisão e espera fixa), P-04 (lado de abertura) e P-05 (arrombamento) não mudam.
2. **Bloqueios de extração e interruptor ficam ativos a raid inteira?** Sim, e acompanham o estado da porta ou da extração (§4).
3. **A depuração roda em produção?** Não. Só com `DebugEnabled` ou `ShowNavMesh` ligado (§5).

## 7. Conclusões para o Cortex

| # | Conclusão | Veredito |
|---|---|---|
| W2-C1 | Portas trancadas bloqueiam a malha e liberam ao destrancar; portas só fechadas continuam passáveis. | **Usar**: o Cortex pode confiar que caminho por porta trancada falha (ou fica parcial, W01 §4). |
| W2-C2 | O abridor vanilla continua sendo o único que abre portas, com seus defeitos (P-02 a P-05). | **Substituir ou complementar** no Cortex (lado de abertura, espera pelo ângulo, quem passa primeiro), como já previsto na doutrina CQB. |
| W2-C3 | Porta fora da grade registrada nos voxels da borda. | **Conferir em jogo** se bots abrem essas portas (hipótese §2.3). |
| W2-C4 | Sem checagem de `AIDoorsHolder` nulo. | **Risco** para mapa novo; o Cortex não depende disso. |
| W2-C5 | Depuração desligada não custa nada. | Nada a fazer. |

## Checklist de cobertura (W02)

| Arquivo | Tipos e membros | Seção |
|---|---|---|
| `Patches/DoorLinkPatch.cs` | `DoorLinkPatch` (`GetTargetMethod`, `PatchPostfix`, `AddToCells`, `IsValidDoor`, `GetCellX`, `GetCellY`, `GetCellZ`, `IsOutsideCells`) | §2 |
| `Patches/DoorLinkStateChangePatch.cs` | `DoorLinkStateChangePatch` (`GetTargetMethod`, `PatchPrefix`) | §3 |
| `Patches/ExfilDoorBlockerPatch.cs` | `ExfilDoorBlockerPatch` (`GetTargetMethod`, `PatchPrefix`) | §4.1 |
| `Patches/SwitchDoorBlockerPatch.cs` | `SwitchDoorBlockerPatch` (`GetTargetMethod`, `PatchPrefix`) | §4.2 |
| `Patches/DebugPatch.cs` | `DebugPatch` (`GetTargetMethod`, `PatchPrefix`) | §5.1 |
| `Components/BotZoneDebugComponent.cs` | `BotZoneDebugComponent` (`gameObjects`, `spawnPoints`, `botZones`, `Awake`, `Dispose`, `createSpawnPointObjects`, `createBotZoneObjects`, `CachePoints`, `Enable`, `Disable`) | §5.2 |
| `Components/NavMeshDebugComponent.cs` | `NavMeshDebugComponent` (`meshData`, `gameObjects`, `Dispose`, `Awake`, `Enable`, `Disable`) | §5.3 |
| Patches | `BotsController.Init` (posfixo), `NavMeshDoorLink.method_0` (prefixo), `GameWorld.OnGameStarted` (três prefixos) | §2–§5 |
