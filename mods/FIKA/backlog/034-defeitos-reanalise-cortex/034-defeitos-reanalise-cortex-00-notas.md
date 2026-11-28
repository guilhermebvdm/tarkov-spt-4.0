---
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.
title: FIKA — 034 — Defeitos achados na reanálise do Cortex
date: 2026-11-06
authors: [Saraiva, Claude]
status: notas (cresce a cada bloco do FIKA na reanálise do TRL-Cortex)
fork: modded-V4-teste-sync (2.10.6, instalado em E:\Tarkov Red Line)
---

# 034 — Defeitos achados na reanálise do Cortex

> Origem: bloco 8 da reanálise do TRL-Cortex (`mods/TRL-Cortex/docs/FIKA/`). Cada defeito cita o bloco onde foi achado. Nada foi alterado no código: as correções ficam para a sessão do fork.

## 1. Seis patches do fork ligados duas vezes (F01) — confirmado no log

**Onde:** `modded-V4-teste-sync/Fika-Plugin/Fika.Core/FikaPlugin.cs`, método `EnableModulePatches`. O mesmo vale para o `modded-V4`.

**O que acontece.** O `PatchManager` é criado em modo automático (`new(this, true)`). Nesse modo, `EnablePatches()` liga toda classe que herda de `ModulePatch`, não é abstrata e não tem `[IgnoreAutoPatch]`. Isso vale também para classes aninhadas, porque a busca usa `Assembly.GetTypes()`. Conferido na DLL `spt-reflection` instalada. Logo depois, o fork chama `EnablePatch(new ...)` à mão para:

- `InOutHandsProcessTimestampPatch.CaptureMovedItemOnRemove`
- `InOutHandsProcessTimestampPatch.RecordBeginSucceed`
- `SplitOperationDescriptorPatch`
- `MoveOperationOrphanSyncPatch`
- `SplitOperationOrphanSyncPatch`
- `HandsBookkeepingTimestampPatch.RecordHandsBookkeepingEvent`

O comentário `ref: CR-01-01` supõe que as aninhadas não seriam achadas, e a suposição está errada. O Harmony não recusa repetição (`PatchInfo.Add` só concatena), então cada prefix e postfix roda duas vezes.

**Prova.** `E:\Tarkov Red Line\BepInEx\LogOutput.log` (2026-11-03, 2.10.6): cada um dos seis aparece em "Enabled patch" antes e depois de "Fika.Core PatchManager Enabled 128 patches" (linhas 254–256, 297–299 e 304–309).

**Efeito.**
- `MoveOperationOrphanSyncPatch` e `SplitOperationOrphanSyncPatch` chamam `BroadcastOrphanedContainerSync` duas vezes por movimento em container órfão (bolsa largada no chão). O convidado recebe dois pacotes.
- ⚠️ Hipótese não medida: pode ter relação com o item visto na mochila e no chão (032 e 033).
- O caminho também roda no host quando um bot mexe numa bolsa no chão.

**Correção provável:** remover as chamadas manuais, já que o modo automático cobre as seis. A outra saída é marcar as seis com `[IgnoreAutoPatch]` e manter o registro manual, que deixa a ordem explícita. Depois, conferir no log que cada uma aparece uma vez só.

**Cuidado.** `RecordHandsBookkeepingEvent` tem alvo resolvido por predicado e pode dar nulo. No modo automático, o erro é capturado pelo `try/catch` do `PatchManager` ("Failed to init"), e o resto do plugin segue normal.

## 2. Defeitos do FIKA original (para saber, não necessariamente corrigir)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 2a | `UnsubscribeEvent` cria um lambda novo e tenta removê-lo, então nada sai. | `Modding/FikaEventDispatcher.cs:54` | Inscrições se acumulam e prendem objetos. Qualquer mod que se inscreva por raid vaza. |
| 2b | `DispatchEvent` chama os inscritos sem `try/catch`. | `Modding/FikaEventDispatcher.cs:28` | Exceção de um mod tira o evento dos outros e sobe no início ou no fim da raid. |
| 2c | `ShowBrokenLimbs` usa a variável `failed` como valor padrão. | `FikaConfig.cs:489` | Só de tela. |
| 2d | `QuestingBotsLoaded` e `SAINLoaded` são marcados e nunca lidos. | `Main/Utils/FikaModHandler.cs:27` | Código morto. |
| 2e | (F02) No `CoopGame.Stop`, o laço que devolve os personagens ao pool relança o erro (`throw;`). **Já é o item 008** (aberto em 2026-09-11, reproduzido em raid real); acrescentei lá o laço do `StopFromCancel`, que nem tem `try/catch`. | `Main/GameMode/CoopGame.cs:797` | Tela preta para a sala inteira se o `Dispose` de um personagem falhar. |
| 2f | (F02) `IsBarbedWireTrap` e `IsTrapDoorTrap` nunca são chamados. | `Main/GameMode/HostGameController.cs:1096` | Código morto. |

