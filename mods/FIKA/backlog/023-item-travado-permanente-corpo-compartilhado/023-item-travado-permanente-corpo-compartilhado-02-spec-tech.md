# 023 — Item travado permanentemente num corpo compartilhado entre jogadores · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Criado:** 2026-10-11

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Memória consultada:** snapshot de 2026-10-11 (Sessão 14) de `mods/FIKA/memory/sessions.md` · pendências que afetam: [P-14.1] — a investigação desta sessão confirma por log real a causa mecânica descrita abaixo; a pendência deve ser marcada resolvida quando este item fechar.
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre) · `spt4-items-inventory-hideout.md` (item/inventário/container — conteúdo é sobre o modelo de dados do servidor SPT (`parentId`/`slotId`/grades); não se aplica aqui, já que a causa raiz e o fix são 100% client-side, bookkeeping nativo do Assembly do EFT, sem nenhum envolvimento do modelo de item do servidor) · `spt4-vs-spt41-gclass-deobfuscation.md` (spec cita `GClass3385`/`GClass3384`/`GClass3113`/`GClass1561`/`GEventArgs1`/`GEventArgs2`/`GEventArgs3` — aliases resolvidos na tabela §0). `fika-packet-desync-prevention-plan.md` não disparado: este item não declara nenhum `INetSerializable` novo nem envia pacote próprio — é um Harmony patch 100% local, sem rede.
**Nota de ferramenta:** o MCP `graphify-eft` (navegação por grafo) estava desconectado nesta sessão; a investigação foi feita inteiramente por leitura direta do Assembly descompilado e grep manual, com evidência de log real do jogo (não é especulação).

## 0. Aliases 4.1 (deofuscação — rótulo, não pinado — AP-09)

| Nome 4.0 | Alias 4.1 (`consolidated-mappings.txt`) |
|---|---|
| `GEventArgs1` | `EFT.InventoryLogic.ItemEventArgs` |
| `GEventArgs2` | `EFT.InventoryLogic.AddItemEventArgs` |
| `GEventArgs3` | `EFT.InventoryLogic.RemoveItemEventArgs` |
| `GClass1561` | `EFT.InventoryLogic.PlayerIsBusyError` |
| `GClass3113` | `EFT.InventoryLogic.ContainerExtensions` |
| `GClass3384` | `EFT.InventoryLogic.PersonItemController` |
| `GClass3385` | `EFT.InventoryLogic.CorpseItemController` |

## 1. Estratégia

### 1.1 Causa raiz confirmada (evidência de log real + leitura direta do Assembly nesta sessão)

