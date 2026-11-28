---
title: FIKA — F08 — Pacotes do jogador e da arma: o que é sincronizado
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-08
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-08)
executor: Claude (formato profundo)
---

# FIKA — F08 — Pacotes do jogador e da arma: o que é sincronizado

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F08-lista-arquivos.txt`](F08-lista-arquivos.txt). Inventário: [`F08-inventario-membros.md`](F08-inventario-membros.md) (60 arquivos, 4859 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 — os 60 arquivos são iguais ao original (§10).
> O Cortex não copia código: aqui estudamos a lógica.

## 1. Resumo em linguagem simples

- **Este bloco é o catálogo do que a mão e o corpo mandam pela rede.** São dois envelopes: um para a arma (30 tipos) e um para o personagem (18 tipos). A posição vai à parte (F07 §5).
- **Gesto de bot tem dois caminhos, e só um chega ao convidado.**
  - Gesto pelo corpo (`vmethod_7`) passa por um gancho do jogo que o FIKA escuta, e o convidado vê.
  - Gesto pela mão (`ShowGesture`), que é o que o SAIN usa, só mexe na animação local. O FIKA não manda. **Os gestos dos bots do SAIN não aparecem para os amigos.**
- **Visão noturna e viseira:** o estado (ligada ou desligada) chega, porque o bot do jogo liga a visão noturna por operação de inventário. A animação de pôr e tirar não vai.
- **Fala de bot chega.** Lanterna de capacete também.
- **Um tiro custa cerca de 58 bytes** para cada convidado, mais os cabeçalhos da rede. Um bot em rajada a 10 tiros por segundo dá cerca de 0,6 KB/s por convidado. O custo é baixo. O risco é a fila confiável (F7-C4).
- **Defeito novo:** o FIKA compacta dois números inteiros de um jeito que devolve um a menos do outro lado (1 vira 0, 2 vira 1). Afeta o cano usado em arma de vários canos e o efeito de estimulante na cópia. É visual.
- **O Cortex não precisa mandar nada por conta própria**, desde que aja pelos caminhos do jogo que o FIKA escuta.

## 2. Respostas às perguntas do bloco

1. **Lista completa do que é sincronizado para o jogador e para a arma.** §4 e §5.
2. **Fala e gesto de bot chegam ao convidado?** ← perguntas §6. Fala, sim (`PhrasePacket`, §5). Gesto, só pelo caminho do corpo (§6.1).
3. **O que o Cortex precisa enviar por conta própria?** Nada, se usar os caminhos do jogo (§9). As exceções viram regras: gesto pelo corpo, visão noturna pelo inventário, e nada de estado novo fora do que o instantâneo leva.

## 3. Os dois envelopes

**Arma** (`WeaponPacket`). Leva o número do personagem, o tipo e o subpacote (`Deserialize`, `WeaponPacket.cs:17`). O subpacote sai de um pool (F07 §7). No destino, cada subpacote só age se a mão da cópia for do tipo certo. Por exemplo, o tiro só roda com arma de fogo observada (`ObservedFirearmController`, `ShotInfoPacket.cs:75`), e o resto é descartado com aviso no log.

**Personagem** (`CommonPlayerPacket`). Mesma forma (`Deserialize`, `CommonPlayerPacket.cs:17`).

Os dois vão "com garantia e em ordem", pelo canal 0 (F07 §5.3).

**A troca de mão da cópia é imediata.** Ao receber "trocou de mão", a cópia termina na hora a mão anterior e cria a nova (`CreateHandsController`, `ObservedPlayer.cs:2024`; `HandleProceedPacket`, `ObservedPlayer.cs:1820`). Como os pacotes chegam em ordem, o tiro que vem depois já acha a arma certa. Só se perde tiro se o item não existir na cópia, que é o caso do F7-C8.

## 4. O que vai pela arma

| Grupo | O que faz na cópia | Tipos |
|---|---|---|
| Tiro | Bala de efeito saindo da posição e direção do host, som, cápsula e aquecimento (F5b-C2). Também tiro em seco e falha. | `ShotInfoPacket`, `FlareShotPacket`, `RocketShotPacket` |
| Mira e acessórios | Mira, modo de tiro, lanterna e laser, mira óptica, bipé, lançador sob o cano, alça do lançador, ombro esquerdo. | `ToggleAimPacket`, `ChangeFireModePacket`, `LightStatesPacket`, `ScopeStatesPacket`, `ToggleBipodPacket`, `ToggleLauncherPacket`, `UnderbarrelSightingRangeUpPacket`, `UnderbarrelSightingRangeDownPacket`, `LeftStanceChangePacket` |
| Recarga | Carregador, troca rápida, munição solta, tambor de revólver, canos de espingarda, lançador, ferrolho. | `ReloadMagPacket`, `QuickReloadMagPacket`, `ReloadWithAmmoPacket`, `CylinderMagPacket`, `ReloadBarrelsPacket`, `ReloadLauncherPacket`, `ReloadBoltActionPacket`, `RollCylinderPacket` |
| Conferir | Olhar a arma, a munição, a câmara e o modo de tiro. | `ExamineWeaponPacket`, `CheckAmmoPacket`, `CheckChamberPacket`, `CheckFireModePacket` |
| Granada | Puxar o pino, lançar alto ou baixo, guardar de volta (`Execute`, `GrenadePacket.cs:47`). | `GrenadePacket`, `CancelGrenadePacket` |
| Faca | Golpe, golpe alternativo, olhar e quebrar a sequência (`Execute`, `KnifePacket.cs:35`). | `KnifePacket` |
| Outros | Abrir o inventário com a arma na mão, saquear com a arma na mão. A bússola está desligada no FIKA ("quebrada no jogo"). | `ToggleInventoryPacket`, `FirearmLootPacket`, `CompassChangePacket` |

## 5. O que vai pelo personagem

| Tipo | O que faz na cópia |
|---|---|
| `PhrasePacket` | Toca a fala, só se a cópia estiver ligada e viva (`activeSelf`, `PhrasePacket.cs:31`). O bot manda pelo `FikaBot` (`PhrasePacket`, `FikaBot.cs:164`). Fala de bot desligado pelo host não toca, o que é coerente com o F3-C1. |
| `WorldInteractionPacket` | Porta, alavanca e fechadura. Destrancar no início procura a chave na cópia (`GetKeyHandler`, `WorldInteractionPacket.cs:55`). Qualquer outro caso, inclusive destrancar só na execução, aplica direto, sem procurar chave (`vmethod_1`, `WorldInteractionPacket.cs:96`). Objeto com interação forçada local é ignorado (`ForceLocalInteraction`, `WorldInteractionPacket.cs:45`). Fecha a parte do pacote no F09. |
| `ContainerInteractionPacket` | Abre e fecha caixa do mapa (`Execute`, `ContainerInteractionPacket.cs:33`). |
| `ProceedPacket` | Troca de mão (§3). |
| `HeadLightsPacket` | Lanterna de capacete. O jogo avisa a mudança e o FIKA manda (`SendHeadlightsPacket`, `FikaPlayer.cs:1249`). O bot herda esse caminho. |
| `InteractionPacket` | Interação animada (gesto, mexer em equipamento), §6. |
| `DamagePacket` | Dano decidido por quem atirou. Só é aplicado em bot ou no próprio jogador (`IsAI`, `DamagePacket.cs:80`). Fecha com o F5-C3. |
| `ArmorDamagePacket` | Desgaste da armadura. |
| `HealthSyncPacket` | Vida, efeitos e morte da cópia. Na morte leva o matador e o corpo (`Execute`, `HealthSyncPacket.cs:35`). Já visto no F3-C12. |
| `DownedSyncPacket`, `RevivingPlayerPacket`, `RevivedPlayerPacket` | Caído e reanimação (F4-C8). |
| `VaultPacket` | Pulo de obstáculo. **No headless não roda** (`IsHeadless`, `VaultPacket.cs:44`): a cópia do convidado no headless não anima o pulo e só segue a posição. Levar ao F13. |
| `MountingPacket` | Apoiar a arma: entrar, sair e ajustar (`Execute`, `MountingPacket.cs:48`). |
| `StationaryPacket` | Ocupar e largar arma fixa (`Execute`, `StationaryPacket.cs:31`). |
| `UsableItemPacket` | Itens de usar na mão, como o telêmetro. |
| `DropPacket`, `InventoryChangedPacket` | Largar a mão e abrir o inventário. |

A posição, a postura, a inclinação, o passo lateral, o fogo cego e a velocidade vão no instantâneo de 40 bytes (F07 §5.1), não aqui.

## 6. Gesto e visão noturna

### 6.1 Gesto: dois caminhos

**Pelo corpo.** O `vmethod_7` (`Player.cs:30741`) chama o `SetInteractInHands` do movimento (`MovementContext.cs:3169`), que toca a animação e chama o gancho do jogo `OnAnimatedInteraction` (`MovementContext.cs:3200`). O FIKA escuta esse gancho e manda a interação a todos (`OnAnimatedInteraction`, `FikaPlayer.cs:1380`). O convidado repete. É o caminho que o FIKA usa para o gesto do ping (`vmethod_7`, `ClientPacketSender.cs:203`).

- O jogo recusa esse caminho se o personagem estiver correndo, apoiado, em arma fixa, pulando ou com a arma fora de repouso (`IsSprintEnabled`, `MovementContext.cs:3171`).
- O FIKA bloqueia o envio de nove interações: largar a mochila, pôr e tirar a visão noturna, baixar e levantar a viseira e as quatro do bipé (`BlockedInteractions`, `FikaGlobals.cs:46`).

**Pela mão.** O `ShowGesture` da mão só toca a animação da arma (`Gesture`, `Player.cs:5579`). No jogo original online, a versão do cliente põe o gesto no pacote da BSG (`ShowGesture`, `ClientFirearmController.cs:572`). O FIKA não tem nada equivalente: nenhuma classe do FIKA sobrescreve o `ShowGesture`. **Gesto pela mão fica só no host.**

O SAIN faz os gestos de grupo pela mão (S11 §5.2). Os amigos não veem esses gestos.

### 6.2 Visão noturna, viseira e lanternas

- **Estado:** o bot do jogo liga a visão noturna por operação de inventário (`TryRunNetworkTransaction`, `BotNightVisionData.cs:190`). Essa operação passa pelo inventário do bot no FIKA e chega ao convidado (F3-C4). O convidado vê a visão noturna abaixada ou levantada.
- **Animação** de pôr e tirar: bloqueada no envio (§6.1). A peça muda de posição sem a mão ir ao capacete.
- **Lanterna de capacete:** chega (§5).
- **Lanterna e laser da arma:** chegam (§4).

## 7. Custo do tiro

O tiro normal leva: tipo do tiro (4 bytes), posição e direção (24), munição (12), aquecimento (2), hora do último tiro (4), durabilidade, cano e duas marcas (4) (`Serialize`, `ShotInfoPacket.cs:85`). Com o envelope (8 bytes) dá **cerca de 58 bytes por tiro**, para cada convidado. Somam-se o cabeçalho da entrega confiável e o do UDP. Não contei o agrupamento que a biblioteca pode fazer com pacotes pequenos.

| Cena | Por convidado |
|---|---|
| 1 bot em rajada, 10 tiros/s | ~0,6 KB/s |
| 5 bots em rajada | ~3 KB/s |
| 20 bots parados, posição a 20/s (F7-C1) | ~16 KB/s |

O tiro pesa pouco em bytes. O que pesa é cada tiro ser um pacote confiável na fila única (F7-C4): numa perda, os tiros de trás e as portas esperam.

## 8. Compactação de inteiro — defeito

O FIKA guarda dois números inteiros num byte só. A conta de ida corta a parte quebrada (`PutPackedInt`, `FikaSerializationExtensions.cs:1076`), e a de volta corta de novo (`GetPackedInt`, `FikaSerializationExtensions.cs:1099`). O resultado volta um a menos para quase todo valor:

| Enviado | 0 | 1 | 2 | 3 | … | 15 | 16 |
|---|---|---|---|---|---|---|---|
| Recebido (de 0 a 16) | 0 | 0 | 1 | 2 | … | 14 | 16 |

Conferido simulando a conta. Usos:

- **Cano do tiro**, de 0 a 16 (`PutPackedInt`, `ShotInfoPacket.cs:109`). A cópia usa o número para o efeito e a cápsula do cano (`ChamberIndex`, `ObservedFirearmController.cs:552`). Em arma de vários canos, o segundo cano aparece como o primeiro. Só visual.
- **Efeito de estimulante**, de 0 a 63 (`GetPackedInt`, `HealthSyncPacket.cs:131`). A cópia aplica o efeito pelo número (`SyncBuff`, `NetworkHealthControllerAbstractClass.cs:2123`), então liga ou desliga o efeito vizinho. Na cópia o efeito é só de aparência.

Para o Cortex não muda decisão. Vai ao item 034.

## 9. O que o Cortex precisa saber

- **Agir pelos caminhos do jogo basta.** Tiro, recarga, mira, lanterna, granada, faca, porta, caixa, fala, apoio da arma e arma fixa chegam sozinhos.
- **Gesto do Cortex vai pelo corpo**, nunca pela mão. E só quando o jogo aceita: parado ou andando, arma em repouso, sem correr nem apoiar.
- **Visão noturna pelo inventário**, como o bot do jogo faz.
- **Nada de estado novo fora do instantâneo.** Pose de arma própria, animação própria ou campo mexido direto não chegam ao convidado (F5-C4).
- **Rajadas longas custam fila, não banda.**

## 10. Fork em uso — `modded-V4-teste-sync` 2.10.6

Os 60 arquivos são iguais ao original. O defeito do §8 também está no fork.

## 11. Defeitos

Nada foi alterado. Vai ao item 034 do FIKA (§9 de lá).

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 11a | A compactação de inteiro devolve um a menos para quase todo valor. | `PutPackedInt` em `FikaSerializationExtensions.cs:1076`; `GetPackedInt` em `FikaSerializationExtensions.cs:1099` | Original e fork. Cano errado no efeito de arma de vários canos e efeito de estimulante trocado na cópia. Visual. |
| 11b | Gesto pela mão (`ShowGesture`) não é enviado. | `Gesture` em `Player.cs:5579`; nenhum `ShowGesture` no FIKA | Original e fork. Gesto de bot (SAIN) e de mod que use esse caminho não aparece para os amigos. Pode ser escolha, não defeito. |

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F8-C1 | A mão e o corpo do bot mandam pela rede tudo o que fazem, em 48 tipos de pacote. | Confirma F6-C1. O Cortex não manda nada por conta própria. |
| F8-C2 | Gesto pelo corpo chega ao convidado. Gesto pela mão, não. | **Regra do Cortex:** gesto sempre pelo corpo (`vmethod_7`), respeitando quando o jogo aceita. Responde às perguntas §6. |
| F8-C3 | Fala de bot chega, e só toca se a cópia estiver ligada e viva. | Fecha o F3-C7 e a fala das perguntas §6. |
| F8-C4 | Estado da visão noturna chega por inventário; a animação, não. | Responde ao F4-C6. **Regra do Cortex:** visão noturna pelo inventário, como o jogo. |
| F8-C5 | Tiro: cerca de 58 bytes para cada convidado, um pacote confiável por disparo. | Responde ao F6-C3. O custo é de fila, não de banda. |
| F8-C6 | Destrancar só na execução é aplicado na cópia sem procurar chave. | Adianta o F09 (porta sem chave no convidado). |
| F8-C7 | No headless a cópia não anima pulo de obstáculo. | Levar ao F13. |
| F8-C8 | Estado fora do instantâneo e fora dos pacotes não chega. | **Regra do Cortex:** comportamento visível só por caminho que o FIKA escuta (reforça F5b-C1). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `enum`

`EFirearmSubPacketType` · `EGrenadePacketType` · `EReloadWithAmmoStatus` · `ECommonSubPacketType` · `EProceedType` · `EStationaryCommand`

### `struct`

`ProceedRequestPacket` · `ProceedResponsePacket` · `CorpseSyncPackets` · `PlayerStateSnapshot` · `PlayerStateData` · `SideEffectPacket`

### `ProceedRequestPacket`

`NetId` · `CallbackId` · `ProceedType` · `ItemId`

### `ProceedResponsePacket`

`CallbackId` · `Error`

### `CancelGrenadePacket`

`FromValue` · `CreateInstance` · `Dispose`

### `ChangeFireModePacket`

`FromValue` · `CreateInstance` · `Dispose`

### `CheckAmmoPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `CheckChamberPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `CheckFireModePacket`

`FromValue` · `CreateInstance` · `Dispose`

### `CompassChangePacket`

`FromValue` · `CreateInstance` · `Dispose`

### `CylinderMagPacket`

`FromValue` · `CreateInstance` · `Status` · `CamoraIndex` · `AmmoLoadedToMag` · `HammerClosed` · `AmmoIds` · `Dispose`

### `ExamineWeaponPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `FirearmLootPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `FlareShotPacket`

`FromValue` · `CreateInstance` · `ShotPosition` · `ShotForward` · `AmmoTemplateId` · `StartOneShotFire` · `Dispose`

### `GrenadePacket`

`FromValue` · `CreateInstance` · `GrenadeRotation` · `GrenadePosition` · `ThrowForce` · `Type` · `HasGrenade` · `LowThrow` · `PlantTripwire` · `ChangeToIdle` · `ChangeToPlant` · `Dispose`

### `KnifePacket`

`FromValue` · `CreateInstance` · `Kick` · `AltKick` · `BreakCombo` · `Dispose`

### `LeftStanceChangePacket`

`FromValue` · `CreateInstance` · `Dispose`

### `LightStatesPacket`

`FromValue` · `CreateInstance` · `Amount` · `Dispose`

### `QuickReloadMagPacket`

`FromValue` · `CreateInstance` · `MagId` · `Dispose`

### `ReloadBarrelsPacket`

`FromValue` · `CreateInstance` · `AmmoIds` · `PlaceToPutContainedAmmoMagazine` · `Descriptor` · `Dispose`

### `ReloadBoltActionPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `ReloadLauncherPacket`