## 3. Caixa fixa do mapa conta como "container órfão" (achado em 2026-11-06, investigando relato de crash)

**Onde:** `modded-V4-teste-sync/.../InventoryPatches/InventoryPatchDiagnostics.cs`, método `ResolveOwner`.

**O que acontece.** A regra marca como órfão todo container cuja raiz não é o inventário de um jogador da sala e que não é corpo. Uma caixa fixa do mapa (caixote, baú, tonel) cai nessa regra, embora o item 018 só tratasse de bolsa largada no chão. Assim, no host, toda operação de mover ou dividir feita por um convidado com origem ou destino numa caixa do mapa passa por `BroadcastOrphanedContainerSync`. Isso serializa a caixa inteira e envia para os outros. Descarregar um carregador que está na caixa gera uma operação dessas a cada passo, e com o §1 o envio sai duas vezes.

**No convidado, o pacote é descartado.** `OnOrphanedContainerSyncPacketReceived` (`FikaClient.Callbacks.cs`) só procura `LootItem`, e a caixa do mapa não é `LootItem`. O custo fica todo no host e na rede, sem efeito visível.

**Relação com crash:** nenhuma provada. Não explica um congelamento seguido de fechamento: é trabalho desperdiçado, não laço nem recursão. Ver o relato abaixo.

**Correção provável:** restringir `ResolveOwner` a raízes que existem como `LootItem` no `GameWorld.LootList` (item solto), excluindo contêineres fixos do mapa.

**Relato de jogadores (2026-11-06), sem causa ainda.** Descarregar carregador dentro de caixa do mapa congela e fecha o jogo. Mexem nesse caminho: o FIKA (trava de item do 023 e as regras acima), o jogo (`Player.PlayerInventoryController.Class1207`), o Continuous Load Ammo 1.2.1, o LoadAmmoAnim 1.8.19 (velocidade), o UIFixes e o TRL-StancesAndMobility. No servidor, `fastLoad` e `instantLoad` estão `false`, então a descarga é a do jogo, e não a `CustomAmmoUnloader` do FIKA. Falta: log do crash e um teste de isolamento.

**Conferido no código (2026-11-06): nenhum dos seis tem, no caminho da descarga, laço sem espera, recursão ou espera bloqueante.**

| Suspeito | O que faz na descarga | Veredito |
|---|---|---|
| Jogo, `Class1207` (`EFT/Player.cs:519`) | Uma bala por vez, com `Task.Delay` entre elas e espera pela confirmação de cada operação. Só descarrega para o equipamento do jogador. | Sem defeito. Um `SetResult` chamado duas vezes lançaria erro, sem travar. |
| Continuous Load Ammo 1.2.1 (`modded-V2`) | O postfix em `Class1207.Start` captura o erro. `IsAtReachablePlace` sobe a árvore até a raiz e termina. Caixa do mapa dá "fora de alcance" e a descarga para quando o inventário fecha. | Sem suspeita. |
| LoadAmmoAnim 1.8.19 (`modded-V2`) | Na descarga, só troca a espera por bala (`Class1207UnloadDelayPatch`, mínimo de 1 ms). | Sem suspeita. |
| UIFixes 5.3.34 | O laço perigoso (`RepeatUntilFull`, `MultiSelect.cs:672`) só é usado para carregar. `UnloadScavTransferPatch` só age na tela de scav. | Sem suspeita. |
| TRL-StancesAndMobility 2.29.1 | `ActionStanceUnloadMagPatch` age ao tirar o carregador da arma, não ao tirar balas do carregador. | Fora do caminho. |
| FIKA 023 (trava de item) | Com `fastLoad: false`, só envia o aviso de rede. Quem recebe chama `TraderControllerClass.method_19` na caixa, que faz a contabilidade da trava sem recursão. | Sem suspeita. |

Hipótese restante, não provada: crash nativo da Unity ou de outro mod fora desta lista. Só o `Player.log` e a pasta `Crashes` dizem qual.

