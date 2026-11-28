# 005 — Prevenção de race condition na inicialização do Hideout · Spec Técnica

**Mod:** UIFixes  
**Fork:** `modded-V2`  
**Spec funcional:** [005-prevencao-race-condition-hideout-init-01-spec.md](005-prevencao-race-condition-hideout-init-01-spec.md)  
**Criado:** 2026-10-28  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`.

## 1. Estratégia

O problema decorre de uma condição de corrida (*race condition*) entre o carregamento assíncrono em segundo plano do Esconderijo disparado em [`TarkovApplication.cs:2056`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L2056) (`hideoutClass.Init(base.Session).HandleExceptions()`) e a inicialização do Menu Principal em [`MainMenuControllerClass.cs:705`](../../../../references/eft-decompiled/Assembly-CSharp/MainMenuControllerClass.cs#L705) (`Singleton<HideoutClass>.Instance.SetInventoryController(...)`).

Quando a máquina do usuário está sob carga de multitarefa (vídeos em *picture-in-picture*, compilação ou alto uso de I/O), o parse assíncrono de templates de áreas em [`HideoutClass.cs:864`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L864) atrasa alguns milissegundos. `SetInventoryController` executa enquanto `AreaTemplate_0` ainda é `null`. Como a BSG colocou guarda nula em `method_14()` ([`HideoutClass.cs:1171`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L1171)), mas esqueceu em `method_13()` ([`HideoutClass.cs:1155`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L1155)), a leitura `areaTemplate_.Length` lança `NullReferenceException [0x000c8]`, quebrando a `Task` do menu e travando o jogo.

A estratégia consiste em duas camadas complementares e seguras:
1. **Proteção Defensiva em `HideoutClass.method_13` (Prefix):** Se `AreaTemplate_0 == null`, aborta a execução do método retornando `false`, impedindo o crash imediato.
2. **Resolução de Concorrência em `HideoutClass.SetInventoryController` (Prefix):** Se o Esconderijo ainda estiver em processo de inicialização (`AreaTemplate_0 == null || !__instance.Bool_1`), o mod adia a execução da vinculação anexando uma ação auto-removível ao evento nativo `__instance.OnInited` ([`HideoutClass.cs:816`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L816)), retornando `false`. Quando a tarefa assíncrona do Hideout terminar em segundo plano, `OnInited` dispara na thread principal do Unity e executa `SetInventoryController` com 100% dos dados preenchidos (`AreaTemplate_0`, `Settings`, `QteData_0`, etc.).

### Alternativas Descartadas

- **Bloqueio Síncrono (`task.Wait()` / `.Result`) na Thread Principal:** Descartado veementemente. Em Unity, bloqueios síncronos na main thread causam travamento irreversível (*deadlock*), pois operações assíncronas do backend dependem do `SynchronizationContext` da thread principal para despachar suas continuações.
- **Apenas Checagem Nula em `method_13`:** Descartada como solução isolada. Se apenas evitássemos a exceção, `method_13` e `method_14` retornariam prematuramente sem registrar as áreas nem calcular os bônus das estações, e o jogo ficaria com o Esconderijo incompleto na sessão, pois `HideoutClass.Init` nativo não invoca `SetInventoryController` por conta própria. Adiar via `OnInited` garante integridade completa dos dados.

---

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`HideoutClass.cs:1000`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L1000) | Prefix | Intercepta `SetInventoryController` prematuro e adia para `OnInited` quando o Esconderijo ainda não terminou o carregamento assíncrono. |
| [`HideoutClass.cs:1145`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutClass.cs#L1145) | Prefix | Guarda defensiva contra `NullReferenceException` se `AreaTemplate_0` for nulo ao chamar `method_13`. |

---

## 3. Novas propriedades F12 (BepInEx)

*Nenhuma nova propriedade necessária. Trata-se de uma correção interna de estabilidade e tolerância a concorrência.*

---

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2/src/Patches/HideoutInitPatches.cs` | CRIAR | Cria os patches `HideoutSetInventoryControllerPatch` e `HideoutMethod13SafetyPatch`. |
| `modded-V2/src/Plugin.cs` | MODIFICAR | Habilita os novos patches no método `Awake()`. |

---

## 5. Stubs de código