`FromValue` · `CreateInstance` · `AmmoIds` · `Dispose`

### `ReloadMagPacket`

`FromValue` · `CreateInstance` · `MagId` · `GridItemAddress` · `Descriptor` · `Dispose`

### `ReloadWithAmmoPacket`

`FromValue` · `CreateInstance` · `Status` · `AmmoLoadedToMag` · `AmmoIds` · `Dispose`

### `RocketShotPacket`

`FromValue` · `CreateInstance` · `ShotPosition` · `ShotForward` · `AmmoTemplateId` · `Dispose`

### `RollCylinderPacket`

`FromValue` · `CreateInstance` · `RollToZeroCamora` · `Dispose`

### `ScopeStatesPacket`

`FromValue` · `CreateInstance` · `Amount` · `Dispose`

### `ShotInfoPacket`

`CreateInstance` · `ShotPosition` · `ShotDirection` · `AmmoTemplate` · `Overheat` · `LastShotOverheat` · `LastShotTime` · `Durability` · `UnderbarrelShot` · `SlideOnOverheatReached` · `ShotType` · `FromDryShot` · `FromMisfire` · `FromShot` · `Dispose`

### `ToggleAimPacket`

`FromValue` · `CreateInstance` · `AimingIndex` · `Dispose`

### `ToggleBipodPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `ToggleInventoryPacket`