## 4. Defeitos do F03 (bots no host) — FIKA original, também presentes no fork

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 4a | A operação de inventário do bot é enviada aos convidados **antes** de o host conferir se vale (`vmethod_0` vem depois). O inventário do jogador do host faz na ordem certa: confere e depois envia. | `Main/BotClasses/BotInventoryController.cs:71` (envio) e `:105` (conferência) | Se o host recusa, o convidado aplica uma operação que não aconteceu, e o inventário do bot fica diferente nas duas máquinas. ⚠️ Hipótese não medida: candidata a explicar item visto em dois lugares (032 e 033). |
| 4b | Se a criação do personagem observado falha (`SpawnObservedPlayer` devolve nulo), `SpawnPlayer` continua com nulo. | `Main/Components/CoopHandler.cs:342` e `:357` | Erro de nulo. O número de rede fica preso em `_queuedPlayers` (`:370` nunca roda), e `CheckIds` nunca o aponta como faltando: o personagem nunca é recriado. |
| 4c | A saída antecipada por falta de modelo também não tira o número da fila. | `Main/Components/CoopHandler.cs:316` | Mesmo efeito do 4b. |
| 4d | A espera de `AddClientToBotEnemies` usa `&&` onde parece pedir `\|\|`. | `Main/Components/CoopHandler.cs:538` | Pode seguir antes de o controlador de bots estar ligado. A espera seguinte (`BotSpawner`) segura parte do caso. Sem prova de efeito. |
| 4e | `BotDifficulties.CoreSettings` registra no log a cada leitura. | `Main/Custom/BotDifficulties.cs:15` | Só polui o log. |
| 4f | Variável `areAllDead` calculada e não usada. | `Main/Components/CoopHandler.cs:169` | Código morto. |

Correção provável do 4a: enviar só depois de `vmethod_0` aprovar, como o `HostInventoryController.RunHostOperation` já faz. Do 4b e 4c: tirar o número da fila em todo caminho de saída (`try/finally`) e não seguir com nulo.

## 5. Defeitos do F04 (jogador no host e armadura) — FIKA original, também presentes no fork

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 5a | **Cache de armadura não é refeito ao trocar placa dentro do colete.** `FikaPlayer_OnItemAddedOrRemoved_Transpiler` apaga as instruções 83–107 de `Player.OnItemAddedOrRemoved`. Conferido no IL da DLL instalada: é o bloco que chama `RecalculateEquipmentParams` (`Assembly-CSharp/EFT/Player.cs:29248`) quando entra ou sai peça com armadura abaixo de slot de armadura. O cache do FIKA (`_preAllocatedArmorComponents`) só é refeito quando muda o item do **slot** (`ReactiveContainedItem`). O cálculo de dano do FIKA (`Player_ProceedDamageThroughArmor_Patch`) usa só esse cache. | `Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:27`; `Main/Players/FikaPlayer.cs:566` e `:575` | Placa antiga segue protegendo e a nova não conta até trocar o colete ou reentrar. Parâmetros de equipamento (penalidade) também não são refeitos. Vale para jogador e bot. ⚠️ Provado no código e no IL, **sem teste em jogo**. Teste: tirar a placa do colete vestido e levar tiro no peito. |
| 5b | O patch de `LocalPlayer.OnDead` (corpo trocado por chamada direta a `Player.OnDead`) pula, para bot, `DisableCullingOnDead` além da dogtag. | `Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:27`; jogo em `Assembly-CSharp/EFT/LocalPlayer.cs:224` | Possível efeito visual no corpo de bot fora da tela. Sem prova de sintoma. |
| 5c | Seis transpiladores cortam instruções por posição fixa (`RemoveRange` com índice). | `Main/Patches/ArmorSystem/*_Transpiler.cs` | Quebra calada em atualização do jogo. Só para saber. |

Correção provável do 5a: em vez de apagar o bloco, refazer o cache do FIKA (`RecalculateEquippedArmorComponents`) quando o item adicionado ou removido tiver `ArmorComponent` e estiver abaixo de um slot de armadura. Ou seja, manter a condição do jogo e trocar só a ação.

