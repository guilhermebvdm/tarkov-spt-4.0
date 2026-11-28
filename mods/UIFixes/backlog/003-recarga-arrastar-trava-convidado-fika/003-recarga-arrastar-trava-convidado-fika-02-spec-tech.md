# 003 — Recarga por arrastar/R trava arma do convidado no FIKA · Spec Técnica

**Mod:** UIFixes
**Spec funcional:** [003-recarga-arrastar-trava-convidado-fika-01-spec.md](003-recarga-arrastar-trava-convidado-fika-01-spec.md)
**Criado:** 2026-10-23

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Memória consultada:** snapshot de 2026-10-12 (Sessão 10) — sem pendências 🔴; `FikaActiveWeaponMagSwapPatch` (P-8.1) já foi estreitado nessa sessão a pedido do item 023 do FIKA — esta spec confirma que nenhuma mudança adicional nele é necessária (ver §1.4).
**Docs técnicos lidos (gatilho disparado):** `spt-antipatterns.md` (sempre — AP-02 é o cerne desta correção) · `spt4-vs-spt41-gclass-deobfuscation.md` (spec cita `GClass1561`, `GInterface438`, `GClass2006` e as classes de estado `GClass2037/2038/2040/2041` — aliases abaixo). `spt4-items-inventory-hideout.md` não disparado (não cria nem reestrutura árvore de item, só decide qual caminho de API chamar). `fika-packet-desync-prevention-plan.md` não disparado (não declara nenhum `INetSerializable` novo).

## 0. Aliases 4.1 (deofuscação — rótulo, não pinado — AP-09)

| Nome 4.0 | Alias 4.1 (`consolidated-mappings.txt`) |
|---|---|
| `GInterface438` | `EFT.InventoryLogic.Operations.IInventoryOperation` (`consolidated-mappings.txt`) |
| `GClass1561` | `EFT.InventoryLogic.PlayerIsBusyError` (`consolidated-mappings.txt`) |
| `GClass2006`, `GClass2037`, `GClass2038`, `GClass2040`, `GClass2041` | sem entrada no mapa — ausência não é prova de que não existem (AP-09); conceito confirmado por leitura: classes de estado/operação do `FirearmController` nativo (`GClass2006` é a operação de recarga citada pelo item `001`; as demais são estados do `CurrentOperation` referenciados em `FirearmController.CanExecute`, `Player.cs:13271-13282`) |

## 1. Estratégia

### 1.1 Causa raiz confirmada (evidência lida diretamente nesta sessão)

O sintoma (arma do **convidado** trava ao recarregar por arrastar ou por "R" com o rig/colete 100% cheio) acontece porque, nesses dois casos, o UIFixes despacha a troca de carregador como uma **operação de inventário genérica** (`InteractionsHandlerClass.Swap`) em vez de como uma **recarga de arma**. Rastreei o caminho que o Fika usa pra replicar essa operação no host, exclusivamente como leitura de contexto (nenhum arquivo em `mods/FIKA/` foi editado):

