# Memory — Climbable Ladders

Memória cronológica de sessões de desenvolvimento, auditoria e manutenção técnica do mod **Climbable Ladders** (SPT 4.0 / EFT 0.16.9 / Fika).

---

## Estado Atual (Snapshot)

- **Versão:** 
  - `tarkin.ladders.shared.dll` $\rightarrow$ **1.0.4**
  - `tarkin.ladders.bep.dll` $\rightarrow$ **1.0.15** (desarmamento antecipado no giro de 180° com `StateLocksInventory = false`, ancoragem anti-slide `transitionAnchorPos`, timeout seguro de 2.5s e free look automático com mouse na escada sem scroll; item 006 🟢)
  - `tarkin.ladders.fika.dll` $\rightarrow$ **1.1.4** (compatibilidade nativa com FIKA modded v2.3.11)
- **Arquitetura:** Interceptação da física do jogador via `Patch_Physical` com isolamento de instância (`MainPlayer.Physical`), controle de estado via `PlayerLadderController` com ancoragem ativa pós-`ApproachDone` (`transitionAnchorPos`), disparo imediato de desarmamento (`player.HideWeapon()`) no início da transição com desbloqueio explícito do inventário no `ApproachState` (`StateLocksInventory = false`), timeout seguro de 2.5s com aceleração limpa, proteção defensiva contra desconexão de mira (`ProceduralWeaponAnimation.ClearPreviousWeapon()`), redirecionamento de mouse para Free Look automático na escada (`OnPlayerInput`), recentralização via `ResetLookDirection()` em `OnDestroy()`, restauração assíncrona defensiva de armas (`RestoreWeaponWhenReady` + destruição de `EmptyHandsController` zumbi em `EnsureHandsReadyForEquip`), ciclo de vida de cenas Release corrigido (`LaddersLoader`), rig procedural de mãos com FinalIK (`ProceduralGrip`) com alocação zero no hot path, sincronização em rede Fika nativa sem reflection (`IFikaNetworkManager.UnregisterPacket<T>()`) e sem chamadas `HideWeapon`/`RevealWeapon` em `ObservedPlayerLadderController` (evitando `DropPacket` reverso), contenção de flags de vaulting com `try/finally` e registro estático com teardown entre raids (`Ladder.ClearRegistry()`).
- **Documentação:** Modular completa em `docs/` (6 artigos técnicos + README + Relatórios de Auditoria 01 e 02 + Relatório de Code Review 02 + Backlog items `002`, `003` [🟢], `004` [🟢], `006` [🟢]).

---

## 2026-10-28 (GMT-3) — Sessão 6: Eliminação do Slide Inicial, Coldre no Giro e Free Look na Escada (Item 006 🟢)