## 6. Achados do F05a (personagem observado)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 6a | O histórico de instantâneos não detecta salto grande de posição. O teleporte de um personagem vira interpolação entre o ponto velho e o novo. O pacote `ClearSnapshotterPacket` só é usado na reconexão. | `Main/Players/ObservedPlayer.cs:874` (`GetInterpolationIndices`); envio em `Main/GameMode/CoopGame.cs:442` | Bot ou jogador teleportado desliza até o destino em cerca de 50 ms, a 20 envios por segundo, atravessando paredes. Original, também no fork. |
| 6b | **Só no fork:** `ClearSnapshotterPacket` ganhou `Position` e `Rotation` (para `ForceTeleport`) sem mudar de nome. | `modded-V4-teste-sync/.../Networking/Packets/Communication/ClearSnapshotterPacket.cs` | Regra AP-11: mudar formato exige renomear o tipo (`V2`). Com todos no mesmo fork, sem efeito. Com par desatualizado, quebra a fila de pacotes daquele frame. |

Correção provável do 6a: no lado que recebe, se a distância entre dois instantâneos seguidos passar de um limite, por exemplo 5 m em um intervalo, pular direto em vez de interpolar. Ou mandar o `ClearSnapshotterPacket` do fork com posição quando o host teleportar um bot. Nota de errata: no F04 eu disse que o tiro de bot em convidado era decidido no convidado. É decidido no host (F05a §5).

## 7. Achado do F06 (convidado e controladores de mão)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 7a | `FikaClientFirearmController.ReloadMag` retorna sem chamar `callback.Fail` quando `CanStartReload()` é falso (e no fogo cego). O jogo chama `callback?.Fail("Cant StartReload")` nesse caso (`Assembly-CSharp/EFT/Player.cs:13942`). O FIKA também não chama `RemoveLeftHandItem(3f)` (`Player.cs:13932`). | `Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:374` | Quem pediu a recarga nunca recebe resposta. Vale para o jogador e para o bot (`BotFirearmController` herda). ⚠️ Sem prova de sintoma: não medi se o cérebro do bot fica preso esperando. |

Correção provável: chamar `callback?.Fail(...)` quando `CanStartReload()` falhar e manter o `RemoveLeftHandItem(3f)`, como o jogo faz.

## 8. Achados do F07 (rede)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 8a | Erro num pacote perde todos os outros eventos de rede do frame e o resto do `Update` do gerente. A biblioteca solta a fila antes de processar e nada protege o tratamento. Tipo de pacote desconhecido também lança erro. | `Networking/LiteNetLib/LiteNetManager.cs:1432` e `:1439`; `Networking/LiteNetLib/Utils/NetPacketProcessor.cs:88` | Original. **O fork já protege** os pacotes comuns nos dois lados e a posição e o BTR no convidado (AUD-01-02). **Falta no fork:** a posição recebida pelo host (`OnNetworkReceive`, ramo `PlayerState`, em `FikaServer.cs` do fork), que também é repassada crua aos convidados antes de ser lida. |
| 8b | Operação de inventário para personagem que o convidado ainda não criou é descartada em silêncio. | `Networking/FikaClient.Callbacks.cs:885` | Original. **O fork já corrige** (item 016, fila de até 64 por personagem). Vale também para bot recém-nascido. |
| 8c | Todo envio usa o canal 0, embora dois canais sejam declarados. Um pacote confiável perdido segura tiro, porta, inventário e vida que vêm atrás, para aquele convidado. | `Networking/LiteNetLib/LiteNetPeer.cs:633`; `Networking/FikaServer.cs:160` | Original e fork. Escolha de projeto: só para saber. Separar tiro (canal 1) do resto seria uma melhoria possível, mas mexe no protocolo e exige todos com a mesma versão. |
| 8d | Queda por tempo esgotado usa `MyPlayer` sem conferir nulo. | `Networking/FikaClient.cs:559` | Original e fork. Se a conexão cai antes de o jogador existir, o erro sai dentro do processamento da rede (ver 8a). |

Correção provável do resto do 8a no fork: envolver o ramo `PlayerState` do host num `try/catch`, como o `TryHandlePlayerState` do convidado, e só repassar depois de ler com sucesso.

## 9. Achados do F08 (pacotes do jogador e da arma)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 9a | A compactação de inteiro num byte corta a parte quebrada na ida e na volta, e devolve um a menos para quase todo valor (de 0 a 16: 1→0, 2→1, …, 15→14; só 0 e 16 voltam certos). Conferido simulando a conta. | `Networking/FikaSerializationExtensions.cs:1076` (`PutPackedInt`) e `:1099` (`GetPackedInt`). Usos: `Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:109` (cano do tiro, 0–16) e `Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:131` (efeito de estimulante, 0–63) | Original e fork. Na cópia, arma de vários canos mostra efeito e cápsula do cano errado, e o efeito de estimulante liga ou desliga o vizinho. Visual. |
| 9b | Gesto feito pela mão (`ShowGesture`) não é enviado. Só o gesto pelo corpo (`vmethod_7` → `OnAnimatedInteraction`) vai. | Nenhum `ShowGesture` no FIKA; jogo em `Assembly-CSharp/EFT/Player.cs:5579` | Original e fork. Gestos de bot do SAIN (e de qualquer mod que use a mão) não aparecem para os convidados. Pode ser escolha do FIKA. |

