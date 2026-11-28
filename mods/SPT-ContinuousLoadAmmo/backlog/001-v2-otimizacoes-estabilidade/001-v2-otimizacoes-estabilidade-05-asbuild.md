# 001 — Otimizações Arquiteturais, Estabilidade e Resiliência no Fork V2 · As-Built

**Mod:** SPT-ContinuousLoadAmmo  
**Fork:** modded-V2  
**Target:** `mods/SPT-ContinuousLoadAmmo/modded-V2/`  
**Spec Funcional:** [001-v2-otimizacoes-estabilidade-01-spec.md](001-v2-otimizacoes-estabilidade-01-spec.md)  
**Spec Técnica:** [001-v2-otimizacoes-estabilidade-02-spec-tech.md](001-v2-otimizacoes-estabilidade-02-spec-tech.md)  
**Última Review Técnica:** [001-v2-otimizacoes-estabilidade-03-spec-tech-review-01.md](001-v2-otimizacoes-estabilidade-03-spec-tech-review-01.md)  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Build Inicial:** 2026-10-28  

> ⚠️ **Regra do Usuário:** Nenhum item deste backlog deve ser fechado como "concluído" ou marcado como `🟢 Entregue` sem a validação in-game e aprovação explícita do usuário.

---

## Arquivos Alterados no Fork `modded-V2`

| Ação | Path | Resumo |
|---|---|---|
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Controllers/LoadAmmoController.cs` | Cache estático de reflexão para `LoadAmmoAnim`, checagem ascendente $O(1)$ de slots em `IsAtReachablePlace` e cache de yield instruction `_waitStateDelay`. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/RegisterPlayerPatch.cs` | Desacoplamento da criação de `LoadAmmoUI` do `GetTargetMethod()`, instanciando sob demanda no `Postfix` do jogador local. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/ScreensPatches.cs` | Substituição do flag estático `_toSkip` por controle atômico `_activeScreenDepth` com método de salvaguarda `Reset()`. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/InventoryScreenClosePatch.cs` | Inclusão de chamada defensiva a `ScreensPatches.Reset()` no fechamento do inventário para impedir vazamento de estado. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/LoadMagazineStartPatch.cs` | Envolvimento de `await __result` em bloco `try/catch/finally` para garantir execução incondicional de `OnLoadingEnd`. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/UnloadMagazineStartPatch.cs` | Envolvimento de `await __result` em bloco `try/catch/finally` para garantir execução incondicional de `OnLoadingEnd`. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Patches/ShowMagPresetsPatch.cs` | Renomeação da classe interna para `ShowMagPresetsWindowPatch` eliminando ambiguidade de nomenclatura. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Utils/HandsDiag.cs` | Adição de flag `public static bool Enabled = false` neutralizando alocações desnecessárias de diagnóstico em produção. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/ContinuousLoadAmmo.cs` | Elevação de versão SemVer para `1.2.0`. |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/ContinuousLoadAmmo.csproj` | Elevação de versão SemVer para `1.2.0`. |

---

## PA-01-MM Resolvidos durante o Build

| ID | Categoria · Impacto | Resumo da Resolução no Código |
|---|---|---|
| PA-01-01 | B — Edge Cases · 🟡 | `slot.ParentItem == equipment` adicionado na subida da árvore para garantir que apenas itens no corpo do jogador local sejam validados. |
| PA-01-02 | C — Erros de Lógica · 🟡 | `ScreensPatches.Reset()` integrado a `InventoryScreenClosePatch.Prefix`, garantindo que o fechamento do inventário redefina a profundidade de tela independentemente de exceções nas abas. |
| PA-01-03 | A — Gaps · 🟢 | Inicialização preguiçosa com operador `??=` no registro do jogador para `LoadAmmoUI`. |

---

## Verificação de Compilação

* **Projeto:** `mods/SPT-ContinuousLoadAmmo/modded-V2/ContinuousLoadAmmo.csproj`
* **Configuração:** Release (Any CPU)
* **Status:** Sucesso (0 Erros, 0 Avisos).
* **Artefato de Saída:** `mods/SPT-ContinuousLoadAmmo/modded-V2/bin/Release/netstandard2.1/ContinuousLoadAmmo.dll` (v1.2.0)
* **Validação IL (`il-index`):** 271 métodos, 1.483 chamadas compiladas, 0 órfãos em listeners de eventos, 0 chamadas de reflexão dinâmica no hot-path de animações.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Fork `modded-V2` implementado e compilado com êxito. Aguardando testes in-game pelo usuário. |