- **Implementação e Refinamento do Item 006 (`/code-mod`)**:
  - **Ancoragem Ativa Anti-Slide (`transitionAnchorPos`)**: Durante o desarmamento pós-`ApproachDone`, o jogador é ativamente travado em `targetWorldPos`, zerando a velocidade de entrada e a aceleração gravitacional a cada frame em `Update()` e no laço assíncrono. Elimina completamente o slide de 5 a 10 metros na descida pelo topo.
  - **Desarmamento durante o Giro de 180°**:
    - Disparo de `player.HideWeapon()` adiantado para o instante 0 da transição (antes de entrar no `ApproachState`).
    - Desbloqueio explícito de `player.MovementContext.StateLocksInventory = false` logo após o `OverrideState(approachStateClass)` — anula o lock nativo de inventário do `ApproachState` do EFT, permitindo que a animação de colocar a arma nas costas ocorra com fluidez total durante a rotação de 180° (~1.5s).
    - Quando o personagem termina de se virar de frente para a escada, a arma já foi completamente guardada e as mãos já estão livres segurando a escada.
  - **Watchdog Seguro e Blindagem de Miras**:
    - Timeout defensivo estendido para 2.5s (com `FastForwardCurrentOperations()` aos 1.2s se necessário), eliminando o disparo prematuro do watchdog.
    - Adicionado `player.ProceduralWeaponAnimation?.ClearPreviousWeapon()` com proteção try/catch antes de qualquer destruição forçada defensiva, blindando o hook do `FOVFix` contra `ArgumentOutOfRangeException`.
  - **Free Look Automático na Escada**: Em `OnPlayerInput`, os eixos do mouse (`axes[2]/axes[3]`) são automaticamente mapeados para a rotação da cabeça (`axes[4]/axes[5]`) quando não estiver segurando o scroll. Ao sair da escada, `OnDestroy()` chama `player.ResetLookDirection()` para recentralizar a visão e restaura os eixos vanilla.
  - **Versionamento & Build**:
    - `tarkin.ladders.bep` atualizado para **`1.0.15`** (`Plugin.cs` e `.csproj`), compilado com 0 erros e 0 avisos em `mods/Climbable Ladders/builds/client/`.
  - **Validação In-Game**: Validado em jogo pelo usuário (sem slide de entrada, guarda de arma casada perfeitamente durante o giro de 180°, mãos prontas sem engasgos e free look fluido pelo mouse). Item fechado como 🟢 Entregue.

---

## 2026-10-28 (GMT-3) — Sessão 5: Diagnóstico Forense (Item 004), Auditoria `il-index`, Correção Definitiva (Item 003) e Validação In-Game

- **Validação In-Game Confirmada (Log `E:\Tarkov Red Line\BepInEx\LogOutput.log`)**:
  - `saida=1` (`saiu-topo`): aguardou a animação de vault/subida (`espera=1.45s`), executou o ciclo `M1`..`M6` e devolveu a arma limpa (`Result=OK` em `1.01s`) sem trava.
  - `saida=2` (`saiu-base`): concluiu imediatamente (`espera=0.00s`) com `Result=OK` em `1.01s`.
  - Nenhuma necessidade de reset com `END` (`HandsAreNotBusy`), nenhum aviso de mão vazia e coop sincronizado perfeitamente. Item 003 marcado como 🟢 Entregue.
- **Leitura dos Logs Coop (Host `UmbigoPreto` + Convidado `Sivan`) & Auditoria `il-index`**:
  - Comprovado pelo observador `[Hands-Diag:Ladders]` (item 004) que todas as saídas travadas (`saida=1` do Host; `saida=1, 2, 3` do Sivan) paravam exatamente em `M2 (dispensa-inicio)` com `antigoDestruido=True op-antigo=Class1262/Finished` e **sem** emitir `op-controle-antigo=...`, provando que o `EmptyHandsController` do escalador já estava destruído (`Class1262/Finished`) **antes** da saída da escada.
  - Via `il-index` (`Assembly-CSharp.dll`, `Fika.Core.dll`, `tarkin.ladders.fika.dll`), rastreado o único chamador que deixa `EmptyHandsController` em `Destroyed = true` / `Class1262/Finished` sem destruir o componente: `FikaPlayer.HandleDropPacket(false)`.
  - **Causa-Raiz #1 (`ObservedPlayerLadderController.cs`)**: Introduzido em `AUD-01-02`, `ObservedPlayerLadderController.Init` e `OnDestroy` chamavam `player?.HideWeapon()` e `player.RevealWeapon()` no `ObservedPlayer` remoto. Como `ObservedPlayer` herda de `FikaPlayer` e possui o `NetId` do escalador, `HideWeapon()`/`RevealWeapon()` executavam `FikaPlayer.DropCurrentController`, enviando pela rede um `CommonPacket(Drop)` reverso com o `NetId` do próprio escalador de volta para a máquina do escalador, matando seu `EmptyHandsController` no meio da subida.
    - Explicou também a assimetria entre Host e Convidado: no fim da `saida=1` do Host, o `observedHost` na máquina do Sivan também travou em `ProcessStatus = Scheduled` ao chamar `RevealWeapon()`, fazendo com que nas subidas seguintes do Host (`saida=2, 3`) a máquina do Sivan caísse em `Skip()` sem enviar `DropPacket` reverso. Já na máquina do Host, o `observedSivan` completava (`ProcessStatus = None`), enviando um novo `DropPacket` reverso contra o Sivan em todas as subidas (`saida=1, 2, 3`).
  - **Causa-Raiz #2 (`PlayerLadderController.RestoreWeaponWhenReady`)**: O laço `while` rodava no mesmo frame de `OnDestroy()` antes do Animator entrar em `ClimbUp`/`Vault` (`espera=0.00s`), disparando `TrySetLastEquippedWeapon` no início de `ClimbUp`.
