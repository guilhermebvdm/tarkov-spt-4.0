# 001 — Correção de Stutter e Nulos na UI (BeltSlot) · Code Review 02

**Mod:** BeltSlot  
**Spec funcional:** [001-correcao-stutter-nulos-ui-01-spec.md](001-correcao-stutter-nulos-ui-01-spec.md)  
**Spec técnica:** [001-correcao-stutter-nulos-ui-02-spec-tech.md](001-correcao-stutter-nulos-ui-02-spec-tech.md)  
**Asbuild:** [001-correcao-stutter-nulos-ui-05-asbuild.md](001-correcao-stutter-nulos-ui-05-asbuild.md)  
**Data:** 2026-11-02  

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-02-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-02-01 | B — Bug latente | 🟠 Forte | Bypass do filtro de pertinência quando `__instance.Item == null` em `ItemViewPatch.Postfix` | ✅ Aplicado em 2026-11-02 |
| CR-02-02 | B — Bug latente | 🟡 Médio | Condição de guarda restritiva (`childCount <= 5`) em `UI_Mappings.toggleBeltSlotFull` | ✅ Aplicado em 2026-11-02 |
| CR-02-03 | B — Bug latente | 🟡 Médio | Risco de travamento permanente do estado `isSavage` por latência na montagem da UI | ✅ Aplicado em 2026-11-02 |
| CR-02-04 | E — Legibilidade/manutenção | 🟢 Menor | `InventoryControllerPatch` presente no código mas inativo em `Awake` (código morto) | ✅ Aplicado em 2026-11-02 |
| CR-02-05 | E — Legibilidade/manutenção | 🟢 Menor | Cadeia profunda e rígida de `GetChild` sem validação intermediária em `setBeltSlot_Settings` | ✅ Aplicado em 2026-11-02 |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-02-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-11-02

**Bypass do filtro de pertinência quando `__instance.Item == null` em `ItemViewPatch.Postfix`**

