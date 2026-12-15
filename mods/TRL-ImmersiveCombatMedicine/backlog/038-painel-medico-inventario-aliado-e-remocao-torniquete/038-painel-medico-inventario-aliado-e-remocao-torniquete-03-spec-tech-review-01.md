# 038 — Spec Técnica Review 01 (Auditoria SPT 4.0 UI, Drag-and-Drop e Sincronia FIKA)

> **Alvos auditados:**
> - [038-painel-medico-inventario-aliado-e-remocao-torniquete-01-spec.md](./038-painel-medico-inventario-aliado-e-remocao-torniquete-01-spec.md)
> - [038-painel-medico-inventario-aliado-e-remocao-torniquete-02-spec-tech.md](./038-painel-medico-inventario-aliado-e-remocao-torniquete-02-spec-tech.md)
> **Fontes conferidas:** `Assembly-CSharp` (`InventoryScreen.cs`, `ItemsPanel.cs`, `GamePlayerOwner.cs`, `ItemView.cs`), `TRL-ICM modded-V6` (`BandAidController.cs`, `BandAidUI.cs`, `BandAidNetworkHandler.cs`, `TourniquetManager.cs`)

---

## 1. Resumo da Auditoria

Foram encontrados **6 pontos críticos** específicos do **SPT 4.0** e do sistema de drag-and-drop / rede do EFT que precisam estar fechados antes da codificação. Todos possuem mitigação limpa e verificável.

---

## 2. Achados Técnicos e Resoluções Obrigatórias

### 🔴 REV-01-01 — `ItemsPanel.Show` é `async Task` e só mostra a aba `Gear` após `await method_0(...)`
- **Risco identificado:** Em `ItemsPanel.cs:219-291`, `ItemsPanel.Show(...)` é `async Task`: o Postfix síncrono do Harmony roda no momento em que o método retorna a `Task` (antes do `await` terminar se `SplitInFrames == true`), o que pode fazer `AllyHealthInventoryColumn` ativar antes de `_simpleStashPanel` ser posicionado ou ser sobrescrito quando `Show` concluir.
- **Resolução obrigatória:**
  - Garantir criação/ativação da coluna direita no **Postfix de `ItemsPanel.Show`** **e** agendar um callback de continuação (ou coroutine de 1 frame / `OnEnable` do `AllyHealthInventoryColumn`) para confirmar que `_simpleStashPanel` e `_complexStashPanel` continuam ocultos e que `TRL_AllyHealthColumn` está como último sibling ativo dentro do `Stash Panel`.
  - Também no **Prefix de `ItemsPanel.Show`**: sempre esconder `AllyHealthInventoryColumn` primeiro se `lootItem != null || !inRaid || !BandAidController.IsInventoryMedicSessionActive`, impedindo qualquer resquício ao lootear corpos/caixas.

---

### 🔴 REV-01-02 — Drag-and-Drop nativo do EFT (`DraggedItemView`) não usa apenas `IDropHandler` do Unity padrão
- **Risco identificado:** No EFT, ao soltar um `ItemView` arrastado fora de um `GridView`/`SlotView` válido, o `ItemView.OnEndDrag` avalia `IContainer` (`GridView`/`SlotView`) via `EventSystem.RaycastAll` — se não achar um `IContainer`, o EFT pode ou cancelar o drag silenciosamente ou tentar jogar o item no chão se soltar sobre a área de drop!
- **Resolução obrigatória:**
  - **NÃO** depender só de `IDropHandler` sem interceptar o `OnEndDrag` do EFT:
    1. Verificar no `Assembly-CSharp` (`ItemView.cs` / `GridItemView.cs` → `OnEndDrag`) como o EFT decide entre cancelar e dropar no chão;
    2. Interceptar o drop quando `AllyHealthInventoryColumn.IsPointerOverColumn(eventData.position)` for `true` e o item arrastado for médico válido (`ItemDatabase.IsKnownMedicalItem(item.TemplateId)`), consumindo a operação (sem jogar o item no chão!) e disparando `BandAidController.Instance.StartHealFromInventory(item)`;
    3. **Camada extra garantida e zero-risco:** adicionar também no **menu de clique direito** de itens médicos do inventário do médico (reaproveitando o mesmo hook `ContextInteractionsAbstractClass` que já usamos no Item 036!) a ação **`Aplicar no aliado`** quando o Painel Médico do Aliado estiver aberto — assim o jogador pode tanto **arrastar** quanto dar **clique direito → Aplicar no aliado**!