Correção provável do 9a: arredondar na ida e na volta (`Mathf.RoundToInt`), ou gravar o número direto num byte, já que os dois cabem. Muda o que o pacote significa, não o formato: todos precisam da mesma versão para o valor sair certo, mas uma versão velha não quebra a leitura. Do 9b: sobrescrever `ShowGesture` nos controladores de mão do FIKA e mandar uma interação, como o cliente da BSG faz.

## 10. Nível do headless (achado em 2026-11-08, pergunta do usuário sobre o nível dos bots)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 10a | A média de nível do headless começa a soma em 1 antes de somar os jogadores, e depois divide pelo número de jogadores. | `Fika-Server-CSharp/FikaServer/Services/Headless/HeadlessService.cs:158` (início em 1), `:169` (soma) e `:176` (divisão) | Original e fork. Sozinho no nível 20, o headless vira 21; com dois jogadores, sobe meio nível antes do corte. Como o APBS e o SPT geram os PMCs em volta do nível de quem pede o bot, os bots saem um pouco acima do grupo. Pequeno. |

Correção provável: começar a soma em 0 e manter o mínimo de 1 na divisão.

**Pedido do usuário (2026-11-08):** o nível de referência dos bots deve ser sempre a média da sala.

- **Host com convidados:** média do host e dos convidados. Hoje vale só o nível do host (`PlayerLevel` em `BotController.cs:352` do SPT, usado pelo APBS em `GetRelativePmcBotLevelRange`).
- **Headless:** média só dos convidados, sem o headless. O FIKA já pula o perfil do headless na conta (`HeadlessService.cs:164`); falta só o 10a.
- O "nível da raid" do APBS (scav de jogador e filtros de peças), que hoje é do último a entrar, deveria seguir a mesma média.

**Cuidado de projeto:** no host, não dá para fazer como no headless, que grava a média no próprio perfil. Gravaria no perfil real do jogador. O caminho é trocar o número na hora de gerar o bot, no servidor: o nível de quem pede (`PlayerLevel`) e o `CurrentRaidLevel` do APBS passam a ser a média dos jogadores da partida, que o servidor do FIKA conhece. Precisa de spec própria (servidor, FIKA + APBS); ainda não decidido onde mora (fork do servidor do FIKA ou mod de servidor do TRL).

## 11. Achados do F09 (pacotes do mundo)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 11a | A sincronização da queda do corpo está desligada: o envio, a criação do sincronizador e o tratamento no convidado estão comentados. | `Main/Components/CorpsePositionSyncer.cs:52`; `Main/Players/FikaPlayer.cs:1302`; `Main/Players/ObservedPlayer.cs:1113`; `Networking/FikaClient.Callbacks.cs:269` | Original e fork. Cada máquina simula a queda com o mesmo empurrão, e o corpo pode parar em lugar um pouco diferente (escada, desnível). Escolha do FIKA: só para saber. |
| 11b | **Só no fork:** o tipo genérico ganhou o valor 18 (`ItemLockNotifyPacket`), e entraram `PlayerRegistrationPacket` e `OrphanedContainerSyncPacket`. | `Networking/Packets/Generic/EGenericSubPacketType.cs` e os três arquivos novos do fork | Exige todos no mesmo fork. Com um par no original, cada um desses pacotes vira tipo desconhecido e derruba o frame de rede dele (AP-11; o original não tem a proteção do fork, ver 8a). Igual ao 6b. |

Nada a corrigir no 11a se a diferença não incomodar. No 11b, vale registrar no changelog do fork que a versão é lockstep.

## 12. Achados do F10 (mundo, minas, farol)

