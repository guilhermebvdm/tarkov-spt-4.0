# Spec Técnica — Item 042: Conversão Automática de Medkits Vanilla em Corpos de Bots

- **Mod:** `TRL-ImmersiveCombatMedicine` (Client `modded-V6`)
- **Arquivo impactado:** `modded-V6/Patches/Medical/MedkitLootConversionPatches.cs` (reaproveitando `MedkitLootConversionHelper`)

---

## 1. Ponto de Hook (`EFT.Interactive.Corpse`)
- **Alvo:** `EFT.Interactive.Corpse.method_17(...)` (resolvido via `[HarmonyTargetMethod]` procurando o método de instância em `typeof(Corpse)` que recebe `InventoryEquipment` como parâmetro — imune a pequenas variações de ofuscação).
- **Por que `method_17`?**
  - É o ponto único chamado tanto por `Corpse.CreateCorpse<T>` (morte de bots/players em raid) quanto por `Corpse.CreateStillCorpse<T>` (corpos estáticos no mapa).
  - Ao final de `method_17` (`HarmonyPostfix`), `this.ItemOwner` e `equipment` já estão inicializados em **todos** os peers (Solo, Host, FIKA Headless e Clientes).

---

## 2. Algoritmo de Conversão Determinística no Cadáver

Em `MedkitLootConversionHelper.ConvertCorpseVanillaMedkits(Corpse corpse)`:

1. **Guards iniciais:**
   - `if (corpse == null || corpse.ItemOwner?.RootItem == null) return;`
   - `if (TRLImmersiveCombatMedicinePlugin.ConfigMedkitLootConversionEnabled != null && !TRLImmersiveCombatMedicinePlugin.ConfigMedkitLootConversionEnabled.Value) return;`
   - `if (!Singleton<ItemFactoryClass>.Instantiated) return;`
2. **Coleta snapshot (sem mutar durante iteração):**
   - Percorre `corpse.ItemOwner.RootItem.GetAllItems()` e coleta uma lista `List<Item> targets` contendo apenas itens onde:
     - `TryMapVanillaToContainer(item.TemplateId.ToString(), out _)` é `true`;
     - `item.CurrentAddress is GClass3393` (está dentro de um `StashGridClass` — bolsos, rig, mochila, etc., nunca `ItemInHands` ou slot de equipamento);
     - `ServerHasContainerTemplate(containerTpl)` é `true`.
3. **Substituição atômica in-place com ID determinístico:**
   - Para cada `origItem` em `targets`:
     - Extrai `grid = gridAddr.Grid`, `loc = gridAddr.LocationInGrid`, `fir = origItem.SpawnedInSession`.
     - Calcula `string newId = DeriveDeterministicCorpseContainerId(origItem.Id)`:
       - `SHA256("trl_icm_corpse_medkit_v1:" + origItem.Id)` → primeiros 12 bytes em lowercase hex (`24` caracteres = `MongoID` 100% válido e idêntico em Host, Headless e todos os clientes!).
     - Cria `Item newContainer = Singleton<ItemFactoryClass>.Instance.CreateItem(newId, containerTpl, null);`
     - `newContainer.SpawnedInSession = fir;`
     - Calcula rotação alvo `ItemRotation targetRot`:
       - Se `origItem.Width == newContainer.Width && origItem.Height == newContainer.Height`: mantém `loc.r`.
       - Caso contrário (ex.: CAR vanilla `2x1` → Estojo CAR `1x2`): inverte `loc.r == ItemRotation.Horizontal ? ItemRotation.Vertical : ItemRotation.Horizontal`!
     - Monta `LocationInGrid targetLoc = new LocationInGrid(loc.x, loc.y, targetRot, loc.isSearched);`
     - **Swap atômico:**
       1. `var rem = grid.RemoveWithoutRestrictions(origItem);` (se falhar, `continue`).
       2. `var add = grid.AddItemWithoutRestrictions(newContainer, targetLoc);`
       3. Se `add.Failed`: tenta `grid.AddItemWithoutRestrictions(newContainer, new LocationInGrid(loc.x, loc.y, loc.r, loc.isSearched))`; se ainda falhar, restaura `grid.AddItemWithoutRestrictions(origItem, loc)` (rollback seguro sem perda de loot!).
       4. Se `add.Succeeded`: `newContainer.SpawnedInSession = fir;` (garantia pós-add).
4. **Logs:**
   - Log informativo conciso: `[Item042] Cadáver {corpse.PlayerProfileID}: {convertedCount} medkit(s) convertido(s) em bolsas médicas.`

---

## 3. Compatibilidade FIKA COOP & Headless
- **Zero pacotes extras de rede:** como `Corpse.method_17` roda no Host/Headless e em cada Cliente com o mesmo `origItem.Id`, a função SHA-256 determinística garante que o container no cadáver tenha o **mesmo `MongoID`, mesmo `Grid.ID`, mesma `(x, y, r)`** em todos os processos!
- **FIKA Headless:** não usa UI nem GPU — roda 100% normalmente no Headless.
- **Fallback existente (`MedkitLootConvertOnAddPatch`):** permanece ativo para medkits soltos no chão ou dentro de caixas médicas estáticas do mapa.