- **Correções Implementadas (`/code-mod` — Item 003)**:
  - `ObservedPlayerLadderController.cs`: Removidas as chamadas `player?.HideWeapon()` e `player.RevealWeapon()`; adicionada guarda `player != null && player.HealthController != null && player.HealthController.IsAlive` em `LateUpdate()`.
  - `PlayerLadderController.cs`:
    - Em `EnsureHandsReadyForEquip`: detecta `EmptyHandsController` já encerrado (`Destroyed == true` ou `CurrentHandsOperation.State == EOperationState.Finished`) e chama `player.DestroyController()`, permitindo que `Player.Process<T, R>.Execute()` vá direto para `CreateController` (`M4`).
    - Em `RestoreWeaponWhenReady`: `yield return null` movido para antes do laço `while`, adicionada verificação de `EPlayerState.ClimbUp` / `EPlayerState.ClimbOver`, e cancelamento seguro se o jogador reentrar em escada ou já tiver equipado uma arma.
    - Em `ForceResetToEmptyHands` e `EnsureHandsReadyForEquip`: substituído `.Where(...).ToArray()` (LINQ) por laço `for` reverso sobre `traderController.List_0`.
  - **Versionamento & Build (`Release`)**:
    - `tarkin.ladders.bep`: `1.0.10` $\rightarrow$ `1.0.11`.
    - `tarkin.ladders.fika`: `1.1.3` $\rightarrow$ `1.1.4`.
    - Compilado com **0 erros e 0 avisos** em `mods/Climbable Ladders/builds/client/`.

---

## 2026-09-03 (GMT-3) — Sessão 4: Resolução dos Achados AUD-02-01 a AUD-02-07 e Code Review 02

- **Implementação dos Achados da Auditoria Técnica 02 (`/code-mod`)**:
  - **`AUD-02-01` & `AUD-02-06` (Cenas e Registry)**:
    - Em `LaddersLoader.cs`, substituído `#elif RELEASE` por `#else` garantindo descarregamento assíncrono de cenas aditivas em Release (`SceneManager.UnloadSceneAsync`).
    - Adicionado método estático `Ladder.ClearRegistry()` invocado em `LaddersLoader.Unload()`.
  - **`AUD-02-02` (Transform)**:
    - Em `ProxyTransformModifierByPath.cs`, gravado `localPosition` e `localRotation` na captura para garantir simetria exata na restauração de objetos de cena.
  - **`AUD-02-03` (Zero-Alloc Hot Path)**:
    - Em `ProceduralGrip.cs`, `SetCurl` modificado para aplicar rotações diretamente em `finger.Base`, `Mid` e `Tip`, eliminando 10 alocações de `IEnumerator` por frame no `LateUpdate()`.
  - **`AUD-02-04` & `AUD-02-05` (Vaulting e CPU)**:
    - Em `PlayerLadderController.cs`, `OverrideVaultObstacleDistance` isolado com `try / finally` exclusivamente dentro de `TryVaultingFakeForwardInput()`, removendo ativação contínua em `Init()` e `OnDestroy()`.
    - Cache do fator de peso `cachedInventoryWeightFactor` no `Init()`, eliminando chamadas recursivas a `InventoryController.TotalWeight()` a cada frame em `Update()`.
  - **`AUD-02-07` & Modernização FIKA Modded**:
    - Em `FikaHandler.cs`, proteção contra `InvalidOperationException` em `AllPlayersEverExisted` via `try / catch`.
    - Substituída Reflection sobre `_packetProcessor` pelo método oficial `manager.UnregisterPacket<T>()` nativo do FIKA modded v2.3.11.
  - **Versionamento SemVer (Gemini)**:
    - `tarkin.ladders.bep`: `1.0.6` $\rightarrow$ `1.0.7` (`Plugin.cs` e `.csproj`).
    - `tarkin.ladders.fika`: `1.1.2` $\rightarrow$ `1.1.3` (`Plugin.cs`, `.csproj` e dependência `com.tarkin.ladders` atualizada para `"1.0.7"`).
  - **Build & Compilação**:
    - Compilação da Solution em `Release` com **0 erros e 0 avisos** (isolamento estrito preservado).
