# 003 — V2 Compatibilidade e Otimizações — Revisão Técnica 01

**Mod:** LoadAmmoAnim  
**Target:** `modded-V2`  
**Status:** Aprovado para implementação  
**Data:** 2026-10-28  

---

## 1. Avaliação Crítica da Especificação Técnica

### 1.1 Resolução de Tipos e Desempenho
- A substituição de `AppDomain.CurrentDomain.GetAssemblies().SelectMany` por `AccessTools.TypeByName` elimina a iteração completa pelo domínio de tipos do .NET. O BepInEx carrega `ContinuousLoadAmmo` antes de `LoadAmmoAnim` devido ao atributo `[BepInDependency("com.ozen.continuousloadammo", BepInDependency.DependencyFlags.SoftDependency)]`, garantindo que o tipo estará presente no cache de assemblies quando `ContinuousLoadAmmoCompat.EnablePatches()` for acionado.

### 1.2 Interoperabilidade CLA V2
- No CLA V2 (`ContinuousLoadAmmo` 1.2.0), `StopLoadingOnHandsChange` recebe `(AbstractHandsController oldHands, AbstractHandsController newHands)`. O patch `ClaStopOnHandsChangePatch` atua como prefix sem argumentos (`public static bool Prefix()`), o que no Harmony 2.x intercepta o método e descarta a execução quando `session.IsOurAnimation == true`, sem problemas de compatibilidade de assinatura.
- O delegate estático em cache que implementamos no CLA V2 para `LoadAmmoAnimState.AnyIsOurAnimation()` continuará funcionando de forma idêntica e sem reflexão por frame, já que o método público estático `LoadAmmoAnimState.AnyIsOurAnimation()` permanece inalterado.

### 1.3 Ciclo de Mãos e Coroutine Safety
- A inclusão da checagem `if (player == null || player.HandsController != controller)` no `AnimLoop` fecha uma janela de risco onde o `AnimLoop` poderia continuar rodando em background após uma interrupção inesperada (ex: morte súbita, desmaio por sangramento, reequip manual via outro mod).

### 1.4 Compatibilidade com Fika
- O projeto `LoadAmmoAnimClientFika` se comunica com o cliente principal por meio dos eventos internos de `LoadAmmoAnimEvents` (`AnimStarted`, `AnimStopped`, `MagSwapped`). Nenhuma dessas interfaces sofreu alterações, garantindo integridade e ausência de regressões no multiplayer.

---

## 2. Decisão e Pendências Bloqueadoras

- **Bloqueadores Técnicos (🔴):** 0
- **Ressalvas / Observações:**
  - Garantir que `HandsDiag.Enabled` esteja setado em `true` em ambos os mods durante a rodada de validação in-game para que os registros `[Hands-Diag:LoadAmmo]` sejam emitidos de forma sincronizada se o usuário precisar auditar transição de mãos.
- **Veredito:** Aprovado para implementação no fork `modded-V2`.

