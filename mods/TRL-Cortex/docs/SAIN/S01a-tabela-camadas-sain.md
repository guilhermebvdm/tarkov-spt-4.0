# SAIN — Camadas por cérebro do EFT (gerada por script)

> Gerada por `mods/TRL-Cortex/scripts/tabela_sain_camadas.py` a partir do registro de camadas do SAIN 4.4.3 (`SAIN/Plugin/BigBrainHandler.cs`, valores padrão do preset) e da tabela [`00a`](../EFT-NUCLEO/00a-tabela-cerebros-camadas.md) do EFT núcleo. Explicação no [S01 §3](S01-entrada-registro-interop.md#3-registro-das-camadas--bigbrainhandler).

## `GClass355` — StandardAssaultLayersStrategy — ShortName `Assault`

Papéis: (default)

**Grupo SAIN:** Scavs (`BigBrainHandler.cs:148-164, :388-401`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (6): `Help`, `AssaultEnemyFar`, `Simple Target`, `AssaultHaveEnemy`, `PushAndSup`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (7): `PmcBear`, `PmcUsec`, `AdvAssaultTarget`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (65) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass310` — ArenaFighterLayersStrategy — ShortName `ArenaFighter`

Papéis: arenaFighter

**Grupo SAIN:** BloodHounds (`BigBrainHandler.cs:213-230, :441-452`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (3): `AdvAssaultTarget`, `Pmc`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (12): `Request`, `KnightFight`, `PmcBear`, `PmcUsec`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass311` — AssaultGroupLayersStrategy — ShortName `PMC`

Papéis: assaultGroup [withPursuit: true]

**Grupo SAIN:** Raiders (PMC + papéis) (`BigBrainHandler.cs:166-183, :403-413`) · papéis afetados: assaultGroup

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (6): `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Pmc`, `AssaultHaveEnemy`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (9): `Request`, `KnightFight`, `PmcBear`, `PmcUsec`, `Hit`, `Simple Target`, `Assault Building`, `Enemy Building`, `PushAndSup`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (73) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass312` — BossBoarLayersStrategy — ShortName `BossBoar`

Papéis: bossBoar

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `BossBoarFight`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `BoarGrenadeDanger` (100) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass313` — BossBoarSniperLayersStrategy — ShortName `BoarSniper`

Papéis: bossBoarSniper

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass314` — BossBullyLayersStrategy — ShortName `BossBully`

Papéis: bossBully

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `Bully Layer`, `AdvAssaultTarget`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass338` — BossGluharLayersStrategy — ShortName `BossGluhar`

Papéis: bossGluhar

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `BossGlFight`, `AdvAssaultTarget`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (90) ⚠️ acima da Squad, `Malfunction` (88) ⚠️ acima da Squad

## `GClass342` — KillaLayersStrategy — ShortName `Killa`

Papéis: bossKilla

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `Simple Target`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad

## `GClass315` — BossKillaAgroLayersStrategy — ShortName `KillaAgro`

Papéis: bossKillaAgro

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `Simple Target`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70)

## `BossKnightBrainClass` — BossKnightLayersStrategy — ShortName `Knight`

Papéis: bossKnight

**Grupo SAIN:** Goons (`BigBrainHandler.cs:277-292, :478-486`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (64), `SAIN : Combat Layer` (62)
- Remove (4): `KnightFight`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`
- Nomes da lista que **não existem** neste cérebro (10): `BirdEyeFight`, `Kill logic`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (62): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass357` — BossKojaniyLayersStrategy — ShortName `BossKojaniy`

Papéis: bossKojaniy

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `KojaniyB_Enemy`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass343` — BossKolontayLayersStrategy — ShortName `BossKolontay`

Papéis: bossKolontay

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `KlnSolo`, `KolontayFight`, `KlnTrg`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (90) ⚠️ acima da Squad, `Malfunction` (88) ⚠️ acima da Squad, `Kln_NIMH` (77) ⚠️ acima da Squad

## `GClass316` — BossPartisanLayersStrategy — ShortName `BossPartisan`

Papéis: bossPartisan

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `PrtFight`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (130) ⚠️ acima da Squad, `Malfunction` (120) ⚠️ acima da Squad, `PrtFMN` (110) ⚠️ acima da Squad, `PrtPst` (100) ⚠️ acima da Squad, `PrtZrSvg` (95) ⚠️ acima da Squad, `PrtBadTrg` (85) ⚠️ acima da Squad, `PrtMany` (80) ⚠️ acima da Squad, `PrtStalk` (70)

## `GClass317` — BossSanitarLayersStrategy — ShortName `BossSanitar`

Papéis: bossSanitar

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `BossSanitarFight`, `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass319` — BossTagillaLayersStrategy — ShortName `Tagilla`

Papéis: bossTagilla, infectedTagilla

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `Simple Target`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass318` — BossTagillaAgroLayersStrategy — ShortName `TagillaAgro`

Papéis: bossTagillaAgro

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (0): nenhuma
- Nomes da lista que **não existem** neste cérebro (22): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass320` — BossTestLayersStrategy — ShortName `BossTest`

Papéis: bossTest

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (0): nenhuma
- Nomes da lista que **não existem** neste cérebro (22): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (180) ⚠️ acima da Squad, `TestLayer` (100) ⚠️ acima da Squad, `TestLayer` (80) ⚠️ acima da Squad

## `GClass321` — BossZryachiyLayersStrategy — ShortName `BossZryachiy`

Papéis: bossZryachiy

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass325` — ObdolbosLayersStrategy — ShortName `Obdolbs`

Papéis: crazyAssaultEvent

**Grupo SAIN:** Others (`BigBrainHandler.cs:185-192, :415-426`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (0): nenhuma
- Nomes da lista que **não existem** neste cérebro (15): `Request`, `KnightFight`, `PmcBear`, `PmcUsec`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `ObdolbosFight` (72) ⚠️ acima da Squad

## `GClass322` — CursedAssaultLayersStrategy — ShortName `CursAssault`

Papéis: cursedAssault

**Grupo SAIN:** Scavs (`BigBrainHandler.cs:148-164, :388-401`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (2): `Help`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (11): `PmcBear`, `PmcUsec`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `GroupForce` (50) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `ExUsecBrainClass` — ExUsecLayersStrategy — ShortName `ExUsec`

Papéis: exUsec

**Grupo SAIN:** Rogues (`BigBrainHandler.cs:194-211, :428-439`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (3): `AdvAssaultTarget`, `Pmc`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (12): `Request`, `KnightFight`, `PmcBear`, `PmcUsec`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (100) ⚠️ acima da Squad, `GroupForce` (95) ⚠️ acima da Squad, `ExURequest` (80) ⚠️ acima da Squad, `?GClass81` (75) ⚠️ acima da Squad, `Malfunction` (73) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `Warn` (65) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass329` — FollowerBigPipeLayersStrategy — ShortName `BigPipe`

Papéis: followerBigPipe

**Grupo SAIN:** Goons (`BigBrainHandler.cs:277-292, :478-486`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (64), `SAIN : Combat Layer` (62)
- Remove (3): `Kill logic`, `Assault Building`, `Enemy Building`
- Nomes da lista que **não existem** neste cérebro (11): `KnightFight`, `BirdEyeFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (62): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass330` — FollowerBirdEyeLayersStrategy — ShortName `BirdEye`

Papéis: followerBirdEye

**Grupo SAIN:** Goons (`BigBrainHandler.cs:277-292, :478-486`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (64), `SAIN : Combat Layer` (62)
- Remove (2): `Assault Building`, `Enemy Building`
- Nomes da lista que **não existem** neste cérebro (12): `KnightFight`, `BirdEyeFight`, `Kill logic`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (62): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass331` — FollowerBoarLayersStrategy — ShortName `FlBoarCl`, `FlBoarSt`

Papéis: followerBoar [closePatrol: false], followerBoarClose1 [closePatrol: true], followerBoarClose2 [closePatrol: true]

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `BoarGrenadeDanger`, `FBoarFght`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `ExURequest` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (74) ⚠️ acima da Squad, `BoarStationary` (70)

## `GClass332` — FollowerBullyLayersStrategy — ShortName `FollowerBully`

Papéis: followerBully

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `AdvAssaultTarget`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass339` — FollowerGluharAssaultLayersStrategy — ShortName `FollowerGluharAssault`

Papéis: followerGluharAssault

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `GluhAssKilla`, `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass341` — FollowerGluharScoutLayersStrategy — ShortName `FollowerGluharScout`

Papéis: followerGluharScout

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass340` — FollowerGluharProtectLayersStrategy — ShortName `FollowerGluharProtect`

Papéis: followerGluharSecurity, followerGluharSnipe

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (70)

## `BossKojaniyBrainClass` — FollowerKojaniyLayersStrategy — ShortName `FollowerKojaniy`

Papéis: followerKojaniy

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `FolKojEnemy`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad

## `GClass344` — FollowerKolontayAssaultStrategy — ShortName `FlKlnAslt`

Papéis: followerKolontayAssault

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass345` — FollowerKolontaySecutiryLayersStrategy — ShortName `KolonSec`

Papéis: followerKolontaySecurity

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass333` — FollowerSanitarLayersStrategy — ShortName `FollowerSanitar`

Papéis: followerSanitar

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (3): `FlSanFight`, `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (19): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Warn` (75) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass334` — FollowerTagillaLayersStrategy — ShortName `TagillaFollower`

Papéis: followerTagilla

**Grupo SAIN:** Followers (`BigBrainHandler.cs:254-275, :466-476`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (1): `Simple Target`
- Nomes da lista que **não existem** neste cérebro (21): `KnightFight`, `BoarGrenadeDanger`, `FBoarFght`, `SecurityKln`, `Kln_NIMH`, `FolKojEnemy`, `KlnForceAtk`, `KolontayAP`, `GluhAssKilla`, `KlnTrg`, `FlSanFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70)

## `GClass335` — FollowerZryachiyLayersStrategy — ShortName `Fl_Zraychiy`

Papéis: followerZryachiy

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass336` — GifterLayersStrategy — ShortName `Gifter`

Papéis: gifter

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (2): `Simple Target`, `AssaultHaveEnemy`
- Nomes da lista que **não existem** neste cérebro (20): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `Gifter` (70)

## `GClass324` — InfectedLayersStrategy — ShortName `None`

Papéis: infectedAssault, infectedPmc, infectedCivil, infectedLaborant

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass346` — MarksmanLayersStrategy — ShortName `Marksman`

Papéis: marksman

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass347` — PeacefullZryachiyEventLayersStrategy — ShortName `PeaceZryachiy`

Papéis: peacefullZryachiyEvent

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass348` — PmcBearLayersStrategy — ShortName `PmcBear`

Papéis: pmcBEAR [withPursuit: false]

**Grupo SAIN:** PMCs (`BigBrainHandler.cs:124-146, :371-386`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (4): `PmcBear`, `AdvAssaultTarget`, `AssaultHaveEnemy`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (11): `Request`, `KnightFight`, `PmcUsec`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Exfiltration` (79) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass349` — PmcLayersStrategy — ShortName `PMC`

Papéis: pmcBot [withPursuit: false], arenaFighterEvent [withPursuit: false]

**Grupo SAIN:** Raiders (PMC + papéis) (`BigBrainHandler.cs:166-183, :403-413`) · papéis afetados: pmcBot

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (4): `AdvAssaultTarget`, `Pmc`, `AssaultHaveEnemy`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (11): `Request`, `KnightFight`, `PmcBear`, `PmcUsec`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Assault Building`, `Enemy Building`, `PushAndSup`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass350` — PmcUsecLayersStrategy — ShortName `PmcUsec`

Papéis: pmcUSEC [withPursuit: false]

**Grupo SAIN:** PMCs (`BigBrainHandler.cs:124-146, :371-386`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Extract` (24), `SAIN : Squad Layer` (22), `SAIN : Combat Layer` (20)
- Remove (4): `PmcUsec`, `AdvAssaultTarget`, `AssaultHaveEnemy`, `Pursuit`
- Nomes da lista que **não existem** neste cérebro (11): `Request`, `KnightFight`, `PmcBear`, `Help`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `Assault Building`, `Enemy Building`, `PushAndSup`
- Vanilla que **sobra acima** da `Combat Layer` (20): `AvoidDanger` (80) ⚠️ acima da Squad, `Exfiltration` (79) ⚠️ acima da Squad, `Malfunction` (78) ⚠️ acima da Squad, `FightReqNull` (70) ⚠️ acima da Squad, `PeacecReqNull` (30) ⚠️ acima da Squad

## `GClass351` — RavangeZryachiyEventLayersStrategy — ShortName `RavangeZryachiy`

Papéis: ravangeZryachiyEvent

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass352` — SectactPriestEventStrategy — ShortName `Prst event`

Papéis: sectactPriestEvent

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass353` — SectantOniLayersStrategy — ShortName `Oni`

Papéis: sectantOni

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass361` — SectantPredvestnikLayersStrategy — ShortName `SctPredvst`

Papéis: sectantPredvestnik

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass362` — SectantPriestLayersStrategy — ShortName `SectantPriest`

Papéis: sectantPriest

**Grupo SAIN:** Bosses (`BigBrainHandler.cs:232-252, :454-464`) · papéis afetados: todos

- Adiciona: `SAIN : SAIN Debug` (99), `SAIN : Avoid Threat` (80), `SAIN : Squad Layer` (70), `SAIN : Combat Layer` (69)
- Remove (0): nenhuma
- Nomes da lista que **não existem** neste cérebro (22): `KnightFight`, `BirdEyeFight`, `BossBoarFight`, `BossGlFight`, `PrtFight`, `KojaniyB_Enemy`, `Bully Layer`, `KlnSolo`, `KolontayFight`, `KlnTrg`, `BossSanitarFight`, `Help`, `AdvAssaultTarget`, `AssaultEnemyFar`, `Hit`, `Simple Target`, `Pmc`, `AssaultHaveEnemy`, `Assault Building`, `Enemy Building`, `PushAndSup`, `Pursuit`
- Vanilla que **sobra acima** da `Combat Layer` (69): `GrenSuicide` (150) ⚠️ acima da Squad, `AvoidDanger` (130) ⚠️ acima da Squad, `Malfunction` (128) ⚠️ acima da Squad, `?GClass152` (120) ⚠️ acima da Squad, `Warn` (100) ⚠️ acima da Squad

## `GClass363` — SectantPrizrakLayersStrategy — ShortName `PrizrakSt`

Papéis: sectantPrizrak

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass360` — SectantWarriorLayersStrategy — ShortName `SectantWarrior`

Papéis: sectantWarrior

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass354` — ShooterBTRLayersStrategy — ShortName `BTR`

Papéis: shooterBTR

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## `GClass364` — TagillaHelperAgroStrategy — ShortName `HelperAgro`

Papéis: tagillaHelperAgro

**Sem camadas do SAIN** (cérebro fora das listas do `BigBrainHandler`). Fica 100% vanilla.

## Nomes de cérebro do SAIN que nenhum cérebro do EFT usa

`BossBoarSniper`, `FollowerBoar`, `FollowerBoarClose1`, `FollowerBoarClose2`, `FollowerKolontayAssault`, `FollowerKolontaySecurity`, `TagillaHelperAgro` (7)

## Resumo

| Classe | ShortName | Grupo SAIN | Removidas | Inexistentes | Vanilla acima da Combat Layer |
|---|---|---|---|---|---|
| `GClass355` | `Assault` | Scavs | 6 removidas | 7 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(65), PeacecReqNull(30) |
| `GClass310` | `ArenaFighter` | BloodHounds | 3 removidas | 12 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70), PeacecReqNull(30) |
| `GClass311` | `PMC` | Raiders (PMC + papéis) | 6 removidas | 9 inexistentes | AvoidDanger(80), Malfunction(78), Warn(73), FightReqNull(70), PeacecReqNull(30) |
| `GClass312` | `BossBoar` | Bosses | 1 removidas | 21 inexistentes | BoarGrenadeDanger(100), Warn(75) |
| `GClass313` | `BoarSniper` | — | sem SAIN |  |  |
| `GClass314` | `BossBully` | Bosses | 3 removidas | 19 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass338` | `BossGluhar` | Bosses | 3 removidas | 19 inexistentes | AvoidDanger(90), Malfunction(88) |
| `GClass342` | `Killa` | Bosses | 1 removidas | 21 inexistentes | AvoidDanger(80), Malfunction(78) |
| `GClass315` | `KillaAgro` | Bosses | 1 removidas | 21 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70) |
| `BossKnightBrainClass` | `Knight` | Goons | 4 removidas | 10 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass357` | `BossKojaniy` | Bosses | 1 removidas | 21 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass343` | `BossKolontay` | Bosses | 3 removidas | 19 inexistentes | AvoidDanger(90), Malfunction(88), Kln_NIMH(77) |
| `GClass316` | `BossPartisan` | Bosses | 1 removidas | 21 inexistentes | AvoidDanger(130), Malfunction(120), PrtFMN(110), PrtPst(100), PrtZrSvg(95), PrtBadTrg(85), PrtMany(80), PrtStalk(70) |
| `GClass317` | `BossSanitar` | Bosses | 3 removidas | 19 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass319` | `Tagilla` | Bosses | 1 removidas | 21 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70) |
| `GClass318` | `TagillaAgro` | Bosses | 0 removidas | 22 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70) |
| `GClass320` | `BossTest` | Bosses | 0 removidas | 22 inexistentes | AvoidDanger(180), TestLayer(100), TestLayer(80) |
| `GClass321` | `BossZryachiy` | — | sem SAIN |  |  |
| `GClass325` | `Obdolbs` | Others | 0 removidas | 15 inexistentes | AvoidDanger(80), ObdolbosFight(72) |
| `GClass322` | `CursAssault` | Scavs | 2 removidas | 11 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), GroupForce(50), PeacecReqNull(30) |
| `ExUsecBrainClass` | `ExUsec` | Rogues | 3 removidas | 12 inexistentes | AvoidDanger(100), GroupForce(95), ExURequest(80), ?GClass81(75), Malfunction(73), FightReqNull(70), Warn(65), PeacecReqNull(30) |
| `GClass329` | `BigPipe` | Goons | 3 removidas | 11 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass330` | `BirdEye` | Goons | 2 removidas | 12 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass331` | `FlBoarCl/FlBoarSt` | Followers | 2 removidas | 20 inexistentes | ExURequest(80), Malfunction(78), Warn(75), FightReqNull(74), BoarStationary(70) |
| `GClass332` | `FollowerBully` | Followers | 2 removidas | 20 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), FightReqNull(70) |
| `GClass339` | `FollowerGluharAssault` | Followers | 3 removidas | 19 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), FightReqNull(70) |
| `GClass341` | `FollowerGluharScout` | Followers | 2 removidas | 20 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), FightReqNull(70) |
| `GClass340` | `FollowerGluharProtect` | Followers | 2 removidas | 20 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), FightReqNull(70) |
| `BossKojaniyBrainClass` | `FollowerKojaniy` | Followers | 2 removidas | 20 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75) |
| `GClass344` | `FlKlnAslt` | — | sem SAIN |  |  |
| `GClass345` | `KolonSec` | — | sem SAIN |  |  |
| `GClass333` | `FollowerSanitar` | Followers | 3 removidas | 19 inexistentes | AvoidDanger(80), Malfunction(78), Warn(75), FightReqNull(70) |
| `GClass334` | `TagillaFollower` | Followers | 1 removidas | 21 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70) |
| `GClass335` | `Fl_Zraychiy` | — | sem SAIN |  |  |
| `GClass336` | `Gifter` | Bosses | 2 removidas | 20 inexistentes | AvoidDanger(80), Malfunction(78), Gifter(70) |
| `GClass324` | `None` | — | sem SAIN |  |  |
| `GClass346` | `Marksman` | — | sem SAIN |  |  |
| `GClass347` | `PeaceZryachiy` | — | sem SAIN |  |  |
| `GClass348` | `PmcBear` | PMCs | 4 removidas | 11 inexistentes | AvoidDanger(80), Exfiltration(79), Malfunction(78), FightReqNull(70), PeacecReqNull(30) |
| `GClass349` | `PMC` | Raiders (PMC + papéis) | 4 removidas | 11 inexistentes | AvoidDanger(80), Malfunction(78), FightReqNull(70), PeacecReqNull(30) |
| `GClass350` | `PmcUsec` | PMCs | 4 removidas | 11 inexistentes | AvoidDanger(80), Exfiltration(79), Malfunction(78), FightReqNull(70), PeacecReqNull(30) |
| `GClass351` | `RavangeZryachiy` | — | sem SAIN |  |  |
| `GClass352` | `Prst event` | — | sem SAIN |  |  |
| `GClass353` | `Oni` | — | sem SAIN |  |  |
| `GClass361` | `SctPredvst` | — | sem SAIN |  |  |
| `GClass362` | `SectantPriest` | Bosses | 0 removidas | 22 inexistentes | GrenSuicide(150), AvoidDanger(130), Malfunction(128), ?GClass152(120), Warn(100) |
| `GClass363` | `PrizrakSt` | — | sem SAIN |  |  |
| `GClass360` | `SectantWarrior` | — | sem SAIN |  |  |
| `GClass354` | `BTR` | — | sem SAIN |  |  |
| `GClass364` | `HelperAgro` | — | sem SAIN |  |  |
