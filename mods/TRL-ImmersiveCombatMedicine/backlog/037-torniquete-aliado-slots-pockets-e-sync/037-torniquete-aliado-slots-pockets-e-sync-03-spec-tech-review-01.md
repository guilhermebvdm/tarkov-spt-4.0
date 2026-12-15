# 037 — Spec Técnica Review 01 (Auditoria de Rede FIKA, UI de Bolsos e Edge Cases Item 036)

> **Alvos auditados:**
> - [037-torniquete-aliado-slots-pockets-e-sync-01-spec.md](./037-torniquete-aliado-slots-pockets-e-sync-01-spec.md)
> - [037-torniquete-aliado-slots-pockets-e-sync-02-spec-tech.md](./037-torniquete-aliado-slots-pockets-e-sync-02-spec-tech.md)
> **Fontes conferidas:** `Assembly-CSharp` (`ContainedGridsView.cs`, `TemplatedGridsView.cs`, `GridView.cs`, `SearchableSlotView.cs`, `TraderControllerClass.cs`, `StashGridClass.cs`), `FIKA modded-V4` (`FikaClient.cs`, `FikaServer.cs`, `HostInventoryController.cs`, `ClientInventoryController.cs`, `ObservedInventoryController.cs`, `CoopGame.cs`), `TRL-ICM modded-V6` (`BandAidNetworkHandler.cs`, `MedicalLogic.cs`, `BandAidController.cs`, `TourniquetManager.cs`, `TourniquetInventoryUIPatches.cs`, `RealisticBleedingPatches.cs`)

---

## 1. Resumo da Auditoria

A revisão identificou **7 pontos críticos** entre comportamento de rede do FIKA, hierarquia de UI do EFT nos Bolsos, ciclo de vida de descarte/remoção e integração com o Item 036. Todos possuem solução determinística sem modificar nenhum arquivo do `FIKA modded-V4` nem JSONs originais do SPT.

---

## 2. Achados Técnicos e Resoluções Obrigatórias

### 🔴 REV-01-01 — Desync no Host (`ObservedInventoryController`) se o torniquete for criado apenas no cliente do Paciente
- **Risco identificado:** `TraderControllerClass.AddAndRaiseEvents` (`TraderControllerClass.cs:1744`) é uma operação **puramente local** (não gera `BaseInventoryOperationClass` nem envia `InventoryPacket`). Se apenas o paciente criar o torniquete em `tq_ally_1` localmente, quando ele posteriormente mover o item para a mochila ou dropar (`MoveOperationClass` / `RemoveOperationClass`), o `FikaServer` (`FikaServer.cs:644`) chamará `player.InventoryController.CreateOperationFromDescriptor` na cópia `ObservedInventoryController` do Host, falhará com `Item not found` e forçará `ResyncInventoryIdPacket`.
- **Verificação pendente na implementação (checar assinatura exata antes de codar):** confirmar se `ObservedInventoryController` herda de `TraderControllerClass` e aceita `AddAndRaiseEvents(tqItem, address)` (em caso de método sobrescrito `SearchController`/eventos no observado, validar `null` guards para `SearchController` / `Owner`).
- **Resolução obrigatória na Spec:**
  1. `AllyTourniquetTransferPacketV1` **deve ser processado pelo Host e por todos os peers** (não apenas pelo paciente): o paciente escolhe `TargetGridId` (`tq_ally_1..4`) e gera `NewItemId` (`MongoID`), aplica localmente e transmite `AllyTourniquetTransferPacketV1` (com relay no Host para todos os peers);
  2. Host (`FikaServer`) e demais observadores inserem o mesmo `Item` (`NewItemId`, `ItemTemplateId`) no mesmo `TargetGridId` do `InventoryController` do paciente;
  3. Assim, toda movimentação futura do paciente (`MoveOperationClass` / `RemoveOperationClass` / `Bind`) encontra o `ItemId` no Host e nos observadores com zero `ResyncInventoryIdPacket`.

---

### 🔴 REV-01-02 — Corrida temporal entre descarte no Médico e handshake / cancelamento
- **Risco identificado:** O médico só agenda `DiscardItemNetworked(doctor, item)` depois que termina `UseTime` + liberação das mãos (`MedicalLogic.cs:527`). Porém:
  - Em `ApplyTreatment` (remoto, `MedicalLogic.cs:62-99`), hoje `RegisterPendingConsume` é chamado **antes** do `TreatmentReport` voltar do paciente;
  - Se o médico fechar/morrer ou desconectar logo após o `TreatmentReport` antes da coroutine de descarte rodar, ou se o paciente **recusar/estiver sem espaço** na hora da aplicação (ex.: outro aliado acabou de aplicar o 4º torniquete no meio do `UseTime`), o médico não pode perder o item sem aplicar nem o paciente pode receber torniquete duplicado.
