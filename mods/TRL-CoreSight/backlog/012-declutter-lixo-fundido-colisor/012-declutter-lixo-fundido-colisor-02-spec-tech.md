# 012 — Declutter: lixo fundido pelo jogo e Collider residual · Spec Técnica

**Mod:** TRL-CoreSight
**Spec funcional:** [012-declutter-lixo-fundido-colisor-01-spec.md](012-declutter-lixo-fundido-colisor-01-spec.md)
**Criado:** 2026-11-23

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) (SPT 4.0.13 / EFT 0.16.9 — conferido diretamente nesta sessão, não só herdado do 4.1).

> **🔄 Redesenhada em 2026-11-23 após teste em raid real (confirma `CR-01-01`):** `GClass1042.Add` **não disparou nenhuma vez** durante uma raid completa (zero linhas de log do patch de diagnóstico, log real: `E:\Tarkov Red Line\BepInEx\LogOutput.log`, raid com 338.438 objetos avaliados e **3.356 descartados por falta de Renderer**). A fusão acontece em tempo de criação do mapa, não durante a raid. O patch sobre `GClass1042.Add` (`GarbageBakePatch.cs`) foi removido — nunca executaria em jogo. A estratégia abaixo foi reescrita pra resolver tudo dentro da varredura já existente (`TimeSlicedScanRoutine`), sem nenhum ponto de patch novo.

## 1. Estratégia

Já que a fusão aconteceu antes da raid começar (confirmado em jogo), tanto a peça original (sem `Renderer`, com `Collider`) quanto o objeto fundido (`"Baked_mesh_..."`, com `Renderer`, sem `Collider`) **já existem na árvore do mapa desde o início** — a própria `TimeSlicedScanRoutine` (varredura única já existente, `DeclutterManager.cs:380+`) os encontra naturalmente, sem precisar de nenhum ponto de patch novo:

1. Quando a varredura encontra uma peça cujo nome bate categoria mas não tem `Renderer` válido (`validRenderers.Count == 0`, já contabilizado hoje em `_skippedNoRendererCount`), ela passa também a procurar `Collider` nessa mesma peça e, se houver, rastreá-lo pra desativação — reversível, mesmo padrão já usado pra `Renderer`.
2. O objeto fundido (`"Baked_mesh_..."`) é um `GameObject` raiz normal (`GClass1042.cs:72`, sem `SetParent`) — a varredura já o alcança como qualquer outro objeto da cena, pelo mesmo `TryClassifyCategory` (o nome dele embute o nome da peça que o originou, então herda a mesma palavra-chave). Não precisa de busca por nome nem lógica nova — só precisa **não ser rejeitado** pela checagem de altura/volume (`CR-01-02`), que é calibrada pra peça única, não pra malha combinada de várias peças espalhadas.

