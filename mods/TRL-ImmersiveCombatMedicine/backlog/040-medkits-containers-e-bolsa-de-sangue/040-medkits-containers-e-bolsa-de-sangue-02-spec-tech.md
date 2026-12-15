# Item 040 — Especificação Técnica (`02-spec-tech`)

- **Referência funcional:** `040-medkits-containers-e-bolsa-de-sangue-01-spec.md`
- **Alvos:** `TRLImmersiveCombatMedicine.Server` (.NET 9 / SPT 4.0) + `TRL-ImmersiveCombatMedicine` Client (netstandard2.1 / FIKA)

---

## 1. Arquitetura Servidor (`TRLImmersiveCombatMedicine.Server`)

### 1.1 Registro de Itens e Bundles (`MedicalContainersAndBloodBagMod.cs`)
- Prioridade DI: `OnLoadOrder.PostDBModLoader + 5`.
- `ModMetadata.IsBundleMod = true` + `bundles.json` mapeando `trl_icm/blood_bag.bundle`.
- Clona `InjectorsCase` (`619cbf7d23893217ec30b689`, parent `SimpleContainer`) para os 5 containers médicos, sobrescrevendo `Width`, `Height`, `Weight`, `BackgroundColor`, `Prefab` (reutilizando o `Prefab.Path` nativo do medkit original) e `Grids` (filtro `Filter: [BaseClasses.MEDS]`, `ExcludedFilter: [BaseClasses.SIMPLE_CONTAINER]`).
- Clona `Salewa` (`544fb45d4bdc2dee738b4568`) para a **Bolsa de Sangue** (`67b100d00000000000000001`), com `MaxHpResource = 400`, `HpResourceRate = 85`, `EffectsDamage = {}` (vazio) e `Prefab.Path = "trl_icm/blood_bag.bundle"`.

### 1.2 Dual Target em Quests (`PatchQuestsForMedicalContainers`)
- Percorre `databaseService.GetTables().Templates.Quests`.
- Para cada quest, percorre `Conditions.AvailableForFinish` (e `AvailableForStart`, se aplicável).
- Em toda condição cujo `ConditionType` seja `"FindItem"` ou `"HandoverItem"` e cuja lista `Target` contenha um dos 5 IDs vanilla (`VanillaIfakTpl`, `VanillaAfakTpl`, `VanillaCarTpl`, `VanillaSalewaTpl`, `VanillaGrizzlyTpl`), adiciona o respectivo ID de container (`67b100d00000000000000011..15`) à lista `Target` (sem duplicar).
- Resultado: tanto o medkit original quanto o container são aceitos na entrega e contagem *Found in Raid* da Therapist (ex.: *Shortage*).

### 1.3 Remoção Comercial dos Medkits Originais
- Remove ofertas dos 5 medkits originais apenas do `Assort` dos traders (`Items`, `BarterScheme`, `LoyalLevelItems`).
- **NÃO** modifica `Templates.Items` originais, `Locations` nem `Bots` — permitindo que bots continuem spawnando e looteando os medkits originais intactos no mundo.

---

## 2. Arquitetura Cliente — Conversão Instantânea no Loot (FIKA-Safe)

### 2.1 Por que NÃO fazer apenas troca local sem sincronização?
No FIKA (COOP):
- Cada item no inventário de um jogador precisa existir com o **mesmo `MongoID` e no mesmo endereço (`ItemAddress`)** tanto no `ClientInventoryController` do jogador quanto no `ObservedInventoryController` do **Host** (e demais peers).
- Se o cliente apenas trocasse o item localmente sem avisar o Host, a próxima movimentação/uso/extração daquele container causaria `Item not found` ou `ResyncInventoryIdPacket` no Host!

### 2.2 Fluxo Lockstep FIKA (`MedkitLootConvertPacketV1`)
Exatamente o mesmo padrão já provado e estável do **Item 037 (`AllyTourniquetTransferPacketV1`)**:

