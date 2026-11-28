---
title: FIKA — F04 — Jogador no host (FikaPlayer), envio de pacotes e patches do jogador
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (formato profundo)
---

# FIKA — F04 — Jogador no host (FikaPlayer), envio de pacotes e patches do jogador

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F04-lista-arquivos.txt`](F04-lista-arquivos.txt). Inventário: [`F04-inventario-membros.md`](F04-inventario-membros.md) (35 arquivos, 4757 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 (§10).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **O `FikaPlayer` é o personagem "dono" de cada máquina.** É o jogador local de cada computador, e é também a base do bot do FIKA. Quase toda ação dele vira um pacote de rede.
- **O FIKA substitui 36 métodos do personagem do jogo sem chamar a versão original**, e o bot do FIKA mais 10. Entre eles: tiro recebido, troca do que está na mão, início de abrir porta, olhar com o mouse e salto de obstáculo. Um patch de outro mod nesses métodos do jogo **não roda** para personagens do FIKA.
- **Tiro de bot é sempre decidido no host.** Errata de 2026-11-06, feita no F05a: a primeira versão dizia o contrário. O projétil do bot atinge a cópia do convidado no host, e o host manda o dano ao convidado. Na máquina do convidado, o tiro copiado do bot é só visual.
- **Tiro de convidado em bot chega ao host como pacote de dano.** O host aplica o dano pelo caminho do jogo que marca o agressor e avisa o cérebro do bot. O bot sabe quem atirou nele.
- **Porta:** o bot do jogo abre porta sem chave e manda só o aviso de "executar". O número da chave vai junto quando a interação usa chave.
- **Corpo:** na morte, o host manda o equipamento inteiro serializado. O corpo que o convidado saqueia é o retrato do inventário do host naquela hora.
- **Armadura:** o FIKA troca o cálculo do jogo por um próprio, com as peças guardadas em cache. ⚠️ O cache só é refeito quando muda o item do slot de armadura. Trocar só a placa do colete pode deixar o cache velho. Está provado no código, sem teste em jogo.
- **Gestos e fala vão para a rede**, menos uma lista de animações bloqueadas: visão noturna, viseira, largar mochila e bipé.

## 2. Respostas às perguntas do bloco

1. **Quais ações do jogador e do bot o host manda pela rede?** §3.
2. **Patch em método virtual deixa de ver o convidado?** ← O3-C5. Deixa de ver todo personagem do FIKA quando o FIKA substitui o método sem chamar o original. §4.
3. **Como a interação com porta é enviada, com o id da chave?** ← Q05. §5.
4. **De onde vêm o agressor e o dano do tiro de convidado em bot?** ← F3-C8. §6.

## 3. O personagem do FIKA e o que ele envia — `FikaPlayer`

`FikaPlayer` (`FikaPlayer.cs:49`) herda o jogador local do jogo. `Create` (`FikaPlayer.cs:161`) monta:

- O inventário do host (`HostInventoryController`, `FikaPlayer.cs:182`) ou do convidado (`ClientInventoryController`, `FikaPlayer.cs:183`).
- As quests, compartilhadas ou não (`ClientSharedQuestController`, `FikaPlayer.cs:199`).
- O emissor do host (`ServerPacketSender`, `FikaPlayer.cs:216`) ou do convidado (`ClientPacketSender`, `FikaPlayer.cs:220`).

Também fixa a velocidade de cirurgia em 5 (`SurgerySpeed`, `FikaPlayer.cs:232`).

**Posição.** Os emissores mandam o estado do jogador a cada `1 / SendRate` segundo:

- no host, `Update` (`ServerPacketSender.cs:91`) chama `SendPlayerState` (`ServerPacketSender.cs:101`);
- no convidado, faz o mesmo `Update` (`ClientPacketSender.cs:80`).

O emissor do host nasce desligado (`enabled`, `ServerPacketSender.cs:61`) até `Init` (`ServerPacketSender.cs:70`). Na morte, o envio de estado para (`SendState`, `FikaPlayer.cs:1579`).

**Ações enviadas.** Cada uma vira um subpacote do pacote comum do jogador:

| Ação | Onde |
|---|---|
| Largar o que está na mão | `DropPacket` (`FikaPlayer.cs:1050`) |
| Abrir e fechar inventário | `InventoryChangedPacket` (`FikaPlayer.cs:1245`) |
| Lanterna do capacete e da arma | `SendHeadlightsPacket` (`FikaPlayer.cs:1249`), `SendWeaponLightPacket` (`FikaPlayer.cs:1261`) |
| Fala | `OnPhraseTold` (`FikaPlayer.cs:1284`) |
| Arma fixa | `StationaryPacket` (`FikaPlayer.cs:1330`) |
| Porta, início e execução | `vmethod_0` (`FikaPlayer.cs:1350`), `vmethod_1` (`FikaPlayer.cs:1361`) |
| Gestos e animações | `InteractionPacket` (`FikaPlayer.cs:1385`) |
| Apoiar a arma | `OnMounting` (`FikaPlayer.cs:1400`) |
| Desarmar arame | `DisarmTripwire` (`FikaPlayer.cs:1469`) |
| Fechar container | `ContainerInteractionPacket` (`FikaPlayer.cs:2101`) |
| Saltar obstáculo | `VaultPacket` (`FikaPlayer.cs:2027`) |
| Caído e de pé, no reviver | `DownedSyncPacket` (`FikaPlayer.cs:681`) |
| Durabilidade de armadura | `ArmorDamagePacket` (`FikaPlayer.cs:1833`) |
| Corpo, na morte | `SetupCorpseSyncPacket` (`FikaPlayer.cs:1497`) |

**Gestos bloqueados.** `OnAnimatedInteraction` (`FikaPlayer.cs:1380`) não envia o que está em `BlockedInteractions` (`FikaPlayer.cs:1382`): ligar e desligar a visão noturna e a viseira, largar mochila e bipé. ⚠️ Para o Cortex: a animação de bot pondo visão noturna não chega ao convidado por aqui. Se o estado do equipamento chega por outro pacote fica para o F08.

**Trânsito, BTR e eventos.** No convidado, `vmethod_3` (`FikaPlayer.cs:1426`), `vmethod_2` (`FikaPlayer.cs:1670`) e `vmethod_5` (`FikaPlayer.cs:1473`) pedem ao host. No host, executam direto.

**Grupo.** `SetupMainPlayer` (`FikaPlayer.cs:1687`) põe todo humano no grupo "Fika" (`GroupId`, `FikaPlayer.cs:1689`).

## 4. Métodos que o FIKA substitui sem chamar o jogo

Contagem feita por script: o corpo de cada `override` foi lido procurando a chamada `base.<mesmo nome>`. São 36 no `FikaPlayer` e 10 no `FikaBot`. **Patch Harmony no método do jogo não roda para esses personagens**, porque a versão do FIKA nunca chama a do jogo. Patch no próprio método do FIKA roda, mas outros mods não sabem que ele existe.

**Os que importam para a IA:**

- **Tiro recebido.** `ApplyShot` (`FikaPlayer.cs:784`) e o do bot (`FikaBot.cs:211`). Patch em `Player.ApplyShot` não vê tiro em humano nem em bot do FIKA.
- **Troca do que está na mão.** As dez versões de `Proceed` (a primeira em `FikaPlayer.cs:835`) e a do bot (`FikaBot.cs:277`). Patch em `Player.Proceed` não vê troca de arma.
- **Início de abrir porta.** `vmethod_0` (`FikaPlayer.cs:1350`) manda o pacote e vai direto ao estado de porta (`StartDoorInteraction`, `FikaPlayer.cs:1356`).
- **Olhar com o mouse.** `MouseLook` (`FikaPlayer.cs:1079`).
- **Conferência de armadura.** `SetShotStatus` (`FikaPlayer.cs:1945`), `ApplyExplosionDamageToArmor` (`FikaPlayer.cs:1802`) e `OnArmorPointsChanged` (`FikaPlayer.cs:1828`).
- **Salto de obstáculo.** `OnVaulting` (`FikaPlayer.cs:2024`) só envia, e no bot não faz nada (`FikaBot.cs:113`).
- **Outros:** `OnAnimatedInteraction`, `OnMounting`, `HealthControllerUpdate`, `UpdateTriggerColliderSearcher`, `TryInteractionCallback`, os de trânsito e evento, os de lanterna, notificação, efeito colateral e criação do movimento.

**Os que chamam o jogo**, e onde um patch funciona: `ApplyDamageInfo` (`FikaPlayer.cs:767`), `vmethod_1` (`FikaPlayer.cs:1361`), `OnDead` (`FikaPlayer.cs:1559`), `OnBeenKilledByAggressor` (`FikaPlayer.cs:1055`), `OnPhraseTold` (`FikaPlayer.cs:1284`), `DropCurrentController` (`FikaPlayer.cs:1047`), `OperateStationaryWeapon` (`FikaPlayer.cs:1313`) e `vmethod_4` (`FikaPlayer.cs:1449`).

**Patches do FIKA que esvaziam métodos do jogo.** Valem para todo personagem:

- `Player_ManageAggressor_Patch` (`Player_ManageAggressor_Patch.cs:13`) troca o corpo de `LocalPlayer.ManageAggressor` por uma chamada direta ao de `Player` (`ManageAggressor`, `Player_ManageAggressor_Patch.cs:28`). Pula a dogtag de bot (`ManageAggressor`, `LocalPlayer.cs:231`).
- `Player_OnDead_Patch` (`Player_OnDead_Patch.cs:13`) faz o mesmo com `LocalPlayer.OnDead`. Além da dogtag (`SetDogtagInfo`, `LocalPlayer.cs:226`), pula para o bot a chamada que desliga o "esconder modelo" na morte (`DisableCullingOnDead`, `LocalPlayer.cs:224`). ⚠️ Pode ser efeito sem querer. Sem prova de sintoma.
- `Player_SetDogtagInfo_Patch` (`Player_SetDogtagInfo_Patch.cs:13`) faz `SetDogtagInfo` retornar na hora (`Ret`, `Player_SetDogtagInfo_Patch.cs:26`). A dogtag é montada pelo FIKA no corpo (`GenerateDogtagDetails`, `FikaPlayer.cs:1507`).
- `Player_ProceedDamageThroughArmor_Patch` (`Player_ProceedDamageThroughArmor_Patch.cs:14`) troca o cálculo de dano pela armadura (§7).

**Para o Cortex:** escutar evento ou patchear ponto de roteamento do cérebro, nunca esses métodos do personagem. Para saber que o bot levou tiro, o ponto certo é o aviso do jogo dentro de `ApplyDamageInfo` (§6).

## 5. Porta e chave

**Jogador.** `vmethod_0` (`FikaPlayer.cs:1350`) manda o início da interação, com o número da chave se for uma interação de chave (`KeyInteractionResultClass`, `FikaPlayer.cs:1354`). `vmethod_1` (`FikaPlayer.cs:1361`) chama o jogo e manda a execução (`KeyInteractionResultClass`, `FikaPlayer.cs:1368`), exceto em porta marcada como só local (`ForceLocalInteraction`, `FikaPlayer.cs:1364`).

**Bot do jogo.** `Interact` (`BotDoorOpener.cs:534`):

1. Monta uma interação simples, sem chave (`InteractionResult`, `BotDoorOpener.cs:564`).
2. Vai direto ao estado de porta (`StartDoorInteraction`, `BotDoorOpener.cs:565`), sem passar por `vmethod_0`.

Para o bot, então, o pacote de início nunca sai. A execução sai, porque o estado de porta chega a `Player.vmethod_1`: pelo il-index, o caminho é `DoorInteractionStateClass.ExecuteInteraction` → `MovementContext.ExecuteInteraction` → `vmethod_1`. SAIN e ORBIT chamam `vmethod_0` e `vmethod_1` diretamente (il-index).

**Resposta à Q05:**

- A chave vai como número do item.
- O bot do jogo nunca usa chave.
- Se o Cortex abrir porta trancada com chave do inventário do bot, o número da chave vai no pacote. Essa chave existe no convidado, porque o inventário do bot é replicado (F3-C4).
- Se o Cortex abrir sem chave, por chance, vai sem número.

Como o convidado aplica cada caso, com a animação, fica para o F09.

## 6. Dano pela rede — `HandleDamagePacket` e `ApplyShot`

**Quem calcula o tiro.** No personagem local de cada máquina, `ApplyShot` (`FikaPlayer.cs:784`) só aplica dano em dois casos:

- tiro de atirador de elite e mina (`Landmine`, `FikaPlayer.cs:786`);
- tiro de IA (`IsAI`, `FikaPlayer.cs:791`).

Nos outros casos, não aplica nada. Para o tiro aceito, `SimulatedApplyShot` (`FikaPlayer.cs:803`) faz a armadura, o dano e a reação.

Na prática (errata de 2026-11-06, conferida no F05a):

- **"Tiro de IA" só existe no host.** Só o bot do host se marca como IA (`IsAI`, `FikaBot.cs:85`). A cópia do bot no convidado não se marca, e o `IsAI` do jogo vem dessa marca (`IsAI`, `Player.cs:25135`). No convidado, o tiro copiado do bot cai no caso "não aplica nada".
- **Bot atirando no jogador do host:** o host calcula aqui.
- **Bot atirando em convidado:** o projétil atinge a cópia do convidado no host, e a ponte do host calcula e manda o dano (F05a §5).
- **Convidado atirando em bot:** o convidado calcula na cópia do bot e manda o pacote ao host (F05a §5).

**Aplicação do pacote.** `HandleDamagePacket` (`FikaPlayer.cs:1838`):

1. Monta o golpe a partir do pacote.
2. Acha o atirador pelo perfil (`GetAlivePlayerBridgeByProfileID`, `FikaPlayer.cs:1866`) e respeita o fogo amigo desligado (`FriendlyFire`, `FikaPlayer.cs:1871`).
3. Faz a reação (`ShotReactions`, `FikaPlayer.cs:1893`), o dano (`ReceiveDamage`, `FikaPlayer.cs:1894`) e chama o `ApplyDamageInfo` do jogo (`ApplyDamageInfo`, `FikaPlayer.cs:1895`).

**O que o jogo faz em `ApplyDamageInfo`** (`Player.cs:30463`):

- marca o agressor (`LastAggressor`, `Player.cs:30476`);
- trata o agressor (`ManageAggressor`, `Player.cs:30492`);
- avisa quem escuta o golpe (`BeingHitAction`, `Player.cs:30498`) e o sistema de eventos dos bots (`BotEventHandler`, `Player.cs:30501`).

**Resposta ao F3-C8:** o bot sabe quem atirou e reage, porque o pacote passa pelo `ApplyDamageInfo` do jogo. O que não passa é o `ApplyShot`.

**Fogo amigo.** No jogador local, `ApplyDamageInfo` (`FikaPlayer.cs:767`) ignora dano de alguém do mesmo grupo se o fogo amigo estiver desligado (`FriendlyFire`, `FikaPlayer.cs:770`). Como todo humano é do grupo "Fika", isso vale entre humanos.

## 7. Armadura — patches do FIKA

`Player_ProceedDamageThroughArmor_Patch` (`Player_ProceedDamageThroughArmor_Patch.cs:14`) troca o cálculo do jogo para **todo** personagem. O prefixo (`Prefix`, `Player_ProceedDamageThroughArmor_Patch.cs:23`) percorre a lista guardada das peças de armadura (`____preAllocatedArmorComponents`, `Player_ProceedDamageThroughArmor_Patch.cs:31`) e não roda o original. O comentário diz que também tira a checagem da balaclava de desenvolvedor.

**Como o cache é mantido:**

- `SubscribeToArmorChangeEvent` (`FikaPlayer.cs:559`) escuta a troca do item em cada slot de armadura (`ReactiveContainedItem`, `FikaPlayer.cs:566`).
- Nessa troca, `RecalculateEquippedArmorComponents` (`FikaPlayer.cs:575`) refaz a lista (`GetPutOnArmorsNonAlloc`, `FikaPlayer.cs:578`).

**O que o FIKA corta do jogo.** `FikaPlayer_OnItemAddedOrRemoved_Transpiler` (`FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:14`) apaga 25 instruções de `OnItemAddedOrRemoved` (`RemoveRange`, `FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:27`). Li o IL da DLL instalada: as instruções 83 a 107 são o bloco que, no jogo, refaz os parâmetros quando entra ou sai uma peça com armadura abaixo de um slot de armadura (`RecalculateEquipmentParams`, `Player.cs:29248`; método em `Player.cs:29212`).

⚠️ **Defeito provável.** Placa colocada ou tirada de dentro do colete não muda o item do slot. Nesse caso, nem o cache do FIKA nem os parâmetros do jogo são refeitos, e o personagem segue protegido pela placa antiga. Está provado na leitura do código e do IL, mas não testei em jogo. Para o Cortex, isso pesa se o bot trocar placa ao saquear.

**Outros cortes por posição fixa no IL:** `Player_method_95_Transpiler` (`Player_method_95_Transpiler.cs:13`) apaga 8 instruções a partir da 7 (`RemoveRange`, `Player_method_95_Transpiler.cs:26`). Os outros quatro transpiladores de armadura fazem o mesmo tipo de corte:

- `Player_CheckArmorHitByDirection_Transpiler` (`Player_CheckArmorHitByDirection_Transpiler.cs:13`);
- `Player_IsShotDeflectedByHeavyArmor_Transpiler` (`Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:13`);
- `Player_RecalculateEquipmentParams_Transpiler` (`Player_RecalculateEquipmentParams_Transpiler.cs:14`);
- `Player_TryGetArmorResistData_Transpiler` (`Player_TryGetArmorResistData_Transpiler.cs:13`).

Corte por posição quebra calado se o jogo mudar.

## 8. Morte, corpo e reviver

**Morte.** `OnDead` (`FikaPlayer.cs:1559`) avisa os inscritos (`OnPlayerDeath`, `FikaPlayer.cs:1561`), procura a arma que matou (`FindKillerWeapon`, `FikaPlayer.cs:1116`) e para o envio de estado. O jogador local avisa o servidor (`LocalPlayerDied`, `FikaPlayer.cs:1649`).

**Corpo.** `SetupCorpseSyncPacket` (`FikaPlayer.cs:1497`) monta:

- o equipamento inteiro serializado (`SerializeItem`, `FikaPlayer.cs:1511`; `InventoryDescriptor`, `FikaPlayer.cs:1521`);
- a força, a direção e o ponto do golpe;
- o matador (`KillerId`, `FikaPlayer.cs:1532`) e a arma.

No host, `CreateCorpse` (`FikaPlayer.cs:1296`) faz o corpo do jogo. No convidado, faz um corpo observado (`ObservedCorpse`, `FikaPlayer.cs:1306`).

**Adianta o F09 (T1-C8):** o que o convidado saqueia no corpo de um bot, inclusive o cinto, é o equipamento do host na hora da morte. Como o corpo é montado no convidado fica para o F10.

**Reviver.** Ficam fora do caminho dos bots:

- `ToggleDowned` (`FikaPlayer.cs:595`) só age no jogador local;
- `ClientHealthController_Kill_Patch` (`ClientHealthController_Kill_Patch.cs:9`) troca a morte por "caído" só no jogador local, com reviver ligado (`ReviveEnabled`, `ClientHealthController_Kill_Patch.cs:20`);
- `Bleedout` (`Bleedout.cs:11`) é o tempo até morrer caído;
- `ReviveInteractable` (`ReviveInteractable.cs:15`) é o ponto de interação no corpo caído (`Create`, `ReviveInteractable.cs:37`);
- `GetActionsClass_GetAvailableActions_Patch` (`GetActionsClass_GetAvailableActions_Patch.cs:10`) é o menu de ações.

⚠️ Para o Cortex: um humano caído está vivo para o jogo e sem receber dano (`ToggleDowned`). O bot pode gastar tiro nele.

## 9. Outros patches e peças

- `BodyPartCollider_SetUpPlayer_Patch` (`BodyPartCollider_SetUpPlayer_Patch.cs:11`) liga as partes do corpo à ponte certa: a do bot (`BotPlayerBridge`, `BodyPartCollider_SetUpPlayer_Patch.cs:26`), a do personagem observado no host (`ObservedHostBridge`, `BodyPartCollider_SetUpPlayer_Patch.cs:35`) ou no convidado (`ObservedClientBridge`, `BodyPartCollider_SetUpPlayer_Patch.cs:38`).
- `Player_Hide_Patch` (`Player_Hide_Patch.cs:7`) troca o esconder do jogador local pelo do controle de ocultação (`Hide`, `Player_Hide_Patch.cs:18`).
- `Player_SpawnInHands_Patch` (`Player_SpawnInHands_Patch.cs:15`) corrige um erro repetido do som espacial ao pôr item na mão de quem não é o jogador local (`IsYourPlayer`, `Player_SpawnInHands_Patch.cs:25`).
- `Player_HasMarkOfUnknown_Patch` (`Player_HasMarkOfUnknown_Patch.cs:8`) procura a Marca do Desconhecido só nos bolsos.
- Cinco transpiladores de movimento tiram leituras repetidas da configuração: `MovementContext_PreviousRotation_Transpiler` (`MovementContext_PreviousRotation_Transpiler.cs:12`), `MovementContext_RestorePreviousYaw_Transpiler` (`MovementContext_RestorePreviousYaw_Transpiler.cs:12`), `MovementContext_Rotation_Transpiler` (`MovementContext_Rotation_Transpiler.cs:12`), `MovementContext_method_11_Transpiler` (`MovementContext_method_11_Transpiler.cs:12`) e `MovementContext_method_9_Transpiler` (`MovementContext_method_9_Transpiler.cs:12`).
- `MuzzleManager_Play_Patch` (`MuzzleManager_Play_Patch.cs:12`) tira uma alocação do clarão do cano.
- `HandsControllerFactory` (`HandsControllerFactory.cs:16`) cria os controladores de mão do personagem observado (F05b).
- Telas e perfis: `PartyInfoPanel_method_3_Patch` (`PartyInfoPanel_method_3_Patch.cs:13`), `OfflineRaidSettingsMenuPatch_Override` (`OfflineRaidSettingsMenuPatch_Override.cs:12`), `GetProfileAtEndOfRaidPatch_Override` (`FixSavageInventoryScreenPatch_Override.cs:12`), `FixSavageInventoryScreenPatch_Override` (`FixSavageInventoryScreenPatch_Override.cs:31`), `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` (`PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:8`) e `ScavProfileLoad_Override` (`ScavProfileLoad_Override.cs:7`).
- O ping do jogador sai do emissor do host (`SendPing`, `ServerPacketSender.cs:120`) e faz o gesto de apontar (`ThereGesture`, `ServerPacketSender.cs:211`).
- O emissor de personagem observado não envia nada (`ObservedPacketSender`, `ObservedPacketSender.cs:8`).

## 10. Fork em uso — `modded-V4-teste-sync` 2.10.6

Dois dos 35 arquivos mudam no fork.

- **Bot pode ocupar arma fixa** mesmo com a mão ocupada ou esperando resposta. A trava agora vale só para humano (`OperateStationaryWeapon`, `FikaPlayer.cs` do fork). No original, bot com a mão ocupada não ocupa arma fixa.
- **Espera passiva de resposta do host** (item 030): o fork mede quanto tempo cada ação espera resposta. Avisa no log acima de 3 s e alarma acima de 60 s, sem marcar a ação como falha (`FikaPlayer.cs` do fork).
- **Inscrições de armadura** limpas e zeradas ao descartar (`FikaPlayer.cs` do fork).
- **Reviver:** as partes do corpo e placas voltam à camada de colisão de tiro ao montar o ponto de reviver (`ReviveInteractable.cs` do fork).

O defeito da placa (§7) continua no fork, com o mesmo transpilador.

## 11. O que o Cortex precisa saber

- **Não patchear** `ApplyShot`, `Proceed`, `vmethod_0`, `MouseLook` nem `OnVaulting` do jogo esperando ver personagens do FIKA.
- **Saber que o bot levou tiro:** pelo aviso do jogo dentro de `ApplyDamageInfo`, que cobre tiro local e pacote de convidado.
- **Pontaria contra convidado é decidida no host**, contra a posição do convidado vista no host, que chega com atraso (F05a).
- **Porta:** o bot do jogo manda só a execução e sem chave. Se o Cortex usar chave, o número vai no pacote.
- **Corpo:** o inventário do bot na hora da morte é o que o convidado saqueia. Arrumar o inventário antes de morrer não é preciso. O que estiver lá vai.
- **Armadura:** se o bot trocar placa sem trocar colete, a proteção pode ficar errada até o FIKA ser corrigido.
- **Humano caído** está vivo para o jogo e não leva dano.

## 12. Defeitos

Nada foi alterado. Os que são do FIKA vão para o item 034.

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 1 | O FIKA corta do jogo o recálculo por peça de armadura, e o cache dele só é refeito com a troca do item do slot. | `RemoveRange` em `FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:27` e `ReactiveContainedItem` em `FikaPlayer.cs:566` | Placa trocada dentro do colete não atualiza a proteção nem os parâmetros. A placa antiga segue protegendo. Provado no código e no IL, sem teste em jogo. |
| 2 | O patch de `LocalPlayer.OnDead` pula, para bot, `DisableCullingOnDead`, além da dogtag. | `DisableCullingOnDead` em `LocalPlayer.cs:224` | Possível efeito visual no corpo do bot. Sem prova de sintoma. |
| 3 | Seis transpiladores cortam instruções por posição fixa. | `RemoveRange` em `Player_method_95_Transpiler.cs:26` e outros (§7) | Quebra calada em atualização do jogo. |

## 13. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F4-C1 | O FIKA substitui 46 métodos de personagem sem chamar o jogo, entre eles tiro, troca de mão e início de porta. | **Regra do Cortex:** não patchear esses métodos do personagem. Usar eventos do jogo e pontos do cérebro. Responde à O3-C5. |
| F4-C2 | O pacote de dano de convidado passa pelo `ApplyDamageInfo` do jogo, que marca o agressor e avisa os bots. | **Regra do Cortex:** ouvir o golpe pelo aviso do jogo, que cobre os dois casos. Responde à F3-C8. |
| F4-C3 | Errata de 2026-11-06: tiro de bot em convidado é decidido no host, contra a cópia do convidado no host. | Ver F5-C2. |
| F4-C4 | Porta: o bot do jogo manda só a execução e sem chave. Com chave, o número vai no pacote. | Levar ao F09: como o convidado aplica, com animação. Responde à Q05 em parte. |
| F4-C5 | O corpo leva o equipamento serializado do host na hora da morte. | Adianta o F09 (cinto). Levar ao F10. |
| F4-C6 | Animação de visão noturna, viseira, mochila e bipé não vai por pacote de gesto. | Levar ao F08: se o estado do equipamento chega ao convidado. |
| F4-C7 | Cache de armadura não é refeito com troca de placa dentro do colete. | Defeito no item 034. **Regra do Cortex:** saque de placa pelo bot só depois de corrigido, ou com troca do colete. |
| F4-C8 | Humano caído está vivo e imune. | **Decisão do usuário (2026-11-08):** o Cortex não protege caído nem desmaiado; o bot atira. Proteção, se houver, vem de fora pela API do Cortex, como o ICM faz hoje com o SAIN e o jogo (perguntas §26). |
| F4-C9 | No fork, bot com a mão ocupada pode ocupar arma fixa. No original, não pode. | Informação para o comportamento de arma fixa. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `interface`

`IPacketSender`

### `class`

`KeyHandler` · `LootableContainerInteractionHandler` · `EmptyHandsControllerHandler` · `FirearmControllerHandler` · `UsableItemControllerHandler` · `PortableRangeFinderControllerHandler` · `QuickUseItemControllerHandler` · `MedsControllerHandler` · `FoodControllerHandler` · `KnifeControllerHandler` · `QuickKnifeControllerHandler` · `GrenadeControllerHandler` · `QuickGrenadeControllerHandler` · `ProceedCallbackHandler`

### `PartyInfoPanel_method_3_Patch`

`typeof(PartyInfoPanel).GetMethod(nameof(PartyInfoPanel.method_3))` · `GetTargetMethod`

### `MovementContext_RestorePreviousYaw_Transpiler`

`.GetMethod(nameof(MovementContext.RestorePreviousYaw))` · `GetTargetMethod`

### `MovementContext_method_11_Transpiler`

`.GetMethod(nameof(MovementContext.method_11))` · `GetTargetMethod`

### `MovementContext_method_9_Transpiler`

`.GetMethod(nameof(MovementContext.method_9))` · `GetTargetMethod`

### `MuzzleManager_Play_Patch`

`.GetMethod(nameof(MuzzleManager.Play))` · `GetTargetMethod`

### `ScavProfileLoad_Override`

`typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_52))` · `GetTargetMethod` · `PatchPrefix`

### `BodyPartCollider_SetUpPlayer_Patch`

`typeof(BodyPartCollider).GetMethod(nameof(BodyPartCollider.SetUpPlayer))` · `GetTargetMethod`

### `Player_HasMarkOfUnknown_Patch`

`typeof(Player).GetMethod(nameof(Player.HasMarkOfUnknown))` · `GetTargetMethod`

### `Player_Hide_Patch`

`.GetMethod(nameof(LocalPlayer.Hide))` · `GetTargetMethod`

### `Player_ManageAggressor_Patch`

`.GetMethod(nameof(LocalPlayer.ManageAggressor))` · `typeof(Player).GetMethod(nameof(Player.ManageAggressor)))` · `GetTargetMethod`

### `Player_OnDead_Patch`

`.GetMethod(nameof(LocalPlayer.OnDead))` · `typeof(Player).GetMethod(nameof(Player.OnDead)))` · `GetTargetMethod`

### `Player_SetDogtagInfo_Patch`

`typeof(Player).GetMethod(nameof(Player.SetDogtagInfo))` · `GetTargetMethod`

### `Player_SpawnInHands_Patch`

`typeof(Player).GetMethod(nameof(Player.SpawnInHands))` · `GetTargetMethod`

### `ClientHealthController_Kill_Patch`

`.GetMethod(nameof(ClientHealthController.Kill))` · `GetTargetMethod`

### `OfflineRaidSettingsMenuPatch_Override`

`overloadCheckmark.GetComponent` · `legsStaminaCheckmark.GetComponent` · `armsStaminaCheckmark.GetComponent` · `____randomWeatherToggle.Bind(ToggleWeather);` · `GetTargetMethod` · `_instance` · `_weatherCanvasGroups` · `PatchPostfix` · `ToggleWeather`

### `Bleedout`

`GameUI` · `GiveUpKey` · `_healthController` · `_bleedoutTime` · `_counter` · `_shouldBleed` · `_giveUpTimer` · `_givingUp` · `_giveUpText` · `_giveUpTime` · `OnPlayerDownedChange` · `OnDestroy` · `AgonySFX` · `BleedOut` · `CheckForKeys` · `ShowRevive` · `HideRevive` · `ShowUI` · `HideUI`

### `ReviveInteractable`

`_playerLayer` · `_ragdollLayer` · `BeingRevived` · `ReviveTime` · `AllowLooting` · `_observedPlayer` · `_startReviveDelegate` · `_revivePlayerDelegate` · `_startSearchingDelegate` · `_finishLootingDelegate` · `_owner` · `_localPlayer` · `_ragdoll` · `OnDestroy` · `AgonySFX` · `RemoveRagdoll` · `CheckCorpseIsStill` · `StartSearching` · `FinishLooting` · `StartRevive` · `RevivePlayer`

### `HandsControllerFactory`

`KnifeComponent` · `MedsItem` · `FoodItem` · `BodyParts` · `Amount` · `AnimationVariant` · `CreateObservedFirearmController` · `CreateObservedGrenadeController` · `CreateObservedQuickGrenadeController` · `CreateObservedKnifeController` · `CreateObservedMedsController`

### `ClientPacketSender`

`NetworkManager` · `_player` · `_animHash` · `_lastPingTime` · `_updateRate` · `_updateCount` · `_updatesPerTick` · `LateUpdate` · `DestroyThis`

### `IPacketSender`

`NetworkManager` · `DestroyThis`

### `ObservedPacketSender`

`NetworkManager` · `Awake` · `DestroyThis`

### `ServerPacketSender`

`NetworkManager` · `_player` · `_animHash` · `_lastPingTime` · `_updateRate` · `_updateCount` · `_updatesPerTick` · `SendPacket` · `LateUpdate` · `DestroyThis`

### `FikaPlayer_OnItemAddedOrRemoved_Transpiler`

`GetTargetMethod`

### `Player_CheckArmorHitByDirection_Transpiler`

`GetTargetMethod`

### `Player_IsShotDeflectedByHeavyArmor_Transpiler`

`GetTargetMethod`

### `Player_ProceedDamageThroughArmor_Patch`

`GetTargetMethod`

### `Player_RecalculateEquipmentParams_Transpiler`

`GetTargetMethod`

### `Player_TryGetArmorResistData_Transpiler`

`GetTargetMethod`

### `Player_method_95_Transpiler`

`GetTargetMethod`

### `MovementContext_PreviousRotation_Transpiler`

`GetTargetMethod`

### `MovementContext_Rotation_Transpiler`

`GetTargetMethod`

### `GetProfileAtEndOfRaidPatch_Override`

`ProfileDescriptor` · `GetTargetMethod` · `PatchPrefix`

### `FixSavageInventoryScreenPatch_Override`

`GetTargetMethod` · `PatchPrefix`

### `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch`

`GetTargetMethod`

### `GetActionsClass_GetAvailableActions_Patch`

`GetTargetMethod`

### `FikaPlayer`

`ObservedOverlap` · `NetId` · `IsObservedAI` · `OperationCallbacks` · `Snapshotter` · `CommonPacket` · `LeftStanceDisabled` · `TalkDateTime` · `_lastWeaponId` · `_armorUnsubcribes` · `LatestDamageInfo` · `_hasSkilledScav` · `_shouldSendSideEffect` · `_voipHandler` · `_voipController` · `_bleedout` · `_currentState` · `_sign` · `_turnSoundTimer` · `OperationStationaryCallbackId` · `_proceedCallbackId` · `_proceedCallbacks` · `_baseInventoryController` · `_getCurrentSet` · `_getLastStepTime` · `_setLastStepTime` · `_setPlayedAtLeastOneStep` · `_getPlayedAtLeastOneStep` · `_getSprintSurfaceCheck` · `_getRunSurfaceCheck` · `_getSpecificStepAudioController` · `OnPlayerSpawned` · `OnPlayerDestroyed` · `OnPlayerDeath` · `OnPlayerDownedChanged` · `GetNextAvailableId` · `CreateProceedCallback` · `HandleCallbackResponse` · `AssignGetCurrentSet` · `InitAudioController` · `SetupFikaAudio` · `MovementContext_OnStateChanged` · `ManualUpdate` · `TickSprintState` · `TickRunState` · `TickIdleState` · `SubscribeToArmorChangeEvent` · `RecalculateEquippedArmorComponents` · `AbuseNotification` · `UnlockAchievement` · `ToggleDowned` · `ToggleRevive` · `InitVoip` · `CreateNestedSource` · `CreatePhysical` · `CreateMovementContext` · `OnSkillLevelChanged` · `SendVoiceMuffledState` · `OnWeaponMastered` · `ApplyDamageInfo` · `ApplyShot` · `SimulatedApplyShot` · `Proceed` · `DropCurrentController` · `OnBeenKilledByAggressor` · `MouseLook` · `FindWeapon` · `FindKillerWeapon` · `HandleTeammateKill` · `HandleSharedExperience` · `ShowStringNotification` · `SetInventoryOpened` · `CreateCorpse` · `OperateStationaryWeapon` · `CheckIfStationarySucceeded` · `vmethod_6` · `HealthControllerUpdate` · `UpdateTriggerColliderSearcher` · `vmethod_4` · `ApplyCorpseImpulse` · `OnDead` · `OnDestroy` · `GenerateDogtagDetails` · `LocalPlayerDied` · `TryInteractionCallback` · `HandleHeadLightsPacket` · `HandleInventoryOpenedPacket` · `HandleDropPacket` · `HandleUsableItemPacket` · `ObservedStationaryInteract` · `DoObservedVault` · `PauseAllEffectsOnPlayer` · `UnpauseAllEffectsOnPlayer` · `HandleCallbackFromServer` · `ApplyExplosionDamageToArmor` · `OnArmorPointsChanged` · `HandleDamagePacket` · `OnSideEffectApplied` · `HandleArmorDamagePacket` · `SetShotStatus` · `UpdateTick` · `CheckAndResetControllers` · `Dispose` · `OnGameSessionEnd` · `OnVaulting` · `ReceiveTraderServicesData` · `FindQuestItem`

### `KeyHandler`

`UnlockResult` · `_player` · `HandleKeyEvent`

### `LootableContainerInteractionHandler`

`_player`

### `EmptyHandsControllerHandler`

`_fikaPlayer` · `_scheduled` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `FirearmControllerHandler`

`_fikaPlayer` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `UsableItemControllerHandler`

`_fikaPlayer` · `_item` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `PortableRangeFinderControllerHandler`

`_fikaPlayer` · `_item` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `QuickUseItemControllerHandler`

`_fikaPlayer` · `_item` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `MedsControllerHandler`

`_fikaPlayer` · `_meds` · `_bodyParts` · `_animationVariant` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `FoodControllerHandler`

`_fikaPlayer` · `_foodDrink` · `_amount` · `_bodyParts` · `_animationVariant` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `KnifeControllerHandler`

`_fikaPlayer` · `Knife` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `QuickKnifeControllerHandler`

`_fikaPlayer` · `Knife` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `GrenadeControllerHandler`

`_fikaPlayer` · `_throwWeap` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `QuickGrenadeControllerHandler`

`_fikaPlayer` · `_throwWeap` · `Process` · `ConfirmCallback` · `ReturnController` · `HandleCallbackResponse` · `SendCallbackRequest` · `SendPacket` · `HandleResult`

### `ProceedCallbackHandler`

`_confirmAction`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `Bleedout`

`Init` · `OnPlayerDeath` · `Update`

### `ReviveInteractable`

`Create` · `Init` · `GetActions`

### `HandsControllerFactory`

`Player`

### `ClientPacketSender`

`SendState` · `Create` · `Init` · `SendPlayerState` · `SendPing`

### `IPacketSender`

`SendState` · `Init`

### `ObservedPacketSender`

`SendState` · `Init`

### `ServerPacketSender`

`Enabled` · `SendState` · `Create` · `Init` · `SendPlayerState` · `SendPing`

### `Player_ProceedDamageThroughArmor_Patch`

`Prefix`

### `PartyInfoPanel_method_3_Patch`

`Prefix`

### `MuzzleManager_Play_Patch`

`Prefix`

### `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch`

`Prefix`

### `BodyPartCollider_SetUpPlayer_Patch`

`Prefix`

### `Player_HasMarkOfUnknown_Patch`

`Prefix`

### `Player_Hide_Patch`

`Prefix`

### `Player_ManageAggressor_Patch`

`Transpile`

### `Player_OnDead_Patch`

`Transpile`

### `Player_SetDogtagInfo_Patch`

`Transpile`

### `Player_SpawnInHands_Patch`

`Prefix`

### `ClientHealthController_Kill_Patch`

`Prefix`

### `GetActionsClass_GetAvailableActions_Patch`

`Prefix`

### `FirearmControllerHandler`

`Weapon`