`FromValue` · `CreateInstance` · `Open` · `Dispose`

### `ToggleLauncherPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `UnderbarrelSightingRangeDownPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `UnderbarrelSightingRangeUpPacket`

`FromValue` · `CreateInstance` · `Dispose`

### `WeaponPacket`

`NetId` · `Type` · `SubPacket` · `Clear` · `Flush`

### `CommonPlayerPacket`

`NetId` · `Type` · `SubPacket` · `Clear` · `Flush`

### `ArmorDamagePacket`

`CreateInstance` · `FromValue` · `ItemId` · `Durability` · `Dispose`

### `ContainerInteractionPacket`

`CreateInstance` · `FromValue` · `InteractiveId` · `InteractionType` · `Dispose`

### `DamagePacket`

`CreateInstance` · `NetId` · `Absorbed` · `PenetrationPower` · `Direction` · `Point` · `HitNormal` · `DamageType` · `BodyPartType` · `ColliderType` · `ArmorPlateCollider` · `Material` · `BlockedBy` · `DeflectedBy` · `ProfileId` · `WeaponId` · `SourceId` · `FromValue` · `Dispose`

### `DownedSyncPacket`

`CreateInstance` · `FromValue` · `Dispose`

### `DropPacket`

`CreateInstance` · `FromValue` · `FastDrop` · `Dispose`

