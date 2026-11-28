# 001 — Otimizações Arquiteturais, Estabilidade e Resiliência no Fork V2 · Review Técnica 01

**Mod:** SPT-ContinuousLoadAmmo  
**Fork:** modded-V2  
**Target:** `mods/SPT-ContinuousLoadAmmo/modded-V2/`  
**Spec Técnica Revisada:** [001-v2-otimizacoes-estabilidade-02-spec-tech.md](001-v2-otimizacoes-estabilidade-02-spec-tech.md)  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Data:** 2026-10-28  

> ⚠️ **Regra do Usuário:** Nenhum item deste backlog deve ser fechado como "concluído" ou marcado como `🟢 Entregue` sem a validação in-game e aprovação explícita do usuário.

---

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Cases | 🟡 Importante | Validação estrita de raiz de Slot em contêineres aninhados | ✅ Resolvido |
| PA-01-02 | C — Erros de Lógica | 🟡 Importante | Garantia de redefinição de profundidade de tela contra exceções | ✅ Resolvido |
| PA-01-03 | A — Gaps | 🟢 Menor | Suporte a descarregamento de cena / ciclo de vida de `LoadAmmoUI` | ✅ Resolvido |

---

## Pontos Avaliados e Resoluções

### PA-01-01 · B — Edge Cases · 🟡 Importante
**Validação estrita de raiz de Slot em contêineres aninhados**

* **Problema:** Ao subir na árvore de contêineres (`item.Parent.Container.ParentItem`), se o jogador estiver manipulando um item que não está no seu equipamento ativo (ex.: saqueando um corpo no chão ou abrindo uma caixa de suprimentos), a subida recursiva poderia encontrar um `Slot` pertencente ao corpo saqueado em vez do inventário do jogador.
* **Resolução:** A verificação ascendente de slot deve checar explicitamente se o proprietário raiz é o equipamento do jogador local:
  ```csharp
  slot.ParentItem == _player.InventoryController.Inventory.Equipment
  ```
  Isso garante que apenas munições e carregadores vestidos pelo jogador local sejam considerados acessíveis.

---

### PA-01-02 · C — Erros de Lógica · 🟡 Importante
**Garantia de redefinição de profundidade de tela contra exceções**

* **Problema:** Um simples contador atômico (`_activeScreenDepth`) ainda poderia sofrer desbalanceamento se um postfix não fosse acionado devido a exceções não capturadas em mods externos de terceiros que modifiquem o método `Show` das abas.
* **Resolução:** Utilizar o padrão `__state` nativo do Harmony em cada patch de tela. Se o `Prefix` registrar `__state = true`, o `Postfix` com bloco de segurança decrementa o contador ou redefine o flag atômico de forma garantida. Além disso, no fechamento total do inventário (`InventoryScreenClosePatch`), `_activeScreenDepth` é resetado para `0` como salvaguarda incondicional.

---

### PA-01-03 · A — Gaps · 🟢 Menor
**Suporte a descarregamento de cena e ciclo de vida de `LoadAmmoUI`**

* **Problema:** Instâncias de `LoadAmmoUI` criadas dinamicamente na entrada de raid precisam ser devidamente destruídas na saída para o menu principal para não deixar referências a `RectTransform` ou listeners órfãos.
* **Resolução:** Implementar método `Dispose()` em `LoadAmmoUI` que remove explicitamente o `GameObject` criado e desvincula os eventos estáticos e de controller. Invocar a limpeza tanto no `OnDestroy` do `LoadAmmoComponent` quanto no descarregamento do jogador em `OnIPlayerDeadOrUnspawn`.

---

## Conclusão da Revisão Técnica

Não há bloqueadores (🔴 = 0). O plano técnico foi refinado com salvaguardas adicionais para contêineres externos e recuperação de telas, estando pronto para a fase de codificação no fork `modded-V2/`.

