# 037 — Transferência de Torniquete em Bolsos Ocultos e Alinhamento Coop Item 036 (Spec Técnica)

> **Spec Funcional:** [037-torniquete-aliado-slots-pockets-e-sync-01-spec.md](./037-torniquete-aliado-slots-pockets-e-sync-01-spec.md)
> **Workspaces alvo (100% autocontido no ICM):**
> - Servidor SPT 4.0 (novo módulo): `mods/TRL-ImmersiveCombatMedicine/server/TRLImmersiveCombatMedicine.Server` (`net9.0`, `SPTarkov.Server.Core 4.0.2`, `SPTarkov.DI 4.0.2`)
> - Cliente BepInEx: `mods/TRL-ImmersiveCombatMedicine/modded-V6` (`v1.30.15` → `v1.30.16`)
> **Fontes verificadas:** `references/eft-decompiled/Assembly-CSharp` (EFT 0.16.9), `mods/FIKA/modded-V4` (v2.10.8), `SPTarkov.Server.Core.dll 4.0.2`, `d:\Projetos\TRABALHO ATUAL\database\templates\items.json`

---

## 1. Arquitetura em Duas Camadas (Sem Alterar Core do SPT nem `FIKA modded-V4`)

1. **SPT 4.0 Server (`TRLImmersiveCombatMedicine.Server` — módulo próprio do ICM):**
   - Novo projeto `mods/TRL-ImmersiveCombatMedicine/server/TRLImmersiveCombatMedicine.Server/` com `ModMetadata.cs` (`AbstractModMetadata`) + serviço injetável `PocketsTourniquetGridsMod.cs` registrado com `[Injectable(TypePriority = OnLoadOrder.PostSptModLoader + 1)] : IOnLoad`;
   - No `OnLoad()`, percorre a tabela de itens do `DatabaseService` (`GetItems()`) para os templates de `Pockets` de jogador (`_parent == BaseClasses.POCKETS` / `"557596e64bdc2dc2118b4571"`, cobrindo pelo menos `627a4e6b255f7527fb05a0f6` Standard PMC, `65e080be269cbd5c5005e529` TUE/Unheard, `557ffd194bdc2d28148b457f` 1x4 base e quaisquer variantes customizadas com grids);
   - Anexa exatamente **4 grids `1x1`** (`tq_ally_1`, `tq_ally_2`, `tq_ally_3`, `tq_ally_4`) ao `Properties.Grids` de cada template de Bolso (idempotente por `Name` / `Id`).
2. **Cliente (`TRL-ImmersiveCombatMedicine`):**
   - **UI e Proteção dos Grids (`Patches/Medical/TourniquetAllyPocketGrids.cs`):** clona/expande `GridView`s na renderização de `ContainedGridsView`/`TemplatedGridsView`, oculta vazios (`SetActive(false)`), tinge ocupados com fundo vinho translúcido, bloqueia drag-and-drop manual *para dentro* e destrava movimentação *para fora* pós-remoção (inclusive no Stash fora da raid);
   - **Transferência Sincronizada no FIKA (`Patches/Medical/AllyTourniquetTransferPacket.cs` + `BandAidNetworkHandler.cs`):** descarta do médico e materializa o torniquete com o mesmo `MongoID` no `tq_ally_X` do paciente em **Host + Paciente + todos os peers observadores**;
   - **Alinhamento Item 036 (`MedicalLogic.cs`, `BandAidNetworkHandler.cs`, `TourniquetManager.cs`, `RealisticBleedingPatches.cs`):** vinculação do item transferido, pós-remoção inteligente (mover para bolso/rig/mochila → fallback drop), cirurgia em `HeavyBleeding`, bloqueio de necrose no handshake e conversão `Heavy → Light`.

---

## 2. Detalhamento Técnico — Servidor (`TRLImmersiveCombatMedicine.Server`)

### 2.1 Contrato Verificado em `SPTarkov.Server.Core 4.0.2`
Propriedades verificadas diretamente por reflexão em `SPTarkov.Server.Core.dll`:
- `SPTarkov.Server.Core.Models.Eft.Common.Tables.Grid`:
  - `string Name`, `string Id`, `string Parent`, `GridProperties Properties`, `string Prototype`
