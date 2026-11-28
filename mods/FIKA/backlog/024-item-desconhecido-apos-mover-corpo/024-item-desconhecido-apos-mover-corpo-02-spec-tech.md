# 024 — Item vira "desconhecido" ao mover dentro de corpo compartilhado · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [024-item-desconhecido-apos-mover-corpo-01-spec.md](024-item-desconhecido-apos-mover-corpo-01-spec.md)
**Criado:** 2026-10-12

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

**Memória consultada:** snapshot de 2026-10-11 (Sessão 15) · pendências que afetam: nenhuma (P-15.1 é sobre validação do item 023, mecanismo nativo totalmente diferente — ver §1.2).

## 1. Estratégia

### 1.1 Causa raiz confirmada (leitura direta do Assembly, sem necessidade de log real)

Diferente do item 023, esta causa raiz **não depende de evidência de log em raid** — é determinável puramente pela leitura da lógica nativa, que é determinística:

- `PlayerSearchControllerClass` ([PlayerSearchControllerClass.cs:8-103](../../../../references/eft-decompiled/Assembly-CSharp/PlayerSearchControllerClass.cs)) é a implementação de `ISearchController` usada pelo `Player.PlayerInventoryController` de **cada jogador humano** (um por jogador, nunca compartilhada — confirmado: o construtor exige `Player.PlayerInventoryController`, e `Player.cs:22907-22932` mostra que só esse controller instancia `PlayerSearchControllerClass`; bots usam `BotSearchControllerClass`, classe totalmente separada — [BotSearchControllerClass.cs:180-183](../../../../references/eft-decompiled/Assembly-CSharp/BotSearchControllerClass.cs), sempre retorna `true`).
- `IsItemKnown(Item item, ItemAddress itemAddress = null)` ([PlayerSearchControllerClass.cs:49-68](../../../../references/eft-decompiled/Assembly-CSharp/PlayerSearchControllerClass.cs#L49)):
  ```csharp
  itemAddress = itemAddress ?? item.Parent;
  if (!(itemAddress.Container is GInterface215)) return true;   // contêiner não exige busca → sempre "conhecido"
  if (HashSet_1.Contains(item)) return true;                     // conhecido temporário
  foreach (var (item3, itemAddress3) in Dictionary_0)
      if (item3 == item && itemAddress3.Equals(itemAddress)) return true;  // ⚠️ exige MESMO endereço
  return false;
  ```
  `Dictionary_0` (`Dictionary<Item, ItemAddress>`, campo **público**, linha 11) é povoado por `SetItemAsKnown`/`method_4` (linhas 80-91 e 98-102): `Dictionary_0[item] = item.Parent;` — ou seja, **o endereço é gravado no momento da descoberta e nunca mais atualizado** a menos que `SetItemAsKnown` rode de novo para aquele item.
  `GInterface215` ([GInterface215.cs:1-6](../../../../references/eft-decompiled/Assembly-CSharp/GInterface215.cs)) = `[SPT 4.1: EFT.ISearchableContainer]` — marca contêineres que exigem "busca" (rig/mochila de um corpo é um caso real, confirmado pelo próprio uso em `GridItemView`/`GClass2235` abaixo).
- O item.`Parent`/`CurrentAddress` **não é recriado** em cada Move — é a mesma propriedade settable (`Item.cs:479-481`: `Parent => CurrentAddress ?? throw ...`, `CurrentAddress { get; set; }`). Ou seja: **quando um Move muda o endereço do item, a entrada antiga em `Dictionary_0` fica automaticamente desatualizada** (a referência de `Item` é a mesma, mas `itemAddress3.Equals(itemAddress)` passa a comparar o endereço ANTIGO gravado contra o endereço ATUAL real — e falha).
- Dois pontos de UI usam exatamente essa chamada pra decidir se mostram o ícone real ou o placeholder "não buscado":
  - Criação da view: `GridItemView.NewGridItemView` → `base.IsSearched = !(item.CurrentAddress?.Container is GInterface215) || itemController.SearchController.IsItemKnown(item);` ([GridItemView.cs:244](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/GridItemView.cs#L244)).
  - Refresh ao vivo: `GridItemView.UpdateInfo` → mesma fórmula ([GridItemView.cs:984](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/GridItemView.cs#L984)); se `false`, esconde todos os filhos visuais e ativa `_unsearchedBackground` ([:985-992](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/GridItemView.cs#L985)) — **exatamente** o "item desconhecido, sem ícone" relatado.
  - `ItemView.method_4` (callback de ícone) também gate a imagem principal por `IsSearched`: `MainImage.gameObject.SetActive(gclass929_0.Sprite != null && IsSearched);` ([ItemView.cs:806](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI.DragAndDrop/ItemView.cs#L806)).
- Por que "procurar" não resolve nada: a ação de busca real é por **contêiner inteiro** (`GClass2235.SearchContents(SearchableItemItemClass searchableItem)`, [GClass2235.cs:64-72](../../../../references/eft-decompiled/Assembly-CSharp/GClass2235.cs#L64)), gatilhada a partir de `IsSearched(SearchableItemItemClass item)` ([:100-103](../../../../references/eft-decompiled/Assembly-CSharp/GClass2235.cs#L100)) — um `HashSet_0` **diferente** de `Dictionary_0`, que já contém o corpo (B já buscou o corpo inteiro antes do Move de A). Como o contêiner-pai já está marcado como buscado, não há nenhuma operação de busca nova a disparar — o botão visualmente "disponível" não tem efeito porque a ação não enxerga a trava real (que está no item individual, não no contêiner).
- Por que sair/reentrar resolve: reabrir o inventário do corpo reconstrói as `GridItemView` do zero a partir do estado ATUAL do item tree — mas isso **não deveria mudar `Dictionary_0`**. **TODO confirmar:** o mecanismo exato pelo qual reabrir "conserta" não foi rastreado até o fim nesta spec (candidato: `method_3` em `PlayerSearchControllerClass.cs:25-47`, que percorre a árvore e chama `method_4`/`UncoverItem` para todo item dentro de um `GInterface215` — se esse walk roda de novo ao reabrir o painel do corpo, ele re-grava `Dictionary_0[item] = item.Parent` com o endereço JÁ CORRETO, resolvendo. Não é bloqueador: o fix proposto abaixo não depende desse mecanismo, só o explica).

### 1.2 Diferença do item 023

Mecanismo nativo **completamente distinto e sem overlap de arquivo/classe**: item 023 é sobre `TraderControllerClass.method_19`/`List_0` (trava de **interação concorrente**); este item é sobre `PlayerSearchControllerClass.Dictionary_0`/`IsItemKnown` (cache de **conhecimento/identificação visual de busca**, por jogador, nunca sincronizado pela rede). Os dois fixes podem coexistir sem qualquer risco de conflito.

### 1.3 Hipótese descartada (sem precisar de log — refutada por leitura do Assembly)

**"O item é destruído e recriado ao mover"** (padrão já confirmado como causa de bugs similares no item 018/V2 — ver `mods/FIKA/memory/sessions.md`) — **descartada**: `MoveDescriptorClass.ToInventoryOperation(IPlayer player)` ([MoveDescriptorClass.cs:17-49](../../../../references/eft-decompiled/Assembly-CSharp/MoveDescriptorClass.cs#L17)) resolve o item via `player.FindItemById(ItemId)` ([:29](../../../../references/eft-decompiled/Assembly-CSharp/MoveDescriptorClass.cs#L29)), que delega a `GameWorld.FindItemWithWorldData` ([GameWorld.cs:2461-2478](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2461)) — um registro **global por dono** (`ItemOwners`), não duplicado por jogador. `Player.FindItemById` ([Player.cs:25551-25559](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25551)) confirma o mesmo caminho pro player "observado" (A, visto da máquina de B, via `GClass3386.CreateOperationFromDescriptor` → `descriptor.ToInventoryOperation(Iplayer_0)`, [GClass3386.cs:92-100](../../../../references/eft-decompiled/Assembly-CSharp/GClass3386.cs#L92)). **Nenhum `new Item(...)` ocorre nesse caminho.** O `Item.TemplateId` ([Item.cs:503](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L503)) e a identificação (`Profile.Examined`, [InventoryController.cs:769-780](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/InventoryController.cs#L769) — conceito **diferente** de `IsItemKnown`, não afetado por este bug) permanecem intactos. O sintoma não é "item sem template" — é "item com template certo, mas marcado como não-buscado pelo cache stale".

### 1.4 Abordagem escolhida

**Harmony Postfix em `PlayerSearchControllerClass.IsItemKnown`** ([PlayerSearchControllerClass.cs:49](../../../../references/eft-decompiled/Assembly-CSharp/PlayerSearchControllerClass.cs#L49)): se o resultado nativo for `false`, mas o item **já existe como chave em `Dictionary_0`** (foi descoberto alguma vez, em qualquer endereço), trata como conhecido mesmo assim. Preserva o fog-of-war real (item nunca visto por este jogador continua retornando `false`, pois nunca entrou em `Dictionary_0`); corrige apenas o falso-negativo de endereço desatualizado.

**Por que este ponto, e não outro:**
- É o **único** método que ambos os pontos de UI (`GridItemView.cs:244` e `:984`) chamam para essa decisão — um único patch corrige os dois caminhos (criação de view E refresh ao vivo) sem duplicar a lógica de relaxamento em cada call site.
- Também corrige de graça `GClass2235.ContainsUnknownItems` ([GClass2235.cs:115-132](../../../../references/eft-decompiled/Assembly-CSharp/GClass2235.cs#L115)), que itera e chama `IsItemKnown` da mesma forma — sem o fix, essa função reportaria incorretamente "ainda há item desconhecido" num corpo que B já buscou por completo, mesmo depois do Move de A.
- `AccessTools.Method(typeof(PlayerSearchControllerClass), "IsItemKnown")` resolve o **override concreto desta classe** — não a base virtual (`GClass2235`/`ISearchController`). `BotSearchControllerClass.IsItemKnown` ([BotSearchControllerClass.cs:180-183](../../../../references/eft-decompiled/Assembly-CSharp/BotSearchControllerClass.cs#L180)) é uma implementação **independente e não-virtual relacionada a este override** — sempre retorna `true`, nunca intersecta este patch (AP-03: nenhum outro override de `IsItemKnown` existe no Assembly fora dessas duas classes — confirmado por grep).
- É um Postfix que só LÊ `Dictionary_0` (via `ContainsKey`, seguro por referência — confirmado em 1.3 que não há duplicação de `Item`); nunca escreve no estado nativo. Alternativa descartada: patchear o momento do Move (`TraderControllerClass.method_19`, mesmo método do item 023, ou `MoveOperationClass.ExecuteInternal`) para **re-gravar** `Dictionary_0[item] = item.Parent` proativamente a cada Move bem-sucedido — descartada porque (a) depende de confirmar em log real que o evento certo (`GEventArgs2`/`Succeeded`) dispara de forma confiável pra Move, o que exigiria a mesma investigação de log do item 023 sem necessidade; (b) `ExecuteInternal` é `async Task<IResult>` com `await` antes da mutação real (`MoveOperationClass.cs:94-98`) — um Postfix nesse método não veria o estado final de forma confiável (roda antes do `await` completar); (c) a correção no ponto de leitura (`IsItemKnown`) **autocura** qualquer entrada já stale, inclusive as que já existem de antes deste fix ser instalado, sem precisar capturar o momento exato do Move.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`PlayerSearchControllerClass.cs:49`](../../../../references/eft-decompiled/Assembly-CSharp/PlayerSearchControllerClass.cs#L49) (`IsItemKnown`) | Postfix | Relaxa o match de endereço: item já presente em `Dictionary_0` (descoberto antes, em qualquer endereço) conta como conhecido mesmo se o endereço atual não bater com o gravado — corrige o cache ficar stale quando OUTRO jogador move o item num contêiner compartilhado. |

## 3. Novas propriedades F12 (BepInEx)

N/A — este item não introduz nenhum `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs` | CRIAR | Postfix em `PlayerSearchControllerClass.IsItemKnown` — corrige item 024. |
| `modded/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão (patch). |
| `modded/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` sincronizada com o bump acima. |

## 5. Stubs de código

```csharp
// modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/StaleSearchKnowledgePatch.cs
using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// Corrige item 024: PlayerSearchControllerClass.IsItemKnown
/// (ref: Assembly-CSharp/PlayerSearchControllerClass.cs:49-68) só considera um item "conhecido" dentro
/// de um contêiner com busca (GInterface215, ex.: rig/mochila de um corpo compartilhado) se o
/// ItemAddress ATUAL do item bater exatamente com o endereço gravado em Dictionary_0 no momento em que
/// foi descoberto (SetItemAsKnown, ...cs:80-91 — Dictionary_0[item] = item.Parent).
/// Isso nunca foi um problema no jogo original (singleplayer): só o próprio jogador move itens que ele
/// conhece, e o próprio fluxo de Move dele reconfirma a descoberta. No FIKA, quando OUTRO jogador move
/// um item dentro de um corpo compartilhado, o endereço muda mas o Dictionary_0 do jogador PASSIVO
/// nunca é atualizado (nada no motor nativo previa esse cenário) — IsItemKnown passa a retornar false
/// pra um item que ele já tinha visto, e GridItemView (GridItemView.cs:244/984) renderiza como "não
/// buscado" (ícone genérico + fundo de busca, que não resolve nada porque o contêiner como um todo já
/// foi buscado — GClass2235.cs:56/83-90/100-103 é um HashSet diferente deste).
/// Este Postfix relaxa o critério: se o item já está em Dictionary_0 (foi descoberto alguma vez, em
/// QUALQUER endereço), conta como conhecido — preserva o fog-of-war real (item nunca visto continua
/// desconhecido) e corrige só o falso-negativo de endereço stale. Também corrige de graça
/// GClass2235.ContainsUnknownItems (GClass2235.cs:115-132), que itera com a mesma chamada.
/// </summary>
public class StaleSearchKnowledgePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/PlayerSearchControllerClass.cs:49 — override concreto desta classe, não
        // a virtual base (GClass2235/ISearchController). BotSearchControllerClass.cs:180-183 tem o
        // próprio override independente (sempre true) — não auditar, não intersecta este patch (AP-03).
        return AccessTools.Method(typeof(PlayerSearchControllerClass), nameof(PlayerSearchControllerClass.IsItemKnown));
    }

    [PatchPostfix]
    public static void Postfix(PlayerSearchControllerClass __instance, Item item, ref bool __result)
    {
        if (__result || item == null)
        {
            return;
        }

        // ref: Assembly-CSharp/PlayerSearchControllerClass.cs:11 — Dictionary_0 é público, chave por
        // referência de Item. Sem duplicação de instância de Item confirmada no caminho de Move
        // (GameWorld.FindItemWithWorldData, EFT/GameWorld.cs:2461-2478) — ContainsKey por referência é
        // seguro aqui.
        if (__instance.Dictionary_0.ContainsKey(item))
        {
            __result = true;
        }
    }
}
```

## 6. Fluxo de dados

```
[A] Jogador A move item dentro do corpo compartilhado (grid → grid, mesmo corpo)
  → [B] MoveDescriptorClass.ToInventoryOperation (MoveDescriptorClass.cs:17-49) resolve o MESMO Item
        compartilhado via FindItemById → GameWorld.FindItemWithWorldData (GameWorld.cs:2461-2478) —
        sem duplicar instância (ver §1.3)
  → [C] MoveOperationClass.ExecuteInternal (MoveOperationClass.cs:94-111) aplica a mutação;
        item.CurrentAddress passa a refletir o novo endereço (Item.cs:479-481)
  → [D] Na tela do jogador B, GridItemView reavalia IsSearched chamando
        PlayerSearchControllerClass.IsItemKnown(item) (GridItemView.cs:244 na criação da view,
        :984 no refresh ao vivo; PlayerSearchControllerClass.cs:49-68). Nota (ref: PA-01-02): este
        mod tem UIFixes instalado, cujo FixGridPrepareItemsPatch substitui por completo
        GridView.PrepareItems (Prefix, return false) chamando __instance.method_4(...) em vez do
        corpo nativo — o caminho exato de criação de view com UIFixes ativo não foi auditado a
        fundo aqui. Não muda a correção: IsItemKnown é chamado também por esse patch
        (FixGridPrepareItemsPatch.cs:24, ver §7), então qualquer caminho de criação/refresh que
        termine chamando-o já está coberto pelo Postfix.
  → [E] SEM o fix: endereço atual ≠ endereço gravado em Dictionary_0 na descoberta → retorna false →
        UI esconde o ícone e mostra o fundo "não buscado" (ItemView.cs:806, GridItemView.cs:985-992)
  → [F] COM o fix (Postfix em IsItemKnown, StaleSearchKnowledgePatch.cs): item já é chave em
        Dictionary_0 (chave por referência, sempre o mesmo Item) → __result forçado para true,
        independente do endereço → UI renderiza o item normalmente, sem passar por "desconhecido"
```

## 7. Riscos e dependências

- **Patches existentes em `modded/Patches/`:** nenhum toca `PlayerSearchControllerClass`, `GridItemView`, `ItemView` ou `GClass2235` (confirmado por grep na pasta `Main/Patches/` antes de escrever esta spec). Zero overlap com o patch de `TraderControllerClass.method_19` do item 023 (arquivo/classe/método diferentes — ver §1.2).
- **Compatibilidade com outros mods (ref: CR/PA-01-01):** `UIFixes` **tem** overlap confirmado e direto: [`FixGridPrepareItemsPatch.cs:24`](../../../UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs#L24) chama `____itemController.SearchController.IsItemKnown(item, item.Parent)` — um **terceiro** consumidor do mesmo método nativo que este item patcheia (além dos dois já citados em `GridItemView.cs:244`/`:984`). Não é conflito: como o nosso patch é um `Postfix` no próprio `PlayerSearchControllerClass.IsItemKnown`, QUALQUER chamador (nativo ou de outro mod) recebe o resultado já corrigido — esse terceiro call site é beneficiado de graça pela mesma correção, sem exigir nenhuma mudança adicional nesta spec. Esse mesmo `FixGridPrepareItemsPatch` substitui por completo `GridView.PrepareItems` (`[PatchPrefix] ... return false;`, [:19-36](../../../UIFixes/modded/src/Patches/FixGridPrepareItemsPatch.cs#L19)) chamando `__instance.method_4(...)` em vez do corpo nativo — o caminho exato de criação de `GridItemView` com UIFixes ativo não foi auditado a fundo nesta spec (ver nota em §6); isso não afeta a correção porque o ponto de patch escolhido (`IsItemKnown`) é alcançado por qualquer caminho de criação/refresh que termine chamando-o, nativo ou não.
- **Ordem de inicialização:** nenhuma — `ModulePatch` comum, sem dependência de outro patch rodar antes/depois (confirmado pelo padrão idêntico do item 023, que também não exige ordem especial).
- **BotSearchControllerClass:** não afetado — ver §1.4 (override independente, não intersecta o alvo do patch).

## 8. Checklist de implementação

- [x] Criar `StaleSearchKnowledgePatch.cs` em `Main/Patches/InventoryPatches/` com o Postfix em `PlayerSearchControllerClass.IsItemKnown` (stub de §5).
- [x] Confirmar que o `ModulePatch` é habilitado automaticamente pelo mesmo mecanismo que os demais patches do mod (nenhum patch existente em `InventoryPatches/` é registrado manualmente em `FikaPlugin.cs` — confirmado por grep; `SPT.Reflection.Patching` aparenta auto-descobrir subclasses de `ModulePatch`). Mesmo padrão seguido, sem registro manual.
- [x] Bump de versão (`FikaPlugin.cs` + `Fika.Core.csproj`) — `2.3.26` → `2.3.27`.
- [ ] Build local (0 erros) antes do `/compile-mod`.
- [ ] Validação in-game cobrindo os critérios/corner cases da spec funcional: item movido dentro do corpo some de "desconhecido" pra B sem precisar sair/reentrar; item aninhado (bolsa dentro do rig); 3+ jogadores olhando o mesmo corpo; item-contêiner com conteúdo interno; B abrindo o inventário só DEPOIS do Move de A (abertura "fresca"); B mexendo no corpo simultaneamente com A.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (AP-01) | N/A | Postfix stateless — nenhum campo estático, nenhum recurso próprio a limpar (stub §5). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player (AP-02) | N/A | Não reage à ação de um player específico — `PlayerSearchControllerClass` só existe pra `Player.PlayerInventoryController` (jogador humano local, sempre "eu mesmo" do ponto de vista de quem está vendo a tela); bots usam `BotSearchControllerClass`, independente (§1.1/§1.4). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados (AP-03) | ✅ | `AccessTools.Method(typeof(PlayerSearchControllerClass), "IsItemKnown")` resolve o override concreto; único outro override (`BotSearchControllerClass.cs:180-183`) é independente e não intersecta (§1.4). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados (AP-04) | ✅ | O patch só lê `Dictionary_0` via `ContainsKey`; nunca escreve estado nativo. Único efeito é o `__result` de saída do Postfix — padrão canônico do Harmony pra correção de leitura. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | N/A | (ref: PA-01-03) O patch não introduz NENHUM estado próprio — é um `Postfix` stateless (confirmado no stub §5, sem campo estático nem recurso a limpar). Não há nada de novo a vazar entre raids, independente do ciclo de vida do `Dictionary_0` nativo em si (responsabilidade do motor, fora do escopo deste patch). |
| 6 | Semântica/defaults/faixas de cada `ConfigEntry` sem ambiguidade (AP-05) | N/A | Sem `ConfigEntry` nesta spec. |
| 7 | Re-invocação de método patcheado tem reentry-guard (AP-07) | N/A | O Postfix não re-invoca `IsItemKnown` nem nenhum outro método patcheado — sem recursão possível. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (AP-08) | ✅ | O próprio bug É um caso de AP-08 (cache de endereço não acompanha a troca de contexto/posição do item) — o fix blinda contra isso relendo `Dictionary_0` sem adicionar cache próprio. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (AP-09) | ✅ | Todas as citações desta spec vêm de leitura direta dos arquivos reais nesta sessão (lista completa em §1, §6); nenhuma linha citada por recon não verificado. |
| 10 | Skill EFT usada como lever confirmada não-inerte (AP-10) | N/A | Não envolve skill do EFT. |
| 11 | Pacote FIKA próprio: envelope, `TryGet*`, `Valid`, main thread, registro por instância, zero `UnregisterPacket`, airbag (AP-11) | N/A | Não declara nenhum pacote de rede novo — a replicação do Move já é tratada nativamente pelo FIKA (`MoveDescriptorClass`/`GClass3386`); esta spec não muda protocolo nem adiciona `INetSerializable`. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-12 | Spec técnica criada via `/create-technical-spec` — causa raiz confirmada por leitura direta do Assembly (sem necessidade de log real): `PlayerSearchControllerClass.IsItemKnown` (PlayerSearchControllerClass.cs:49-68) pina o endereço do item no momento da descoberta (`Dictionary_0`) e nunca o atualiza quando OUTRO jogador move o item num contêiner compartilhado — gap nativo que só existe no FIKA coop (singleplayer nunca teria um "outro jogador" movendo itens já conhecidos). Fix: Postfix relaxando o match de endereço quando o item já é chave em `Dictionary_0`. Hipótese de destruição/recriação de item descartada por leitura do Assembly (§1.3). |
| 2026-10-12 | Review técnica 01 (3 achados, 0 bloqueadores) resolvida — §7 corrigido com overlap real confirmado no UIFixes (`FixGridPrepareItemsPatch.cs:24`, terceiro consumidor de `IsItemKnown`, beneficiado de graça pelo mesmo fix); nota adicionada em §6 sobre a substituição de `GridView.PrepareItems`; check 5 (§9) reescrito com justificativa mais precisa. Ver [03-spec-tech-review-01.md](024-item-desconhecido-apos-mover-corpo-03-spec-tech-review-01.md). |
