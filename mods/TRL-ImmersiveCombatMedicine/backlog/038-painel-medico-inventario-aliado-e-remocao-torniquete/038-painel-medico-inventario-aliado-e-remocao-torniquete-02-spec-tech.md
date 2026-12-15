# 038 — Painel Médico do Aliado Integrado ao Inventário + Remoção de Torniquete por Clique Direito (Spec Técnica)

> **Spec Funcional:** [038-painel-medico-inventario-aliado-e-remocao-torniquete-01-spec.md](./038-painel-medico-inventario-aliado-e-remocao-torniquete-01-spec.md)
> **Workspace alvo:** `mods/TRL-ImmersiveCombatMedicine/modded-V6` (`v1.30.16` → `v1.30.17`)
> **Fontes validadas (SPT 4.0):**
> - `references/eft-decompiled/Assembly-CSharp/EFT.UI/InventoryScreen.cs` (`GClass3871`, `Show`, `Close`, `_itemsPanel`)
> - `references/eft-decompiled/Assembly-CSharp/EFT.UI/ItemsPanel.cs` (`_simpleStashPanel`, `_complexStashPanel`, `Show`)
> - `references/eft-decompiled/Assembly-CSharp/EFT/GamePlayerOwner.cs` (`TranslateInventoryScreenInput`, `CloseInventoryIfOpen`)
> - Referência conceitual (SPT 4.1, **não copiar símbolos**): `mods/healthyinventory/original/src/HealthyInventory/HealthColumn.cs`

---

## 1. Arquitetura (100% Nativa para SPT 4.0)

Diferente do `HealthyInventory` (que no SPT 4.1 usa `InventoryScreen.InventoryScreenController` e `ItemsPanel.UpdateEquipment` e apenas realoca o `_healthPanel` do próprio jogador), no **SPT 4.0** precisamos:
1. Hookar os métodos reais do **SPT 4.0**:
   - `InventoryScreen.Show(InventoryScreen.GClass3871 controller)` (`InventoryScreen.cs:493`)
   - `InventoryScreen.Close()` (`InventoryScreen.cs:664`)
   - `ItemsPanel.Show(...)` (`ItemsPanel.cs:219`)
2. Em vez de emprestar o `_healthPanel` do próprio médico, montar um **`AllyHealthInventoryColumn`** dedicado dentro do container pai de `_simpleStashPanel` (`Stash Panel`), renderizando os dados do **ALIADO** (`BandAidController.TargetPatient`) + **ECG** + **ícone de torniquete com clique direito (`IPointerClickHandler`)** + **zona de drop para itens médicos (`IDropHandler` / `ItemUiContext` drag hook)**.

---

## 2. Ciclo de Vida do Modo Médico no Inventário

### 2.1 Abertura (`BandAidController.ActivateMedicMode`)
1. Quando `ConfigAllyInventoryPanelEnabled.Value == true` (padrão):
   - Registra `_targetPatient = target`, `_isMedicModeActive = true`, `_isInventoryMedicSession = true`;
   - Se paciente for remoto (`!(target.HealthController is ActiveHealthController)`), envia `BandAidNetworkHandler.SendAllyMedicalSnapshotRequest(mainPlayer, target)`;
   - Abre o inventário nativo do médico de forma limpa via `GamePlayerOwner`:
     - `mainPlayer.SetInventoryOpened(true);` (mesma linha executada por `GamePlayerOwner.TranslateInventoryScreenInput(ECommand.ToggleInventory)` em `GamePlayerOwner.cs:836`!).
2. **Quando `ItemsPanel.Show(...)` executa (`ItemsPanel.cs:219`):**
   - **Condição de ativação:** `inRaid == true && lootItem == null && BandAidController.IsInventoryMedicSessionActive && BandAidController.TargetPatient != null`.
   - Oculta `_simpleStashPanel` e `_complexStashPanel` (já vêm inativos quando `lootItem == null`) e ativa `AllyHealthInventoryColumn.ShowFor(itemsPanel, targetPatient)`.
   - Quando **qualquer** condição acima for falsa (inventário normal do jogador, loot de caixa/corpo ou Stash fora da raid), `AllyHealthInventoryColumn.Hide()` garante que a coluna direita permanece **100% vanilla**.
3. **Ao fechar o inventário (`InventoryScreen.Close` Postfix):**
   - Chama `AllyHealthInventoryColumn.Hide()`;
   - Se `BandAidController.IsInventoryMedicSessionActive` estiver ativo e não estiver transitando para uma cura recém-disparada (`!_closingInventoryToStartHeal`), chama `BandAidController.Instance?.DeactivateMedicMode()`.