Todos no original e no fork. Nenhum testado em jogo.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 12a | O atordoamento do campo minado (código do jogo) chama o controle de vida ativo de cada personagem da lista. A cópia não tem esse controle (é `NetworkHealthControllerAbstractClass`), e o jogo devolve nulo. | Jogo: `Assembly-CSharp/EFT.Interactive/Minefield.cs:128` (`DoContusion`), `EFT/Player.cs:25291`; FIKA: `Main/ObservedClasses/ObservedHealthController.cs:13` | Mina pisada por bot ou pelo host (no host), ou pelo próprio convidado (no computador dele), com uma cópia a até 20 m: erro de nulo, e a explosão para no meio da lista. Quem vem depois fica sem dano, e a segunda explosão não acontece. |
| 12b | Mina pisada por convidado: o host calcula e manda pacote, mas o pacote só vale para bot e para o próprio jogador de quem recebe. O host não recebe o próprio pacote. | `Main/Patches/Mines/Minefield_method_2_Patch.cs:31` e `:88` | Bots e o host perto do convidado ficam sem dano. O convidado que pisou leva o dano local e o do pacote: possível dano em dobro. |
| 12c | Mina pisada por bot ou host não fere convidado perto: o golpe chega sem atirador, e a ponte da cópia no host só aceita IA ou o jogador do host. | `Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:62` | Convidado perto sem dano (se o 12a não parar antes). |
| 12d | A carga de dificuldade de bots usa as dificuldades baixadas do servidor sem conferir nulo no laço. | `Main/Patches/BotCacher_Patch.cs:41` (a conferência só existe em `:20`) | Se o download das dificuldades falhou ao abrir, nenhuma configuração de bot carrega. |
| 12e | Zona do Lightkeeper: o aviso de "ferido por" só é ligado no jogador do host. O jogo liga também nos bots permitidos (Rogue, Zryachiy) e nos jogadores com transmissor. | `Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:39` e `:63`; jogo em `EFT.Interactive/LighthouseTraderZone.cs:171` e `:189` | Ferir Rogue na zona não marca agressor; ferir convidado também não. O FIKA tem um "a fazer" no código. Muda o comportamento do Lighthouse em coop. |
| 12f | Ao sair da zona do Lightkeeper, o FIKA põe o aviso de dano de novo (`+=`) em vez de tirar (`-=`, como o jogo). | `Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:109`; jogo em `LighthouseTraderZone.cs:206` | Avisos acumulam no jogador do host a cada saída. |
| 12g | Cada projétil de artilharia se inscreve no relógio do host e nunca sai. | `Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:24` | Custo pequeno e crescente durante o bombardeio. Sem medida. |

Correções prováveis: 12a — conferir `ActiveHealthController` antes do atordoamento (patch no `method_3` do jogo) ou tirar as cópias da conta; 12b/12c — decidir uma regra única (o host calcula para todos e manda pacote também para os próprios bots e para o jogador do host, e o convidado não aplica o código do jogo para si); 12d — conferir nulo no laço; 12e — ligar o aviso como o jogo, inclusive nos bots permitidos, e repassar o estado de agressor ao convidado; 12f — trocar `+=` por `-=`; 12g — tirar a inscrição quando o projétil explode.

## 13. Achados do F11 (serialização)

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 13a | Perfil e descritor de item são comprimidos a partir de `_bufferWriter.Data`, que é o vetor inteiro do buffer (toda a capacidade), e não só os bytes escritos. O `Reset` não apaga o conteúdo. | `Networking/FikaSerializationExtensions.cs:283` (perfil) e `:194` (item); `Networking/LiteNetLib/Utils/NetDataWriter.cs:38` | Original e fork (o fork protegeu o buffer com `try/finally`, item 019, mas segue usando `Data`). O buffer cresce até o maior perfil e não encolhe; cada perfil seguinte é comprimido nesse tamanho, com sobras do anterior. Mais CPU no host e mais banda a cada bot que nasce, corpo e item. Resultado correto. Sem medida. |
| 13b | Serialização polimórfica: tipo fora da lista do jogo não grava nada; tipo sem conversor grava só o byte de tipo; na leitura, tipo sem conversor devolve nulo sem consumir o conteúdo. | `Networking/EFTSerializationExtensions.cs:315` e `:345` | Original e fork. Os bytes seguintes ficam fora do lugar, e o erro pode derrubar o frame de rede (8a). Só com operações de inventário criadas por mods. |

Correção provável do 13a: comprimir só `_bufferWriter.AsReadOnlySpan()` (ou `CopyData()`), com o tamanho certo no cabeçalho. Do 13b: lançar erro na escrita (para não sair pacote torto) ou gravar um marcador de "desconhecido" com o tamanho do conteúdo, para o leitor pular.

## 14. Próximos blocos

Os defeitos achados no F02 em diante entram aqui, na mesma forma.