- `SPTarkov.Server.Core.Models.Eft.Common.Tables.GridProperties`:
  - `IEnumerable<GridFilter> Filters`, `int? CellsH`, `int? CellsV`, `int? MinCount`, `int? MaxCount`, `int? MaxWeight`, `bool? IsSortingTable`
- `SPTarkov.Server.Core.Models.Eft.Common.Tables.GridFilter`:
  - `HashSet<MongoId> Filter`, `HashSet<MongoId> ExcludedFilter`, `bool? Locked`

### 2.2 Schema Injetado nos Bolsos
Para cada `TemplateItem` cujo `Parent == new MongoId("557596e64bdc2dc2118b4571")` (`BaseClasses.POCKETS`) e `Properties?.Grids != null`:
- IDs determinísticos de 24 hex chars válidos como `MongoId` derivados do índice `1..4` + prefixo estável por template (ou IDs únicos determinísticos por `(templateId, index)` para evitar colisão de `_id` de `Grid` entre templates diferentes, mantendo `Name = "tq_ally_1"`..`"tq_ally_4"` consistente em todos os clientes);
- `Parent = template.Id.ToString()`;
- `Prototype = existingGrid.Prototype ?? "55d329c24bdc2d892f8b4567"` (mesmo `_proto` de `pocket1` verificado em `items.json:382864`);
- `Properties`:
  - `CellsH = 1`, `CellsV = 1`, `MinCount = 0`, `MaxCount = 0`, `MaxWeight = 0`, `IsSortingTable = false`;
  - `Filters`: `[ new GridFilter { Filter = [ "60098af40accd37ef2175f27" (CAT), "5e831507ea0a7c419c2f9bd9" (Esmarch) ], ExcludedFilter = [] } ]`.

**Decisão importante sobre Templates:**
Injetar em todos os templates com `_parent == BaseClasses.POCKETS` garante cobertura automática tanto do bolso Standard (`627a4e6b255f7527fb05a0f6`), quanto do Unheard/TUE (`65e080be269cbd5c5005e529`) e bolso base (`557ffd194bdc2d28148b457f`) caso algum jogador/classe os utilize, sendo 100% inofensivo para IA pois a UI só revela grids ocupados e bots nunca recebem torniquetes em `tq_ally_*`.

---

## 3. Detalhamento Técnico — UI dos Bolsos Ocultos (`TRL-ImmersiveCombatMedicine`)

### 3.1 Cadeia Real de Renderização no `Assembly-CSharp`
Verificado diretamente nos arquivos decompilados:
1. `ContainersPanel.Show` (`EFT.UI/ContainersPanel.cs:39-67`): instancia `_defaultSlotTemplate` (`SearchableSlotView`) para `EquipmentSlot.Pockets` e ajusta `HorizontalLayoutGroup.spacing += 10f`.
2. `SearchableSlotView.method_13` (`SearchableSlotView.cs:97-104`): chama `_searchableItemView.Show(compoundItem, ...)`.
3. `SearchableItemView.Show` (`SearchableItemView.cs:67-84`): instancia `ContainedGridsView.CreateGrids(...)` (retorna `TemplatedGridsView` quando há `GridLayoutComponent` ou `GeneratedGridsView` via `_containedGridsTemplate`).
4. `TemplatedGridsView.Show` (`TemplatedGridsView.cs:131-133`): chama `ContainedGridsView.Show(compoundItem, itemContext, _presetGridViews, _presetSlotViews, ...)`.
5. `ContainedGridsView.Show` (`ContainedGridsView.cs:54-65`):
   ```csharp
   StashGridClass[] array = compoundItem.Containers.OfType<StashGridClass>().ToArray();
   for (int i = 0; i < gridViews.Length && i < array.Length; i++)
   {
       gridViews[i].Show(array[i], itemContext, itemController, itemUiContext, filterPanel, magnify);
       UI.AddDisposable(gridViews[i]);
   }
   ```
   **Achado crítico:** se `Pockets` usar `TemplatedGridsView`, `_presetGridViews` tem comprimento `4` (vanilla) enquanto `compoundItem.Grids` tem `8` (4 normais + `tq_ally_1..4`). Sem expandir `gridViews` antes do loop, os 4 novos grids nunca seriam vinculados a um `GridView`.