> **Nota:** as seções 2/4/5/6/7/8 abaixo descrevem o desenho original (com patch) e estão desatualizadas após o redesenho acima. O estado real e final está em [012-declutter-lixo-fundido-colisor-05-asbuild.md](012-declutter-lixo-fundido-colisor-05-asbuild.md).

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`GClass1042.cs:27`](../../../../references/eft-decompiled/Assembly-CSharp/GClass1042.cs#L27) (`Add`) | Prefix + Postfix | Capturar o `Material` antes da fusão destruir o `Renderer`; agir sobre a peça original e localizar o objeto fundido depois |

Não há overload de `Add` no dump atual (único método estático com esse nome em `GClass1042`) — resolução por nome direta, sem ambiguidade a desempatar.

## 3. Novas propriedades F12 (BepInEx)

Nenhuma — reusa os toggles de categoria já existentes (`DeclutterGarbage`, `DeclutterHeaps` etc.) e o `EnableDeclutter`/mapa habilitado. Sem `ConfigEntry` nova.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Patches/GarbageBakePatch.cs` | CRIAR | Prefix+Postfix sobre `GClass1042.Add`; delega a decisão para `DeclutterManager` |
| `modded/Core/DeclutterManager.cs` | MODIFICAR | Novos métodos públicos `OnPieceBaked(GameObject obj)` e campo `TrackedClutterItem.Colliders`/`OriginalColliderStates`; `RestoreItem`/`ApplyDeclutterStates` passam a tratar `Collider` igual já tratam `Renderer`; `Cleanup()` limpa o novo `HashSet` de materiais resolvidos; log final passa a somar quantas peças foram descartadas por falta de `Renderer` antes desta correção (contador simples incrementado onde hoje há o `continue` da linha 311) |
| `modded/Plugin.cs` | MODIFICAR | Registrar `new GarbageBakePatch().Enable();` junto aos demais patches |

## 5. Stubs de código

```csharp
// modded/Patches/GarbageBakePatch.cs
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLCoreSight.Core;
using UnityEngine;

namespace TRLCoreSight.Patches
{
    // ref: Assembly-CSharp/GClass1042.cs:27 (rótulo obfuscado; nome 4.1 projetado,
    // não verificado: AdditiveMeshBakeManager). Intercepta o momento exato em que o
    // jogo funde uma peça de lixo numa malha única, substituindo a necessidade de
    // varrer o mapa de novo.
    public class GarbageBakePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass1042), nameof(GClass1042.Add));
        }

        [PatchPrefix]
        private static void Prefix(GameObject obj, out Material __state)
        {
            __state = null;
            try
            {
                // ref: PA-01-03 — espelha exatamente a checagem de GClass1042.Add:29-31 (MeshRenderer, não Renderer genérico)
                var renderer = obj != null ? obj.GetComponent<MeshRenderer>() : null;
                __state = renderer != null ? renderer.sharedMaterial : null;
            }
            catch { }
        }

        [PatchPostfix]
        private static void Postfix(GameObject obj, Material __state)
        {
            try
            {
                DeclutterManager.Instance?.OnPieceBaked(obj, __state);
            }
            catch (System.Exception ex)
            {
                Plugin.LogSource?.LogError($"[TRL-CoreSight][Declutter] Erro em GarbageBakePatch: {ex.Message}");
            }
        }
    }
}
```

```csharp
// DeclutterManager.cs — novo método público (esboço; integra com _trackedItems existente)
// ref: GClass1042.cs:72 — nome do objeto fundido é sempre "Baked_mesh_" + nome da peça
private readonly HashSet<Material> _resolvedBakedMaterials = new HashSet<Material>();
private int _skippedNoRendererCount = 0;

public void OnPieceBaked(GameObject obj, Material material)
{
    if (!ModConfig.EnableDeclutter.Value || !IsMapEnabled(_currentLocationId)) return;
    if (obj == null) return;

    // 1. Peça original: Renderer já destruído pela fusão; se bater categoria e ainda
    // tiver Collider, desativa (reversível, igual já acontece hoje com Renderer).
    if (EvaluateGameObject(obj, out EClutterType category))
    {
        Collider[] colliders = obj.GetComponentsInChildren<Collider>(true);
        if (colliders != null && colliders.Length > 0 && ShouldHideCategory(category))
        {
            // ... registra em _trackedItems com Colliders preenchido, mesmo padrão
            // já usado para Renderers (OriginalColliderStates, IsHidden).
        }
    }

    // 2. Objeto fundido: só resolve uma vez por Material (evita GameObject.Find repetido).
    if (material != null && _resolvedBakedMaterials.Add(material))
    {
        GameObject baked = GameObject.Find("Baked_mesh_" + obj.name);
        if (baked != null && EvaluateGameObject(baked, out EClutterType bakedCategory))
        {
            // ... mesmo tratamento de Renderer já usado para itens comuns.
        }
    }
}
```

## 6. Fluxo de dados

```
[A] Rigidbody da peça de lixo adormece (física do EFT)
    └──> [B] CW2.AdditiveMeshBaker.FixedUpdate (AdditiveMeshBaker.cs:19-24)
         └──> [C] GClass1042.Add(obj, saveCollider, dontDesttroyComponents) (GClass1042.cs:27)
              ├──> [C1] Prefix (GarbageBakePatch) — captura Material do Renderer ainda vivo
              ├──> [C2] Fusão real do jogo: cria/atualiza "Baked_mesh_<material>" (GClass1042.cs:72),
              │         destrói Renderer/MeshFilter/outros da peça original, preserva Collider
              └──> [C3] Postfix (GarbageBakePatch) → DeclutterManager.OnPieceBaked(obj, material)
                        ├──> desativa Collider da peça original, se categoria bater
                        └──> (1x por Material) localiza e esconde o Renderer do objeto fundido
