# 036 — Auto-exibição do modal de notas pós-login — Revisão Técnica

**Mod:** Launcher4.0-v2  
**Status:** 🟢 Aprovado (0 🔴 Bloqueadores)  
**Data:** 2026-09-28  

---

## 1. Análise Crítica de Riscos e Trade-offs

| ID | Severidade | Descrição | Mitigação / Resolução |
| :--- | :--- | :--- | :--- |
| **TR-01** | 🟡 Médio | **Concorrência com auto-login e sync inicial:** se o modal abrir no exato milissegundo em que a UI está navegando, pode haver flicker ou contenção de diálogos (`DialogHost`). | Executar a verificação e abertura através de `Dispatcher.UIThread.Post` com pequeno delay assíncrono (ex: `Task.Delay(500)`), garantindo que a tela e o login estejam completamente estabilizados. |
| **TR-02** | 🟡 Médio | **Servidor sem notas cadastradas (lista vazia):** se abrir o modal sem notas, exibirá "Nenhuma nota de atualização disponível", incomodando o jogador desnecessariamente. | Checagem estrita: só abrir se `updates.Count > 0`. Se não houver notas, apenas atualiza as flags de versão para não verificar repetidamente. |
| **TR-03** | 🟢 Baixo | **Clique manual no botão "VER ATUALIZAÇÕES":** se o jogador clicar no botão antes do auto-popup disparar, o modal abriria de novo? | Não: ao abrir o modal pelo botão manual, as versões já são marcadas como vistas e salvas no `config.json`. |
| **TR-04** | 🟢 Baixo | **Rollback ou reinstalação:** o formato em string simples preserva compatibilidade retroativa sem quebrar schemas anteriores do `config.json`. | Schema preservado sem quebra. |

---

## 2. Veredito

- **🔴 Bloqueadores:** 0  
- **🟡 Advertências resolvidas:** 2  
- **Decisão:** Aprovado para implementação da v2.11.4.