### 3.2 Hook em `ContainedGridsView` / `TemplatedGridsView` (`TourniquetAllyPocketGrids.cs`)
1. Helper `IsAllyTourniquetGrid(StashGridClass grid)` → `grid != null && grid.ID != null && grid.ID.StartsWith("tq_ally_", StringComparison.Ordinal)`.
2. **Linha dedicada ABAIXO dos bolsos originais (`pocket1..4`):**
   - Os 4 grids `tq_ally_1..4` **não** são parentados ao lado de `pocket1..4` no mesmo `HorizontalLayoutGroup` (o que empurraria a largura horizontal do container e colidiria com o Dogtag).
   - Em vez disso, no Prefix de `ContainedGridsView.Show` / `TemplatedGridsView.Show` (quando `compoundItem` contém grids `tq_ally_*`):
     - Cria um `GameObject` filho dedicado (`"TRL_AllyTourniquetRow"`) com `RectTransform` + `HorizontalLayoutGroup` (`childAlignment = TextAnchor.UpperLeft`, `spacing` alinhado ao grid de bolso, `childControlWidth/Height = false`, `childForceExpandWidth/Height = false`) + `ContentSizeFitter` (`HorizontalFit = PreferredSize`, `VerticalFit = PreferredSize`);
     - Empilha essa linha **verticalmente abaixo** dos grids originais de bolso (`pocket1..4`) — garantindo `VerticalLayoutGroup` no container pai dos grids (`ContainedGridsView` / `_gridsContainer`, ou ajustando o container de `pocket1..4` em uma linha superior + `TRL_AllyTourniquetRow` imediatamente abaixo, preservando `_specSlotsPanel` por último como `SearchableSlotView.method_14` já faz com `_specSlotsPanel.SetAsLastSibling()`);
     - Clona `gridViews[0]` (ou o último `GridView` 1×1 do bolso) para cada `tq_ally_*` ausente em `gridViews`, parentando os clones **dentro de `TRL_AllyTourniquetRow`** (e se `GeneratedGridsView` já instanciou os `GridView`s extras, reparenta os `GridView`s de `tq_ally_*` para dentro de `TRL_AllyTourniquetRow`!), passando o array `GridView[]` completo para `ContainedGridsView.Show(...)`;
     - Registra `TRL_AllyTourniquetRow` e os clones no `UI.AddDisposable(...)` do `ContainedGridsView` para limpeza garantida em `Close()` / `Destroy`.
3. **Postfix em `ContainedGridsView.Show` + Reatividade em tempo real:**
   - Para cada `GridView` ligado a um `tq_ally_*`:
     - Armazena referência à linha `TRL_AllyTourniquetRow` e aos `GridView`s associados;
     - **Estado ocupado:** `occupied = grid.Items.Any()`;
     - `gridView.gameObject.SetActive(occupied)`: cada slot vazio fica oculto (`false`) e só aparece 1 por vez quando ocupado;
     - `rowContainer.SetActive(anyOccupied)`: quando todos os 4 `tq_ally_*` estão vazios, a linha inteira fica `SetActive(false)` (0 pixels de altura extra nos Bolsos); ao entrar/sair item, chama `LayoutRebuilder.ForceRebuildLayoutImmediate` no container pai para recalcular a altura imediatamente;
     - **Fundo vermelho meio transparente / vinho:** aplica tint em `Image` de fundo do `GridView` clonado (ex.: `Image` raiz ou filho direto de moldura/fundo, preservando `_highlightPanel` para drag hover — ex. `new Color32(115, 16, 28, 165)`), excluindo `_highlightPanel` pelo `FieldInfo` já conhecido em `GridView.cs:181`.

### 3.3 Bloqueio de Inserção Manual vs Saída Livre (`StashGridClass` + `GridView`)
- **Prefix/Postfix em `StashGridClass.CheckCompatibility(Item item)` (`StashGridClass.cs:594`):**
  - Se `IsAllyTourniquetGrid(__instance)`:
    - Quando `AllyPocketTransferContext.IsAuthorizedInsert` for `true` (apenas durante a materialização programática do pacote de rede), permite normalmente se for `CAT`/`Esmarch`;
    - Em **qualquer tentativa manual/nativa** (drag-and-drop do jogador, `Ctrl+Click` rápido, loot auto-sort, ou se `IsRealisticBleedingActive == false`), retorna `false`!
    - Como `CheckCompatibility` é chamado para *colocar* item no grid (nunca para *retirar*), o jogador consegue arrastar o torniquete **para fora** de `tq_ally_X` assim que o torniquete for removido do membro e destravado por `TourniquetManager`, mas nunca consegue enfiar itens lá dentro!