### `HeadLightsPacket`

`CreateInstance` · `FromValue` · `Amount` · `IsSilent` · `Dispose`

### `HealthSyncPacket`

`CreateInstance` · `KillerId` · `WeaponId` · `BodyPart` · `CorpseSyncPacket` · `TriggerZones` · `FromValue` · `Dispose`

### `CorpseSyncPackets`

`InventoryDescriptor` · `ItemInHands` · `BodyPartColliderType` · `Direction` · `Point` · `ItemSlot`

### `InteractionPacket`

`CreateInstance` · `FromValue` · `Dispose`

### `InventoryChangedPacket`

`CreateInstance` · `FromValue` · `InventoryOpen` · `Dispose`

### `MountingPacket`

`CreateInstance` · `FromValue` · `Command` · `IsMounted` · `MountDirection` · `MountingPoint` · `TargetPos` · `TargetPoseLevel` · `TargetHandsRotation` · `PoseLimit` · `PitchLimit` · `YawLimit` · `TargetBodyRotation` · `CurrentMountingPointVerticalOffset` · `MountingDirection` · `TransitionTime` · `Dispose`

### `PhrasePacket`

`CreateInstance` · `FromValue` · `PhraseTrigger` · `PhraseIndex` · `Dispose`

### `ProceedPacket`

