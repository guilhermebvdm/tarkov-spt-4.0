# Review Técnico 01 — Item 042: Conversão Automática de Medkits Vanilla em Corpos de Bots

- **Escopo revisado:** `042-conversao-medkits-em-corpos-de-bots-01-spec.md` e `042-conversao-medkits-em-corpos-de-bots-02-spec-tech.md`
- **Veredito:** **APROVADO COM 4 AJUSTES PREVENTIVOS** (incorporar na implementação)

---

## Achados e Ajustes Preventivos

### REV-042-01 — Paridade obrigatória entre Host/Headless e Clientes no FIKA COOP [ALTO]
- **Problema:** Se a conversão de cadáveres depender de uma flag local do F12 (`ConfigMedkitLootConversionEnabled`) que um jogador possa desligar enquanto o Host/Headless a mantém ligada, o Host teria o container com `newId` determinístico e o cliente teria o `origItem.Id` → erro `Item not found` no FIKA ao lootear o corpo.
- **Solução obrigatória:** Em sessão COOP (ou sempre que `ServerHasContainerTemplate(containerTpl)` for `true`), a conversão de cadáveres deve ser guiada pela presença dos templates do servidor (`ServerHasContainerTemplate`), garantindo que Host, Headless e todos os clientes sempre tenham exatamente a mesma árvore de itens e os mesmos `MongoID` no `Corpse`.

### REV-042-02 — Medkit que estava na mão do bot no momento da morte (`corpse.ItemInHands`) [MÉDIO]
- **Problema:** Se um bot morrer exatamente durante uma animação de cura, `corpse.ItemInHands?.Value` pode apontar para o medkit vanilla. Removê-lo do grid durante `method_17` enquanto `ItemInHands` referencia o mesmo objeto pode causar comportamento inesperado no `Ragdoll` / `RemoveLootItem`.
- **Solução obrigatória:** Ignorar `origItem` se `corpse.ItemInHands != null && ReferenceEquals(corpse.ItemInHands.Value, origItem)`. Caso o jogador ainda consiga pegar esse item do chão/corpo, o fallback existente `MedkitLootConvertOnAddPatch` fará a conversão normalmente.

### REV-042-03 — Resolução robusta de `Corpse.method_17` sem depender de nome ofuscado fixo [MÉDIO]
- **Problema:** O nome `method_17` em `EFT.Interactive.Corpse` é ofuscado e pode mudar em updates do EFT.
- **Solução obrigatória:** Usar `[HarmonyTargetMethod]` buscando em `typeof(Corpse)` o método de instância (`BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly`) que recebe `(string, InventoryEquipment, ...)` com `>= 8` parâmetros — identifica exatamente o inicializador único chamado por `CreateCorpse` e `CreateStillCorpse`.

### REV-042-04 — Dimensões `Width x Height` do CAR (`2x1` vanilla → `1x2` Estojo CAR) e rollback atômico [BAIXO]
- **Problema:** O CAR vanilla é `2x1`, enquanto nosso Estojo CAR (`67b100d00000000000000013`) é `1x2`. Inserir sem inverter a rotação falharia em rigs/mochilas onde há exatamente 2 células horizontais livres.
- **Solução obrigatória:** Comparar `origItem.Width`/`Height` com `newContainer.Width`/`Height`: se forem invertidos (`origW == newH && origH == newW && origW != origH`), inverter automaticamente `ItemRotation.Horizontal ↔ ItemRotation.Vertical`. Se `AddItemWithoutRestrictions` ainda falhar, executar rollback imediato recolocando `origItem` na `loc` original (zero perda de loot).

---

## Checklist Pré-Implementação
- [x] `042-conversao-medkits-em-corpos-de-bots-01-spec.md` criada.
- [x] `042-conversao-medkits-em-corpos-de-bots-02-spec-tech.md` criada.
- [x] `042-conversao-medkits-em-corpos-de-bots-03-spec-tech-review-01.md` criada com os 4 ajustes preventivos.
- [ ] **Aguardando aprovação do usuário para implementar e compilar.**