- **Auto-evacuação pós-remoção (`TourniquetManager.Remove` / `ReleaseAllyPocketTourniquet`):**
  - Quando o paciente conclui a remoção de um torniquete cuja `CurrentAddress` pertence a um `tq_ally_*`:
    1. Primeiro `TourniquetManager` remove a trava (`_active.Remove`), atualiza `ItemView` para normal;
    2. Agenda/executa movimentação imediata (`TryMoveOutOfAllyPocket(player, item)`):
       - Busca endereço livre em: `Pockets` (apenas grids não-`tq_ally_*`) → `TacticalVest` → `Backpack` (via `StashGridClass.FindLocationForItem(item)`);
       - Se encontrar endereço livre: executa `InteractionsHandlerClass.Move(item, targetAddr, player.InventoryController, simulate: true)` via `TryRunNetworkTransaction(...)` — `tq_ally_X` fica vazio e desaparece imediatamente;
       - Se o inventário estiver 100% cheio *na retirada*: chama `player.InventoryController.ThrowItem(item, downDirection: false, ...)` (dropa no chão aos pés apenas após ser desaplicado do membro, com fallback para `DiscardItemNetworked` caso o throw falhe).
    3. Atualiza visibilidade de `tq_ally_*` (`RefreshAllyPocketGridViews()`).

---

## 4. Detalhamento Técnico — Transferência e Sincronia FIKA (`Inventory` + Rede)

### 4.1 Por que `AllyTourniquetTransferPacketV1` é Obrigatório no FIKA
Verificado em `Mods/FIKA/modded-V4/Fika.Core`:
- `HostInventoryController` e `ClientInventoryController` replicam operações via `InventoryPacket` contendo `BaseDescriptorClass`;
- `InteractionsHandlerClass.Add` não possui `BaseDescriptorClass` no protocolo de raid online do EFT (`MoveDescriptorClass` exige `player.FindItemById(ItemId)` em item preexistente e dono válido);
- Se o cliente paciente criasse o torniquete apenas localmente via `AddAndRaiseEvents`, o `ObservedInventoryController` do **Host** (e dos demais peers) **não teria o `Item.Id`**, fazendo qualquer movimentação posterior (`MoveDescriptorClass` para mochila ou `RemoveOperationClass`) falhar no Host (`"Item not found"` + `ResyncInventoryIdPacket`).

### 4.2 Fluxo Sincronizado Lockstep (Zero Alterações no `FIKA modded-V4`)
1. **Novo pacote `AllyTourniquetTransferPacketV1 : INetSerializable`** (usando `PacketEnvelope`, seguindo o padrão rigoroso de `BandAidHealPacket.cs`):
   - `string DoctorProfileId`
   - `string PatientProfileId`
   - `string NewItemId` (novo ID de 24 hex chars gerado com `new MongoID(true).ToString()`)
   - `string ItemTemplateId` (`CAT` ou `Esmarch`)
   - `string TargetGridId` (`tq_ally_1`..`4`)
   - `byte BodyPart` (`LeftArm`..`RightLeg`)
   - `bool Valid` (não serializado — proteção contra pacote truncado).