4. **Distância / morte durante inventário aberto:**
   - O loop existente em `BandAidController.Update()` (`BandAidController.cs:231-247`) continua vigiando distância (`MedicInteractDistance + 1f`) e vida do paciente: se exceder a distância ou morrer, fecha o inventário (`mainPlayer.PlayerOwner?.CloseInventoryIfOpen()` ou `CurrentScreenSingletonClass.Instance.CloseAllScreensForced()`) e chama `DeactivateMedicMode()`.

---

## 3. Sincronização de Estado Médico do Aliado (Rede FIKA)

### 3.1 Por que precisamos de Snapshot de Rede (`ObservedHealthController` não basta!)
No FIKA, `ObservedHealthController` sincroniza HP dos membros, mas **não expõe** de forma confiável para o médico:
- Quais membros têm `HeavyBleeding`, `LightBleeding`, `Fracture` ativos;
- Quais membros estão com **torniquete ativo** (`TourniquetManager.HasTourniquet`) e há quantos segundos / se já foram tratados (`WoundTreated`);
- Quais membros estão **necróticos** (`TourniquetManager.IsNecrotic`).

### 3.2 Novos Pacotes FIKA (`Patches/Medical/AllyMedicalHudPackets.cs`, usando `PacketEnvelope`)
1. **`AllyMedicalSnapshotRequestPacketV1 : INetSerializable`:**
   - `string DoctorProfileId`
   - `string PatientProfileId`
   - Enviado pelo médico ao abrir o painel (e opcionalmente em refresh periódico leve ~1.5s enquanto o painel está aberto).
2. **`AllyMedicalSnapshotPacketV1 : INetSerializable`:**
   - `string DoctorProfileId`
   - `string PatientProfileId`
   - `bool IsFainted`
   - `byte HeavyBleedMask` (bitmask dos 7 membros: bit `i` = `(int)EBodyPart`)
   - `byte LightBleedMask`
   - `byte FractureMask`
   - `byte TourniquetMask` (quais membros têm torniquete ativo)
   - `byte TourniquetTreatedMask` (quais torniquetes já tiveram a ferida tratada — permite colorir/sinalizar "Pronto p/ remover")
   - `byte NecroticMask` (quais membros estão necróticos)
   - `bool Valid`
   - **Tamanho total:** ~45 bytes (extremamente leve no Canal 3 `ReliableUnordered`!).
   - **Auto-push proativo:** sempre que o paciente aplicar/remover torniquete (`TourniquetManager.Apply` / `Remove`) ou receber tratamento (`ApplyFullTreatmentLocally`), pode notificar se houver médico examinando — ou o snapshot é reenviado imediatamente após `AllyTourniquetRemoveRequestPacketV1`!
3. **`AllyTourniquetRemoveRequestPacketV1 : INetSerializable`:**
   - `string DoctorProfileId`
   - `string PatientProfileId`
   - `byte BodyPart` (`LeftArm`..`RightLeg`)
   - `bool Valid`
   - **Fluxo no paciente (`OnAllyTourniquetRemoveRequestReceived`):**
     - Valida que `mainPlayer.ProfileId == packet.PatientProfileId` e `!mainPlayer.IsAI` e `mainPlayer.HealthController.IsAlive`;
     - Verifica `TourniquetManager.HasTourniquet(mainPlayer.ProfileId, bodyPart)`:
       - Chama `TourniquetManager.Remove(mainPlayer, bodyPart)` (que já dispara `TourniquetAllyPocketHelper.EvacuateAfterRemoval(mainPlayer, sourceItem)` limpando `tq_ally_X` de forma 100% sincronizada no FIKA!);
       - Envia imediatamente um novo `AllyMedicalSnapshotPacketV1` ao `DoctorProfileId` para o ícone sumir instantaneamente do painel do médico!

---

## 4. UI da Coluna Direita (`Patches/Medical/AllyHealthInventoryColumn.cs`)