1. **Detecção no Dono (`MainPlayer` humano, `!player.IsAI`, em raid):**
   - Escuta a adição de item no `InventoryController` do `MainPlayer` (`InventoryController.AddItemEvent`, filtrando `eventArgs.Status == CommandStatus.Succeed`).
   - Verifica se:
     - `eventArgs.Item` é um dos 5 medkits vanilla mapeados (`CAR`, `Salewa`, `IFAK`, `AFAK`, `Grizzly`);
     - O destino (`eventArgs.To`) pertence ao inventário do `MainPlayer` (ex.: `Pockets`, `TacticalVest`, `Backpack`, `SecuredContainer` — **não** um container do mundo);
     - Não está em reentrância de conversão.
2. **Captura de metadados antes do descarte:**
   - Captura `originalItemId = item.Id`, `containerTemplateId = MapToContainer(item.TemplateId)`, `targetAddress = item.CurrentAddress` (mesmo grid, mesma coordenada `(x,y)` e rotação — garantido caber porque `Width x Height` é 100% idêntico!), e `spawnedInSession = item.SpawnedInSession` (preserva *Found in Raid*!).
3. **Execução coordenada (Descarte Networked + Materialização Lockstep):**
   - Passo A: executa `InteractionsHandlerClass.Discard(originalItem, controller, simulate: true)` via `TryRunNetworkTransaction` — assim o Host e todos os peers removem o medkit original de forma 100% nativa e autoritativa.
   - Passo B: no callback de sucesso do descarte (`!result.Failed`), gera `newItemId = new MongoID(true).ToString()` e:
     - Em **Solo/Offline**: materializa o novo container diretamente no mesmo `targetAddress` com `created.SpawnedInSession = spawnedInSession` via `controller.AddAndRaiseEvents(created, targetAddress)`.
     - Em **COOP (FIKA)**: envia `MedkitLootConvertPacketV1 { PlayerProfileId, NewItemId, ContainerTemplateId, SlotOrGridPath, LocationX, LocationY, Rotation, SpawnedInSession }`. O Host retransmite para todos os peers; Host, Dono e Observadores executam `AddAndRaiseEvents(created, address)` com o **mesmo `NewItemId`**!
4. **Bots (IA):**
   - `MainPlayer` é sempre humano; bots nunca disparam esse evento de conversão. Se um bot lootear uma Salewa do chão, ele pega a Salewa original intacta e se cura normalmente.
5. **Segurança fora da raid (Stash):**
   - O listener só roda **em raid** (`Singleton<GameWorld>.Instantiated`). Itens vanilla que o jogador eventualmente já tinha no Stash (ou ganhou de recompensa de quest) não são destruídos sem aviso fora da raid.

---

## 3. Arquitetura Cliente — Bolsa de Sangue (`BloodBagVisualPatches.cs`)

Já implementada e validada na `v1.30.28`:
- `BloodBagForceSyringeVariantPatch` (`Player.SetInHands` / `Player.Proceed`): trava `animationVariant = 1` antes da criação do `MedsController` e antes do envio pela rede FIKA.
- `BloodBagContinuousMethod6LockPatch` (`ObservedMedsControllerClass.method_6`) + `BloodBagContinuousSmethod10LockPatch` (`Player.MedsController.smethod_10`) + `CrossFadeInFixedTime("OUT TO USE S")` no `LateUpdate` e em `MedkitSemanticVariantDriver.Tick`: corrige o bug nativo do Animator da Salewa no modo contínuo.
- `BloodBagFirstPersonSpawnPatch` (`Player.MedsController.Spawn`) + `BloodBagThirdPersonFikaSpawnPatch` (`CoopObservedMedsController.Spawn`): oculta `salewa_mesh` e `bint`, ancora `blood_bag.bundle` em `HumanLPalm` (1ª pessoa) / `PlayerBones.LeftPalm` (3ª pessoa), e restaura `salewa_mesh` + `bint` em pooling quando o item seguinte for uma Salewa real.
- `BloodBagLootPhysicsPatch` (`GameWorld.CreateLootWithRigidbody`): garante `BoxCollider` sólido + `ContinuousDynamic` no drop.