2. **Ordem autoritativa na aplicação (`MedicalLogic` / `BandAidController` / `BandAidNetworkHandler`):**
   - **Step 1 — Handshake (`BandAidHealCheckPacketV2`):**
     - No paciente (`OnHealCheckReceived`), se `IsRealisticBleedingActive && stats.IsTourniquet`:
       - Usa `FindBestAllyTourniquetTarget(activeHc, patient.ProfileId)` em vez de aceitar qualquer `HeavyBleeding`: requer membro periférico com `HeavyBleeding` **sem** torniquete ativo **e** pelo menos um grid `tq_ally_1..4` livre em `Pockets`;
       - Se falhar, responde `Approved = false`, `DenyReasonId = MedicDenyReasonId.NoCompatibleWound` (ou novo motivo específico se desejado, ou mensagem clara via `MedicLocale`).
   - **Step 2 — Médico conclui animação (`ApplyTreatment` → paciente remoto humano):**
     - Médico **agenda/executa descarte** do seu torniquete (`DiscardItemNetworked(doctor, item)` — `RemoveOperationClass` nativo do FIKA, replica para Host/peers removendo o item do médico);
     - Médico envia `BandAidHealPacketV2` (`ApplyFullTreatment = true`) com `TemplateId` do torniquete usado.
   - **Step 3 — Paciente recebe `BandAidHealPacketV2` (`ApplyFullTreatmentLocally`):**
     - Seleciona membro alvo `tqPart` e o primeiro grid livre `targetGrid` dentre `tq_ally_1..4` nos bolsos do paciente;
     - Gera `string newItemId = new MongoID(player.Profile).ToString()` (ou `new MongoID(true)`);
     - Executa localmente em si mesmo **e** envia `AllyTourniquetTransferPacketV1` ao servidor FIKA (Host retransmite para todos os demais peers; se o próprio Host é o paciente, Host faz broadcast direto para todos os clientes);
     - Envia `BandAidTreatmentReportPacketV3` ao médico (`cost = 1f`, `part = tqPart`) mantendo o fluxo de feedback e XP.
   - **Step 4 — Execução em Host, Paciente e Observadores (`OnAllyTourniquetTransferReceived`):**
     - Localiza `patient` em `GameWorld.AllAlivePlayersList` por `PatientProfileId`;
     - Guard de idempotência: se `patient.InventoryController` já contém `NewItemId`, ignora duplicata;
     - Resolve `StashGridClass targetGrid` pelo `TargetGridId` em `patient.Inventory.Equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem` (`CompoundItem.Grids`);
     - Dentro de `using (AllyPocketTransferContext.AllowInsert())`:
       - Cria item via `Singleton<ItemFactoryClass>.Instance.CreateItem(packet.NewItemId, packet.ItemTemplateId, null)`;
       - Insere via `patient.InventoryController.AddAndRaiseEvents(tqItem, targetGrid.CreateItemAddress(new LocationInGrid(0, 0, ItemRotation.Horizontal)))` (nota: só para `MainPlayer`/Client/Host ou também `ObservedInventoryController` — verificar na Review 01 se `ObservedInventoryController` aceita `AddAndRaiseEvents`!).
     - Se `patient.IsYourPlayer` (local): chama `TourniquetManager.Apply(patient, bodyPart, tqItem, fromRemoteAlly: true)` (com `SourceItem = tqItem` preenchido!), dispara `RefreshTrackedItemViews()`, `RefreshAllyPocketGridViews()` e `RefreshTrackedIcons()`.
     - Nos demais peers: registra `TourniquetManager` para `patient.ProfileId` se aplicável (para o examinador Band-Aid exibir o estado de torniquete do aliado com `_sprTourniquet`).

---

## 5. Detalhamento Técnico — Alinhamento Item 036 ↔ Cura de Aliado

### 5.1 Cirurgia em Aliado (`CMS` / `Surv12`)
- **Novo helper compartilhado em `MedicalLogic.cs` / `RealisticBleedingPatches.cs`:**
  - `CanApplySurgeryToPart(IHealthController hc, string profileId, EBodyPart part, bool isAi)`:
    - Se `!isAi && TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive && TourniquetManager.IsNecrotic(profileId, part)` → retorna `false`;
    - Se `hc.IsBodyPartDestroyed(part)` (`Current <= 0`) → retorna `true`;
    - Se `!isAi && TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive && HasEffect(hc, part, _heavyBleedType)` → retorna `true` (permite cirurgia em sangramento pesado mesmo sem membro zerado!).
  - **`MedicalLogic.GetSurgeryTarget(IHealthController hc, string profileId, bool isAi)`** (substitui/estende `GetBlackedPart`):
    - Prioridade 1: membro zerado (`Current <= 0`) não necrótico (Head/Chest excluded como no vanilla);
    - Prioridade 2 (se `IsRealisticBleedingActive && !isAi`): membro periférico/torso com `HeavyBleeding` não necrótico (priorizando membro já com torniquete ou qualquer membro com `HeavyBleeding`).
  - **Handshake remoto (`MedicalLogic.CanUseItem`):**
    - Em paciente remoto (`isRemotePatient == true`): quando `stats.IsSurgery`, **não confiar apenas em `GetBlackedPart(ObservedHC)`** se `IsRealisticBleedingActive == true`! Motivo: `ObservedHC` não conhece `HeavyBleeding` nem `IsNecrotic` com autoridade; se o membro parecer válido no `ObservedHC` ou se `IsRealisticBleedingActive == true`, deixar o handshake ir até o paciente (`OnHealCheckReceived` valida com `ActiveHealthController` autoritativo!). *(Se todos os membros no `ObservedHC` já estão > 0 HP E `IsRealisticBleedingActive == false`, recusa localmente como antes.)*
  - **Aplicação da cirurgia no paciente (`BandAidNetworkHandler.ApplyFullTreatmentLocally` & `MedicalLogic.ApplySurgery`):**
    - Se `targetPart` está zerado (`Destroyed`): executa `RestoreBodyPart(targetPart, penalty)` como hoje (e se também tiver `HeavyBleeding` no membro restaurado + `!patient.IsAI && IsRealisticBleedingActive`, converte `HeavyBleeding → LightBleeding` + `MarkWoundTreated`);
    - Se `targetPart` **não** está zerado, mas tem `HeavyBleeding` (`!patient.IsAI && IsRealisticBleedingActive`): não chama `RestoreBodyPart` (já vivo), mas remove `HeavyBleeding`, injeta `LightBleeding` usando o helper seguro do `RealisticBleedingPatches` (`AddLightBleeding` / sem corromper generic sharing de `method_16<LightBleeding>`) e chama `TourniquetManager.MarkWoundTreated(patient.ProfileId, targetPart)`.