- **Code Review Crítico (`/code-review`)**:
  - Relatório formal gerado em `docs/relatorio-code-review-02.md`: **0 Bloqueadores**, **0 Fortes**, **0 Médios**, **0 Menores** — **Aprovado para Produção**.

---

## 2026-09-03 (GMT-3) — Sessão 3: Fix do Bug de "Busy Hands" na Primeira Subida da Raid (CR-01-01 a CR-01-03)

- **Correção da Dessincronização da FSM de Mãos (`/code-mod`)**:
  - **`CR-01-01` (Prevenção no Frame Zero & Transição)**:
    - No `Init()`, solta gatilho residual (`SetTriggerPressed(false)`), executa `player.HideWeapon()` e dispara imediatamente `player.FastForwardCurrentOperations()`.
    - No `Transition()`, garante avanço prévio antes de aplicar o `ApproachState` no `MovementContext`, prevenindo que a sobreposição de animators engula o evento de animação de coldre da arma na primeira subida (cold cache).
    - Watchdogs com teto de 0.5s nos loops assíncronos `while (player.HandsController.IsInInteraction())` e `while (!player.HandsIsEmpty)` com fallback via `FastForwardCurrentOperations()`.
  - **`CR-01-02` (Restauração Resiliente)**:
    - Em `RestoreWeaponWhenReady`, caso o controlador ainda acuse interação ou não seja `EmptyHandsController` após a saída da escada, força `FastForwardCurrentOperations()` antes de chamar `TrySetLastEquippedWeapon()`.
    - Callback assíncrono com checagem de sobrevivência (`player.HealthController.IsAlive`) e retry defensivo.
  - **`CR-01-03` (Higiene de Logs)**:
    - Logs informativos e de depuração migrados para `Plugin.Logger.LogDebug` e `LogWarning`.
  - **Versionamento SemVer (Gemini)**:
    - `tarkin.ladders.bep`: `1.0.5` $\rightarrow$ `1.0.6` (`Plugin.cs` e `.csproj`).
    - `tarkin.ladders.fika`: `1.1.1` $\rightarrow$ `1.1.2` (`Plugin.cs`, `.csproj` e BepInDependency).
  - **Build & Compilação**:
    - Build da solução `ladders.sln` em `Release` com **0 erros e 0 avisos** (isolamento preservado em `bin/Release/`).

---

## 2026-08-31 (GMT-3) — Sessão 2: Unificação do FikaSync, Resolução dos Achados AUD-01 a AUD-09 e Fix Definitivo de Hands Busy