---

### 🟠 REV-01-03 — Fechar o Inventário para Curar vs `BandAidController.DeactivateMedicMode()`
- **Risco identificado:** O hook de `InventoryScreen.Close()` fecha o Modo Médico automaticamente quando o jogador aperta `Tab`/`Esc`. Porém, quando o jogador **arrasta um item médico** (ou clica em `Aplicar no aliado`), nós fechamos o `InventoryScreen` justamente para rodar a animação de cura (`HealRoutine`) em 1ª pessoa! Se `InventoryScreen.Close()` chamar `DeactivateMedicMode()` nesse momento, ele cancelaria o `_targetPatient` antes da cura começar!
- **Resolução obrigatória:**
  - Flag explícita `BandAidController.SuppressDeactivateOnInventoryClose` (ou `_closingInventoryToStartHeal`): setada `true` imediatamente antes de fechar o inventário para iniciar uma cura, e limpa em `try/finally` após o `CloseInventoryIfOpen()` — mantendo `_targetPatient` vivo durante a `HealRoutine` e reabrindo (ou encerrando conforme preferência) ao fim do tratamento.

---

### 🟠 REV-01-04 — Distância / Segurança na Remoção Remota de Torniquete (`AllyTourniquetRemoveRequestPacketV1`)
- **Risco identificado:** Se o médico clicar em **`Remover torniquete`** no painel no mesmo milissegundo em que o aliado saiu correndo ou morreu, ou clicar 2 vezes rápido antes do snapshot voltar:
  - Pode disparar 2 pedidos simultâneos ou remover à distância de 50 metros.
- **Resolução obrigatória:**
  - Validar distância no médico antes de enviar (`Vector3.Distance <= MedicInteractDistance + 1.5f`) e aplicar cooldown curto por `(patientId, bodyPart)` (~1.0s) no botão;
  - No paciente (`OnAllyTourniquetRemoveRequestReceived`): verificar `IsAlive` + `TourniquetManager.HasTourniquet(patient.ProfileId, bodyPart)` (idempotente: se já foi removido, apenas responde com snapshot atualizado sem erro nem mensagem duplicada).

---

### 🟡 REV-01-05 — Atualização de HP/Efeitos em Tempo Real com o Inventário Aberto
- **Risco identificado:** `ObservedHealthController` no médico atualiza o HP dos membros continuamente, mas os **efeitos e torniquetes** vêm do `AllyMedicalSnapshotPacketV1`. Se um sangramento novo surgir ou um torniquete entrar em isquemia enquanto o médico olha o painel aberto, o snapshot inicial ficaria desatualizado.
- **Resolução obrigatória:**
  - Enquanto `AllyHealthInventoryColumn.IsVisible` for `true`, atualizar HP/ECG localmente a cada frame (`ObservedHealthController.GetBodyPartHealth`) e disparar um `AllyMedicalSnapshotRequestPacketV1` leve a cada **`1.0s`** (apenas enquanto o painel estiver aberto — 0 tráfego fora do Modo Médico!).

---

### 🟡 REV-01-06 — Compatibilidade com `BandAidUI` Clássico e F12
- **Risco identificado:** Alguns jogadores podem gostar do HUD flutuante clássico sem abrir inventário.
- **Resolução obrigatória:**
  - Adicionar config F12 `ConfigAllyInventoryPanelEnabled` (default `true`):
    - `true`: `Examinar (Médico)` abre o `InventoryScreen` com `AllyHealthInventoryColumn` na coluna direita (e mantém `BandAidUI` flutuante oculto durante o inventário aberto);
    - `false`: comportamento 100% igual ao HUD flutuante clássico atual.

---

## 3. Veredicto da Review 01

**APROVADO PARA IMPLEMENTAÇÃO**, condicionado ao cumprimento dos itens `REV-01-01` a `REV-01-06` e verificação rápida de `ItemView.OnEndDrag` e `GamePlayerOwner.CloseInventoryIfOpen` no `Assembly-CSharp` antes da codificação.
