# Item 040 — Revisão Técnica (`03-spec-tech-review-01`)

Auditoria técnica do código já escrito na `v1.30.27/28` + revisão preventiva do design da nova mecânica de **Conversão Instantânea no Loot** e **Dual Target em Quests** antes da implementação final.

---

## 1. Achados na Auditoria do Código Atual (`v1.30.28`)

### [PA-040-01] `MedicalContainersAndBloodBagMod.cs` — Quests ainda não incluem os novos Containers (Gap Real)
- **Status atual:** `v1.30.28` remove os 5 medkits originais das lojas dos traders, mas ainda **não** adiciona os IDs `67b100d00000000000000011..15` no `Target` das quests (`Templates.Quests`).
- **Impacto:** sem isso, o jogador não conseguiria entregar a nossa `Bolsa Médica Salewa` na quest *Shortage* da Therapist.
- **Ação obrigatória:** implementar `PatchQuestsForMedicalContainers()` no servidor SPT 4.0.

### [PA-040-02] `MedicalContainersAndBloodBagMod.cs` — `InjectorsCase` tem restrições de `DiscardLimit` / `CanRequireOnRagfair` e slots permitidos em Secure Containers
- **Análise:** ao clonar `InjectorsCase` (`619cbf7d23893217ec30b689`), os 5 containers herdam o `ParentId = SimpleContainer` (`5795f317245977243854e041`), o que é excelente porque já permite entrar em bolsos, coletes, mochilas e Secure Containers.
- **Ponto de atenção:** `InjectorsCase` tem `DiscardLimit = 0` (não pode ser dropado em raid se o servidor exigir limite de RMT!). Precisamos sobrescrever `DiscardLimit = -1` (ou remover limite de descarte) nos 5 containers para o jogador poder dropar uma Bolsa Salewa/IFAK no chão para um amigo em COOP sem ser destruída!

### [PA-040-03] `MedicalContainersAndBloodBagMod.cs` — Bolsos internos dentro de Bolsos (recursão de filtro)
- **Análise:** o `ExcludedFilter = [BaseClasses.SIMPLE_CONTAINER]` bloqueia corretamente colocar um Medkit-Container dentro de outro Medkit-Container (sem "boneca russa" infinita).
- **Ponto de atenção:** verificar se a **Bolsa de Sangue** (`Parent = MedKit`, que herda de `BaseClasses.MEDS`) passa no filtro `[BaseClasses.MEDS]`. **Confirmado:** `MedKit` → `Meds`, então Bolsa de Sangue, Bandagem, Torniquete, Tala, Hemostático, Estimulantes e CMS/Surv12 entram normalmente!

### [PA-040-04] `BloodBagVisualPatches.cs` — Offsets de calibração F12
- **Status atual:** no protótipo `TRL-BloodBagTest`, os sliders de `PosX/Y/Z`, `RotX/Y/Z`, `Scale` e `Pause` estavam no F12. No `BloodBagVisualPatches.cs` do ICM (`v1.30.28`), fixamos `(0,0,0)` sem sliders no F12.
- **Recomendação:** assim que você calibrar os valores exatos de `Pos/Rot/Scale` no `TRL-BloodBagTest`, travamos os valores calibrados como default no `BloodBagVisualPatches.cs` do ICM!

---

## 2. Revisão Preventiva da Nova Mecânica — Conversão Instantânea no Loot

### [PA-040-05] Edge Case: Medkit original já no inventário ao entrar na raid vs. looteado em raid
- **Análise:** escutar `InventoryController.AddItemEvent` com `Status == CommandStatus.Succeed` **apenas enquanto `GameWorld` está ativo** garante que só dispara quando o jogador **move/pega** um medkit original em raid (chão, caixa médica, cadáver de bot). Itens que já estavam no inventário no spawn da raid não disparam `AddItemEvent` novamente.

### [PA-040-06] Edge Case: Endereço (`ItemAddress`) na materialização FIKA (`MedkitLootConvertPacketV1`)
- **Risco:** se o jogador lootear a Salewa para dentro de uma **Mochila** ou **Colete** (que tem seu próprio `Item.Id` de container), o endereço precisa identificar `(ParentContainerItemId, GridName, LocationX, LocationY, Rotation)` — e não apenas `EquipmentSlot`!
- **Solução aprovada:** serializar no `MedkitLootConvertPacketV1`:
  - `PlayerProfileId` (string)
  - `NewItemId` (string — `MongoID` gerado pelo dono)
  - `ContainerTemplateId` (string — ex.: `67b100d00000000000000014`)
  - `ParentContainerItemId` (string — `gridAddress.Grid.ParentItem.Id`, funciona para Pockets, Vest, Backpack, SecureContainer ou até outro container!)
  - `GridName` (string — `gridAddress.Grid.ID`)
  - `LocX`, `LocY` (byte), `Rotation` (byte)
  - `SpawnedInSession` (bool — preserva *Found in Raid*!)
- **Fallback:** se o `ParentContainerItemId` + `(LocX, LocY)` já tiver sido ocupado entre o descarte e a chegada do pacote, faz fallback para `FindNormalInventoryAddress` (Pockets → Vest → Backpack).

### [PA-040-07] Edge Case: Jogador abrindo uma caixa médica e vendo "Salewa" antes de pegar
- **Comportamento esperado (confirmado com o usuário):** no chão / na caixa médica / no cadáver do bot, o item continua sendo a `Salewa` original (assim um bot que passar lá consegue lootear a Salewa normal). No instante em que o **jogador humano** pega/move para o próprio inventário, ela se converte instantaneamente na **Bolsa Médica Salewa (Container)** no mesmo slot, mantendo *Found in Raid*!

### [PA-040-08] Edge Case: Toggle de desligamento (`ConfigMedkitLootConversionEnabled`)
- Adicionar toggle no F12 (`ConfigMedkitLootConversionEnabled`, default `true`) + verificação se o template `67b100d00000000000000014` existe no `ItemFactoryClass` do cliente (se o servidor não tiver o módulo Item 040 ativado, o patch faz **True Bypass automático** e nunca descarta nada!).

---

## 3. Veredito da Revisão

- **Aprovado para implementação** após resolver os 4 itens levantados acima:
  1. `PatchQuestsForMedicalContainers()` no servidor (`PA-040-01`);
  2. `DiscardLimit = -1` nos 5 containers no servidor (`PA-040-02`);
  3. `MedkitLootConvertPacketV1` + listener `AddItemEvent` com auto-detecção do servidor (`PA-040-05`, `PA-040-06`, `PA-040-08`);
  4. Manter builds isolados em `builds/V6-...` sem copiar automaticamente para a pasta do jogo até aprovação final.