```csharp
// modded-V2/src/Patches/HideoutInitPatches.cs
using System;
using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace UIFixes
{
    public static class HideoutInitPatches
    {
        public static void Enable()
        {
            new HideoutSetInventoryControllerPatch().Enable();
            new HideoutMethod13SafetyPatch().Enable();
        }

        public class HideoutSetInventoryControllerPatch : ModulePatch
        {
            private static Action _pendingDeferredHandler;
            private static bool _isExecutingDeferred;

            protected override MethodBase GetTargetMethod()
            {
                // ref: Assembly-CSharp/HideoutClass.cs:1000
                return AccessTools.Method(
                    typeof(HideoutClass),
                    nameof(HideoutClass.SetInventoryController)
                );
            }

            [PatchPrefix]
            public static bool Prefix(
                HideoutClass __instance,
                InventoryController inventoryController,
                HealthControllerClass healthController,
                LocalQuestControllerClass questController,
                AbstractAchievementControllerClass achievementsController,
                AbstractPrestigeControllerClass prestigeController,
                GClass3617 dialogController)
            {
                if (_isExecutingDeferred)
                {
                    return true;
                }

                // ref: Assembly-CSharp/HideoutClass.cs:483 (Bool_1 = flag de inicialização concluída)
                // ref: Assembly-CSharp/HideoutClass.cs:858 (Bool_1 = true)
                // ref: Assembly-CSharp/HideoutClass.cs:1155 (AreaTemplate_0)
                if (__instance.AreaTemplate_0 == null || !__instance.Bool_1)
                {
                    Plugin.Instance.Logger.LogInfo("[UIFixes] Hideout still initializing in background; deferring SetInventoryController until OnInited.");

                    // Limpa delegate anterior caso tenha havido chamada prévia
                    if (_pendingDeferredHandler != null)
                    {
                        __instance.OnInited -= _pendingDeferredHandler;
                        _pendingDeferredHandler = null;
                    }

                    _pendingDeferredHandler = () =>
                    {
                        try
                        {
                            __instance.OnInited -= _pendingDeferredHandler;
                            _pendingDeferredHandler = null;

                            _isExecutingDeferred = true;
                            __instance.SetInventoryController(
                                inventoryController,
                                healthController,
                                questController,
                                achievementsController,
                                prestigeController,
                                dialogController
                            );
                            Plugin.Instance.Logger.LogInfo("[UIFixes] Deferred SetInventoryController completed successfully.");
                        }
                        catch (Exception ex)
                        {
                            Plugin.Instance.Logger.LogError($"[UIFixes] Error during deferred SetInventoryController: {ex}");
                        }
                        finally
                        {
                            _isExecutingDeferred = false;
                        }
                    };

                    // ref: Assembly-CSharp/HideoutClass.cs:816 (public event Action OnInited)
                    __instance.OnInited += _pendingDeferredHandler;
                    return false; // Ignora a execução prematura para não estourar NullReferenceException
                }

                return true; // Esconderijo já carregado; executa normalmente
            }
        }

        public class HideoutMethod13SafetyPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                // ref: Assembly-CSharp/HideoutClass.cs:1145
                return AccessTools.Method(typeof(HideoutClass), nameof(HideoutClass.method_13));
            }

            [PatchPrefix]
            public static bool Prefix(HideoutClass __instance)
            {
                // ref: Assembly-CSharp/HideoutClass.cs:1155
                // Se por qualquer razão externa method_13 for invocado sem AreaTemplate_0,
                // aborta para não estourar AreaTemplate_0.Length (exatamente como method_14 faz na L1171).
                if (__instance.AreaTemplate_0 == null)
                {
                    return false;
                }

                return true;
            }
        }
    }
}
```

---

## 6. Fluxo de dados

```mermaid
sequenceDiagram
    autonumber
    participant TarkovApp as TarkovApplication
    participant Hideout as HideoutClass (Background)
    participant Menu as MainMenuControllerClass (Main Thread)
    participant Patch as UIFixes (HideoutInitPatches)

    TarkovApp->>Hideout: Init(session).HandleExceptions() [Assíncrono]
    TarkovApp->>Menu: Execute() -> await method_5()
    
    rect rgb(240, 240, 240)
        Note over Menu,Patch: Cenário com Concorrência / CPU Ocupada
        Menu->>Hideout: SetInventoryController(...) [Prematuro]
        Hideout->>Patch: Prefix(HideoutSetInventoryControllerPatch)
        Patch-->>Hideout: AreaTemplate_0 == null || !Bool_1? SIM!
        Patch->>Hideout: Inscreve callback em OnInited
        Patch-->>Menu: return false (Suprime execução prematura e crash)
        Menu-->>TarkovApp: method_5() conclui com SUCESSO sem exceções
    end

    rect rgb(230, 255, 230)
        Note over Hideout,Patch: Conclusão do Carregamento em Background
        Hideout->>Hideout: Task.WhenAll() termina -> Bool_1 = true
        Hideout->>Patch: Dispara OnInited
        Patch->>Hideout: Desinscreve callback e executa SetInventoryController(...) com dados 100% prontos
        Hideout->>Hideout: method_13() e method_14() rodam sem erros
    end
```

---

## 7. Riscos e dependências

- **Ordem de Execução:** Como a inscrição ocorre via `__instance.OnInited +=`, se a tarefa de inicialização já tiver terminado quando `SetInventoryController` for chamado pela primeira vez, a checagem `if (__instance.AreaTemplate_0 == null || !__instance.Bool_1)` resulta em `false`, executando nativamente sem atraso.
- **Desinscrição Confiável:** O delegate `onInitedHandler` remove a si mesmo no início da execução (`__instance.OnInited -= onInitedHandler`), garantindo que não haja invocações duplicadas ou vazamento de memória.
- **Compatibilidade FIKA / Multiplayer:** Totalmente independente de conexões cooperativas; ocorre antes do menu ser interativo.
