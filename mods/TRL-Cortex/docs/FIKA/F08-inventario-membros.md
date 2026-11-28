# Inventário — FIKA F08

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **60** · Linhas: **4859**
- Tipos: **62**
- Ocorrências de patch (atributos + alvos): **0**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **0**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EFirearmSubPacketType.cs` | 157 | EFirearmSubPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EGrenadePacketType.cs` | 37 | EGrenadePacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EReloadWithAmmoStatus.cs` | 27 | EReloadWithAmmoStatus | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs` | 34 | ProceedRequestPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs` | 19 | ProceedResponsePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs` | 46 | CancelGrenadePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs` | 51 | ChangeFireModePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs` | 46 | CheckAmmoPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs` | 46 | CheckChamberPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs` | 46 | CheckFireModePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs` | 50 | CompassChangePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs` | 98 | CylinderMagPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs` | 46 | ExamineWeaponPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs` | 42 | FirearmLootPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs` | 94 | FlareShotPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs` | 156 | GrenadePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs` | 88 | KnifePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs` | 53 | LeftStanceChangePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs` | 75 | LightStatesPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs` | 87 | QuickReloadMagPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs` | 92 | ReloadBarrelsPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs` | 46 | ReloadBoltActionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs` | 64 | ReloadLauncherPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` | 114 | ReloadMagPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs` | 77 | ReloadWithAmmoPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs` | 63 | RocketShotPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs` | 50 | RollCylinderPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs` | 76 | ScopeStatesPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs` | 157 | ShotInfoPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs` | 50 | ToggleAimPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs` | 47 | ToggleBipodPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs` | 50 | ToggleInventoryPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs` | 46 | ToggleLauncherPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs` | 47 | UnderbarrelSightingRangeDownPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs` | 46 | UnderbarrelSightingRangeUpPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs` | 48 | WeaponPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs` | 48 | CommonPlayerPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/ECommonSubPacketType.cs` | 97 | ECommonSubPacketType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EProceedType.cs` | 67 | EProceedType | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EStationaryCommand.cs` | 22 | EStationaryCommand | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs` | 49 | ArmorDamagePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs` | 67 | ContainerInteractionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs` | 197 | DamagePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs` | 50 | DownedSyncPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs` | 46 | DropPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs` | 76 | HeadLightsPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs` | 467 | HealthSyncPacket, CorpseSyncPackets | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs` | 45 | InteractionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs` | 46 | InventoryChangedPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs` | 156 | MountingPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs` | 54 | PhrasePacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs` | 108 | ProceedPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs` | 50 | RevivedPlayerPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs` | 55 | RevivingPlayerPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs` | 61 | StationaryPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs` | 75 | UsableItemPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs` | 82 | VaultPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs` | 172 | WorldInteractionPacket | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs` | 377 | PlayerStateSnapshot, PlayerStateData | | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs` | 21 | SideEffectPacket | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EFirearmSubPacketType.cs:6` | enum | `EFirearmSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EGrenadePacketType.cs:6` | enum | `EGrenadePacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EReloadWithAmmoStatus.cs:6` | enum | `EReloadWithAmmoStatus` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:6` | struct | `ProceedRequestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:3` | struct | `ProceedResponsePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:7` | class | `CancelGrenadePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:8` | class | `ChangeFireModePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:7` | class | `CheckAmmoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:7` | class | `CheckChamberPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:7` | class | `CheckFireModePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:6` | class | `CompassChangePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:7` | class | `CylinderMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:7` | class | `ExamineWeaponPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:6` | class | `FirearmLootPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:9` | class | `FlareShotPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:9` | class | `GrenadePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:8` | class | `KnifePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:7` | class | `LeftStanceChangePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:7` | class | `LightStatesPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:10` | class | `QuickReloadMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:9` | class | `ReloadBarrelsPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:7` | class | `ReloadBoltActionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:7` | class | `ReloadLauncherPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:11` | class | `ReloadMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:7` | class | `ReloadWithAmmoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:9` | class | `RocketShotPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:7` | class | `RollCylinderPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:7` | class | `ScopeStatesPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:9` | class | `ShotInfoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:7` | class | `ToggleAimPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:7` | class | `ToggleBipodPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:7` | class | `ToggleInventoryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:7` | class | `ToggleLauncherPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:7` | class | `UnderbarrelSightingRangeDownPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:7` | class | `UnderbarrelSightingRangeUpPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:6` | class | `WeaponPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:6` | class | `CommonPlayerPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/ECommonSubPacketType.cs:6` | enum | `ECommonSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EProceedType.cs:6` | enum | `EProceedType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EStationaryCommand.cs:6` | enum | `EStationaryCommand` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:7` | class | `ArmorDamagePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:10` | class | `ContainerInteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:8` | class | `DamagePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:7` | class | `DownedSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:6` | class | `DropPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:6` | class | `HeadLightsPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:12` | class | `HealthSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:454` | struct | `CorpseSyncPackets` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:5` | class | `InteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:6` | class | `InventoryChangedPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:8` | class | `MountingPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:6` | class | `PhrasePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:7` | class | `ProceedPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:7` | class | `RevivedPlayerPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:7` | class | `RevivingPlayerPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:8` | class | `StationaryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:6` | class | `UsableItemPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:8` | class | `VaultPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:13` | class | `WorldInteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:14` | struct | `PlayerStateSnapshot` | public readonly | ISnapshot | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:39` | struct | `PlayerStateData` | public readonly |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:5` | struct | `SideEffectPacket` | public | INetSerializable | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|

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
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:8` | `ProceedRequestPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:9` | `ProceedRequestPacket` | campo | `CallbackId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:10` | `ProceedRequestPacket` | campo | `ProceedType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:11` | `ProceedRequestPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:13` | `ProceedRequestPacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:24` | `ProceedRequestPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:5` | `ProceedResponsePacket` | campo | `CallbackId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:6` | `ProceedResponsePacket` | campo | `Error` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:8` | `ProceedResponsePacket` | método | `Serialize` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:14` | `ProceedResponsePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:9` | `CancelGrenadePacket` | construtor | `CancelGrenadePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:14` | `CancelGrenadePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:19` | `CancelGrenadePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:24` | `CancelGrenadePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:32` | `CancelGrenadePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:37` | `CancelGrenadePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:42` | `CancelGrenadePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:10` | `ChangeFireModePacket` | construtor | `ChangeFireModePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:15` | `ChangeFireModePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:22` | `ChangeFireModePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:27` | `ChangeFireModePacket` | campo | `FireMode` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:29` | `ChangeFireModePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:37` | `ChangeFireModePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:42` | `ChangeFireModePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:47` | `ChangeFireModePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:9` | `CheckAmmoPacket` | construtor | `CheckAmmoPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:14` | `CheckAmmoPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:19` | `CheckAmmoPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:24` | `CheckAmmoPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:32` | `CheckAmmoPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:37` | `CheckAmmoPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:42` | `CheckAmmoPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:9` | `CheckChamberPacket` | construtor | `CheckChamberPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:14` | `CheckChamberPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:19` | `CheckChamberPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:24` | `CheckChamberPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:32` | `CheckChamberPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:37` | `CheckChamberPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:42` | `CheckChamberPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:9` | `CheckFireModePacket` | construtor | `CheckFireModePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:14` | `CheckFireModePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:19` | `CheckFireModePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:24` | `CheckFireModePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:32` | `CheckFireModePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:37` | `CheckFireModePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:42` | `CheckFireModePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:8` | `CompassChangePacket` | construtor | `CompassChangePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:13` | `CompassChangePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:20` | `CompassChangePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:25` | `CompassChangePacket` | campo | `Enabled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:27` | `CompassChangePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:36` | `CompassChangePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:41` | `CompassChangePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:46` | `CompassChangePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:9` | `CylinderMagPacket` | construtor | `CylinderMagPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:14` | `CylinderMagPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:26` | `CylinderMagPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:31` | `CylinderMagPacket` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:32` | `CylinderMagPacket` | campo | `CamoraIndex` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:33` | `CylinderMagPacket` | campo | `AmmoLoadedToMag` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:34` | `CylinderMagPacket` | campo | `Changed` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:35` | `CylinderMagPacket` | campo | `HammerClosed` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:36` | `CylinderMagPacket` | campo | `AmmoIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:38` | `CylinderMagPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:63` | `CylinderMagPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:76` | `CylinderMagPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:89` | `CylinderMagPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:9` | `ExamineWeaponPacket` | construtor | `ExamineWeaponPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:14` | `ExamineWeaponPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:19` | `ExamineWeaponPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:24` | `ExamineWeaponPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:32` | `ExamineWeaponPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:37` | `ExamineWeaponPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:42` | `ExamineWeaponPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:8` | `FirearmLootPacket` | construtor | `FirearmLootPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:13` | `FirearmLootPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:18` | `FirearmLootPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:23` | `FirearmLootPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:28` | `FirearmLootPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:33` | `FirearmLootPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:38` | `FirearmLootPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:11` | `FlareShotPacket` | construtor | `FlareShotPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:16` | `FlareShotPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:26` | `FlareShotPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:31` | `FlareShotPacket` | campo | `ShotPosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:32` | `FlareShotPacket` | campo | `ShotForward` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:33` | `FlareShotPacket` | campo | `AmmoTemplateId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:34` | `FlareShotPacket` | campo | `StartOneShotFire` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:36` | `FlareShotPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:65` | `FlareShotPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:76` | `FlareShotPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:87` | `FlareShotPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:11` | `GrenadePacket` | construtor | `GrenadePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:16` | `GrenadePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:32` | `GrenadePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:37` | `GrenadePacket` | campo | `GrenadeRotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:38` | `GrenadePacket` | campo | `GrenadePosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:39` | `GrenadePacket` | campo | `ThrowForce` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:40` | `GrenadePacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:41` | `GrenadePacket` | campo | `HasGrenade` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:42` | `GrenadePacket` | campo | `LowThrow` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:43` | `GrenadePacket` | campo | `PlantTripwire` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:44` | `GrenadePacket` | campo | `ChangeToIdle` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:45` | `GrenadePacket` | campo | `ChangeToPlant` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:47` | `GrenadePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:112` | `GrenadePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:128` | `GrenadePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:144` | `GrenadePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:10` | `KnifePacket` | construtor | `KnifePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:15` | `KnifePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:25` | `KnifePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:30` | `KnifePacket` | campo | `Examine` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:31` | `KnifePacket` | campo | `Kick` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:32` | `KnifePacket` | campo | `AltKick` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:33` | `KnifePacket` | campo | `BreakCombo` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:35` | `KnifePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:65` | `KnifePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:73` | `KnifePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:81` | `KnifePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:9` | `LeftStanceChangePacket` | construtor | `LeftStanceChangePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:14` | `LeftStanceChangePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:21` | `LeftStanceChangePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:26` | `LeftStanceChangePacket` | campo | `LeftStance` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:28` | `LeftStanceChangePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:39` | `LeftStanceChangePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:44` | `LeftStanceChangePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:49` | `LeftStanceChangePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:9` | `LightStatesPacket` | construtor | `LightStatesPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:14` | `LightStatesPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:22` | `LightStatesPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:27` | `LightStatesPacket` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:28` | `LightStatesPacket` | campo | `States` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:30` | `LightStatesPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:38` | `LightStatesPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:52` | `LightStatesPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:70` | `LightStatesPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:12` | `QuickReloadMagPacket` | construtor | `QuickReloadMagPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:17` | `QuickReloadMagPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:25` | `QuickReloadMagPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:30` | `QuickReloadMagPacket` | campo | `MagId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:31` | `QuickReloadMagPacket` | campo | `Reload` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:33` | `QuickReloadMagPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:64` | `QuickReloadMagPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:73` | `QuickReloadMagPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:82` | `QuickReloadMagPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:11` | `ReloadBarrelsPacket` | construtor | `ReloadBarrelsPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:16` | `ReloadBarrelsPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:24` | `ReloadBarrelsPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:29` | `ReloadBarrelsPacket` | campo | `AmmoIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:30` | `ReloadBarrelsPacket` | campo | `PlaceToPutContainedAmmoMagazine` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:31` | `ReloadBarrelsPacket` | campo | `Descriptor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:33` | `ReloadBarrelsPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:65` | `ReloadBarrelsPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:76` | `ReloadBarrelsPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:86` | `ReloadBarrelsPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:9` | `ReloadBoltActionPacket` | construtor | `ReloadBoltActionPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:14` | `ReloadBoltActionPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:19` | `ReloadBoltActionPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:24` | `ReloadBoltActionPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:32` | `ReloadBoltActionPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:37` | `ReloadBoltActionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:42` | `ReloadBoltActionPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:9` | `ReloadLauncherPacket` | construtor | `ReloadLauncherPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:14` | `ReloadLauncherPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:22` | `ReloadLauncherPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:27` | `ReloadLauncherPacket` | campo | `AmmoIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:28` | `ReloadLauncherPacket` | campo | `Reload` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:30` | `ReloadLauncherPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:41` | `ReloadLauncherPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:50` | `ReloadLauncherPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:59` | `ReloadLauncherPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:13` | `ReloadMagPacket` | construtor | `ReloadMagPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:18` | `ReloadMagPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:26` | `ReloadMagPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:31` | `ReloadMagPacket` | campo | `MagId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:32` | `ReloadMagPacket` | campo | `GridItemAddress` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:33` | `ReloadMagPacket` | campo | `Descriptor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:35` | `ReloadMagPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:87` | `ReloadMagPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:98` | `ReloadMagPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:108` | `ReloadMagPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:9` | `ReloadWithAmmoPacket` | construtor | `ReloadWithAmmoPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:14` | `ReloadWithAmmoPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:23` | `ReloadWithAmmoPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:28` | `ReloadWithAmmoPacket` | campo | `Status` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:29` | `ReloadWithAmmoPacket` | campo | `AmmoLoadedToMag` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:30` | `ReloadWithAmmoPacket` | campo | `AmmoIds` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:32` | `ReloadWithAmmoPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:51` | `ReloadWithAmmoPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:61` | `ReloadWithAmmoPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:71` | `ReloadWithAmmoPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:11` | `RocketShotPacket` | construtor | `RocketShotPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:16` | `RocketShotPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:25` | `RocketShotPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:30` | `RocketShotPacket` | campo | `ShotPosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:31` | `RocketShotPacket` | campo | `ShotForward` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:32` | `RocketShotPacket` | campo | `AmmoTemplateId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:34` | `RocketShotPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:43` | `RocketShotPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:50` | `RocketShotPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:57` | `RocketShotPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:9` | `RollCylinderPacket` | construtor | `RollCylinderPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:14` | `RollCylinderPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:21` | `RollCylinderPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:26` | `RollCylinderPacket` | campo | `RollToZeroCamora` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:28` | `RollCylinderPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:36` | `RollCylinderPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:41` | `RollCylinderPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:46` | `RollCylinderPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:9` | `ScopeStatesPacket` | construtor | `ScopeStatesPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:13` | `ScopeStatesPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:21` | `ScopeStatesPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:26` | `ScopeStatesPacket` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:27` | `ScopeStatesPacket` | campo | `States` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:29` | `ScopeStatesPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:37` | `ScopeStatesPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:52` | `ScopeStatesPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:71` | `ScopeStatesPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:11` | `ShotInfoPacket` | construtor | `ShotInfoPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:13` | `ShotInfoPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:18` | `ShotInfoPacket` | campo | `ShotPosition` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:19` | `ShotInfoPacket` | campo | `ShotDirection` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:20` | `ShotInfoPacket` | campo | `AmmoTemplate` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:21` | `ShotInfoPacket` | campo | `Overheat` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:22` | `ShotInfoPacket` | campo | `LastShotOverheat` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:23` | `ShotInfoPacket` | campo | `LastShotTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:24` | `ShotInfoPacket` | campo | `Durability` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:25` | `ShotInfoPacket` | campo | `ChamberIndex` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:26` | `ShotInfoPacket` | campo | `UnderbarrelShot` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:27` | `ShotInfoPacket` | campo | `SlideOnOverheatReached` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:28` | `ShotInfoPacket` | campo | `ShotType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:30` | `ShotInfoPacket` | método | `FromDryShot` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:39` | `ShotInfoPacket` | método | `FromMisfire` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:48` | `ShotInfoPacket` | método | `FromShot` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:67` | `ShotInfoPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:85` | `ShotInfoPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:114` | `ShotInfoPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:143` | `ShotInfoPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:9` | `ToggleAimPacket` | construtor | `ToggleAimPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:14` | `ToggleAimPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:21` | `ToggleAimPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:26` | `ToggleAimPacket` | campo | `AimingIndex` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:28` | `ToggleAimPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:36` | `ToggleAimPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:41` | `ToggleAimPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:46` | `ToggleAimPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:9` | `ToggleBipodPacket` | construtor | `ToggleBipodPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:14` | `ToggleBipodPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:20` | `ToggleBipodPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:25` | `ToggleBipodPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:33` | `ToggleBipodPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:38` | `ToggleBipodPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:43` | `ToggleBipodPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:9` | `ToggleInventoryPacket` | construtor | `ToggleInventoryPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:14` | `ToggleInventoryPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:21` | `ToggleInventoryPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:26` | `ToggleInventoryPacket` | campo | `Open` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:28` | `ToggleInventoryPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:36` | `ToggleInventoryPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:41` | `ToggleInventoryPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:46` | `ToggleInventoryPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:9` | `ToggleLauncherPacket` | construtor | `ToggleLauncherPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:14` | `ToggleLauncherPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:19` | `ToggleLauncherPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:24` | `ToggleLauncherPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:32` | `ToggleLauncherPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:37` | `ToggleLauncherPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:42` | `ToggleLauncherPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:9` | `UnderbarrelSightingRangeDownPacket` | construtor | `UnderbarrelSightingRangeDownPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:14` | `UnderbarrelSightingRangeDownPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:20` | `UnderbarrelSightingRangeDownPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:25` | `UnderbarrelSightingRangeDownPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:33` | `UnderbarrelSightingRangeDownPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:38` | `UnderbarrelSightingRangeDownPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:43` | `UnderbarrelSightingRangeDownPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:9` | `UnderbarrelSightingRangeUpPacket` | construtor | `UnderbarrelSightingRangeUpPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:14` | `UnderbarrelSightingRangeUpPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:19` | `UnderbarrelSightingRangeUpPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:24` | `UnderbarrelSightingRangeUpPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:32` | `UnderbarrelSightingRangeUpPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:37` | `UnderbarrelSightingRangeUpPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:42` | `UnderbarrelSightingRangeUpPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:8` | `WeaponPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:9` | `WeaponPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:10` | `WeaponPacket` | campo | `SubPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:12` | `WeaponPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:17` | `WeaponPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:25` | `WeaponPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:32` | `WeaponPacket` | método | `Clear` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:42` | `WeaponPacket` | método | `Flush` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:8` | `CommonPlayerPacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:9` | `CommonPlayerPacket` | campo | `Type` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:10` | `CommonPlayerPacket` | campo | `SubPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:12` | `CommonPlayerPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:17` | `CommonPlayerPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:25` | `CommonPlayerPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:32` | `CommonPlayerPacket` | método | `Clear` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:42` | `CommonPlayerPacket` | método | `Flush` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:9` | `ArmorDamagePacket` | construtor | `ArmorDamagePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:11` | `ArmorDamagePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:16` | `ArmorDamagePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:24` | `ArmorDamagePacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:25` | `ArmorDamagePacket` | campo | `Durability` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:27` | `ArmorDamagePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:32` | `ArmorDamagePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:38` | `ArmorDamagePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:44` | `ArmorDamagePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:12` | `ContainerInteractionPacket` | construtor | `ContainerInteractionPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:17` | `ContainerInteractionPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:22` | `ContainerInteractionPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:30` | `ContainerInteractionPacket` | campo | `InteractiveId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:31` | `ContainerInteractionPacket` | campo | `InteractionType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:33` | `ContainerInteractionPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:50` | `ContainerInteractionPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:56` | `ContainerInteractionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:62` | `ContainerInteractionPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:10` | `DamagePacket` | construtor | `DamagePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:12` | `DamagePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:17` | `DamagePacket` | campo | `NetId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:18` | `DamagePacket` | campo | `Damage` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:19` | `DamagePacket` | campo | `Absorbed` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:20` | `DamagePacket` | campo | `PenetrationPower` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:21` | `DamagePacket` | campo | `ArmorDamage` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:23` | `DamagePacket` | campo | `Direction` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:24` | `DamagePacket` | campo | `Point` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:25` | `DamagePacket` | campo | `HitNormal` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:27` | `DamagePacket` | campo | `DamageType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:28` | `DamagePacket` | campo | `BodyPartType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:29` | `DamagePacket` | campo | `ColliderType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:30` | `DamagePacket` | campo | `ArmorPlateCollider` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:31` | `DamagePacket` | campo | `Material` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:33` | `DamagePacket` | campo | `BlockedBy` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:34` | `DamagePacket` | campo | `DeflectedBy` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:35` | `DamagePacket` | campo | `ProfileId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:36` | `DamagePacket` | campo | `WeaponId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:37` | `DamagePacket` | campo | `SourceId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:39` | `DamagePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:78` | `DamagePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:86` | `DamagePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:127` | `DamagePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:173` | `DamagePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:9` | `DownedSyncPacket` | construtor | `DownedSyncPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:11` | `DownedSyncPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:16` | `DownedSyncPacket` | campo | `Downed` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:18` | `DownedSyncPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:25` | `DownedSyncPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:36` | `DownedSyncPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:41` | `DownedSyncPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:46` | `DownedSyncPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:8` | `DropPacket` | construtor | `DropPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:13` | `DropPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:18` | `DropPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:25` | `DropPacket` | campo | `FastDrop` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:27` | `DropPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:32` | `DropPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:37` | `DropPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:42` | `DropPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:8` | `HeadLightsPacket` | construtor | `HeadLightsPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:13` | `HeadLightsPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:18` | `HeadLightsPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:27` | `HeadLightsPacket` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:28` | `HeadLightsPacket` | campo | `IsSilent` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:29` | `HeadLightsPacket` | campo | `LightStates` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:31` | `HeadLightsPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:36` | `HeadLightsPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:51` | `HeadLightsPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:70` | `HeadLightsPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:14` | `HealthSyncPacket` | construtor | `HealthSyncPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:16` | `HealthSyncPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:21` | `HealthSyncPacket` | campo | `Packet` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:22` | `HealthSyncPacket` | campo | `KillerId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:23` | `HealthSyncPacket` | campo | `WeaponId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:24` | `HealthSyncPacket` | campo | `BodyPart` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:25` | `HealthSyncPacket` | campo | `CorpseSyncPacket` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:26` | `HealthSyncPacket` | campo | `TriggerZones` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:28` | `HealthSyncPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:35` | `HealthSyncPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:62` | `HealthSyncPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:251` | `HealthSyncPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:440` | `HealthSyncPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:456` | `CorpseSyncPackets` | campo | `InventoryDescriptor` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:457` | `CorpseSyncPackets` | campo | `ItemInHands` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:459` | `CorpseSyncPackets` | campo | `BodyPartColliderType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:461` | `CorpseSyncPackets` | campo | `Direction` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:462` | `CorpseSyncPackets` | campo | `Point` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:464` | `CorpseSyncPackets` | campo | `Force` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:466` | `CorpseSyncPackets` | campo | `ItemSlot` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:7` | `InteractionPacket` | construtor | `InteractionPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:12` | `InteractionPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:17` | `InteractionPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:24` | `InteractionPacket` | campo | `Interaction` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:26` | `InteractionPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:31` | `InteractionPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:36` | `InteractionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:41` | `InteractionPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:8` | `InventoryChangedPacket` | construtor | `InventoryChangedPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:13` | `InventoryChangedPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:18` | `InventoryChangedPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:25` | `InventoryChangedPacket` | campo | `InventoryOpen` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:27` | `InventoryChangedPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:32` | `InventoryChangedPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:37` | `InventoryChangedPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:42` | `InventoryChangedPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:10` | `MountingPacket` | construtor | `MountingPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:15` | `MountingPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:20` | `MountingPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:33` | `MountingPacket` | campo | `Command` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:34` | `MountingPacket` | campo | `IsMounted` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:35` | `MountingPacket` | campo | `MountDirection` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:36` | `MountingPacket` | campo | `MountingPoint` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:37` | `MountingPacket` | campo | `TargetPos` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:38` | `MountingPacket` | campo | `TargetPoseLevel` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:39` | `MountingPacket` | campo | `TargetHandsRotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:40` | `MountingPacket` | campo | `PoseLimit` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:41` | `MountingPacket` | campo | `PitchLimit` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:42` | `MountingPacket` | campo | `YawLimit` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:43` | `MountingPacket` | campo | `TargetBodyRotation` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:44` | `MountingPacket` | campo | `CurrentMountingPointVerticalOffset` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:45` | `MountingPacket` | campo | `MountingDirection` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:46` | `MountingPacket` | campo | `TransitionTime` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:48` | `MountingPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:84` | `MountingPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:111` | `MountingPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:139` | `MountingPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:8` | `PhrasePacket` | construtor | `PhrasePacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:13` | `PhrasePacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:18` | `PhrasePacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:26` | `PhrasePacket` | campo | `PhraseTrigger` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:27` | `PhrasePacket` | campo | `PhraseIndex` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:29` | `PhrasePacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:37` | `PhrasePacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:43` | `PhrasePacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:49` | `PhrasePacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:9` | `ProceedPacket` | construtor | `ProceedPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:14` | `ProceedPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:19` | `ProceedPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:31` | `ProceedPacket` | campo | `BodyParts` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:32` | `ProceedPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:33` | `ProceedPacket` | campo | `Amount` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:34` | `ProceedPacket` | campo | `AnimationVariant` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:35` | `ProceedPacket` | campo | `ProceedType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:36` | `ProceedPacket` | campo | `Scheduled` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:38` | `ProceedPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:46` | `ProceedPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:73` | `ProceedPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:99` | `ProceedPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:9` | `RevivedPlayerPacket` | construtor | `RevivedPlayerPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:11` | `RevivedPlayerPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:16` | `RevivedPlayerPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:21` | `RevivedPlayerPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:36` | `RevivedPlayerPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:41` | `RevivedPlayerPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:46` | `RevivedPlayerPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:9` | `RevivingPlayerPacket` | construtor | `RevivingPlayerPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:11` | `RevivingPlayerPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:16` | `RevivingPlayerPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:24` | `RevivingPlayerPacket` | campo | `_reviving` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:25` | `RevivingPlayerPacket` | campo | `_nickname` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:27` | `RevivingPlayerPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:38` | `RevivingPlayerPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:44` | `RevivingPlayerPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:50` | `RevivingPlayerPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:10` | `StationaryPacket` | construtor | `StationaryPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:15` | `StationaryPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:20` | `StationaryPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:28` | `StationaryPacket` | campo | `Command` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:29` | `StationaryPacket` | campo | `Id` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:31` | `StationaryPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:38` | `StationaryPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:47` | `StationaryPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:56` | `StationaryPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:8` | `UsableItemPacket` | construtor | `UsableItemPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:10` | `UsableItemPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:15` | `UsableItemPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:26` | `UsableItemPacket` | campo | `HasCompassState` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:27` | `UsableItemPacket` | campo | `CompassState` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:28` | `UsableItemPacket` | campo | `ExamineWeapon` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:29` | `UsableItemPacket` | campo | `HasAim` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:30` | `UsableItemPacket` | campo | `AimState` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:32` | `UsableItemPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:37` | `UsableItemPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:52` | `UsableItemPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:67` | `UsableItemPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:10` | `VaultPacket` | construtor | `VaultPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:15` | `VaultPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:20` | `VaultPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:33` | `VaultPacket` | campo | `VaultingStrategy` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:34` | `VaultPacket` | campo | `VaultingPoint` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:35` | `VaultPacket` | campo | `VaultingHeight` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:36` | `VaultPacket` | campo | `VaultingLength` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:37` | `VaultPacket` | campo | `VaultingSpeed` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:38` | `VaultPacket` | campo | `BehindObstacleHeight` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:39` | `VaultPacket` | campo | `AbsoluteForwardVelocity` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:41` | `VaultPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:50` | `VaultPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:61` | `VaultPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:72` | `VaultPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:15` | `WorldInteractionPacket` | construtor | `WorldInteractionPacket` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:20` | `WorldInteractionPacket` | método | `CreateInstance` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:25` | `WorldInteractionPacket` | método | `FromValue` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:35` | `WorldInteractionPacket` | campo | `InteractiveId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:36` | `WorldInteractionPacket` | campo | `InteractionType` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:37` | `WorldInteractionPacket` | campo | `InteractionStage` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:38` | `WorldInteractionPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:40` | `WorldInteractionPacket` | método | `Execute` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:106` | `WorldInteractionPacket` | método | `GetKeyHandler` | private | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:143` | `WorldInteractionPacket` | método | `Serialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:154` | `WorldInteractionPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:165` | `WorldInteractionPacket` | método | `Dispose` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:17` | `PlayerStateSnapshot` | construtor | `PlayerStateSnapshot` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:25` | `PlayerStateSnapshot` | propriedade | `RemoteTime` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:27` | `PlayerStateSnapshot` | propriedade | `LocalTime` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:29` | `PlayerStateSnapshot` | campo | `Data` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:44` | `PlayerStateData` | campo | `PacketSize` | public static readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:47` | `PlayerStateData` | campo | `Position` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:50` | `PlayerStateData` | campo | `_rotYaw` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:53` | `PlayerStateData` | campo | `_tiltPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:56` | `PlayerStateData` | campo | `_movementSpeedPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:59` | `PlayerStateData` | campo | `_sprintSpeedPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:62` | `PlayerStateData` | campo | `_poseLevelPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:65` | `PlayerStateData` | campo | `_weaponOverlapPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:68` | `PlayerStateData` | campo | `_headRotYawPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:71` | `PlayerStateData` | campo | `_headRotPitchPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:74` | `PlayerStateData` | campo | `_rotPitchPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:77` | `PlayerStateData` | campo | `_moveDirXPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:80` | `PlayerStateData` | campo | `_moveDirYPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:83` | `PlayerStateData` | campo | `NetId` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:86` | `PlayerStateData` | campo | `_stepPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:89` | `PlayerStateData` | campo | `_blindfirePacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:92` | `PlayerStateData` | campo | `State` | public readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:95` | `PlayerStateData` | campo | `_boolFlags` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:98` | `PlayerStateData` | campo | `_velocityDirXPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:101` | `PlayerStateData` | campo | `_velocityDirYPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:104` | `PlayerStateData` | campo | `_velocityDirZPacked` | private readonly | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:269` | `PlayerStateData` | método | `PackFloatToByte` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:272` | `PlayerStateData` | campo | `maxInt` | const | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:278` | `PlayerStateData` | método | `PackFloatToUShort` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:281` | `PlayerStateData` | campo | `maxInt` | const | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:287` | `PlayerStateData` | método | `PackIntToByte` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:289` | `PlayerStateData` | campo | `minTarget` | const | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:290` | `PlayerStateData` | campo | `maxTarget` | const | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:302` | `PlayerStateData` | método | `UnpackByteToFloat` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:309` | `PlayerStateData` | método | `UnpackUShortToFloat` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:316` | `PlayerStateData` | método | `UnpackByteToInt` | private static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:323` | `PlayerStateData` | método | `PackBools` | public static | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:336` | `PlayerStateData` | construtor | `PlayerStateData` |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:7` | `SideEffectPacket` | campo | `ItemId` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:8` | `SideEffectPacket` | campo | `Value` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:10` | `SideEffectPacket` | método | `Deserialize` | public | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:16` | `SideEffectPacket` | método | `Serialize` | public readonly | |
