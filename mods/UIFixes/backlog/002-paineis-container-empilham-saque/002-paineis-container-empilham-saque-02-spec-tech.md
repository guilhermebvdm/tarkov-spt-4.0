# 002 — Painéis de container se empilham ao saquear corpos, vaza pro stash · Spec Técnica

**Mod:** UIFixes
**Spec funcional:** [002-paineis-container-empilham-saque-01-spec.md](002-paineis-container-empilham-saque-01-spec.md)
**Criado:** 2026-09-26

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Memória consultada:** snapshot de 2026-09-08 (Sessão 9b) — sem pendências (P-8.1/8.2/9.1/9.2/9.3 são todas do item `001`, não relacionadas a este item).
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre — AP-03 é o antipadrão-irmão desta causa raiz) · `spt4-vs-spt41-gclass-deobfuscation.md` (spec cita `GClass3829`/`GClass3831` — aliases resolvidos abaixo). `spt4-items-inventory-hideout.md` não disparado (não mexe em árvore de item/grade/preset, só em gerenciamento de janela de UI). `fika-packet-desync-prevention-plan.md` não disparado (mod não declara `INetSerializable`, é 100% client-side de UI).

## 0. Aliases 4.1 (deofuscação — rótulo, não pinado — AP-09)

| Nome 4.0 | Alias 4.1 (`consolidated-mappings.txt`) |
|---|---|
| `GClass3829` | `EFT.UI.WindowContext` (`consolidated-mappings.txt:4376`) |
| `GClass3831` | `EFT.UI.GridWindowContext` (`consolidated-mappings.txt:4164`) — confirmado por leitura direta: `GClass3831 : GClass3829` ([`GClass3831.cs:7`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3831.cs#L7)) |

## 1. Estratégia

**Causa raiz confirmada (evidência lida diretamente nesta sessão):** `WindowClosePatch` ([`WindowPatches.cs:55-67`](../../modded/src/Patches/WindowPatches.cs#L55)) resolve seu alvo como:

```csharp
AccessTools.Method(typeof(Window<>).MakeGenericType([typeof(WindowContext)]), nameof(Window<>.method_0))
```

Isso fecha o genérico `Window<TContext>` especificamente com `TContext = WindowContext` (`GClass3829`) — ou seja, o Harmony patch só existe para a instanciação genérica fechada `Window<GClass3829>.method_0`. Essa instanciação é exatamente a que `InfoWindow` usa: `InfoWindow : Window<GClass3829>` ([`InfoWindow.cs:12`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/InfoWindow.cs#L12)).

Só que `GridWindow` — a janela usada para **todo** container (rig/colete de corpo, mochila, baú, e os sub-containers do próprio jogador) — usa uma instanciação genérica **diferente**: `GridWindow : Window<GClass3831>` ([`GridWindow.cs:11`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/GridWindow.cs#L11)), e `GClass3831` (`GridWindowContext`) é uma **subclasse** de `GClass3829` ([`GClass3831.cs:7`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3831.cs#L7)) — relacionadas por herança, mas duas classes concretas distintas. Em C#, cada instanciação fechada de um tipo/método genérico (`Window<GClass3829>` vs `Window<GClass3831>`) é compilada e despachada como algo **independente** — um `MethodInfo`/handle próprio. Harmony patcheia exatamente o `MethodInfo` resolvido; não existe propagação automática pra "qualquer instanciação fechada do mesmo genérico aberto". Resultado: o Postfix de `WindowClosePatch` **nunca dispara** quando um `GridWindow` é fechado — só quando um `InfoWindow` (a janela de "inspecionar item") é fechado.

`WindowManager.OnOpen` ([`WindowManager.cs:39-62`](../../modded/src/WindowManager.cs#L39)) rastreia exatamente os dois tipos afetados por essa lacuna: `InfoWindow` e `GridWindow` (guard na linha 41). Como `OnClose` ([`WindowManager.cs:64-74`](../../modded/src/WindowManager.cs#L64)) nunca é chamado pra `GridWindow`, toda entrada desse tipo em `_openWindows` só é **adicionada** (a cada `OpenItem`) e nunca **removida** pelo caminho de fechamento — reabrir o mesmo corpo substitui a referência interna (linha 49: `openWindow.Window = windowData.Window;`) sem nunca destruir/fechar o painel visual antigo (porque nada jamais chamou `Close()` nele), e cada corpo novo soma mais uma entrada. É exatamente o empilhamento relatado. O vazamento pro stash é consequência direta: `RestoreWindows` ([`WindowManager.cs:123-149`](../../modded/src/WindowManager.cs#L123)) só roda fora de raid e tenta reabrir tudo que sobrou em `_openWindows` — que a essa altura já acumulou entradas de `GridWindow` de corpos de raids inteiras, nunca descartadas pelo caminho de fechamento.

**Confirmado como bug pré-existente do upstream, não regressão deste fork:** comparação byte-a-byte com `mods/UIFixes/original/src/Patches/WindowPatches.cs` e `mods/UIFixes/original/src/WindowManager.cs` mostra o mesmo `WindowClosePatch` e a mesma lógica de `OnOpen`/`OnClose`/`RestoreWindows` idênticas ao fork `modded/` neste trecho — Tyfon (autor upstream) nunca cobriu essa lacuna.

**Correção escolhida:** em vez de adicionar um segundo `WindowClosePatch` fechando o genérico com `GClass3831` (que resolveria só os dois tipos conhecidos hoje, mas reabriria a mesma lacuna pra qualquer `Window<T>` futuro que `WindowManager` passe a rastrear), patchear o **método virtual não-genérico** que ambas as cadeias de fechamento sempre atravessam: `UIInputNode.Close()` ([`UIInputNode.cs:19`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/UIInputNode.cs#L19)). `Window<TContext>.Close()` ([`Window-1.cs:155-169`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/Window-1.cs#L155)) é chamado tanto pelo clique no "X" quanto pelo Escape (via `method_0()`, linhas 139-153, que chama `Close()` na linha 151) — e **incondicionalmente**, antes de qualquer outra lógica, chama `base.Close()` (linha 159), não importa qual `TContext` fechado a instância usa. Esse é o ponto de roteamento único que cobre `InfoWindow`, `GridWindow`, e qualquer tipo futuro — mesma família de correção do antipadrão AP-03 (Harmony cobrindo só parte dos caminhos reais), mas aqui a lacuna é por **multiplicidade de instanciação genérica fechada**, não por override que pula `base`.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT.UI/UIInputNode.cs:19`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/UIInputNode.cs#L19) — `UIInputNode.Close()` | Postfix (novo alvo, substitui o atual) | Ponto de roteamento único e não-genérico por onde `InfoWindow` e `GridWindow` sempre passam ao fechar — corrige a lacuna de cobertura |
| [`EFT.UI/Window-1.cs:155-169`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/Window-1.cs#L155) — `Window<TContext>.Close()` | Leitura/evidência | Confirma que `base.Close()` (linha 159) é chamado incondicionalmente por QUALQUER `TContext`, antes de qualquer lógica condicional |
| [`EFT.UI/GridWindow.cs:11`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/GridWindow.cs#L11) — `class GridWindow : Window<GClass3831>` | Leitura/evidência | Confirma a instanciação genérica fechada usada por `GridWindow`, diferente da usada pelo patch atual |
| [`EFT.UI/GridWindow.cs:193-210`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/GridWindow.cs#L193) — `GridWindow.Close()` (override mais derivado) | Leitura/evidência (PA-01-01) | Confirma que o override PRÓPRIO de `GridWindow` (não só o de `Window<TContext>`) também chama `base.Close()` incondicionalmente (linha 205), sem nenhum `return` antes disso |
| [`EFT.UI/InfoWindow.cs:12`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/InfoWindow.cs#L12) — `class InfoWindow : Window<GClass3829>` | Leitura/evidência | Confirma que só `InfoWindow` bate com a instanciação genérica que o patch atual cobre |
| [`EFT.UI/InfoWindow.cs:138-153`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/InfoWindow.cs#L138) — `InfoWindow.Close()` (override mais derivado) | Leitura/evidência (PA-01-01) | Confirma que o override PRÓPRIO de `InfoWindow` também chama `base.Close()` incondicionalmente (linha 149), sem nenhum `return` antes disso |
| [`GClass3831.cs:7`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3831.cs#L7) — `class GClass3831 : GClass3829` | Leitura/evidência | Confirma que `GridWindowContext` é subclasse de `WindowContext` — relacionadas, mas instanciações genéricas fechadas distintas |
| `mods/UIFixes/modded/src/Patches/WindowPatches.cs:55-67` — `WindowClosePatch` | Edição direta (mod source) | Ponto de patch atual, com o alvo incorreto a ser substituído |
| `mods/UIFixes/modded/src/WindowManager.cs:64-74` — `OnClose` | Edição direta (mod source) | Assinatura precisa aceitar `UIInputNode` (tipo já usado internamente por `OpenWindow.Window`) em vez de `Window<WindowContext>` |

## 3. Novas propriedades F12 (BepInEx)

N/A — a correção não introduz nenhum `ConfigEntry` novo; reusa `Settings.SaveOpenContainerWindows`/`Settings.SaveOpenInspectWindows`/`Settings.PerItemContainerPositions`/`Settings.PerItemInspectPositions` já existentes, sem alterar nenhum deles.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/src/Patches/WindowPatches.cs` | MODIFICAR | `WindowClosePatch.GetTargetMethod()` passa a resolver `UIInputNode.Close()`; `Postfix` passa a receber `UIInputNode __instance` |
| `modded/src/WindowManager.cs` | MODIFICAR | `OnClose` muda a assinatura do parâmetro de `Window<WindowContext>` para `UIInputNode` |

## 5. Stubs de código

```csharp
// Edição em mods/UIFixes/modded/src/Patches/WindowPatches.cs
// Substitui inteiramente a classe WindowClosePatch existente (linhas 55-67 atuais).

public class WindowClosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/EFT.UI/UIInputNode.cs:19 — Close() virtual, não-genérico.
        // Window<TContext>.Close() (EFT.UI/Window-1.cs:155-169) sempre chama base.Close() (linha 159)
        // incondicionalmente, não importa qual TContext fechado a instância usa. Esse é o único ponto
        // que InfoWindow (Window<GClass3829>/WindowContext) e GridWindow (Window<GClass3831>/
        // GridWindowContext) têm em comum — o alvo anterior (Window<WindowContext>.method_0) só
        // cobria a instanciação genérica fechada de InfoWindow; GridWindow usa uma instanciação
        // fechada diferente (GClass3831), então o patch nunca disparava pra ele (mesma família de
        // falha silenciosa de cobertura da AP-03, aqui via genérico em vez de override que pula base).
        return AccessTools.Method(typeof(UIInputNode), nameof(UIInputNode.Close));
    }

    [PatchPostfix]
    public static void Postfix(UIInputNode __instance)
    {
        // ref: PA-01-02 (review 01) — alvo agora dispara pra QUALQUER UIInputNode do jogo (não só
        // InfoWindow/GridWindow), então isola qualquer efeito colateral inesperado do mod do
        // fechamento nativo da janela (mesmo padrão de try/catch já usado em outros patches do mod).
        try
        {
            WindowManager.Instance.OnClose(__instance);
        }
        catch (Exception ex)
        {
            Plugin.Instance.Logger.LogError(ex);
        }
    }
}
```

```csharp
// Edição em mods/UIFixes/modded/src/WindowManager.cs
// Troca só a assinatura de OnClose (linha 64 atual) — corpo do método inalterado.

public void OnClose(UIInputNode window)
{
    var openWindow = _openWindows.FirstOrDefault(w => w.Window == window);
    if (openWindow == null)
    {
        return;
    }

    SaveItemWindowPosition(openWindow);
    _openWindows.Remove(openWindow);
}
```

## 6. Fluxo de dados

```
[A] Jogador fecha o painel de saque de um corpo (botão X, Escape, ou qualquer outro caminho que
    acabe chamando Close() na instância) — a instância real é um GridWindow (Window<GClass3831>)
      → Window<TContext>.Close() (Window-1.cs:155) roda no contexto de GClass3831
      → base.Close() (Window-1.cs:159) invoca UIInputNode.Close() (UIInputNode.cs:19)
[B] Harmony Postfix (WindowClosePatch, novo alvo) dispara em UIInputNode.Close() — __instance é a
    GridWindow real (upcast implícito, GridWindow herda de UIInputNode via Window<GClass3831>)
      → WindowManager.Instance.OnClose(__instance) (WindowManager.cs)
[C] OnClose acha a entrada correspondente em _openWindows por igualdade de referência (WindowManager.cs:66)
    e remove — SaveItemWindowPosition (linha 72) ainda roda antes, preservando a posição salva se a
    configuração correspondente estiver ligada
[D] Próxima vez que esse OU outro corpo for saqueado, OnOpen (WindowManager.cs:39) não encontra
    entrada velha pra esse ItemId → cria uma nova sem nenhuma sobra da anterior — sem empilhamento
[E] Fora de raid, InventoryShowPatch → RestoreWindows (WindowManager.cs:123) só itera entradas que
    representam containers genuinamente ainda "em aberto" no momento em que a raid terminou — sem
    itens de corpos de raids anteriores acumulados, o vazamento pro stash deixa de ter dado órfão
    pra tentar restaurar
```

## 7. Riscos e dependências

- **Confirmado como bug pré-existente do upstream (Tyfon), não regressão deste fork:** `mods/UIFixes/original/src/Patches/WindowPatches.cs` e `mods/UIFixes/original/src/WindowManager.cs` têm exatamente o mesmo `WindowClosePatch`/`OnOpen`/`OnClose` nesse trecho — a correção diverge do upstream aqui.
- **Superfície do Postfix aumenta:** `UIInputNode.Close()` é chamado por qualquer subclasse de `UIInputNode` no jogo inteiro (não só `InfoWindow`/`GridWindow`), diferente do alvo anterior (restrito a uma única instanciação genérica). Sem risco funcional: `WindowManager.OnClose` já retorna cedo (`WindowManager.cs:67-70`) se a instância não está em `_openWindows`, e só `OnOpen` (guard `WindowManager.cs:41`) adiciona entradas — restrito a `InfoWindow`/`GridWindow`. Custo extra é uma busca LINQ sobre um `HashSet` tipicamente pequeno, por fechamento de qualquer janela — fechar janela é evento raro (não é hot path por frame/tick).
- **Risco aceito, a validar em teste manual:** não foi encontrado, na leitura de `GridWindow.cs`/`Window-1.cs`/`ItemUiContext`, nenhum caminho de fechamento de `GridWindow` que **não** passe por `Close()` (ex.: destruição direta do GameObject, ou alguma lógica de auto-esconder ao se afastar do corpo que manipule visibilidade sem fechar formalmente) — mas só teste em raid confirma 100% que todo caminho real de "sair do saque" passa por aqui.
- Nenhum outro patch em `modded/src/Patches/` toca `UIInputNode.Close()` ou `Window<>.method_0` — sem conflito de patch.
- Sem impacto em rede/Fika: mod é 100% client-side de UI, sem `INetSerializable` próprio; a correção não muda nenhum pacote nem pipeline de rede.

## 8. Checklist de implementação

- [x] Editar `WindowClosePatch.GetTargetMethod()` em `WindowPatches.cs` conforme stub §5.
- [x] Editar `WindowClosePatch.Postfix` em `WindowPatches.cs` conforme stub §5 (`UIInputNode __instance`, com try/catch per PA-01-02).
- [x] Editar `WindowManager.OnClose` em `WindowManager.cs` conforme stub §5 (`UIInputNode window`).
- [ ] Compilar (`/compile-mod`) e confirmar 0 erros. **Pendente — próximo passo.**
- [ ] Validar manualmente: saquear corpo A, fechar, saquear corpo A de novo → só um painel do rig, sem empilhar. **Pendente — in-game.**
- [ ] Validar manualmente: saquear corpo A, fechar, saquear corpo B → sem resquício do painel de A. **Pendente — in-game.**
- [ ] Validar manualmente: sair de raid com múltiplos corpos saqueados e voltar ao stash → sem rótulo/painel vazando atrás da tela de personagem. **Pendente — in-game.**
- [ ] Validar manualmente: reabrir a própria tela de inventário do jogador (fora de raid) ainda restaura corretamente containers que estavam abertos — sem regressão do recurso original. **Pendente — in-game.**
- [ ] **Fika/multiplayer:** validar em sessão host + convidado via Fika, sem headless — cenário exato do relato original. **Pendente — in-game.**
- [x] Bump de versão (`Shared.props`/`mod.json`): `5.3.26` → `5.3.27`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Correção não introduz nenhum hook de raid novo; `WindowManager` continua sendo o `MonoBehaviour` singleton já existente anexado ao GameObject de `ItemUiContext.Instance` (`WindowManager.cs:26-37`, inalterado); `Clear()` (chamado por `InventoryShowPatch` já existente, inalterado) continua sendo o único ponto de reset entre raids |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | UI 100% local do cliente observando a própria tela; não reage a ação de bot nem de outro jogador Fika; mod não tem componente de rede |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `UIInputNode.Close()` é `virtual` mas **não ofuscado** (nome literal real, [`UIInputNode.cs:19`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/UIInputNode.cs#L19)), resolvido via `nameof` (não string mágica). Cadeia de 3 camadas auditada (PA-01-01, review 01): `GridWindow.Close()` ([`GridWindow.cs:193-210`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/GridWindow.cs#L193), chama base incondicionalmente na linha 205) → `Window<GClass3831>.Close()` ([`Window-1.cs:155-169`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/Window-1.cs#L155), chama base na linha 159) → `UIInputNode.Close()`; simetricamente `InfoWindow.Close()` ([`InfoWindow.cs:138-153`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/InfoWindow.cs#L138), chama base na linha 149) → `Window<GClass3829>.Close()` → `UIInputNode.Close()`. As TRÊS camadas de ambos os tipos chamam `base.Close()` incondicionalmente, sem nenhum `return` antes disso — confirmado por leitura direta de todas elas, sem caminho que pule a base |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Correção não muda nenhuma lógica de jogo/estado do EFT — é um Postfix puramente observacional (Harmony), só corrige qual evento nativo o mod escuta; nenhum side-effect novo introduzido |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Coberto pelo critério "Estado entre raids" da spec funcional e pelo checklist §8 acima; a correção elimina a fonte do vazamento (entradas de `_openWindows` nunca removidas) sem introduzir nenhum estado novo a gerenciar |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova; reusa as já existentes (`Settings.SaveOpenContainerWindows` etc.) sem alterar semântica |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Postfix observacional; não invoca `UIInputNode.Close()` nem `WindowClosePatch` de volta, sem risco de recursão |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | Sem cache/flag paralelo à validar — `_openWindows` já é a própria fonte de verdade, sem estado derivado que precise revalidação |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `UIInputNode.Close()`, `Window<TContext>.Close()`, `GridWindow`, `InfoWindow`, `GClass3829`, `GClass3831` — todos lidos diretamente nesta sessão (linhas citadas na tabela §2), não só citados por grep |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca |
| 11 | Pacote FIKA próprio: envelope/`TryGet*`/`Valid`/main thread/registro por instância/zero `UnregisterPacket` — AP-11 | N/A | Mod não declara nenhum `INetSerializable`; é 100% client-side de UI |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Spec técnica criada via `/create-technical-spec` — causa raiz confirmada por leitura direta do Assembly (multiplicidade de instanciação genérica fechada em `Window<TContext>`), confirmado bug pré-existente do upstream via diff com `original/`, correção desenhada como patch no ponto de roteamento não-genérico (`UIInputNode.Close()`) |
