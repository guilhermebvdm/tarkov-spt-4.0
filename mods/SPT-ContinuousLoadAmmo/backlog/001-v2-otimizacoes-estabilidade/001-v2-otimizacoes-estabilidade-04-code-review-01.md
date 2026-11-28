# 001 — Otimizações Arquiteturais, Estabilidade e Resiliência no Fork V2 · Code Review 01

**Mod:** SPT-ContinuousLoadAmmo  
**Fork:** modded-V2  
**Target:** `mods/SPT-ContinuousLoadAmmo/modded-V2/`  
**Spec Funcional:** [001-v2-otimizacoes-estabilidade-01-spec.md](001-v2-otimizacoes-estabilidade-01-spec.md)  
**Spec Técnica:** [001-v2-otimizacoes-estabilidade-02-spec-tech.md](001-v2-otimizacoes-estabilidade-02-spec-tech.md)  
**As-Built:** [001-v2-otimizacoes-estabilidade-05-asbuild.md](001-v2-otimizacoes-estabilidade-05-asbuild.md)  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Data:** 2026-10-28  

> ⚠️ **Regra do Usuário:** Nenhum item deste backlog deve ser fechado como "concluído" ou marcado como `🟢 Entregue` sem a validação in-game e aprovação explícita do usuário.

---

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 2 · ✅ Aprovado para Validação in-game

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| CR-01-01 | E — Legibilidade/manutenção | 🟢 Menor | Comentários de referência ao Assembly-CSharp nas subidas de slot | ✅ Resolvido |
| CR-01-02 | F — Melhoria opcional | 🟢 Menor | Limpeza de `_reachablePlaceItemScratch` no build | ✅ Resolvido |

---

## Análise por Dimensão Técnica

### 1. Desempenho e Alocação de Memória (GC)
* **Avaliação:** Excelente.
* O gargalo crítico de `AppDomain.CurrentDomain.GetAssemblies().SelectMany(...)` dentro de `IsLoadAmmoAnimActiveOrPending` foi completamente erradicado através do delegate resolvido na primeira invocação.
* A verificação ascendente de slot em `IsAtReachablePlace` transformou a complexidade de $O(N)$ (com alocação de coleções e `.Contains()`) em $O(1)$ puro.
* `_waitStateDelay` agora reutiliza a mesma instância estática de `WaitForSeconds(0.8f)`.

### 2. Resiliência de Estado e Integridade de Interface
* **Avaliação:** Excelente.
* O booleano estático vulnerável `ScreensPatches._toSkip` foi substituído pelo contador `_activeScreenDepth` e protegido pela salvaguarda incondicional `ScreensPatches.Reset()` em `InventoryScreenClosePatch.Prefix`. Mesmo diante de qualquer crash nas telas de UI do EFT, `StopProcesses()` nunca ficará desativado.

### 3. Tratamento de Erros e Exceções Assíncronas
* **Avaliação:** Excelente.
* Tanto `LoadMagazineStartPatch` quanto `UnloadMagazineStartPatch` agora protegem a espera da Task com `try/catch/finally`. Em caso de rejeição da ação (comum em servidores multiplayer Fika ou lags de inventário), o evento `OnLoadingEnd` sempre dispara, destravando a mobilidade do jogador.

### 4. Ciclo de Vida e Anti-Patterns
* **Avaliação:** Excelente.
* Removida a instanciação de `LoadAmmoUI` de dentro de `GetTargetMethod()`, eliminando o acoplamento do ciclo de vida da interface ao registro estático do BepInEx.

---

## Pontos Avaliados

### CR-01-01 · E — Legibilidade · 🟢 Menor
**Comentários de referência ao Assembly-CSharp nas subidas de slot**
* **Local:** `modded-V2/Controllers/LoadAmmoController.cs:640-675`
* **Avaliação:** A subida na árvore de parentesco segue perfeitamente a estrutura de `Slot` e `Container` do EFT. As restrições de `IAmmoContainer` e `SearchableItemItemClass` foram preservadas para garantir paridade comportamental.
* **Status:** Aprovado.

### CR-01-02 · F — Melhoria Opcional · 🟢 Menor
**Remoção de listas residuais**
* **Local:** `modded-V2/Controllers/LoadAmmoController.cs`
* **Avaliação:** A lista `_reachablePlaceItemScratch` que acumulava alocações foi totalmente removida sem qualquer efeito colateral.
* **Status:** Aprovado.

---

## Conclusão do Code Review

O código no fork `modded-V2` atinge nível pleno de conformidade com o design system arquitetural, sem bloqueadores (🔴 = 0). O projeto está compilado com êxito (v1.2.0) e pronto para testes de validação em incursão.