**Local:** [`mods/BeltSlot/modded/Patches/ContainersPanelPatch.cs:154-167`](../../modded/Patches/ContainersPanelPatch.cs#L154-L167)

**Problema:**
No patch de `ItemView.Update()`, o filtro de pertinência estava encapsulado dentro do bloco `if (item != null)`. Caso `__instance.Item` fosse nulo (cenário comum em visualizadores de células vazias de grids, slots sem item inicializado ou durante transições de drag & drop), a verificação `if (!isMonitored) return;` era completamente ignorada e a execução continuava em direção aos métodos de atualização de slots.

**Por que importa:**
Em um inventário com múltiplos `ItemView` vazios, a ausência de um item associado fazia com que o método continuasse executando os três updates de slot a cada frame, reintroduzindo desperdício de CPU no loop principal da UI.

**Sugestão:**
Rejeitar precocemente instâncias sem item antes de avaliar o monitoramento:
```csharp
EFT.InventoryLogic.Item item = __instance?.Item;
if (item == null)
{
    return;
}

bool isMonitored = (Plugin.Instance.playerArmbandSlot?.ContainedItem == item)
    || (Plugin.Instance.lootArmbandSlot?.ContainedItem == item)
    || (item.Id == Plugin.Instance.itemId)
    || (item.Id == Plugin.Instance.raidItemId);

if (!isMonitored)
{
    return;
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Em `mods/BeltSlot/modded/Patches/ContainersPanelPatch.cs`, adicionada checagem defensiva `if (item == null) return;` antes da avaliação de monitoramento (`// ref: CR-02-01`).

---

### CR-02-02 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-02

**Condição de guarda restritiva (`childCount <= 5`) em `UI_Mappings.toggleBeltSlotFull`**

**Local:** [`mods/BeltSlot/modded/Helpers/UI Mappings.cs:223-228`](../../modded/Helpers/UI%20Mappings.cs#L223-L228)

**Problema:**
O método acessa os filhos `0` até `4` de `_slotPanelTransform`. Acessar índices de 0 a 4 exige apenas que o container possua ao menos 5 filhos (`childCount >= 5`). No entanto, a guarda verificava `_slotPanelTransform.childCount <= 5`.

**Por que importa:**
Se o painel do slot de cinto contiver exatamente 5 filhos no EFT 0.16.9 (sem componentes visuais extras além do layout padrão), `childCount <= 5` avaliava como verdadeiro e o método retornava sem alternar a visibilidade de `_backImage`, `_backGround`, `_emptyBorder`, `_fullBorder` e `_slotLayout`.

**Sugestão:**
Ajustar o operador de comparação para menor estrito (`< 5`):
```csharp
if (_slotPanelTransform == null || _slotPanelTransform.childCount < 5)
{
    return;
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Em `mods/BeltSlot/modded/Helpers/UI Mappings.cs:toggleBeltSlotFull`, a guarda foi ajustada de `<= 5` para `< 5` (`// ref: CR-02-02`).

---

### CR-02-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-02

**Risco de travamento permanente do estado `isSavage` por latência na montagem da UI**

**Local:** [`mods/BeltSlot/modded/Plugin.cs:540-545`](../../modded/Plugin.cs#L540-L545)

**Problema:**
No método `getInventoryContainer_Mappings`, caso `countTransformChildren(containerGameObject) < 8`, a flag `Plugin.Instance.isSavage = true` era setada de forma persistente. Se a montagem dos elementos da UI demorasse 1 frame na abertura inicial da tela, o jogador PMC ficava marcado como savage e o mod parava de atualizar seus slots para sempre.

**Por que importa:**
Em mapas com carregamento pesado de texturas e objetos (como Lighthouse e Streets), atrasos de 1 ou 2 frames na instanciação de prefabs da UI bloqueavam o funcionamento do cinto no inventário.

**Sugestão:**
Resetar `isSavage = false` ao entrar em `SetPlayerArmbandSlotOnOpen()`, permitindo nova tentativa de vinculação caso a tela seja reaberta ou layout atualizado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Em `mods/BeltSlot/modded/Plugin.cs:SetPlayerArmbandSlotOnOpen`, `isSavage = false;` é redefinido no início da rotina de abertura (`// ref: CR-02-03`).

---

### CR-02-04 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-02

**`InventoryControllerPatch` presente no código mas inativo em `Awake` (código morto)**

**Local:** [`mods/BeltSlot/modded/Patches/InventoryControllerPatch.cs:8-12`](../../modded/Patches/InventoryControllerPatch.cs#L8-L12)

**Problema:**
A classe `InventoryControllerPatch` compila com sucesso, mas `new InventoryControllerPatch().Enable();` não é invocada no `Awake()` de `Plugin.cs`. O patch encontra-se inativo e constitui código morto herdado do repositório original.

**Por que importa:**
Gera ruído na manutenção e dúvidas sobre a necessidade do patch.

**Sugestão:**
Adicionar comentário explícito informando que o patch é mantido inativo deliberadamente por ser uma tentativa upstream desnecessária no SPT 4.0, preservando os fluxos nativos de `ReplaceInventory`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Em `mods/BeltSlot/modded/Patches/InventoryControllerPatch.cs`, adicionada documentação formal esclarecendo a inatividade deliberada do patch (`// ref: CR-02-04`).

---

### CR-02-05 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-02

**Cadeia profunda e rígida de `GetChild` sem validação intermediária em `setBeltSlot_Settings`**

**Local:** [`mods/BeltSlot/modded/Helpers/UI Mappings.cs:200-213`](../../modded/Helpers/UI%20Mappings.cs#L200-L213)

**Problema:**
A renomeação do slot para "BELT" navegava por transformações filhas em múltiplos níveis encadeados sem verificação defensiva.

**Por que importa:**
Variações estruturais de UI em versões futuras ou mods visuais poderiam lançar `ArgumentOutOfRangeException`.

**Sugestão:**
Envolver a atribuição de texto em `try/catch` defensivo e validar o componente `TextMeshProUGUI`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Em `mods/BeltSlot/modded/Helpers/UI Mappings.cs:setBeltSlot_Settings`, inserido bloco `try/catch` defensivo com log único via `Plugin.LogErrorOnce` (`// ref: CR-02-05`).

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-02 | Code review 02 criada via `/code-review` com 5 achados críticos (0 🔴, 1 🟠, 2 🟡, 2 🟢). |
| 2026-11-02 | Aplicação automática de 5 achados via `/apply-code-review` — IDs aplicados: CR-02-01, CR-02-02, CR-02-03, CR-02-04, CR-02-05. |
