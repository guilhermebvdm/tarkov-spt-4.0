# 003 — V2 Compatibilidade e Otimizações — Especificação Técnica

**Mod:** LoadAmmoAnim  
**Target:** `modded-V2`  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Data:** 2026-10-28  

---

## 1. Mapeamento Arquitetural e Referências Canônicas

### 1.1 EFT Assembly-CSharp (0.16.9)
- **`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:31704`:**
  - Método: `public void SetEmptyHands(Callback<GInterface198> callback)`
  - Usado por: Interceptado por `ClaSetEmptyHandsPatch`. Quando CLA tenta esvaziar mãos no início de sua rotina, o prefix bloqueia enquanto `session.IsLoading` for verdadeiro para evitar que a arma seja guardada duas vezes ou interrompa a inicialização da animação.
- **`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:31800`:**
  - Método: `public void TrySetLastEquippedWeapon(bool equipFirstAvaliableOnFail = true, Callback callback = null)`
  - Usado por: Interceptado por `ClaTrySetLastEquippedWeaponPatch`. Quando o CLA finaliza a fila de carregamento e solicita devolução de arma, o prefix sinaliza `session.IsOurAnimation = false` e chama `LoadAmmoAnimDriver.StopAnimationInstantly(player)` para liberar as mãos imediatamente para a arma.
- **`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:191`:**
  - Tipo interno: `Player.PlayerInventoryController.Class1204`
  - Método `Start()`: Interceptado por `LoadAmmoAnimDetectPatch` (prefix e postfix) para capturar o tempo de inserção de munição (`Float_0`), magazine e ammo items.
  - Método `method_5()`: Interceptado por `Class1204DrawDelayPatch` para aplicar o delay do draw da animação na primeira bala.
- **`references/eft-decompiled/Assembly-CSharp/EFT/Animations/ProceduralWeaponAnimation.cs`:**
  - Método: `ProcessEffectors` e `Player.VisualPass` protegidos defensivamente por `ProcessEffectorsNullGuardPatch` e `VisualPassNullGuardPatch` para evitar NRE transitório durante a transição de GameObjects.

### 1.2 Interoperabilidade com CLA V2 (`ContinuousLoadAmmo`)
- **Alvo no CLA:** `ContinuousLoadAmmo.Controllers.LoadAmmoController`
  - Método: `private void StopLoadingOnHandsChange(AbstractHandsController oldHands, AbstractHandsController newHands)`
  - Patch: `ClaStopOnHandsChangePatch`
  - Comportamento: Se `session != null && session.IsOurAnimation`, o prefix pula a execução original retornando `false`. Isso impede que o CLA cancele o carregamento contínuo quando as mãos do jogador trocam para `LoadAmmoBundleController`.

### 1.3 Suporte Fika (`references/fika-plugin/Fika.Core/Modding/FikaEventDispatcher.cs`)
- Módulo: `LoadAmmoAnimClientFika/FikaCompatModule.cs`
- Registra pacotes de rede no frame zero via `FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>`:
  - `LoadAmmoBundleStartPacket`
  - `LoadAmmoBundleStopPacket`
  - `LoadAmmoBundleSwapMeshPacket`
- Sem alterações estruturais de rede necessárias no módulo Fika; compatibilidade binária total mantida.

---

## 2. Detalhamento das Alterações Técnicas em `modded-V2`

### 2.1 Otimização de Reflexão em `ContinuousLoadAmmoCompatPatches.cs`
- **Antes:**
  ```csharp
  var claType = AppDomain.CurrentDomain.GetAssemblies()
      .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
      .FirstOrDefault(t => t.FullName == "ContinuousLoadAmmo.Controllers.LoadAmmoController");
  ```
- **Depois:**
  ```csharp
  var claType = AccessTools.TypeByName("ContinuousLoadAmmo.Controllers.LoadAmmoController");
  if (claType == null)
  {
      Plugin.LogSource.LogWarning("[LoadAmmoAnim] CLA compat: could not find LoadAmmoController type.");
      return null;
  }

  var method = AccessTools.Method(claType, "StopLoadingOnHandsChange");
  ```
- **Impacto:** Elimina alocações redundantes no carregamento do patch e usa a infraestrutura otimizada do Harmony.

### 2.2 Otimização em `HandsDiag.cs`
- **Antes:**
  `ClaEstado()` chamava `AppDomain.CurrentDomain.GetAssemblies().SelectMany` para resolver `LoadAmmoController.Instance` e `IsActive`.
- **Depois:**
  Utilizar `AccessTools.TypeByName("ContinuousLoadAmmo.Controllers.LoadAmmoController")`.
  Adicionar a propriedade `public static bool Enabled = true;` (para permanecer sincronizado com o CLA V2).
  Adicionar checagem rápida `if (!Enabled) return null;` em `Begin()`, `Emit()`, `ScheduleAfter()` e `LogSetEmptyHandsBloqueado()`, evitando geração de strings e overhead em execução regular sem necessidade de telemetria.

### 2.3 Blindagem e Robustez em `LoadAmmoAnimDriver.cs` (`AnimLoop`)
- No laço `AnimLoop(Player player, LoadAmmoBundleController controller)`:
  - Adicionar validação de consistência:
    ```csharp
    if (player == null || player.HandsController != controller)
    {
        session.IsOurAnimation = false;
        break;
    }
    ```
  - Se as mãos deixarem de ser o `controller` (troca forçada externa de arma, dano letal, etc.), a coroutine interrompe imediatamente e limpa a sessão, prevenindo loops órfãos.

### 2.4 Versionamento e Build SemVer
- Em `Directory.Build.props`:
  - `ModVersion` atualizado de `1.8.17` para `1.8.18`.
- Projetos compilados:
  - `LoadAmmoAnimClient.csproj` (`netstandard2.1`)
  - `LoadAmmoAnimClientFika.csproj` (`netstandard2.1`)
  - `LoadAmmoAnimServer.csproj` (`net9.0`)

---

## 3. Matriz de Riscos e Mitigações

| Risco | Impacto | Mitigação |
|---|---|---|
| Incompatibilidade com CLA V2 | Falha em encadear carregamento de munição | Teste de reflexão com `AccessTools.TypeByName`, conferindo assinaturas de métodos exatas |
| Dessincronização do Fika | Falha na replicação remota de animação | Eventos `LoadAmmoAnimEvents` preservados sem nenhuma alteração de assinatura |
| Mãos presas em caso de interrupção | Jogador desarmado em raid | Adição de saída defensiva no `AnimLoop` quando `player.HandsController != controller` |