`CreateInstance` · `FromValue` · `BodyParts` · `ItemId` · `Amount` · `AnimationVariant` · `ProceedType` · `Scheduled` · `Dispose`

### `RevivedPlayerPacket`

`CreateInstance` · `FromValue` · `Dispose`

### `RevivingPlayerPacket`

`CreateInstance` · `FromValue` · `_reviving` · `_nickname` · `Dispose`

### `StationaryPacket`

`CreateInstance` · `FromValue` · `Command` · `Id` · `Dispose`

### `UsableItemPacket`

`CreateInstance` · `FromValue` · `HasCompassState` · `CompassState` · `HasAim` · `AimState` · `Dispose`

### `VaultPacket`

`CreateInstance` · `FromValue` · `VaultingStrategy` · `VaultingPoint` · `VaultingHeight` · `VaultingLength` · `VaultingSpeed` · `BehindObstacleHeight` · `AbsoluteForwardVelocity` · `Dispose`

### `WorldInteractionPacket`

`CreateInstance` · `FromValue` · `InteractiveId` · `InteractionType` · `InteractionStage` · `ItemId` · `Dispose`

### `PlayerStateSnapshot`

`PlayerStateSnapshot` · `RemoteTime` · `LocalTime`

### `PlayerStateData`

`PacketSize` · `Position` · `_rotYaw` · `_tiltPacked` · `_movementSpeedPacked` · `_sprintSpeedPacked` · `_poseLevelPacked` · `_weaponOverlapPacked` · `_headRotYawPacked` · `_headRotPitchPacked` · `_rotPitchPacked` · `_moveDirXPacked` · `_moveDirYPacked` · `NetId` · `_stepPacked` · `_blindfirePacked` · `_boolFlags` · `_velocityDirXPacked` · `_velocityDirYPacked` · `_velocityDirZPacked` · `PackFloatToByte` · `maxInt` · `PackFloatToUShort` · `PackIntToByte` · `minTarget` · `maxTarget` · `UnpackByteToFloat` · `UnpackUShortToFloat` · `UnpackByteToInt` · `PackBools` · `PlayerStateData`