- **Resolução obrigatória na Spec:**
  1. Quando `stats.IsTourniquet && !isRemotePatient`? Não — bots não usam `TourniquetManager`. Quando `stats.IsTourniquet && isRemotePatient` (aliado humano coop):
     - No `BandAidHealCheckPacketV2` (Step 1), paciente já reserva/valida `tq_ally_1..4` livre + membro periférico;
     - Na execução autoritativa (`ApplyFullTreatmentLocally`), paciente só retorna `TreatmentReport` (`cost = 1f`, `bodyPart = tqPart`) se `FindFreeAllyPocketGrid` **e** `TourniquetManager.Apply` sucederam; se por corrida de 2 médicos simultâneos não houver mais membro/slot válido, retorna `cost = 0f` e `BandAidTreatmentReportPacketV3` não descarta o item do médico!
  2. Em `ResolvePendingConsumeFromReport` (`MedicalLogic.cs:416+`): se `templateId` for torniquete e `costAmount <= 0f`, **cancelar o pendente sem chamar `ConsumeSafe`**.

---

### 🟠 REV-01-03 — Estrutura Real dos `GridView` nos Bolsos (`TemplatedGridsView` vs `GeneratedGridsView`)
- **Risco identificado:** Em `ContainedGridsView.cs:46-65`, `ContainedGridsView.CreateGrids` olha se o item possui `GridLayoutComponent`:
  - `GeneratedGridsView` usa `Array.ConvertAll(compoundItem.Grids, ...)` (já cria 8 `GridView`s automaticamente);
  - `TemplatedGridsView` usa `_presetGridViews` (fixo no prefab com 4 slots para Pockets vanilla) e faz `for (int i = 0; i < gridViews.Length && i < array.Length; i++)` (`ContainedGridsView.cs:61`), **cortando silenciosamente** os `tq_ally_1..4` se não forem clonados!
- **Resolução obrigatória na Spec:**
  - Não assumir qual dos dois `ContainedGridsView` cada template de Bolsos (`627a4e6b...`, `65e080be...`, `557ffd19...`) instancia: fazer Prefix/Postfix direto em `Show` verificando:
    - se existir algum `StashGridClass` com ID `tq_ally_*` ainda sem `GridView` pareado em `gridViews`, clonar o `GridView` 1×1 do bolso e construir `GridView[]` completo para `ContainedGridsView.Show`;
    - posicionar os `GridView`s de `tq_ally_*` em uma **linha horizontal dedicada (`TRL_AllyTourniquetRow`) logo ABAIXO dos bolsos originais (`pocket1..4`)** — nunca ao lado — garantindo empilhamento vertical limpo sem colidir com o slot de Dogtag e mantendo `_specSlotsPanel` por último (`SetAsLastSibling`);
    - inspecionar no mesmo Hook se a placa visual do fundo do `GridView` é o próprio componente `Image` do `GridView` (excluindo explicitamente `_highlightPanel`) para tingir com o tom **vermelho meio transparente / vinho** sem afetar o verde/vermelho de hover de drag-and-drop.

---

### 🟠 REV-01-04 — Recarregamento da Visibilidade em Tempo Real sem Fechar o Inventário
- **Risco identificado:** O jogador pode abrir o Inventário já com um `tq_ally_1` ocupado, clicar em **`Remover torniquete`** (ou duplo clique), continuar com a janela de Inventário aberta/reabrindo quando o item for movido para a mochila. Se `gridView.gameObject.SetActive(occupied)` só rodar em `ContainedGridsView.Show`, o slot vazio pode continuar visível como um quadrado vinho morto até fechar e reabrir a tela!
- **Resolução obrigatória na Spec:**
  - Hookar também `GridView.OnItemAdded` / `GridView.OnItemRemoved` (ou subscrever via evento do `StashGridClass` / método chamado após `Move`/`Remove` na `AllyPocketGridManager`) para reavaliar imediatamente `gridView.gameObject.SetActive(occupied)`, `rowContainer.SetActive(anyOccupied)` e disparar `LayoutRebuilder.ForceRebuildLayoutImmediate` no container pai sempre que um item entrar ou sair de um `tq_ally_*` enquanto o painel de Bolsos estiver aberto.

---

### 🟡 REV-01-05 — O que fazer no Bot do Host quando `stats.IsTourniquet` é usado?
- **Risco identificado:** `MedicalLogic.ApplyTreatment` (no caminho de paciente **local** = médico curando um bot spawnado localmente no Host, onde `hc is ActiveHealthController && player.IsAI`) atualmente tem apenas `RemoveEffectNative` / `ActiveHealthController.RemoveNegativeEffects` ou falta explícita de respeito à regra "bots excluídos" caso `MedicalLogic.ApplyTreatment` tente chamar `TourniquetManager`!
- **Verificação:** Ler `MedicalLogic.cs:100-190` antes de editar `MedicalLogic.cs` para garantir que bots locais continuem sendo curados diretamente pelo fluxo de efeito simples (`StopsHeavyBleed`) sem tentar inserir nada em `tq_ally_1..4` e sem entrar em `TourniquetManager` (`patient.IsAI` já é barrado na linha 146 do `TourniquetManager.Apply`).

---