O bloqueio nativo "item sendo usado por outro jogador" (`GClass1561`) é levantado por `TraderControllerClass.CheckItemAction` ([`TraderControllerClass.cs:1098`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1098) e o override usado para jogadores observados, [`ObservedInventoryController.cs:70-228`](../../modded/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs#L70)) quando o item que está sendo validado — ou, se for um item composto como um carregador, **qualquer item dentro dele** — aparece referenciado numa entrada pendente da lista de "operações em andamento" do dono daquele item (`List_0`, propriedade pública em [`TraderControllerClass.cs:465`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L465), backed por `List_1` em [`TraderControllerClass.cs:362`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L362)).

Para um item dentro do rig de um corpo, o "dono" resolvido por `Item.CheckAction`/`GClass3113.GetOwner` ([`Item.cs:638-665`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L638), [`GClass3113.cs:29-42`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3113.cs#L29)) é uma instância de `GClass3385` (`CorpseItemController`) — classe **100% nativa do jogo**, sem nenhum override do FIKA (`CheckItemAction` não é sobrescrito nem por `GClass3385` nem por sua base `GClass3384`, confirmado por leitura de [`GClass3385.cs`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3385.cs) inteiro — só `OutProcess`/`InProcess` são sobrescritos, e ambos delegam pro `base.` no final).

A entrada e saída de `List_0` passam por um hub único, `TraderControllerClass.method_19(GEventArgs1 args)` ([`TraderControllerClass.cs:1822-1838`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1822)):

```csharp
public void method_19(GEventArgs1 args)
{
    if (args.Status == CommandStatus.Begin)
    {
        method_15(args);           // adiciona em List_0 — sempre, sem checar duplicata
        return;
    }
    foreach (GEventArgs1 item in List_0)
    {
        if (!(item.GetType() != args.GetType()) && item.Item == args.Item)
        {
            RemoveActiveEvent(item);  // remove só a PRIMEIRA entrada que bater tipo+item
            return;
        }
    }
    Logger.LogError(...);  // nenhuma entrada batia — nada é removido, erro só vai pro log
}
```

**Confirmado em log real do jogador afetado** (`BepInEx/LogOutput.log`, raid real, dois jogadores interagindo com o mesmo corpo): ao replicar na máquina do jogador B a ação de descarregar munição que o jogador A fez, a remoção de uma das balas do carregador (`GEventArgs3`/`RemoveItemEventArgs`, status `Begin`) é processada **duas vezes seguidas, sem nada entre elas**, pro mesmo item exato, no mesmo `CorpseItemController` (mesma instância, mesmo hash de objeto). Isso adiciona **duas** entradas idênticas em `List_0`. Só chega **um** sinal de conclusão (`Failed`) depois — e como `method_19` remove no máximo uma entrada por chamada (`return` logo após o primeiro `RemoveActiveEvent`), a segunda entrada nunca é removida. Ela fica presa em `List_0` pelo resto da raid.

O carregador em si é um item composto (`CompoundItem`) que contém essa munição. O bloco de `CheckItemAction` que trata itens compostos ([`ObservedInventoryController.cs:85-124`](../../modded/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs#L85) — o mesmo padrão existe na implementação nativa base) itera **todos os itens internos** do composto contra `List_0`; encontrando a entrada órfã da munição, bloqueia o carregador inteiro — mesmo que a munição em si já não seja mais relevante/visível.

**A causa exata da duplicação do `Begin` ainda não foi localizada** (ver §1.3 — TODO confirmar). Confirmado que `FikaClient.HandleInventoryPacket` ([`FikaClient.cs:675-713`](../../modded/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L675), que é o método que aplica na máquina do jogador B a operação recebida da rede referente à ação do jogador A) é **idêntico, byte a byte**, entre `mods/FIKA/original/` e `mods/FIKA/modded/` — então a duplicação não vem de uma mudança direta nesse caminho. A classe `CustomAmmoUnloader` ([`BaseInventoryController.cs:334-572`](../../modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs#L334)), que processa a ação de descarregar munição, só roda na máquina de quem está **fazendo** a ação (o jogador A) — confirmado que ela nunca executa na máquina do jogador B (nenhuma linha do log de diagnóstico que só essa classe emite aparece no log do jogador B). Ou seja, a duplicação acontece especificamente no caminho de **replicar/aplicar** a ação de outro jogador, não no caminho de quem a origina.

### 1.2 Por que a mensagem de bloqueio nativa não evita o problema sozinha

`CheckItemAction` (tanto a base quanto o override de `ObservedInventoryController`) **já existe** justamente pra impedir que uma segunda tentativa de interação colida com uma operação pendente — e essa checagem funciona corretamente *durante* a janela real da ação. O bug não está na checagem (ela está fazendo exatamente o que deveria: bloquear enquanto há uma entrada pendente), está em `method_19` nunca ter sido projetado pra tolerar **duas entradas idênticas** (`Begin` duplicado) — ele assume implicitamente que pra cada `Begin` existe exatamente um `Succeed`/`Failed` correspondente, e remove no máximo uma entrada por chamada de conclusão.

### 1.3 Caminhos de correção considerados

- **Investigar e eliminar a causa exata da duplicação do pacote/operação antes de corrigir qualquer coisa.** Descartado como bloqueador deste item (não como trabalho futuro): a causa ainda não foi isolada apesar da investigação desta sessão ter restringido bastante o espaço de busca (não é `HandleInventoryPacket`, não é `CustomAmmoUnloader` rodando duas vezes). Insistir em achar a causa exata antes de proteger o sintoma deixaria o bug ativo em produção por mais tempo sem necessidade — a correção em §1.4 resolve o sintoma observado de forma robusta **independente** da causa raiz da duplicação, e não impede que a causa seja investigada depois (ver `TODO confirmar` no checklist §8).
- **Corrigir a reconciliação de dono em `CustomAmmoUnloader`/`RaiseUnloadEvent`** (`_initialOwner` capturado uma vez vs. recalculado a cada chamada, diferença real entre `original` e `modded` identificada nesta sessão, ver `mods/FIKA/memory/sessions.md` Sessão 14). Descartado como causa deste bug específico: essa classe só roda na máquina de quem origina a ação (jogador A), e a duplicação acontece na máquina de quem **recebe** a replicação (jogador B), onde `CustomAmmoUnloader` nunca executa. Pode ser uma causa real de outro sintoma, mas não deste.
- **Tornar `method_19` resiliente a `Begin` duplicado, direto na fonte do problema** (escolhida — ver §1.4).

### 1.4 Abordagem escolhida

Harmony `Prefix` em `TraderControllerClass.method_19` ([`TraderControllerClass.cs:1822`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1822), método não-virtual, confirmado sem nenhum override em todo o Assembly, no `mods/FIKA/original/` nem no `mods/FIKA/modded/` — ver §9 check 3): quando `args.Status == CommandStatus.Begin` **e** já existe em `List_0` uma entrada com o mesmo tipo de evento e a mesma instância de item, o Prefix retorna `false`, pulando a chamada original (`method_15`, que faria a segunda adição). Isso torna o registro de `List_0` **idempotente por par (tipo, item)** — no máximo uma entrada pendente por combinação, que é o invariante que o resto do sistema (`CheckItemAction`, a própria remoção em `method_19`) já assume implicitamente. Com isso, basta **um** sinal de conclusão pra liberar o item, não importa quantos `Begin` idênticos cheguem antes dele.

Essa correção resolve o sintoma observado (trava permanente) de forma robusta, sem depender de entender a causa exata da duplicação — mas **não garante** que o dado em si (a operação de mover/remover a munição) não esteja sendo aplicado duas vezes na prática. Isso é tratado como risco separado em §7 e como item de validação explícito no checklist §8.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`TraderControllerClass.cs:1822`](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1822) — `method_19(GEventArgs1 args)` | Prefix | Suprimir um `Begin` duplicado (mesmo tipo + mesma instância de item já pendente em `List_0`) antes que ele seja adicionado de novo via `method_15` |

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. Correção de comportamento, não uma feature configurável.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryLockLifecyclePatch.cs` | MODIFICAR | Já existe como instrumentação de diagnóstico temporária (criada nesta sessão) patcheando o mesmo `method_19`. Vira a correção real: adiciona o `Prefix` que suprime `Begin` duplicado, mantendo os logs `[INVESTIGAÇÃO-UNLOAD]` existentes até a validação in-game confirmar o fix (decisão de remover ou não no checklist §8). |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/CheckItemActionDiagnosticsPatch.cs` | MODIFICAR/REMOVER | Instrumentação de diagnóstico temporária (criada nesta sessão) sem relação com a correção em si — decidir no checklist §8 se é removida após a validação ou mantida como telemetria permanente de baixo custo. |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de `FikaVersion` (SemVer patch). |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` sincronizada com `FikaPlugin.cs`. |

## 5. Stubs de código

```csharp
// mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryLockLifecyclePatch.cs
using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using Fika.Core.Main.Utils;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Fika.Core.Main.Patches.InventoryPatches;

/// <summary>
/// Corrige item 023: TraderControllerClass.method_19 (ref: Assembly-CSharp/TraderControllerClass.cs:1822)
/// adiciona uma entrada em List_0 sempre que recebe um evento com Status == Begin, sem checar se já
/// existe uma entrada igual (mesmo tipo + mesma instância de item) pendente. Quando isso acontece (ex.:
/// a ação de um jogador é aplicada duas vezes ao ser replicada na máquina de um segundo jogador — causa
/// exata ainda não confirmada, ver 02-spec-tech §1.1/§1.3), a segunda entrada nunca é removida: a
/// remoção (mesmo método, ramo de status != Begin) só tira a PRIMEIRA entrada que bater tipo+item e
/// retorna — a lista fica com uma trava "órfã" presa pro resto da raid, bloqueando qualquer item
/// composto (ex.: carregador) que contenha o item travado via CheckItemAction.
/// Este Prefix torna o registro idempotente por (tipo, item): um Begin duplicado é simplesmente
/// ignorado, então basta UM sinal de conclusão pra liberar a trava, não importa quantos Begins
/// idênticos cheguem antes dele.
/// </summary>
public class InventoryLockLifecyclePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // ref: Assembly-CSharp/TraderControllerClass.cs:1822 — método não-virtual, sem overrides
        // confirmados em todo o Assembly nem nos forks deste repo (ver 02-spec-tech §9 check 3).
        return AccessTools.Method(typeof(TraderControllerClass), "method_19");
    }

    [PatchPrefix]
    public static bool Prefix(TraderControllerClass __instance, GEventArgs1 args)
    {
        if (args == null)
        {
            return true;
        }

        var controllerTag = $"{__instance?.GetType().Name}#{__instance?.GetHashCode()}";

        if (args.Status == CommandStatus.Begin)
        {
            // ref: CR-NN-NN (preencher no code-review) — idempotência por (tipo, item): se já existe
            // uma entrada igual pendente, não adiciona outra. List_0 é a propriedade pública nativa
            // (TraderControllerClass.cs:465), backed por List_1 (TraderControllerClass.cs:362).
            // ref: PA-01-02 — só deduplica quando args.Item não é nulo; dois eventos do mesmo tipo
            // com Item == null não são necessariamente a mesma coisa, e suprimir um Begin legítimo
            // por engano reintroduziria o problema que CheckItemAction existe pra evitar.
            var duplicate = args.Item != null && __instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item);
            if (duplicate)
            {
                FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 BEGIN duplicado SUPRIMIDO tipo={args.GetType().Name} " +
                    $"item={args.Item?.Id} ({args.Item?.GetType().Name}) controller={controllerTag} ownerId={args.OwnerId}");
                return false; // pula method_15 — não adiciona a entrada duplicada
            }

            FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 BEGIN tipo={args.GetType().Name} item={args.Item?.Id} " +
                $"({args.Item?.GetType().Name}) controller={controllerTag} ownerId={args.OwnerId}");
            return true;
        }

        var hasMatch = __instance.List_0.Any(e => e.GetType() == args.GetType() && e.Item == args.Item);
        if (!hasMatch)
        {
            FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 {args.Status} SEM CORRESPONDÊNCIA (trava ficaria presa sem o fix!) " +
                $"tipo={args.GetType().Name} item={args.Item?.Id} ({args.Item?.GetType().Name}) controller={controllerTag} " +
                $"ownerId={args.OwnerId} List_0.Count={__instance.List_0.Count}");
        }
        else
        {
            FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] method_19 {args.Status} removendo normalmente tipo={args.GetType().Name} " +
                $"item={args.Item?.Id} controller={controllerTag}");
        }

        return true;
    }
}
```

## 6. Fluxo de dados

```
[A] Jogador A descarrega munição de um carregador dentro do rig de um corpo
      → CustomAmmoUnloader (BaseInventoryController.cs:334-572, roda só na máquina de A)
      → envia operação pela rede (FikaClient/FikaServer, inalterado por este item)