### `SideEffectPacket`

`ItemId` · `Value`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `ProceedRequestPacket`

`Serialize` · `Deserialize`

### `ProceedResponsePacket`

`Serialize` · `Deserialize`

### `CancelGrenadePacket`

`Execute` · `Serialize` · `Deserialize`

### `ChangeFireModePacket`

`Execute` · `Serialize` · `Deserialize`

### `CheckAmmoPacket`

`Execute` · `Serialize` · `Deserialize`

### `CheckChamberPacket`

`Execute` · `Serialize` · `Deserialize`

### `CheckFireModePacket`

`Execute` · `Serialize` · `Deserialize`

### `CompassChangePacket`

`Enabled` · `Execute` · `Serialize` · `Deserialize`

### `CylinderMagPacket`

`Changed` · `Execute` · `Serialize` · `Deserialize`

### `ExamineWeaponPacket`

`Execute` · `Serialize` · `Deserialize`

### `FirearmLootPacket`

`Execute` · `Serialize` · `Deserialize`

### `FlareShotPacket`

`Execute` · `Serialize` · `Deserialize`

### `GrenadePacket`

`Execute` · `Serialize` · `Deserialize`

### `KnifePacket`

`Examine` · `Execute` · `Serialize` · `Deserialize`

### `LeftStanceChangePacket`