### 4.1 Hierarquia Unity UI dentro do `Stash Panel`
- `AllyHealthInventoryColumn` (`MonoBehaviour`) anexado a um `GameObject("TRL_AllyHealthColumn")` filho de `itemsPanel._simpleStashPanel.transform.parent` (`Stash Panel`), com `anchorMin=(0,0)`, `anchorMax=(1,1)`, `offsetMin/Max=0`:
  1. **Painel de Fundo** (escuro tático consistente com o tema do inventário do EFT);
  2. **Header + Monitor ECG:**
     - Nome do paciente + badge de status (`ESTÁVEL` / `CRÍTICO` / `DESMAIADO`);
     - `RawImage` com a textura procedural do ECG (reaproveitando o mesmo gerador de forma de onda do `BandAidUI`, ~180×44px + leitura de BPM);
  3. **Grade / Corpo Anatômico dos 7 Membros:**
     - Layout limpo (Cabeça no topo; Braço Esq | Tórax/Estômago | Braço Dir no meio; Perna Esq | Perna Dir embaixo);
     - Cada `AllyLimbCard` exibe:
       - Nome do membro + `HP atual / máximo` + barra de progresso colorida;
       - Linha de ícones de efeitos (`HeavyBleeding`, `LightBleeding`, `Fracture`, `Necrose`);
       - **Botão/Ícone dedicado de Torniquete (`ico_tourniquet`)** quando o bit `TourniquetMask` estiver ligado naquele membro (com destaque visual verde-âmbar se `WoundTreated` = pronto para remover, ou vermelho-laranja se ainda sangrando);
       - Componente `AllyTourniquetIconClickHandler : MonoBehaviour, IPointerClickHandler` no ícone de torniquete (e no card do membro quando garroteado):
         - Em `OnPointerClick(PointerEventData eventData)`: se `eventData.button == PointerEventData.InputButton.Right` → chama `ShowTourniquetContextMenu(bodyPart, eventData.position)`!
  4. **Menuzinho de Contexto (`TRL_TourniquetContextMenu`):**
     - `GameObject` flutuante dentro do `TRL_AllyHealthColumn` (último sibling, acima de tudo), posicionado em `eventData.position`, contendo:
       - Fundo escuro com borda fina (estilo EFT `SimpleContextMenu`);
       - Botão **`Remover torniquete`** (com ícone `ico_tourniquet` + texto localizado via `MedicLocale.Get(MedicTextId.ContextRemoveTourniquet)`);
       - Overlay invisível (`Blocker`) atrás do menu que fecha o menuzinho ao clicar fora;
       - Ao clicar no botão: fecha o menuzinho, envia `BandAidNetworkHandler.SendAllyTourniquetRemoveRequest(mainPlayer, targetPatient, bodyPart)` (ou remove direto se paciente local/teste) e exibe feedback ao médico!
  5. **Zona de Drop de Itens Médicos (`AllyMedicalDropZone`):**
     - Implementa interação com drag-and-drop do inventário do médico:
       - Hook no `ItemView.OnEndDrag` / `DraggedItemView` ou `IDropHandler` sobre o `TRL_AllyHealthColumn`: quando o médico arrasta um `Item` presente no `ItemDatabase` (medkit, bandagem, torniquete, CALOK-B, tala, CMS, Surv12, injetor) e solta sobre o painel do aliado:
       - Cancela o drop de inventário (não joga fora no chão!), fecha o `InventoryScreen` (`_closingInventoryToStartHeal = true` → `CloseInventoryIfOpen()`), e dispara `BandAidController.Instance.StartHealWithItem(targetPatient, draggedItem)`!

---

## 5. Mapa de Arquivos Modificados / Criados

| Arquivo (`modded-V6`) | Tipo | Responsabilidade |
| --- | --- | --- |
| `Patches/Medical/AllyMedicalHudPackets.cs` | Novo | Pacotes `AllyMedicalSnapshotRequestPacketV1`, `AllyMedicalSnapshotPacketV1` e `AllyTourniquetRemoveRequestPacketV1` |
| `Patches/Medical/AllyHealthInventoryColumn.cs` | Novo | Coluna direita no `Stash Panel` (ECG + 7 membros + ícone de torniquete + clique direito → menuzinho `Remover torniquete` + zona de drop de remédios) + patches `InventoryScreen`/`ItemsPanel` |
| `Patches/Medical/BandAidNetworkHandler.cs` | Alterado | Registrar e tratar os 3 novos pacotes (snapshot + remoção remota de torniquete com relay no Host) |
| `Patches/Medical/BandAidController.cs` | Alterado | Abrir inventário em Modo Médico quando `ConfigAllyInventoryPanelEnabled == true`, método `StartHealWithItem(patient, item)` para drag-and-drop/clique, fechamento sincronizado |
| `Patches/Medical/TourniquetManager.cs` | Alterado | Expor snapshot de bitmasks (`BuildMasksForPlayer`) para alimentar `AllyMedicalSnapshotPacketV1` |
| `TRLImmersiveCombatMedicinePlugin.cs` | Alterado | Nova config F12 `ConfigAllyInventoryPanelEnabled` (default `true`) + bump `1.30.16` → `1.30.17` |
| `Patches/Medical/MedicLocale.cs` | Alterado | Textos localizados EN/PT para cabeçalho do painel, dica de clique direito e confirmação de remoção remota |