### 🟡 REV-01-06 — Paciente Extraído com Item em `tq_ally_X` e True Bypass Desligado
- **Risco identificado:**
  1. Se o jogador extrair com um torniquete aplicado no membro (dentro de `tq_ally_1`), o perfil é salvo no SPT com o item dentro do container `tq_ally_1` de `Pockets`;
  2. Na volta ao menu/Hideout/Stash, `TourniquetManager` já foi limpo no fim da raid, mas se `tq_ally_X` continuasse escondido (`!IsRealisticBleedingActive` ou lógica só-raid), o torniquete ficaria "preso invisível" no inventário do personagem;
  3. Por outro lado, se o jogador desligar o True Bypass no F12 e não tiver nada em `tq_ally_1..4`, todos devem ficar 100% invisíveis.
- **Resolução obrigatória na Spec:**
  - Regra única de visibilidade UI:
    `bool visible = IsAllyTourniquetGrid(grid) && (grid.Items.Any() && (IsInMenuOrHideout || TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive));`
    *(Ou mais simples: `bool visible = grid.Items.Any()`! Se há item físico ali — inclusive após extração ou com True Bypass religado/desligado em Stash — o usuário SEMPRE vê o item e pode puxá-lo para fora; assim que sai, `grid.Items.Any()` vira `false` e o grid desaparece imediatamente!)*
  - Regra de trava de entrada (`CheckCompatibility`): **sempre** `false` para ação manual (drag-in nunca entra em `tq_ally_*`), em raid ou no Stash, garantindo que o jogador nunca use `tq_ally_1..4` como 4 slots extras de loot!

---

### 🟡 REV-01-07 — Cirurgia em Aliado (`BandAidHealCheckPacketV2` + `ObservedHealthController`)
- **Risco identificado:** Em `MedicalLogic.CanUseItem(patient, stats)` (`MedicalLogic.cs:695-699`), quando `stats.IsSurgery` é testado no lado do médico **antes** do handshake, ele chama `GetBlackedPart(hc)` diretamente no `ObservedHealthController` do aliado:
  - Se o aliado tem um braço **não zerado** com `HeavyBleeding`, `GetBlackedPart` retorna `Common` e o médico nem sequer envia `BandAidHealCheckPacketV2` ao paciente!
  - Se o aliado tem uma perna zerada por **necrose**, `GetBlackedPart` no médico retorna a perna, manda o check e só o paciente sabe que está necrótica.
- **Resolução obrigatória na Spec:**
  - Em `MedicalLogic.CanUseItem(patient, stats)` para `isRemotePatient && stats.IsSurgery`:
    - Se `TRLImmersiveCombatMedicinePlugin.IsRealisticBleedingActive`, **permitir o envio do handshake `BandAidHealCheckPacketV2` se o paciente estiver vivo** (assim o paciente valida com seu `ActiveHealthController` real: membro zerado não-necrótico OU membro com `HeavyBleeding` não-necrótico!);
    - Quando `IsRealisticBleedingActive == false`, manter a verificação atual (`GetBlackedPart(hc) != Common`) preservando o True Bypass 100%.
  - Em `BandAidNetworkHandler.ApplyFullTreatmentLocally` (`stats.IsSurgery`):
    - Implementar `MedicalLogic.ResolveAllySurgeryTarget(activeHc, profileId, out EBodyPart part, out bool isDestroyedPart)`:
      1. Primeiro procura membro zerado (`IsBodyPartDestroyed`) que **não** seja `IsNecrotic(profileId, p)`;
      2. Se não houver, e `IsRealisticBleedingActive && !patient.IsAI`, procura membro vivo com `HeavyBleeding` que **não** seja `IsNecrotic(profileId, p)`;
      3. Se `isDestroyedPart`: chama `ApplySurgeryFromNetwork` (`RestoreBodyPart`) **e**, se esse membro também tinha `HeavyBleeding` ativo no momento (`IsRealisticBleedingActive`), remove `HeavyBleeding`, aplica `LightBleeding` e chama `TourniquetManager.MarkWoundTreated`;
      4. Se `!isDestroyedPart` (cirurgia apenas de `HeavyBleeding`): remove `HeavyBleeding`, aplica `LightBleeding` e chama `TourniquetManager.MarkWoundTreated` (sem `RestoreBodyPart`).

---

## 3. Veredicto da Review 01

**APROVADO PARA IMPLEMENTAÇÃO**, condicionado ao cumprimento rigoroso dos itens `REV-01-01` a `REV-01-07` durante a codificação e validação do build em `Release` (`0 Erro(s)`) tanto em `TRLImmersiveCombatMedicine.Server` quanto em `TRL-ImmersiveCombatMedicine` (cliente).

### Verificações pontuais durante a implementação (antes de compilar):
1. Ler `ObservedInventoryController` (`FIKA`) e `TraderControllerClass.AddAndRaiseEvents` para confirmar se `AddAndRaiseEvents` funciona em `ObservedInventoryController` sem `NullReferenceException` em `SearchController` / `Owner`;
2. Ler `MedicalLogic.cs:100-190` para garantir preservação limpa do caminho de bot local (`IsAI`);
3. Inspecionar no prefab de runtime (ou `GridView.cs`) qual componente `Image` compõe o fundo da célula do `GridView` (excluindo `_highlightPanel`) para aplicar a cor vinho translúcida sem quebrar o highlight de arraste.
