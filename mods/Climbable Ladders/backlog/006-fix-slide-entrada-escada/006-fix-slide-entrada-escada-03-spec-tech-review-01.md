# 006 — fix-slide-entrada-escada · Review Técnica 01

**Mod:** Climbable Ladders
**Spec técnica:** [006-fix-slide-entrada-escada-02-spec-tech.md](006-fix-slide-entrada-escada-02-spec-tech.md)
**Data:** 2026-10-28
**Veredito:** APROVADA

## 1. Avaliação de Riscos e Gaps

### PA-01-01 — Conflito com `ApproachState` durante a aproximação inicial
- **Risco:** Se `player.Position` for forçado enquanto o `ApproachState` ainda estiver guiando o personagem até a escada, a animação de montagem pode sofrer jitter ou abortar precocemente.
- **Mitigação:** `transitionAnchorPos` é mantido como `null` durante todo o laço `while (!approachStateClass.ApproachDone)`. A âncora só é atribuída após a saída explícita do `ApproachState` via `player.MovementContext.ExitOverridenState()`. Risco nulo.

### PA-01-02 — Impacto de `FastForwardCurrentOperations()` em 0.4s
- **Risco:** Chamar `FastForwardCurrentOperations()` muito cedo poderia cortar a animação de guardar a arma de forma abrupta?
- **Mitigação:** 0.4s é tempo suficiente para o início da animação de coldre (o braço direito do personagem puxar a arma para trás). Como o mod BTR do jogo também acelera o descarte de armas ao embarcar, 0.4s proporciona uma transição natural e imediata sem que o jogador perceba um corte seco, eliminando a sensação de "boneco travado" no topo.

### PA-01-03 — Reset de estado em caso de cancelamento / morte
- **Risco:** O jogador morre ou é atingido durante o desarmamento, deixando `transitionAnchorPos` pendente.
- **Mitigação:** O bloco `finally` de `Transition()` limpa rigorosamente `transitionAnchorPos = null` e `isTransitioning = false`.

### PA-01-04 — Sensibilidade e limites de Free Look no mouse
- **Risco:** O redirecionamento de `axes[2]/axes[3]` para `axes[4]/axes[5]` poderia causar giros anômalos ou câmera descontrolada.
- **Mitigação:** `Player.Look()` aplica internamente os clamps rígidos do EFT (`MOUSE_LOOK_HORIZONTAL_LIMIT` [-40°, +40°] e `MOUSE_LOOK_VERTICAL_LIMIT` [-50°, +20°]), garantindo que o movimento da cabeça respeite a anatomia do personagem sem distorções. Ao sair da escada, `player.ResetLookDirection()` restaura o alinhamento da cabeça para 0°.


