# 005 — Prevenção de race condition na inicialização do Hideout · Review Técnica 01

**Mod:** UIFixes  
**Fork:** `modded-V2`  
**Spec técnica revisada:** [005-prevencao-race-condition-hideout-init-02-spec-tech.md](005-prevencao-race-condition-hideout-init-02-spec-tech.md)  
**Data:** 2026-10-28  

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 1 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | Prevenção contra múltiplos delegates pendentes em `OnInited` | ✅ Resolvido em 2026-10-28 |
| PA-01-02 | A — Gap | 🟢 Menor | Rastreabilidade do ciclo de vida adiado | ✅ Resolvido em 2026-10-28 |

---

## Pontos

### PA-01-01 · B — Edge Case · 🟡 Importante

**Prevenção contra múltiplos delegates pendentes em `OnInited`**

**Problema:** Caso `MainMenuControllerClass.method_5` ou qualquer outro fluxo tente chamar `SetInventoryController` mais de uma vez enquanto o Hideout ainda estiver carregando em segundo plano (`!Bool_1`), novos delegates `onInitedHandler` seriam inscritos cumulativamente no evento `__instance.OnInited`.

**Por que importa:** Quando `OnInited` disparasse, `SetInventoryController` seria executado tantas vezes quantos foram os chamados prematuros, recriando controladores desnecessariamente.

**Sugestão:** Armazenar uma referência estática única `_pendingDeferredAction` ou flag de adiamento em andamento. Se uma nova chamada chegar enquanto já existe um callback aguardando, apenas atualiza os argumentos/ação pendente sem duplicar a inscrição no evento `__instance.OnInited`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Adicionada guarda estática com desinscrição e substituição da ação pendente no stub da spec técnica, garantindo que o disparo em `OnInited` ocorra estritamente uma única vez.

---

### PA-01-02 · A — Gap · 🟢 Menor

**Rastreabilidade do ciclo de vida adiado**

**Problema:** A spec técnica precisa deixar claro o nível e prefixo das mensagens de log ao adiar e ao concluir o `SetInventoryController` para facilitar auditoria em runtime.

**Por que importa:** Sem logs claros no console do BepInEx, fica difícil diagnosticar se a máquina do usuário precisou ou não do adiamento em uma inicialização específica.

**Sugestão:** Utilizar `Plugin.Instance.Logger.LogInfo` com prefixo padronizado `[UIFixes]` registrando o timestamp e resultado da sincronização deferida.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Padronizado o logging com `[UIFixes]` na spec técnica e no stub de código.