```

## 7. Riscos e dependências

- **Renumeração de `GClass1042`/obfuscados em patch futuro do EFT** — mesmo risco já aceito em todo o resto do codebase para alvos `GClassNNNN`; mitigado por `/create-technical-spec`/`/code-mod` sempre reconferirem o `.cs` do dump atual antes de codar (feito nesta sessão).
- **`GameObject.Find` por nome** — custo aceitável porque roda no máximo 1x por `Material` distinto por raid (tipicamente poucas dezenas), nunca por peça individual.
- **Patches existentes em `modded/Patches/`:** nenhum outro patch toca `GClass1042` ou `AdditiveMeshBaker` — sem conflito.
- **Compatibilidade com outros mods:** se outro mod também patchear `GClass1042.Add`, ambos Postfix coexistem normalmente (Harmony permite múltiplos); nenhuma mudança de `__result`/`__args` que afete terceiros, já que `Add` é `void`.
- **🔴 Nunca chamar `GClass1042.Reset()` nem limpar `Dictionary_0`/`Dictionary_1` (`PA-01-01`).** `Reset()` só limpa `Dictionary_0`; `Dictionary_1` fica com a chave antiga. A próxima fusão desse `Material` cai no ramo `else` de `Add()` (`GClass1042.cs:42-48`), que tenta `Dictionary_1.Add(sharedMaterial, @class)` numa chave já existente — `Dictionary<K,V>.Add` lança `ArgumentException` **dentro do ciclo de física do jogo** (chamado por `AdditiveMeshBaker.FixedUpdate`, fora de qualquer `try/catch` nosso). Isso quebraria a fusão de lixo pra qualquer material repetido entre raids na mesma sessão. Este item **não toca** nesse estado estático, em nenhuma hipótese.
- **Cache estático do jogo sobrevive entre raids (`PA-01-02`).** `Dictionary_0`/`Dictionary_1` nunca são limpos pelo próprio jogo entre raids da mesma sessão. Se um `Material` já foi fundido numa raid anterior, `Add()` entra no ramo de cache-hit e **não cria** um novo `"Baked_mesh_..."` nesta raid — `GameObject.Find` vai retornar nulo, e esse material simplesmente não tem objeto fundido visível pra esconder nesta raid. **Limitação conhecida e aceita**, não um bug deste item: a peça original (com `Collider` residual) ainda é tratada normalmente pela parte 1 do fluxo, independente disso.

## 8. Checklist de implementação

- [ ] Criar `modded/Patches/GarbageBakePatch.cs` (Prefix captura Material, Postfix delega)
- [ ] Adicionar `TrackedClutterItem.Colliders`/`OriginalColliderStates` em `DeclutterManager.cs`
- [ ] Implementar `DeclutterManager.OnPieceBaked(GameObject, Material)`
- [ ] Estender `ApplyDeclutterStates`/`RestoreItem` para tratar `Collider` igual a `Renderer`
- [ ] Adicionar `_resolvedBakedMaterials` e limpar em `Cleanup()`
- [ ] Adicionar contador de peças descartadas por falta de `Renderer` e somar no log final (`DeclutterManager.cs:339`)
- [ ] Registrar `new GarbageBakePatch().Enable();` em `Plugin.cs`

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Patch é global (não registrado/desregistrado por raid); `OnPieceBaked` sai cedo se `EnableDeclutter`/mapa desabilitado; `Cleanup()` (`DeclutterManager.cs:230-241`) já limpa `_trackedItems` e passa a limpar também `_resolvedBakedMaterials`/contador novo |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Fusão de lixo é evento de física/cena local do cliente, não ação de jogador específico; mesmo raciocínio já aplicado ao `DeclutterManager` existente |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | ✅ | `GClass1042.Add` é `static`, não virtual — sem hierarquia de override a auditar. Único método com esse nome no tipo (sem overload) |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Só desativa `Collider`/`Renderer` (`enabled = false`), nunca `Destroy`; mesmo padrão reversível já usado pelo `DeclutterManager` existente |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `_resolvedBakedMaterials` e o contador são campos de instância do `DeclutterManager` (singleton por raid, recriado via `OnRaidStarted`/`Cleanup`); limpos no mesmo `Cleanup()` que já roda em todos os caminhos de fim de raid |
| 6 | Semântica/defaults/faixas de cada ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` nova (seção 3) |
| 7 | Reentry-guard em re-invocação de método patcheado — AP-07 | N/A | Patch não chama `GClass1042.Add` de volta nem invoca o método original manualmente |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | `_resolvedBakedMaterials` é só-um-raid (limpo em `Cleanup`); `OnPieceBaked` reconfirma `IsMapEnabled`/`EnableDeclutter` a cada chamada, não assume estado antigo |
| 9 | Todo patch-point reconfirmado no `.cs` do dump atual — AP-09 | ✅ | `GClass1042.cs` e `AdditiveMeshBaker.cs` lidos diretamente nesta sessão em `references/eft-decompiled/Assembly-CSharp/`, não herdados de auditoria externa (4.1) sem conferência |
| 10 | Skill EFT usada como lever — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não cria pacote de rede; comportamento 100% local de cada cliente |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-23 | Spec técnica criada |