1. No host, uma operação que afeta a arma nas mãos de um jogador observado (o convidado, do ponto de vista do host) passa por `ObservedInventoryController.HandleInProcess` ([`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:366-399`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs#L366)). Quando a condição de transição de mãos bate (linha 380), ela chama `handler.player_0.HandsController.Execute(operation, handler.method_1)` (linha 388) — isto é código idêntico ao FIKA original, não uma modificação deste fork do FIKA.
2. `HandsController`, quando a arma está em mãos, é uma instância de `ObservedFirearmController` ([`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:17`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs#L17)). Essa classe **não sobrescreve `Execute`** — só sobrescreve os métodos nomeados de recarga (`ReloadMag` na linha 183, `QuickReloadMag` na linha 189, etc., todos delegando pra `CurrentOperation.<Método>(...)`).
3. Sem override, `Execute` cai na implementação nativa de `Player.FirearmController.Execute` ([`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:13297-13300`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L13297)): `CurrentOperation.Execute(operation, callback)`. Pra uma operação do tipo "troca de inventário" (`SwapOperationClass`, não uma recarga), isso nunca conclui — bate com o log real (`[Fika-Inv] Operação #0 aguardando o host há 16.7s...`, sem confirmação nunca).
4. Confirmei que isso não é peculiaridade do lado **cliente** do FIKA: o próprio `FikaClientFirearmController.ReloadMag` (quem o convidado usaria se o caminho fosse uma recarga de verdade) só delega pra `CurrentOperation.ReloadMag(...)` ([`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:372-388`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs#L372)) — ou seja, o FIKA não tem nenhuma lógica própria de "reconciliar" um `ReloadMag`; ele simplesmente aciona a MESMA máquina de operação nativa (`CurrentOperation`) que o jogo já usa, e essa máquina **já é replicada corretamente** pro lado observado (`ObservedFirearmController.ReloadMag`, item acima) — só não pra uma `Swap` genérica.

**Conclusão da causa raiz:** o problema não é "o FIKA não sabe replicar recarga" — ele sabe, e sabe bem (prova: a recarga normal pelo "R" sem rig cheio nunca trava pra ninguém). O problema é que o UIFixes, só pro caso "mesmo slot" (rig 100% cheio) e pro drag-and-drop na arma em mãos, **não usa o caminho de recarga** — usa uma `Swap` de inventário crua, que o lado observado do FIKA não sabe processar até o fim.

### 1.2 Por que não dá pra simplesmente trocar a `Swap` por `ReloadMag` (dilema confirmado)

A pergunta óbvia — "por que não chamar `ReloadMag` direto, pros dois casos?" — já tem resposta documentada pelo item `001` deste mesmo backlog: `ReloadMag` nativo (`GClass2006.Run`, sem entrada no mapa de deofuscação) move o carregador antigo pro destino **antes** de mover o carregador novo pra fora dali. Quando o destino é exatamente a vaga que o carregador novo ainda ocupa (o cenário "mesmo slot", rig 100% cheio — a única vaga possível é a que o próprio carregador novo está liberando), esse `Move` colide consigo mesmo e o reload aborta silenciosamente. **Foi exatamente por isso que o item `001` trocou pra `Swap` atômico nesse caso específico** — e confirmei (`FikaClientFirearmController.ReloadMag`, acima) que o FIKA não muda nada nesse comportamento nativo; ele só adiciona o envio de pacote por cima da mesma `CurrentOperation.ReloadMag`.

Ou seja: **as duas opções "puras" falham, cada uma por um motivo diferente, especificamente pro caso "mesmo slot"**:
- `ReloadMag` nativo → colide consigo mesmo (native self-collision, item `001`), silencioso — mas isso é **local**, acontece igual pro host e pro convidado.
- `Swap` genérica → funciona localmente (atômica, sem self-collision), mas nunca é confirmada pelo host quando quem a executa é um jogador **observado** (convidado) — essa é a causa raiz nova encontrada nesta sessão.

Reescrever a sequência nativa de `Move`s via transpiler foi **avaliado e rejeitado pelo usuário** na investigação original do item `001` ("risco de regressão e fragilidade contra atualizações do jogo") — não é reaberto aqui. E mexer em `mods/FIKA/` pra ensinar o lado observado a processar uma `Swap` está **fora de escopo** por decisão explícita do usuário para este item.

### 1.3 Correção escolhida

Dado o dilema confirmado em §1.2, a correção segura e inteiramente contida no UIFixes é: **restringir o caminho de `Swap` atômica ao host e à partida solo — nunca tentá-lo quando quem está executando a ação é um jogador conectado como CLIENTE (convidado) no FIKA.** Pro convidado, nos dois pontos de patch envolvidos, cai no mesmo fallback seguro que já existe hoje pra "não achei vaga nenhuma": o carregador antigo é derrubado no chão (comportamento nativo, sem rede nenhuma envolvida, sem risco de travar). Isso sacrifica, só pro convidado e só no caso "rig 100% cheio", a conveniência de trocar no mesmo slot — mas nunca mais trava a arma, que é o critério central da spec funcional.

Detectar "sou o convidado" reusa a mesma propriedade pública do FIKA que o próprio UIFixes já referencia em `Fika/Sync.cs` ([`Fika.Core.Main.Utils.FikaBackendUtils.IsServer`](../../modded/src/Fika/Sync.cs#L37)) — só que, como `ReloadInPlacePatches.cs` e `SwapPatches.cs` **não têm** (e não devem ganhar) uma referência direta e compilada ao `Fika.Core` (precisam continuar carregando sem Fika instalado, partida solo), a leitura dessa propriedade é feita por reflection pura (`Type.GetType` com string, igual ao padrão já usado em `SwapIfNoSpacePatch.GetTargetMethod()`, [`ReloadInPlacePatches.cs:139-144`](../../modded/src/Patches/ReloadInPlacePatches.cs#L139)), encapsulada num novo helper estático em `Plugin.cs` (`FikaIsClient()`), espelhando o helper já existente `FikaPresent()` ([`Plugin.cs:155-178`](../../modded/src/Plugin.cs#L155)).

### 1.4 `FikaActiveWeaponMagSwapPatch` — reavaliado, sem mudança adicional

A spec funcional propôs reavaliar esse patch ([`SwapPatches.cs:891-928`](../../modded/src/Patches/SwapPatches.cs#L891)), porque ele permite uma segunda tentativa de `Swap` ser enviada em cima de uma primeira ainda pendente (agravando o travamento). Com a correção de §1.3, o convidado **nunca mais tenta** uma `Swap` no caso "mesmo slot"/arma em mãos — não há mais nada pra se empilhar nesse gatilho específico. A condição desse patch já foi corretamente estreitada na Sessão 10 (2026-10-12, a pedido do item 023 do FIKA) pra só cobrir casos envolvendo uma `Weapon` — e esse escopo continua válido e necessário pra outros cenários não afetados por este item (ex.: o **host** trocando carregador na própria arma, ou troca de carregador num slot `mod_magazine` de uma arma que não está em mãos de ninguém). **Nenhuma mudança de código neste patch é proposta aqui** — item 2 da correção proposta na spec funcional é resolvido por análise, não por edição.

## 2. Pontos de patch

| Alvo (Assembly/mod) | Tipo | Motivo |
|---|---|---|
| [`ReloadInPlacePatches.cs:244-278`](../../modded/src/Patches/ReloadInPlacePatches.cs#L244) — `SwapIfNoSpacePatch.Prefix`, ramo "mesmo slot" | Edição direta (mod source) | Adicionar guarda: convidado no Fika não tenta a `Swap` atômica, cai no fallback nativo (derruba no chão) |
| [`SwapPatches.cs:834-840`](../../modded/src/Patches/SwapPatches.cs#L834) — `WeaponApplyPatch.Postfix` | Edição direta (mod source) | Mesma guarda, só quando a arma-alvo é a que o jogador local está segurando |
| `Plugin.cs` (novo método, perto de `FikaPresent()` em [`Plugin.cs:155-178`](../../modded/src/Plugin.cs#L155)) | Edição direta (mod source) | Novo helper `FikaIsClient()`, reflection sobre `FikaBackendUtils.IsServer` |
| [`ReloadInPlacePatches.cs:235-243`](../../modded/src/Patches/ReloadInPlacePatches.cs#L235) — comentário | Edição direta (mod source) | Corrigir a afirmação desatualizada de que o Swap "já funciona com sucesso no Fika" |
| [`mods/FIKA/modded-V4/.../ObservedInventoryController.cs:366-399`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs#L366) — `HandleInProcess` | Leitura/evidência (NÃO é ponto de patch — `mods/FIKA/` fora de escopo) | Confirma que uma operação genérica na arma em mãos de um jogador observado cai em `HandsController.Execute` |
| [`mods/FIKA/modded-V4/.../ObservedFirearmController.cs:17,183-191`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs#L17) | Leitura/evidência | Confirma que só os métodos nomeados de recarga são sobrescritos pro lado observado — `Execute` cai no nativo |
| [`mods/FIKA/modded-V4/.../FikaClientFirearmController.cs:372-388`](../../../FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs#L372) | Leitura/evidência | Confirma que o lado cliente do FIKA não adiciona nenhuma lógica própria de reconciliação pro `ReloadMag` — delega pra `CurrentOperation.ReloadMag`, mesma máquina nativa |
| [`EFT/Player.cs:13271-13300`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L13271) — `FirearmController.Execute`/`CanExecute` | Leitura/evidência | Confirma o fallback nativo `CurrentOperation.Execute(operation, callback)` pra qualquer operação sem tratamento especial |

## 3. Novas propriedades F12 (BepInEx)

> **Atualizado em 2026-10-23** — decisão de design mudou após a sessão dedicada ao FIKA confirmar e corrigir uma causa raiz mais profunda no fork de teste (`modded-V4-teste-sync` 2.10.4, item `030` do backlog do FIKA: `CurrentOperation.FastForward()` após 8s sem resposta de animação). A restrição deste item agora é uma `ConfigEntry`, ligada por padrão, pra permitir desligá-la e validar a correção do FIKA sem precisar recompilar o UIFixes.

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Item Swapping` | `Conservative Guest Magazine Swap` | `bool` | `false` (desde 2026-10-24) | — | Não | Em partida coop via Fika, impede que o jogador convidado tente trocar o carregador no mesmo slot da própria arma em mãos quando o slot está ocupado — alguns builds do FIKA podiam nunca confirmar essa operação, travando a arma. **Desligado por padrão**: a causa raiz foi corrigida do lado do FIKA (item 030, `CurrentOperation.FastForward()`) e confirmada funcionando pelo usuário. Ligar só se estiver num fork/versão do FIKA sem esse fix. |

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/src/Plugin.cs` | MODIFICAR | Novo método estático `FikaIsClient()` — true só quando o Fika está presente e esta máquina NÃO é o host |
| `modded/src/Patches/ReloadInPlacePatches.cs` | MODIFICAR | `SwapIfNoSpacePatch.Prefix`: guarda no ramo "mesmo slot" pra pular a `Swap` quando `FikaIsClient()`; comentário desatualizado corrigido |
| `modded/src/Patches/SwapPatches.cs` | MODIFICAR | `WeaponApplyPatch.Postfix`: mesma guarda, restrita a quando a arma-alvo é a que o jogador local está segurando |
| `modded/src/Settings/Settings.cs` | MODIFICAR | Nova `ConfigEntry<bool> ConservativeGuestMagSwap` (Seção `Item Swapping`, padrão `false` desde 2026-10-24 — ver histórico) |
| `PROPRIEDADES.md` | MODIFICAR | Documenta a nova `ConfigEntry` |

## 5. Stubs de código

```csharp
// Edição em mods/UIFixes/modded/src/Plugin.cs — novo método, perto de FikaPresent() (linha ~178)

private static Type _fikaBackendUtilsType;
private static PropertyInfo _fikaIsServerProperty;

// ref: item 003 do backlog — true só quando o Fika está carregado E esta máquina é quem SE
// CONECTOU numa sessão de outra pessoa (nunca o host, nunca solo). Motivo: uma operação de
// inventário genérica (Swap) envolvendo a arma nas mãos de um jogador OBSERVADO (como o host vê
// um convidado) cai em Player.FirearmController.Execute -> CurrentOperation.Execute
// (Assembly-CSharp/EFT/Player.cs:13297-13300) e nunca conclui — só os métodos nomeados de
// recarga (ReloadMag/QuickReloadMag) são corretamente replicados pro lado observado
// (Fika.Core/.../ObservedFirearmController.cs:183-191, lido como contexto, não editado).
// Reflection pura (sem `using Fika.Core`) pelo mesmo motivo do Type.GetType em
// SwapIfNoSpacePatch.GetTargetMethod() — este arquivo precisa continuar carregando sem Fika
// instalado (partida solo).
public static bool FikaIsClient()
{
    if (!FikaPresent())
    {
        return false;
    }

    _fikaBackendUtilsType ??= Type.GetType("Fika.Core.Main.Utils.FikaBackendUtils, Fika.Core");
    _fikaIsServerProperty ??= _fikaBackendUtilsType?.GetProperty("IsServer", BindingFlags.Public | BindingFlags.Static);
    if (_fikaIsServerProperty == null)
    {
        Instance.Logger.LogWarning("[UIFixes] FikaBackendUtils.IsServer não encontrado por reflection — assumindo não-convidado (comportamento anterior preservado)");
        return false;
    }

    return !(bool)_fikaIsServerProperty.GetValue(null);
}
```

```csharp
// Edição em mods/UIFixes/modded/src/Patches/ReloadInPlacePatches.cs
// Substitui o comentário desatualizado (linhas 235-243 atuais) e adiciona a guarda logo no
// início do ramo "mesmo slot" (linha 244 atual em diante).

// ref: same-slot swap discovery — when candidateAddress is exactly the spot the NEW magazine
// currently occupies (the only possibility once rig/pockets are 100% full), the native
// ReloadMag pipeline (GClass2006.Run) can never place the old magazine there: it moves the
// old magazine into vestTargetAddress BEFORE moving the new magazine out of that same spot,
// so the Move always collides with itself (GridSpaceTakenError) and the whole reload silently
// aborts. A true atomic Swap (both items exchange positions in one operation) is required
// instead for the HOST and for solo play — confirmed safe for those two cases.
//
// ref: item 003 do backlog — pro CONVIDADO no Fika, esse Swap nunca é confirmado pelo host:
// uma operação de inventário genérica na arma nas mãos de um jogador observado trava em
// FirearmController.Execute -> CurrentOperation.Execute (nativo, nunca conclui pra Swap), ao
// contrário de ReloadMag/QuickReloadMag, que o Fika já replica corretamente pro lado observado
// (ver spec técnica deste item, §1.1-1.2). Sem jeito seguro de contornar isso sem mexer em
// mods/FIKA/ (fora de escopo) nem reabrir a ideia de transpiler no ReloadMag nativo (já
// rejeitada na investigação original do item 001). Por isso, só o convidado cai no mesmo
// fallback nativo do caso "nenhuma vaga encontrada" (derruba o carregador antigo no chão) —
// pior que a troca no mesmo slot, mas infinitamente melhor que travar a arma pro resto da raid.
if (candidateAddress.Equals(magAddress))
{
    if (Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient())
    {
        Plugin.Instance.Logger.LogWarning("[UIFixes-Diag] same-slot case detected, mas sou convidado no Fika (ConservativeGuestMagSwap ligado) — não arrisco o Swap atômico (pode nunca ser confirmado pelo host), deixando o nativo derrubar o carregador no chão");
        return true;
    }

    Plugin.Instance.Logger.LogWarning("[UIFixes-Diag] same-slot case detected — using atomic Swap instead of native Move+Move");

    // ref: native Player.FirearmController.ReloadMag (and FikaClientFirearmController.ReloadMag)
    // both call RemoveLeftHandItem(3f) + ForceStopInteractions() as the very first thing they do,
    // before touching any item — that's the left-hand-releases-the-grip animation/pacing every
    // reload plays. Since we return false below and skip that method entirely, we have to
    // replicate this ourselves (same as the original upstream Swap-based Prefix did) or the swap
    // happens instantly with no animation at all.
    ____player.RemoveLeftHandItem(3f);
    ____player.MovementContext.PlayerAnimator.AnimatedInteractions.ForceStopInteractions();
    if (____player.MovementContext.PlayerAnimator.AnimatedInteractions.IsInteractionPlaying)
    {
        Plugin.Instance.Logger.LogWarning("[UIFixes-Diag] bail: interaction already playing after ForceStopInteractions");
        return false;
    }

    if (!__instance.CanStartReload())
    {
        Plugin.Instance.Logger.LogWarning("[UIFixes-Diag] bail: CanStartReload false");
        callback?.Fail("Cant StartReload");
        return false;
    }

    ItemAddress weaponMagSlotAddress = __instance.Weapon.GetMagazineSlot().CreateItemAddress();
    var swapResult = InteractionsHandlerClass.Swap(magazine, weaponMagSlotAddress, currentMagazine, candidateAddress, controller, true);

    Plugin.Instance.Logger.LogWarning($"[UIFixes-Diag] Swap result: Succeeded={swapResult.Succeeded} Error={swapResult.Error?.GetType().Name}");

    controller.TryRunNetworkTransaction(swapResult, callback);

    // Skip the native ReloadMag entirely for this case — we already performed and networked the swap.
    return false;
}
```

```csharp
// Edição em mods/UIFixes/modded/src/Patches/SwapPatches.cs — dentro de WeaponApplyPatch.Postfix,
// logo antes da linha atual `__result = InteractionsHandlerClass.Swap(...)` (linha 840 atual).

ItemAddress currentMagAddress = magazineSlot.ContainedItem.CurrentAddress;
if (currentMagAddress == null)
{
    return;
}

// ref: item 003 do backlog — mesmo motivo do guard em SwapIfNoSpacePatch
// (ReloadInPlacePatches.cs): a Swap atômica na arma em mãos pode nunca ser confirmada pelo host
// quando quem arrasta é um CONVIDADO no Fika. Só desarma esse caminho quando a arma-alvo é a que o
// jogador LOCAL está segurando agora (mesma checagem de isHeldWeapon já usada em
// ActiveWeaponMagDropPatch, logo acima neste arquivo) — trocar carregador numa arma guardada
// (fora das mãos de qualquer um) não passa pelo caminho observado problemático e continua
// funcionando igual. Desligável no F12 (Settings.ConservativeGuestMagSwap).
if (Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient())
{
    Player mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
    bool isHeldWeapon = mainPlayer?.HandsController is Player.FirearmController firearmController
        && firearmController.Item?.Id == __instance.Id;
    if (isHeldWeapon)
    {
        Plugin.Instance.Logger.LogWarning($"[UIFixes-Diag] WeaponApplyPatch: sou convidado no Fika (ConservativeGuestMagSwap ligado) e a arma {__instance.Id} está nas minhas mãos — não arrisco o Swap, deixando a rejeição original (slot ocupado) valer");
        return;
    }
}

__result = InteractionsHandlerClass.Swap(item, currentMagAddress, magazineSlot.ContainedItem, itemAddress, itemController, simulate);
```

## 6. Fluxo de dados

```
[A] Convidado aperta "R" com rig 100% cheio, OU arrasta carregador sobre a própria arma em mãos
      → SwapIfNoSpacePatch.Prefix (ReloadInPlacePatches.cs:152) OU WeaponApplyPatch.Postfix
        (SwapPatches.cs:791) identificam o cenário "mesmo slot"/slot ocupado
[B] NOVO: Plugin.FikaIsClient() checa — Fika presente E esta máquina não é o host
      → Se true (convidado): devolve controle ao caminho nativo sem nenhuma troca de rede
        → ReloadInPlacePatches: itemAddress fica null, native ReloadMag/FikaClientFirearmController
          roda e derruba o carregador antigo no chão (mesmo fallback de "candidateAddress == null")
        → SwapPatches: __result mantém o erro original (SlotNotEmptyError), drag-and-drop rejeita
          normalmente, sem tentar nada
      → Se false (host ou solo): segue o caminho já existente (Swap atômico local +
        controller.TryRunNetworkTransaction), comprovadamente seguro pra esses dois casos
[C] Resultado: a arma do convidado nunca mais fica esperando uma confirmação do host que nunca
    chega — ou recebe o fallback seguro (derruba no chão), ou (fora deste cenário "mesmo slot")
    continua recarregando normalmente pelo caminho de ReloadMag já replicado com sucesso pelo FIKA.
```

## 7. Riscos e dependências

- **Regressão do item `001`:** o fallback "derruba no chão pro convidado" é o MESMO comportamento que já existia pro caso "candidateAddress == null" (nenhuma vaga em lugar nenhum) antes do item 001 existir — não é um código novo e não testado, é reaproveitar um caminho já comprovadamente seguro, só estendendo quando ele se aplica (também pro convidado no caso "mesmo slot").
- **UX:** o convidado perde a conveniência "troca no mesmo slot" especificamente no cenário "rig 100% cheio" — precisa manualmente reorganizar o inventário se quiser evitar derrubar o carregador. Aceito deliberadamente como troca pelo critério central da spec funcional (nunca travar a arma).
- **Dependência de `Fika.Core.Main.Utils.FikaBackendUtils.IsServer`:** API pública já usada por este mod em `Fika/Sync.cs:37`; confirmada idêntica entre os forks `modded`/`modded-V4` do FIKA deste repositório (mesma assinatura, mesmo namespace) numa investigação anterior desta sessão — risco de quebra só existiria se um fork FUTURO renomeasse essa propriedade pública, o que quebraria `Fika/Sync.cs` também (não é uma dependência nova introduzida só por este item).
- **Nenhuma mudança em `mods/FIKA/`** — toda leitura de código do FIKA nesta spec é só evidência/contexto, confirmado nenhuma edição necessária lá.
- **`FikaActiveWeaponMagSwapPatch`:** nenhuma mudança proposta (ver §1.4) — continua coberto pelo estreitamento já feito na Sessão 10.
- **Interação com drum magazines (carregador de tambor, 2x2):** mesmo código, mesma guarda — o usuário confirmou que o relato anterior desse bug também envolvia um convidado; esta correção deve resolvê-lo também, sem tratamento especial por tamanho/formato de carregador.

## 8. Checklist de implementação

- [x] Adicionar `FikaIsClient()` em `Plugin.cs` conforme stub §5.
- [x] Adicionar `ConservativeGuestMagSwap` em `Settings.cs` (Seção `Item Swapping`, padrão `true` inicialmente, trocado pra `false` em 2026-10-24 após teste confirmado — ver histórico).
- [x] Adicionar a guarda (`Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient()`) em `SwapIfNoSpacePatch.Prefix` (`ReloadInPlacePatches.cs`) conforme stub §5, substituindo o comentário desatualizado.
- [x] Adicionar a mesma guarda em `WeaponApplyPatch.Postfix` (`SwapPatches.cs`) conforme stub §5.
- [x] Documentar a nova `ConfigEntry` em `PROPRIEDADES.md`.
- [x] Compilar (`dotnet build`) e confirmar 0 erros.
- [x] Validar manualmente: com a ConfigEntry **desligada** (padrão atual) e o fork do FIKA com o fix do item 030, convidado arrasta carregador sobre a própria arma com slot ocupado — faz o swap de verdade (reload + troca no mesmo espaço), sem travar. **Confirmado pelo usuário em 2026-10-24.**
- [ ] Validar manualmente: com a ConfigEntry **ligada**, convidado aperta "R" com rig 100% cheio, 20x — nunca trava, carregador antigo cai no chão (fallback de segurança, pra quando não tiver o fix do FIKA). **Pendente — in-game.**
- [ ] Validar manualmente: mesmo teste com um carregador de tambor (2x2) — não trava, nem com a opção ligada nem desligada. **Pendente — in-game.**
- [ ] Validar manualmente: host faz as mesmas duas ações — continua trocando no mesmo slot, sem regressão. **Pendente — in-game.**
- [ ] Validar manualmente: partida solo (sem Fika) — continua trocando no mesmo slot, sem regressão. **Pendente — in-game.**
- [ ] Validar manualmente: raid1 → sair → raid2 — sem estado preso entre raids.
- [x] Bump de versão (`Shared.props`/`mod.json`): `5.3.30` → `5.3.31`.
- [x] **Não instalado no jogo** — só compilado localmente em `mods/UIFixes/builds/` (restrição explícita do usuário respeitada).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Nenhum estado raid-scoped novo; `_fikaBackendUtilsType`/`_fikaIsServerProperty` são caches de reflection (Type/PropertyInfo), estáveis pra vida inteira do processo, não por raid — mesmo padrão de cache já usado em `IsFikaPresent` (`Plugin.cs:155`) |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | É o cerne desta correção: `FikaIsClient()` distingue explicitamente convidado de host/solo antes de decidir qual caminho seguir (§1.3, §5); `WeaponApplyPatch` também filtra por `isHeldWeapon` (arma do jogador LOCAL), igual ao padrão já usado em `ActiveWeaponMagDropPatch` (`SwapPatches.cs:875-877`) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `FirearmController.Execute` (`Player.cs:13297`) e `ObservedFirearmController` (sem override de `Execute`, só dos métodos nomeados de recarga, `ObservedFirearmController.cs:183-224`) auditados por leitura direta — confirma que o fallback nativo é o único caminho pra uma operação sem tratamento especial. Nenhum novo ponto de patch Harmony introduzido (a correção é lógica interna de patches já existentes) |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | A correção só decide QUAL caminho já-existente seguir (Swap atômico vs. fallback nativo de derrubar no chão) — nenhuma mutação de estado nova; ambos os caminhos já são canônicos e usados hoje em cenários diferentes |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | N/A | Nenhum estado persistido entre raids — a decisão de `FikaIsClient()` é recalculada (via cache de reflection, não de valor) a cada chamada, sem nada guardado entre raids |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | `ConservativeGuestMagSwap` (§3): `bool`, padrão `false` desde 2026-10-24 (causa raiz confirmada corrigida do lado do FIKA, teste real do usuário sem travamento), sem faixa (é liga/desliga), tooltip explica exatamente quando tem efeito e quando vale religar (fork do FIKA sem o fix) |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Nenhum patch invoca a si mesmo ou o método-alvo recursivamente |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | `_fikaBackendUtilsType`/`_fikaIsServerProperty` cacheiam só a resolução de tipo/propriedade (estável durante todo o processo), nunca o VALOR de `IsServer` em si — cada chamada de `FikaIsClient()` lê o valor atual via `GetValue(null)` |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `Player.cs:13271-13300` lido diretamente nesta sessão; `ObservedInventoryController.cs:366-399`, `ObservedFirearmController.cs:17,183-191` e `FikaClientFirearmController.cs:372-388` (FIKA `modded-V4`) lidos diretamente nesta sessão, só como evidência/contexto |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca |
| 11 | Pacote FIKA próprio: envelope/`TryGet*`/`Valid`/main thread/registro por instância/zero `UnregisterPacket` — AP-11 | N/A | Mod não declara nenhum `INetSerializable` novo; reusa `TryRunNetworkTransaction`/`ReloadMag` já existentes sem alteração |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Spec técnica criada via `/create-technical-spec` — causa raiz confirmada por leitura direta do FIKA (`modded-V4`, só como contexto) e do Assembly EFT; dilema entre `ReloadMag` (self-collision nativo, item 001) e `Swap` (nunca conclui pro lado observado do FIKA) documentado e resolvido com guarda por `FikaIsClient()`, sem editar `mods/FIKA/` |
| 2026-10-23 | Review 01 sem bloqueadores (2 pontos 🟢 de clareza, resolvidos na própria spec) |
| 2026-10-23 | Design atualizado a pedido do usuário: a sessão dedicada ao FIKA encontrou e corrigiu a causa raiz mais profunda no fork de teste (`modded-V4-teste-sync` 2.10.4, item `030`); a guarda deste item virou `ConfigEntry` (`ConservativeGuestMagSwap`, ligada por padrão) em vez de restrição incondicional, pra permitir desligar e validar a correção do FIKA sem recompilar. Implementado e compilado (`Tyfon.UIFixes.dll` v5.3.31, 0 erros) — build local, não instalado |
| 2026-10-24 | Usuário testou com a ConfigEntry desligada rodando o fix do item 030 do FIKA — confirmado: arrastar o carregador faz o swap de verdade (reload + troca no mesmo espaço), sem travar a arma. Padrão da `ConfigEntry` trocado de `true` pra `false` (opção mantida no código como rede de segurança pra forks do FIKA sem o fix). Recompilado (`Tyfon.UIFixes.dll` v5.3.32, 0 erros) — build local, não instalado |