`Execute` · `Serialize` · `Deserialize`

### `LightStatesPacket`

`Execute` · `Serialize` · `Deserialize`

### `QuickReloadMagPacket`

`Execute` · `Serialize` · `Deserialize`

### `ReloadBarrelsPacket`

`Execute` · `Serialize` · `Deserialize`

### `ReloadBoltActionPacket`

`Execute` · `Serialize` · `Deserialize`

### `ReloadLauncherPacket`

`Execute` · `Serialize` · `Deserialize`

### `ReloadMagPacket`

`Execute` · `Serialize` · `Deserialize`

### `ReloadWithAmmoPacket`

`Execute` · `Serialize` · `Deserialize`

### `RocketShotPacket`

`Execute` · `Serialize` · `Deserialize`

### `RollCylinderPacket`

`Execute` · `Serialize` · `Deserialize`

### `ScopeStatesPacket`

`Execute` · `Serialize` · `Deserialize`

### `ShotInfoPacket`

`ChamberIndex` · `Execute` · `Serialize` · `Deserialize`

### `ToggleAimPacket`

`Execute` · `Serialize` · `Deserialize`

### `ToggleBipodPacket`

`Execute` · `Serialize` · `Deserialize`

### `ToggleInventoryPacket`

`Execute` · `Serialize` · `Deserialize`

### `ToggleLauncherPacket`

`Execute` · `Serialize` · `Deserialize`

### `UnderbarrelSightingRangeDownPacket`

`Execute` · `Serialize` · `Deserialize`

### `UnderbarrelSightingRangeUpPacket`

`Execute` · `Serialize` · `Deserialize`

### `WeaponPacket`

`Execute` · `Deserialize` · `Serialize`

### `CommonPlayerPacket`

`Execute` · `Deserialize` · `Serialize`

### `ArmorDamagePacket`

`Execute` · `Deserialize` · `Serialize`

### `ContainerInteractionPacket`

`Execute` · `Serialize` · `Deserialize`

### `DamagePacket`

`ArmorDamage` · `Execute` · `Deserialize` · `Serialize`

### `DownedSyncPacket`

`Execute` · `Deserialize` · `Serialize`

### `DropPacket`

`Execute` · `Serialize` · `Deserialize`

### `HeadLightsPacket`

`LightStates` · `Execute` · `Serialize` · `Deserialize`

### `HealthSyncPacket`

`Execute` · `Deserialize` · `Serialize`

### `CorpseSyncPackets`

`Force`

### `InteractionPacket`

`Execute` · `Serialize` · `Deserialize`

### `InventoryChangedPacket`

`Execute` · `Serialize` · `Deserialize`

### `MountingPacket`

`Execute` · `Serialize` · `Deserialize`

### `PhrasePacket`

`Execute` · `Serialize` · `Deserialize`

### `ProceedPacket`

`Execute` · `Serialize` · `Deserialize`

### `RevivedPlayerPacket`

`Execute` · `Deserialize` · `Serialize`

### `RevivingPlayerPacket`

`Execute` · `Deserialize` · `Serialize`

### `StationaryPacket`

`Execute` · `Serialize` · `Deserialize`

### `UsableItemPacket`

`ExamineWeapon` · `Execute` · `Deserialize` · `Serialize`

### `VaultPacket`

`Execute` · `Serialize` · `Deserialize`

### `WorldInteractionPacket`

`Execute` · `GetKeyHandler` · `Serialize` · `Deserialize`

### `PlayerStateSnapshot`

`Data`

### `SideEffectPacket`

`Deserialize` · `Serialize`