[B] Cliente do jogador B recebe o pacote
      → FikaClient.HandleInventoryPacket (FikaClient.cs:675, idêntico original/modded)
      → cria e executa a operação localmente na cópia de B do corpo (Item.CheckAction → GClass3113.GetOwner
        resolve o dono como a instância de GClass3385/CorpseItemController de B — Item.cs:638-665)
[C] A execução da operação dispara TraderControllerClass.method_19 (TraderControllerClass.cs:1822)
      → SEM O FIX: Begin duplicado (causa ainda não confirmada) adiciona DUAS entradas em List_0;
        só uma conclusão chega; uma entrada fica órfã pra sempre
      → COM O FIX: o Prefix detecta a entrada já pendente e suprime a segunda — só uma entrada existe,
        a única conclusão que chega remove ela normalmente
[D] CheckItemAction (base nativa ou ObservedInventoryController.cs:70) consulta List_0 do controller
      do corpo ao validar qualquer interação futura com o carregador (item composto que contém a
      munição) — SEM O FIX: encontra a entrada órfã e bloqueia pra sempre; COM O FIX: List_0 já está
      limpa, interação liberada normalmente assim que a ação de A termina
```

## 7. Riscos e dependências

- **A causa exata da duplicação do `Begin` continua desconhecida.** Este fix protege o sintoma (a trava) de forma robusta, mas não confirma nem descarta se a *operação em si* (não só o bookkeeping de `List_0`) está sendo aplicada duas vezes na cópia do jogador B — ex.: a munição sendo removida duas vezes do carregador, ou a contagem final divergindo da do jogador A. **Validação obrigatória:** depois do fix, confirmar que a contagem de munição/posição final dos itens bate exatamente entre as telas dos dois jogadores após a ação, não só que a trava libera (ver checklist §8).
- **`UIFixes` (`mods/UIFixes/modded/src/Patches/SwapPatches.cs:891-924`, classe `FikaActiveWeaponMagSwapPatch`) já patcheia `TraderControllerClass.CheckItemAction`** (método diferente de `method_19`, sem sobreposição direta) suprimindo `GClass1561` de forma ampla para qualquer ação envolvendo `MagazineItemClass`, sem distinguir colisão legítima de outro jogador de colisão própria. Esse patch não é alterado por este item, mas é relevante: ele pode mascarar o sintoma visual (a mensagem de bloqueio) no lado de quem está fazendo a ação, sem resolver (nem piorar) a trava órfã que fica no `CorpseItemController`. Sem conflito de código com a correção proposta aqui.
- **Itens 003/004/006 deste mesmo backlog** já tocam `ObservedInventoryController.CheckItemAction` (não `method_19`) pra tolerar colisões de auto-referência do próprio jogador. Sem sobreposição: aqueles itens mudam **quando bloquear**; este item muda **quando a trava nunca libera**. Convivem sem conflito.
- **Instrumentação de diagnóstico desta sessão** (`CheckItemActionDiagnosticsPatch.cs`, e os logs já existentes em `RaiseUnloadEvent`/`BaseInventoryController.cs` e em `ObservedInventoryController.CheckItemAction`) não é alterada por este item além do já descrito em §4 — decidir no checklist §8 se fica permanente (baixo custo, só loga em caso de falha/bloqueio) ou é removida.
- **Ordem de inicialização:** nenhuma — o patch é descoberto automaticamente por `_patchManager.EnablePatches()` (mesmo padrão dos itens 003/004/006), sem exigir edição de `FikaPlugin.cs` além do bump de versão.

## 8. Checklist de implementação

- [x] Editar `InventoryLockLifecyclePatch.cs` conforme stub §5: adicionar a checagem de duplicata e `return false` no `Begin` duplicado, preservando os logs `[INVESTIGAÇÃO-UNLOAD]` existentes.
- [x] Bump `FikaPlugin.cs` (`FikaVersion`) e `Fika.Core.csproj` (`<Version>`) — SemVer patch (`2.3.24` → `2.3.25`).
- [ ] Compilar `Fika.Core.dll`. **Pendente — `/compile-mod`.**
- [ ] **TODO confirmar (não bloqueia este item, mas deve ficar registrado):** investigar a causa exata da duplicação do `Begin` ao replicar a ação de um jogador na máquina de outro — candidatos a verificar: retransmissão de pacote no LiteNetLib, `HandleInventoryOperations()` sendo chamado mais de uma vez pro mesmo pacote (via `Update()` por frame + chamada direta em `HandleInventoryPacket`), ou algo específico da decomposição da operação de descarregar munição em múltiplos passos. Registrar como pendência na memória do mod se não for resolvido durante este item.
- [ ] **Teste manual dedicado (cenário principal da spec funcional):** 2 jogadores no mesmo corpo; A descarrega munição de um carregador; confirmar que B recupera a interação normal com o carregador assim que A termina, sem sair/reentrar no inventário. **Pendente — in-game.**
- [ ] **Teste manual dedicado (integridade de dados, AP-04/risco §7):** no mesmo cenário acima, confirmar que a contagem final de munição no carregador e a posição dos itens batem exatamente entre as telas de A e B — não só que a trava libera. **Pendente — in-game.**
- [ ] **Teste manual dedicado (regressão, corner case da spec funcional):** enquanto A ainda está no meio da ação (antes de terminar), confirmar que B continua vendo o bloqueio normalmente (a correção não pode remover a proteção legítima durante a janela real de uso). **Pendente — in-game.**
- [ ] **Teste manual dedicado (3+ jogadores, corner case da spec funcional):** 3 jogadores no mesmo corpo; confirmar que o destravamento funciona pra todos, não só pra um. **Pendente — in-game.**
- [ ] Validar in-game os demais corner cases da spec funcional (corpo de jogador morto vs. bot; item removido por completo por A enquanto B olha; item aninhado) conforme a oportunidade de reprodução permitir — não todos são fáceis de forçar deliberadamente.
- [ ] Decidir e aplicar: manter, ajustar ou remover a instrumentação de diagnóstico (`[INVESTIGAÇÃO-UNLOAD]` em `RaiseUnloadEvent`, `ObservedInventoryController.CheckItemAction`, `CheckItemActionDiagnosticsPatch.cs`) depois que a validação acima confirmar o fix.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | O patch não cria nenhum estado estático/persistente próprio — só lê/escreve `List_0`, uma coleção nativa do próprio `TraderControllerClass`/`CorpseItemController`, cuja instância é criada e destruída pelo motor junto com o corpo/raid (§1.1, construtor de `GClass3385` roda por corpo). Nada pra limpar no fim da raid além do que o jogo já limpa sozinho. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | O patch roda em `method_19` pra **qualquer** controller (jogador local, observado, bot, corpo) de propósito — o bug acontece justamente porque esse bookkeeping é cego a "de quem é a ação". O efeito do Prefix é puramente estrutural (idempotência do registro), idêntico e seguro independente de qual controller dispara — não há "efeito aplicado no ator errado" possível, só evita uma duplicata na própria lista do controller que a recebeu. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `method_19` não-virtual confirmado: grep por `override.*method_19` em todo `references/eft-decompiled/Assembly-CSharp/GClass338*.cs` e `EFT/Player.cs` sem resultado; grep por `method_19` em `mods/FIKA/original/` e `mods/FIKA/modded/` sem nenhuma referência além de usos coincidentes de nomes reindexados em classes não relacionadas (`CoopGame.cs`, `ObservedPlayer.cs`, confirmados por leitura como métodos diferentes, não o `TraderControllerClass.method_19` alvo deste patch). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | O Prefix não muta `List_0` diretamente — só decide se deixa `method_19` seguir seu caminho normal (que chama `method_15`, a própria API nativa de adicionar) ou pula a chamada quando é uma duplicata genuína. Nenhum bypass de side-effect: quando a entrada NÃO é duplicada, o fluxo nativo roda 100% intacto. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | N/A | Ver check 1 — corpos e seus controllers (`List_0` incluída) existem só dentro de uma raid; não há nada deste patch que sobreviva a uma raid encerrar, já que ele não guarda nenhum estado próprio. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | O Prefix nunca chama `method_19` (nem `method_15`) de volta — ele só retorna `true`/`false` pro Harmony decidir se o método original roda. Sem recursão possível. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | O Prefix não mantém nenhum cache entre chamadas — cada invocação consulta `List_0` ao vivo, no exato instante da checagem. Nada pra ficar stale. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as citações desta spec (`method_19`, `method_15`, `RemoveActiveEvent`, `List_0`/`List_1`, `GEventArgs1`/`GEventArgs3`, `GClass3385`/`GClass3384`, `Item.CheckAction`, `GClass3113.GetOwner`, `FikaClient.HandleInventoryPacket`, `ObservedInventoryController.CheckItemAction`) foram lidas diretamente nesta sessão nos `.cs` do dump — nenhuma citação vem só de relato de subagente ou de memória não-reconferida. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca. |
| 11 | Pacote FIKA próprio: envelope/`TryGet*`/`Valid`/main thread/registro por instância/zero `UnregisterPacket` — AP-11 | N/A | Não declara nenhum `INetSerializable` novo; não envia nada pela rede — é um Harmony patch 100% local, reagindo a um evento já existente no motor do jogo. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-11 | Spec técnica criada via `/create-technical-spec`, a partir da investigação com log real desta mesma sessão (ver `mods/FIKA/memory/sessions.md` Sessão 14) |
| 2026-10-11 | Revisão `/review-technical-spec` 01 — 8 achados resolvidos (todos aceitos): 6 citações de linha corrigidas (`TraderControllerClass.cs:1163→1098`, `GClass3113.cs:30-42→29-42`, `BaseInventoryController.cs:333-555→334-572` ×2, `ObservedInventoryController.cs:70-213→70-228` e `85-120→85-124`, `FikaClient.cs:646-685→675-713`), 1 gap real corrigido (guarda `args.Item != null` antes de deduplicar, PA-01-02), 1 nota de justificativa adicionada (doc `spt4-items-inventory-hideout.md` não se aplica — causa/fix são 100% client-side) |