- **Unificação FikaSync no `ladders.fika` & Resolução da Auditoria (`/code-mod`)**:
  - Incorporado todo o código do mod externo `TRL-FikaSync-ClimbableLadders` diretamente no módulo `ladders.fika`, tornando o mod externo desnecessário.
  - **`AUD-01-01` (Memory Leak)**: `MainPlayerLadderControllerTracker` descartado síncrono em `OnProceduralBodyDestroy` e auto-removido da lista de trackers com lock thread-safe.
  - **`AUD-01-02` (Glitch 3ª Pessoa)**: `ObservedPlayerLadderController` atualizado com `player.HideWeapon()` no `Init()`, `player.RevealWeapon()` condicional no `OnDestroy()`, `[DefaultExecutionOrder(100)]` e interpolação rápida `SmoothTime = 0.08f`.
  - **`AUD-01-03` (Concorrência)**: `Patch_Physical` isolado exclusivamente para a instância `MainPlayer.Physical`.
  - **`AUD-01-04` (Heap Estático)**: `Ladder.TryIdentifySurfaceSound` com bloco `finally { overlapCols[0] = null; }`.
  - **`AUD-01-05` (Reflection)**: `_packetProcessor` em cache estático com lazy init em `FikaHandler`.
  - **`AUD-01-06` (PhysX Hot Path)**: Gating de altura `currentHeight < 1.0f` no raycast de descida em `PlayerLadderController.TryExit`.
  - **`AUD-01-07` & `AUD-01-08` (Limpeza)**: Removido `return;` inalcançável em `Patch_VaultingComponent` e método órfão `TestSinAnimation` em `ProceduralGrip`.
  - **`AUD-01-09` & Diagnóstico Forense de Hands Busy**: Investigado o erro `Default Inventory is currently being modified` do Fika Server. Blindada a coroutine `RestoreWeaponWhenReady` para aguardar a confirmação do desarmamento no servidor (`HandsIsEmpty == true`), término de vaulting, liberação de interações e 1 frame de ACK antes de chamar `TrySetLastEquippedWeapon()`.
  - **Identificação de Rede**: Pacotes `LadderStatePacket` e `BarAnglePacket` migrados para `FikaPlayer.NetId` e resolução em 3 camadas (`CoopHandler.Players` $\rightarrow$ `AllAlivePlayersList` $\rightarrow$ `AllPlayersEverExisted`).
- **Revisão Crítica de Código (`/code-review`)**:
  - Aprovado com **0 bloqueadores** e **0 riscos fortes**.
  - Todos os 3 projetos compilados em `Release` com **0 erros e 0 avisos**.

---

## 2026-08-30 (GMT-3) — Sessão 1: Documentação Modular e Auditoria Técnica

- **Documentação Modular (`/document-mod`)**:
  - Criada a suíte documental completa em `docs/`:
    - `01-visao-geral-e-arquitetura.md` — Visão geral da arquitetura de escadas escaláveis e pipeline do mod.
    - `02-controlador-de-jogador-e-maquina-de-estados.md` — `PlayerLadderController`, máquina de estados (Mounting, Climbing, Sliding, Dismounting) e custos de stamina/fadiga.
    - `03-cinematica-inversa-e-animacao-procedural.md` — Algoritmos de IK (FinalIK), posicionamento de pés e mãos em degraus (`ProceduralGrip`).
    - `04-infraestrutura-de-cenas-e-ferramentas-de-edicao.md` — Detecção de escadas por colisor/tag, ferramentas de debug e spawn de escadas em mapas.
    - `05-patches-harmony-e-integracao-com-eft.md` — Patches de física (`MovementContext`), transição de vaulting e bloqueio de disparo durante escalada.
    - `06-suporte-multiplayer-coop-fika.md` — Sincronização em rede Fika, replicação de estado de subida e animação de clones observados (`ObservedPlayerLadderController`).
    - `README.md` — Índice central dos artigos técnicos.
- **Auditoria de Código (`/audit-mod-code`)**:
  - Relatório registrado em `docs/relatorio-auditoria-codigo-01.md`.
  - Mapeadas melhorias de zero-allocation em hot paths e segurança de cancelamento de subida.
