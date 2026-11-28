# 006 — Slide na entrada da escada, guardar arma no giro e olhar livre — Code Review 02

**Mod:** Climbable Ladders  
**Target:** `modded/` (commit `c2127c66`, `tarkin.ladders.bep` 1.0.15 / `tarkin.ladders.fika` 1.1.4)  
**Revisor:** Claude  
**Status:** 🟡 Aprovado com testes obrigatórios em raid  
**Data:** 2026-10-29  

## Aprovado
- Ancoragem (`transitionAnchorPos`, `PlayerLadderController.cs:262-266`, `:368-373`): mantém o corpo no ponto de entrada enquanto guarda a arma. A âncora é limpa no `finally` da transição (`:318`) e a velocidade volta com `ChangeSpeed(1000)` no fim da transição.
- Espera de desarme estendida para 2,5 s; `ResetLookDirection` ao sair (`:741`).

## RV-02-01 🟡 — Olhar livre por desvio dos eixos
`PlayerLadderController.cs:140`: a cada frame na escada, copia `axes[2]/axes[3]` para `axes[4]/axes[5]` e força `0.0001f` no eixo nulo para ativar o modo de olhar livre do `Player`. Funciona, mas é um truque.
**Teste:** sensação da câmera na escada, mirar/ADS na escada (se houver), sair e entrar várias vezes, com e sem o botão do meio.

## RV-02-02 🟡 — `StateLocksInventory = false` durante o giro
`:245`: força o destravamento do inventário a cada frame do `ApproachState`, que o jogo trava de propósito. Permite abrir o inventário ou trocar item no meio do giro de 180°.
**Teste:** abrir inventário, trocar de arma e usar item durante a entrada na escada.

## RV-02-03 🟢 — `HideWeapon` no início da transição
`:215` e `:272` (este com guarda `!HandsIsEmpty` e sem interação). Correto, mas depende do RV-02-02 para não ser bloqueado pelo `ApproachState`.