### 5.2 Hemostáticos & Medkits em Aliado
- Já implementado parcialmente em `BandAidNetworkHandler.cs:552-560`: manter `RemoveEffectNative(HeavyBleeding)` + `TourniquetManager.MarkWoundTreated(patient.ProfileId, target)` quando `IsRealisticBleedingActive && !patient.IsAI`.
- Validar no handshake remoto (`MedicalLogic.CanUseItem` / `OnHealCheckReceived`): para torniquete, verificar `HasTourniquet` + membro periférico + slot `tq_ally_*` livre.

---

## 6. Mapa de Arquivos Modificados / Criados

| Projeto | Arquivo | Tipo | Responsabilidade |
| --- | --- | --- | --- |
| `TRL-ICM (server)` | `server/TRLImmersiveCombatMedicine.Server/TRLImmersiveCombatMedicine.Server.csproj` + `ModMetadata.cs` + `PocketsTourniquetGridsMod.cs` | Novo | Módulo SPT 4.0 próprio do ICM: injeta `tq_ally_1..4` (`1x1`, filtro CAT/Esmarch) nos templates `BaseClasses.POCKETS` em `PostSptModLoader + 1` |
| `TRL-ICM (modded-V6)` | `Patches/Medical/AllyTourniquetTransferPacket.cs` | Novo | Pacote de rede FIKA (Host+Client+Observadores) para criação idempotente do torniquete em `tq_ally_X` |
| `TRL-ICM (modded-V6)` | `Patches/Medical/TourniquetAllyPocketGrids.cs` | Novo | Expansão dinâmica de `GridView`, ocultação vazia (`SetActive(false)`), tint vinho, bloqueio entrada manual e refresh |
| `TRL-ICM (modded-V6)` | `Patches/Medical/TourniquetManager.cs` | Alterado | Suportar `SourceItem` físico vindo de aliado (`FromRemoteAlly` + `IsItemInUse`), e auto-evacuação pós-remoção (`TryMoveOutOfAllyPocket` → `ThrowItem`) |
| `TRL-ICM (modded-V6)` | `Patches/Medical/MedicalLogic.cs` | Alterado | `CanUseItem` / `GetSurgeryTarget` alinhados ao Item 036 (cirurgia em `HeavyBleed`, bloqueio necrótico, entrega remota de torniquete) |
| `TRL-ICM (modded-V6)` | `Patches/Medical/BandAidNetworkHandler.cs` | Alterado | Registrar `AllyTourniquetTransferPacketV1`, handshake inteligente de TQ/cirurgia, cirurgia `Heavy→Light`, transferência para `tq_ally_X` |
| `TRL-ICM (modded-V6)` | `Patches/Medical/RealisticBleedingPatches.cs` | Alterado | Expor helper seguro `ApplyPostSurgeryLightBleeding` (reuso sem duplicar reflexão de `method_16<LightBleeding>`) |
| `TRL-ICM (modded-V6)` | `Patches/Medical/MedicLocale.cs` | Alterado | Mensagem de recusa quando não há slot/membro periférico válido ou membro necrótico (se necessário) |
