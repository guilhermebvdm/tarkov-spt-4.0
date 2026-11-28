# 002 — Freeze ao mexer em mag de caixa do mapa · Spec Técnica

**Mod:** SPT-ContinuousLoadAmmo (fork `modded-V2`, plugin 1.2.1 → 1.2.3; 1.2.2 é o build interno de verificação do teto)
**Spec funcional:** [002-freeze-mag-caixa-mapa-01-spec.md](002-freeze-mag-caixa-mapa-01-spec.md)
**Criado:** 2026-11-13

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

**Memória consultada:** snapshot de 2026-10-28 (Sessão 6) · pendências que afetam: 🟡 item 001 (que introduziu a subida "O(1)" em Sessão 6, decisão 6) segue sem teste in-raid — este item corrige um defeito dele e deve ser validado junto.
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre); `spt4-items-inventory-hideout.md` (gatilho "contêiner/grade") — é sobre árvore de item do **servidor** (`parentId`/`slotId`), sem aplicação direta ao endereço de item do **cliente**; nada a incorporar além da confirmação de que grade e slot são os dois tipos de contêiner de item.
**Grafo:** `graphify affected "IsAtReachablePlace"` só cobre o fork V1 (`modded/`, a V2 não tem grafo); callers do V2 confirmados por Grep ([LoadAmmoController.cs:494](../../modded-V2/Controllers/LoadAmmoController.cs#L494), [:501](../../modded-V2/Controllers/LoadAmmoController.cs#L501), [:686](../../modded-V2/Controllers/LoadAmmoController.cs#L686)). Grafo aponta, leitura prova.

## 1. Estratégia

**Não é um patch Harmony.** É correção no próprio código do mod: reescrever `LoadAmmoController.IsAtReachablePlace(Item)` ([LoadAmmoController.cs:638-679](../../modded-V2/Controllers/LoadAmmoController.cs#L638-L679)) para que a subida pelos contêineres **sempre termine**.

### Causa raiz (✅ provada por leitura, 4 elos)

1. O laço sobe com `current = container.ParentItem` até achar um `Slot` ([LoadAmmoController.cs:655-674](../../modded-V2/Controllers/LoadAmmoController.cs#L655-L674)). Para item de um inventário de jogador/corpo, o `Slot` do equipamento aparece antes do topo e o laço retorna ali.
2. O item raiz de qualquer dono (`TraderControllerClass`) recebe como endereço um `OwnerItself` (`Class2455 : GClass3390`): o construtor faz `RootItem.CurrentAddress = CreateItemAddress()` ([TraderControllerClass.cs:1029-1031](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1029-L1031)), que devolve `new Class2455(this)` ([TraderControllerClass.cs:2050-2053](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L2050-L2053)), cuja base guarda o dono como `Container` ([GClass3390.cs:12-16](../../../../references/eft-decompiled/Assembly-CSharp/GClass3390.cs#L12-L16), `ItemAddress.Container` em [ItemAddress.cs:5](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ItemAddress.cs#L5)). `GClass3390` = `EFT.InventoryLogic.OwnerItself` (nome 4.1 projetado — AP-09: rótulo, não pinar).
3. `TraderControllerClass` é ele mesmo `IContainer` e `ParentItem => RootItem` ([TraderControllerClass.cs:20](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L20), [:410](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L410), RootItem [:412-418](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L412-L418)) — o **próprio** item raiz.
4. Caixa do mapa e item solto **têm** esse dono próprio: caixa fixa — `lc.Init(new TraderControllerClass(item, item.Id, name))` ([LootItem.cs:284](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L284); `LootableContainer.Init` guarda em `ItemOwner`, [LootableContainer.cs:246-250](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootableContainer.cs#L246-L250)); loot estático/solto — [GameWorld.cs:1682](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1682) e `LootItem.ItemOwner = (TraderControllerClass)GetOwner(item.Parent)` ([LootItem.cs:198](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L198)); FIKA (cliente) — mesmo tipo ([FikaClientGameWorld.cs:154](../../../../references/fika-plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs#L154); inventário do jogador herda `PlayerOwnerInventoryController`, [BaseInventoryController.cs:16](../../../../references/fika-plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs#L16)). Resultado: numa caixa do mapa (e em item solto no chão) não há `Slot` entre o item e a raiz. O laço chega na caixa, lê `caixa.Parent.Container` (= o dono), que não é `Slot`, faz `current = dono.ParentItem` = **a mesma caixa**, e repete indefinidamente na thread principal. O `break` de `current == null` nunca dispara. Resultado: laço infinito, "Application Hang" sem exceção.

**O EFT termina o mesmo tipo de subida pelo tipo do endereço**, não por `null`: `GetRootItem(ItemAddress)` retorna ao ver `GClass3390` ([GClass3380.cs:414-421](../../../../references/eft-decompiled/Assembly-CSharp/GClass3380.cs#L414-L421)) e `IsChildOf` tem `while (itemAddress != null && !(itemAddress is GClass3390))` ([GClass3380.cs:423-445](../../../../references/eft-decompiled/Assembly-CSharp/GClass3380.cs#L423-L445)). A correção adota a mesma condição de parada.

**Defeito acessório (✅):** `while (current.Parent != null)` nunca vê `null` — `Item.Parent` **lança** exceção quando `CurrentAddress` é nulo ([Item.cs:481](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L481)). Um ancestral sem endereço derrubaria o evento de carga/descarga em vez de dar "fora de alcance". A correção lê `CurrentAddress` direto.

### Correção (3 camadas, a ordem importa)

1. **Parada canônica na raiz:** `address.Container is IItemOwner` → `false` (fora de alcance). Em vez de testar `GClass3390` (nome ofuscado que muda entre builds — AP-03/AP-09), testa-se `IItemOwner`, a interface estável que o construtor de `GClass3390` recebe ([GClass3390.cs:8,12](../../../../references/eft-decompiled/Assembly-CSharp/GClass3390.cs#L8)). Todo controlador de inventário herda de `TraderControllerClass` (`GClass3384 : TraderControllerClass`, [GClass3384.cs:5](../../../../references/eft-decompiled/Assembly-CSharp/GClass3384.cs#L5); `PlayerInventoryController : InventoryController : GClass3384`, [InventoryController.cs:13](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/InventoryController.cs#L13)), então é `IItemOwner`.
2. **Guarda de progresso:** `container.ParentItem == null` ou `ReferenceEquals(parent, current)` → `false`. Cobre qualquer contêiner cujo `ParentItem` devolva o próprio item (o mesmo padrão do passo 3 acima), mesmo que o tipo de dono não seja `IItemOwner`.
3. **Teto de profundidade:** `MaxAscentDepth = 32`; ao estourar, `false` + `LogWarning` **uma vez** (flag estática). Rede de segurança — nunca deveria disparar; aninhamento real de contêiner no EFT é de um dígito.
4. **Sinal de diagnóstico (PA-01-03):** ao cair no ramo da camada 1 depois de subir pelo menos um contêiner (`depth > 0`), um `LogInfo` **único por raid** (campo de instância do controlador, CR-01-01) com `TemplateId` e profundidade. É a prova, no `LogOutput.log` do teste, de que foi esse ramo — e não outra coisa — que evitou o laço. Não é por evento, não é por frame.

**Por que não reaproveitar a verificação do jogo:** `InventoryController.IsAtReachablePlace(Item)` ([InventoryController.cs:443-458](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/InventoryController.cs#L443-L458)) tem outro significado (item em slot de acesso rápido e tipo "usável"), não "colete/bolsos/seguro". Reaproveitar mudaria o comportamento — fora de escopo (decisão pendente de escopo na spec funcional).

**Por que não voltar ao V1 (`GetReachableItems` + `Contains`):** perderia a eliminação de coleções por evento, que é o objetivo do item 001.

### Alternativas descartadas
- **Só o teto de profundidade:** evitaria o travamento mas faria 32 passos inúteis por evento, e mascararia a causa. Mantido só como terceira camada.
- **Testar `GClass3390` por nome:** quebra a cada build do EFT (AP-09).

## 2. Pontos de patch

Nenhum patch Harmony novo. Pontos de **leitura** do EFT que a correção usa:

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT.InventoryLogic/Item.cs:479-481`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L479-L481) | leitura | `CurrentAddress` (nulável) vs `Parent` (lança) |
| [`EFT.InventoryLogic/ItemAddress.cs:5`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/ItemAddress.cs#L5) | leitura | `Container` do endereço |
| [`GClass3390.cs:5-16`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3390.cs#L5-L16) | leitura | endereço raiz guarda o `IItemOwner` como Container |
| [`TraderControllerClass.cs:410`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L410) | leitura | `ParentItem => RootItem` (origem do ciclo) |
| [`GClass3380.cs:414-445`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3380.cs#L414-L445) | referência | o jogo termina subidas pelo tipo do endereço raiz |
| [`EFT.InventoryLogic/IContainer.cs:12`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/IContainer.cs#L12) | leitura | `ParentItem` de contêiner |

AP-03 (overrides): **N/A** — não há patch em método virtual. O conjunto de `IContainer` que pode aparecer em `item.CurrentAddress.Container` foi enumerado por Grep: `Slot` ([Slot.cs:11](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Slot.cs#L11)), `StashGridClass` ([StashGridClass.cs:13](../../../../references/eft-decompiled/Assembly-CSharp/StashGridClass.cs#L13), `GClass3117` herda), `StackSlot` ([StackSlot.cs:9](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/StackSlot.cs#L9)) e os donos `TraderControllerClass`/controladores. As demais implementações (`GridView`, `SlotView`, `QuickSlotView`, `TradingRequisitePanel` — UI; `GClass3129` — contêiner virtual) não aparecem como endereço de item.

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Sem alteração em `PROPRIEDADES.md`. (O limite de 32 é constante interna, não configurável: um knob de "profundidade" só abriria espaço para o usuário reintroduzir o defeito.)

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2/Controllers/LoadAmmoController.cs` | MODIFICAR | reescrever `IsAtReachablePlace(Item)` (638-679) com as 3 camadas; adicionar `MaxAscentDepth` e flag de aviso único; `IsAtReachablePlace(Item, Item)` (684-687) herda a correção sem mudança |
| `modded-V2/ContinuousLoadAmmo.cs` | MODIFICAR | `[BepInPlugin(... "1.2.1")]` → `"1.2.2"` (build de verificação do teto) e depois `"1.2.3"` (build final) — PA-01-04 |
| `modded-V2/ContinuousLoadAmmo.csproj` | MODIFICAR | `<Version>` idem: 1.2.1 → 1.2.2 → 1.2.3 |
| `mod.json` | **NÃO TOCAR** | declara `1.1.16` (diverge do plugin, fora do portão de versão do `/compile-mod`); registrar a divergência na memória, sem editar — PA-01-05 |
| `backlog/002-.../002-...-05-asbuild.md` | CRIAR | no `/code-mod` |

`modded/` (V1) e `original/` **não são tocados** (V1 já é imune: `GetReachableItems` + `Contains`, [modded/Controllers/LoadAmmoController.cs:626-633](../../modded/Controllers/LoadAmmoController.cs#L626-L633)).

## 5. Stubs de código

```csharp
// modded-V2/Controllers/LoadAmmoController.cs — substitui o método em :638-679
// ref: 002 — laço infinito em caixa do mapa (OwnerItself); ver §1 desta spec

// Deepest real container nesting in EFT is single-digit; this only bounds a structure we do not know.
private const int MaxAscentDepth = 32;
private static bool _ascentLimitWarned; // once per game session, not per raid (diagnostic only, no gameplay state)
private bool _ownerRootLogged;           // instance field: one confirmation line per RAID (PA-01-03 / CR-01-01)

/// <summary>
/// Check if item is reachable by walking the container chain up to the local equipment slot.
/// Always terminates: the root address of any owner (OwnerItself) ends the walk as "not reachable",
/// a container whose ParentItem is the item itself ends it, and a depth cap bounds anything else.
/// </summary>
private bool IsAtReachablePlace(Item item)
{
    if (item?.CurrentAddress == null || !PlayerInventoryController.Examined(item)) return false;

    var equipment = PlayerInventoryController.Inventory.Equipment;
    Item current = item;

    for (int depth = 0; depth < MaxAscentDepth; depth++)
    {
        // CurrentAddress, not Parent: Item.Parent throws when the address is null
        // ref: Assembly-CSharp/EFT.InventoryLogic/Item.cs:481
        var address = current.CurrentAddress;
        if (address == null) return false;

        var container = address.Container; // ref: Assembly-CSharp/EFT.InventoryLogic/ItemAddress.cs:5
        if (container is null) return false;

        // Root address (OwnerItself) holds the IItemOwner as its Container and the walk reached the top
        // without an equipment slot: a map stash, a loose item, anything outside the local equipment.
        // ref: Assembly-CSharp/GClass3390.cs:12-16 (OwnerItself); GClass3380.cs:416,429 (the game stops here too)
        if (container is IItemOwner)
        {
            if (depth > 0 && !_ownerRootLogged)
            {
                _ownerRootLogged = true;
                ContinuousLoadAmmo.LogSource.LogInfo(
                    $"ContinuousLoadAmmo: '{item.TemplateId}' reached its owner root after {depth} container(s) without an equipment slot — not reachable (logged once).");
            }
            return false;
        }

        // unchanged from 1.2.1 ↓
        if (container is IAmmoContainer) return false;
        if (container is SearchableItemItemClass searchable && !PlayerInventoryController.SearchController.IsSearched(searchable))
        {
            return false;
        }

        if (container is Slot slot)
        {
            if (slot.ParentItem != equipment) return false;

            var slotId = slot.ID;
            if (ContinuousLoadAmmo.ReachableOnly.Value)
            {
                return slotId == EquipmentSlot.TacticalVest.ToString()
                    || slotId == EquipmentSlot.Pockets.ToString()
                    || slotId == EquipmentSlot.SecuredContainer.ToString()
                    || slotId == EquipmentSlot.ArmBand.ToString();
            }
            return slotId == EquipmentSlot.TacticalVest.ToString()
                || slotId == EquipmentSlot.Pockets.ToString()
                || slotId == EquipmentSlot.SecuredContainer.ToString()
                || slotId == EquipmentSlot.ArmBand.ToString()
                || slotId == EquipmentSlot.Backpack.ToString();
        }
        // unchanged from 1.2.1 ↑

        // No progress: a container whose ParentItem is the item itself (TraderControllerClass.ParentItem => RootItem).
        // ref: Assembly-CSharp/TraderControllerClass.cs:410
        var parent = container.ParentItem;
        if (parent == null || ReferenceEquals(parent, current)) return false;
        current = parent;
    }

    if (!_ascentLimitWarned)
    {
        _ascentLimitWarned = true;
        ContinuousLoadAmmo.LogSource.LogWarning(
            $"ContinuousLoadAmmo: IsAtReachablePlace exceeded {MaxAscentDepth} steps for '{item.TemplateId}' — treated as not reachable (logged once).");
    }
    return false;
}
```

Notas do stub:
- O corpo do ramo `Slot` e os dois testes `IAmmoContainer`/`SearchableItemItemClass` ficam **idênticos** ao 1.2.1 — o comportamento dos casos que funcionam não muda. Nota de risco (§7): ambos são código morto hoje.
- `IItemOwner` já está em escopo (`using EFT.InventoryLogic;` no topo do arquivo; [GClass3113.cs:1-9](../../../../references/eft-decompiled/Assembly-CSharp/GClass3113.cs#L1-L9) usa o mesmo tipo).
- Para a verificação do teto (§8), trocar temporariamente `MaxAscentDepth` para `1` num build de teste **não entregue**: um carregador no colete passa a exigir 2 passos e cai no teto → "fora de alcance" + 1 aviso.

## 6. Fluxo de dados

```
[A] jogador inicia carga/descarga (UI nativa ou atalho Quick Load)
      → PlayerInventoryController.ActiveEventAdded  (assinado no ctor, só para o jogador local:
        RegisterPlayerPatch.cs:25 filtra IsYourPlayer; LoadAmmoController.cs:55)
[B] LoadingStart(GEventArgs7|8)            LoadAmmoController.cs:476-510
      → _isReachable = IsAtReachablePlace(mag[, ammo])        :494 / :501
[C] IsAtReachablePlace(Item)               (este item)
      mag.CurrentAddress → Container
        ├─ Grid  → ParentItem (colete/mochila/caixa) → repete
        ├─ Slot  → compara com Equipment e decide por slotId           (inventário do jogador/corpo)
        └─ IItemOwner (raiz OwnerItself) → false  ← NOVO (caixa do mapa, item solto)
[D] _isReachable alimenta apenas CanLoadOutsideInventory()  :68
      → com inventário aberto não tem efeito; fechado, false = não continua carregando fora do inventário
```

Antes: no ramo `IItemOwner` o laço voltava ao passo `Grid → ParentItem` com a mesma caixa (laço). Depois: retorna `false`.

Passo a passo, caixa do mapa: `mag.CurrentAddress.Container` = grade da caixa → `grade.ParentItem` = caixa; `caixa.CurrentAddress.Container` = dono (`IItemOwner`) → **retorna false** (antes: `dono.ParentItem` = caixa → repete).

## 7. Riscos e dependências

- **Item 001 sem validação in-raid:** a subida "O(1)" é do 001 e segue 🟡; este fix entra na mesma build e deve ser testado junto (regressão do inventário do jogador/corpo é obrigatória).
- **`Examined` ≠ "pesquisado" (PA-01-01):** `PlayerInventoryController.Examined(item)` ([LoadAmmoController.cs:640](../../modded-V2/Controllers/LoadAmmoController.cs#L640)) só diz que o **template** está na enciclopédia do jogador ([Profile.cs:977-988](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Profile.cs#L977-L988)). Caixa pesquisada e não pesquisada entram no laço do mesmo jeito (o teste de "pesquisada" é o ramo morto abaixo); o resultado novo vem do ramo da raiz do dono, não de uma regra de pesquisa.
- **Código morto, não alterado (só reportado):** `container is IAmmoContainer` e `container is SearchableItemItemClass` nunca são verdadeiros — `ItemAddress.Container` é `IContainer` (`Slot`/grade/`StackSlot`/dono), e `IAmmoContainer` é implementado por itens (`MagazineItemClass` [MagazineItemClass.cs:13](../../../../references/eft-decompiled/Assembly-CSharp/MagazineItemClass.cs#L13), `AmmoBox` [AmmoBox.cs:8](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/AmmoBox.cs#L8)), que não são `IContainer` ([Item.cs:12](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L12)). Consequência: a regra "só em contêiner pesquisado" não vale na prática. Alterar mudaria comportamento — fora de escopo; fica como observação para decisão do usuário.
- **`IsLoadableOutsideWeapon`** ([LoadAmmoController.cs:244](../../modded-V2/Controllers/LoadAmmoController.cs#L244)) usa `mag.Parent?.Container` — `Parent` lança se não houver endereço; não é laço (não trava), mas é o mesmo tipo de fragilidade que o defeito acessório. Fora do escopo; reportado.
- **Outros mods:** `UIFixes` só **patcheia** o `IsAtReachablePlace` vanilla ([TacticalBindsPatches.cs:50](../../../UIFixes/modded-V2/src/Patches/TacticalBindsPatches.cs#L50)) — sem laço próprio; `LoadAmmoAnim`, `Stances`, `TRL-Fixes` não copiam esse código (Grep por `IsAtReachablePlace` e por subida `Parent`/`ParentItem` em `mods/`). Único outro `ParentItem`-chain fora do EFT: [FikaInventoryDesyncSafetyPatch.cs:289](../../../TRL-Fixes/modded/Patches/Deprecated-Fika/FikaInventoryDesyncSafetyPatch.cs#L289), passo único, sem laço. Nada a alterar fora do mod.
- **Ordem de inicialização:** n/a — método puro chamado em evento.
- **Hot path:** ≤ 32 iterações, sem alocação, 1 chamada por evento de carga/descarga (não por frame) — spt-performance n/a.

## 8. Checklist de implementação

- [x] Reescrever `IsAtReachablePlace(Item)` no `modded-V2` conforme §5; manter `IsAtReachablePlace(Item, Item)` como está.
- [x] Anotar `// ref: 002` no ponto da correção (rastreabilidade) e remover o comentário "(O(1))" enganoso do XML-doc se a descrição ficar imprecisa.
- [x] Bump `1.2.1 → 1.2.2` em `ContinuousLoadAmmo.cs` e `ContinuousLoadAmmo.csproj` (`mod.json` fica como está — PA-01-05).
- [x] ~~_(opcional)_ Build **1.2.2 de verificação**~~ — **dispensado pelo usuário em 2026-11-13** (CR-01-04, dívida aceita; o build final é o 1.2.2). Texto original: Build **1.2.2 de verificação** (`MaxAscentDepth = 1`, **não entregue**): compilar em `builds/` sem instalar; o `.dll` fica arquivado com carimbo — marcá-lo como "teste, não copiar para o jogo". Verificar o teto sem custo de raid: confirmado por leitura do stub, e (opcional, se o usuário quiser) carregador no colete → 1 `LogWarning` e "fora de alcance".
- [ ] Reverter para `MaxAscentDepth = 32`, bump `1.2.2 → 1.2.3` e compilar o **build final** em `builds/` **sem instalar** (`/compile-mod ... --src modded-V2`, sem `--install`); reportar versão e bytes da DLL **1.2.3**.
- [ ] Teste in-raid (usuário): caixa militar — descarregar um mag; carregar um mag com munição; repetir com o mag no inventário próprio e num corpo (regressão); com "Apenas Locais Acessíveis" ligado e desligado; como convidado no FIKA. Conferir no `BepInEx/LogOutput.log` a linha única "reached its owner root … not reachable" (prova do mecanismo, PA-01-03) e a **ausência** do aviso de teto.
- [ ] `05-asbuild.md`, atualizar `mod-backlog.md` (🟡 → 🟢 só após o teste in-raid, AP-06) e `/update-memory` com a lição: laço de subida por `Parent`/`ParentItem` precisa tratar a raiz `OwnerItself`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Sem estado de raid novo. A única variável nova é `_ascentLimitWarned` (diagnóstico, por sessão do jogo, sem referência a `Player`/`Item`) — §5. O ciclo do `LoadAmmoController` já tem `Dispose` idempotente (`_disposed`, [LoadAmmoController.cs:440](../../modded-V2/Controllers/LoadAmmoController.cs#L440)) |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | O controlador só é criado para `IsYourPlayer` ([RegisterPlayerPatch.cs:25](../../modded-V2/Patches/RegisterPlayerPatch.cs#L25)) e só assina o `ActiveEventAdded` do inventário local ([LoadAmmoController.cs:55](../../modded-V2/Controllers/LoadAmmoController.cs#L55)); o método corrigido é privado e chamado só de `LoadingStart` (§6). Convidado no FIKA: o dono das caixas é o mesmo `TraderControllerClass` ([FikaClientGameWorld.cs:154](../../../../references/fika-plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs#L154)) e o inventário local herda `PlayerOwnerInventoryController` ([BaseInventoryController.cs:16](../../../../references/fika-plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs#L16)) — o teste `IItemOwner` vale para host e convidado (§1, elo 4) |
| 3 | Alvos ofuscados/virtuais por assinatura; overrides auditados — AP-03 | ✅ | Sem patch em virtual; o teste usa `IItemOwner` (interface estável) em vez de `GClass3390`; conjunto de `IContainer` enumerado em §2 |
| 4 | Mudança de estado via API canônica — AP-04 | N/A | Correção só **lê** o grafo de contêineres; não muta estado do jogo |
| 5 | Estado entre raids: raid1→exit→raid2, alt-F4/morte/MIA | ✅ | Nenhum estado de gameplay novo (§9 #1); a correção remove a causa do travamento que exigia matar o processo; teste in-raid em §8 cobre raid1→raid2 |
| 6 | ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3); a semântica de `Reachable Places Only` não muda ([PROPRIEDADES.md:16](../../PROPRIEDADES.md)) |
| 7 | Reentry-guard em método patcheado — AP-07 | N/A | Sem patch nem re-invocação de método patcheado |
| 8 | Flags/caches validados contra o contexto atual — AP-08 | ✅ | O método é puro (sem cache de contexto); `_isReachable` é recalculada a cada evento ([LoadAmmoController.cs:494,501](../../modded-V2/Controllers/LoadAmmoController.cs#L494)) e zerada em `ResetLoading` ([:631](../../modded-V2/Controllers/LoadAmmoController.cs#L631)) |
| 9 | Todo ponto reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Todas as refs do §2 foram abertas no dump nesta sessão; `GClass3390`/`IItemOwner`/`Class2455` lidos no `.cs` (não só no índice) |
| 10 | Skill EFT como lever não-inerte — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não declara `INetSerializable` nem envia pela rede |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-13 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-13 | Review 01 (`03-spec-tech-review-01.md`): PA-01-01..05 resolvidos — origem dos donos (caixa/solto/FIKA) citada, `Examined` ≠ "pesquisado", log de confirmação único, plano de versões 1.2.2 (teste) → 1.2.3 (final), `mod.json` não tocado |
