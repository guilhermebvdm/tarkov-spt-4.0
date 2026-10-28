# 006 — fix-slide-entrada-escada · Spec Técnica

**Mod:** Climbable Ladders
**Spec funcional:** [006-fix-slide-entrada-escada-01-spec.md](006-fix-slide-entrada-escada-01-spec.md)
**Data:** 2026-10-28

## 1. Diagnóstico e Causa-Raiz Técnica

1. No método `Transition(CancellationToken cToken)` de [`PlayerLadderController.cs:180-281`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/Climbable%20Ladders/modded/ladders.bep/PlayerLadderController.cs#L180-L281):
   - O flag `isTransitioning` é setado para `true`.
   - O `ApproachState` posiciona o jogador em `targetWorldPos` (`InteractionParameters.InteractionPosition`).
   - Após `while (!approachStateClass.ApproachDone)` concluir, o estado sobrescrito é encerrado via `player.MovementContext.ExitOverridenState()`.
   - Em seguida, `player.HideWeapon()` é invocado e o loop `while (!player.HandsIsEmpty)` aguarda a conclusão da FSM de mãos.
2. No método `Update()` de [`PlayerLadderController.cs:322-323`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/Climbable%20Ladders/modded/ladders.bep/PlayerLadderController.cs#L322-L323):
   ```csharp
   if (isTransitioning)
       return;
   ```
   Enquanto `isTransitioning == true`, o `Update()` do mod retorna imediatamente, deixando de executar:
   - `player.MovementContext.IsGrounded = true;`
   - `player.MovementContext.ResetFlying();`
   - `player.Position = GetWorldPositionAtHeight(desiredHeight);`
3. O `CharacterController` do EFT continua processando gravidade e aceleração vertical durante esse intervalo ($\sim 1.0$ a $1.2$ segundos), fazendo o jogador cair livremente ao longo do colisor da escada por cerca de 5 a 10 metros.
4. Quando `HandsIsEmpty` finalmente se torna `true`, `isTransitioning` é desativado e o `Update()` subitamente força a posição no degrau onde o jogador se encontra no momento da queda, gerando a sensação de "slide inicial" seguido de travamento abrupto.

## 2. Mudanças Planejadas

### 2.1 Desarmamento Antecipado durante o Giro de 180°
No laço `while (!approachStateClass.ApproachDone)` de `Transition()`:
```csharp
bool weaponHideTriggered = false;
while (!approachStateClass.ApproachDone)
{
    cToken.ThrowIfCancellationRequested();

    // Inicia o coldre no meio do giro (ApproachProgress >= 0.35f)
    if (!weaponHideTriggered && approachStateClass.ApproachProgress >= 0.35f)
    {
        weaponHideTriggered = true;
        player.HideWeapon();
    }

    await Task.Yield();
}

player.MovementContext.ExitOverridenState();

// Ancoragem ativa pós-ApproachDone
transitionAnchorPos = targetWorldPos;
player.Position = targetWorldPos;
player.MovementContext.ResetFlying();
player.MovementContext.IsGrounded = true;
player.MovementContext.SetCharacterMovementSpeed(0, true);
player.MovementContext.InputMotionBeforeLimit = Vector2.zero;
player.MovementContext.InputMotion = Vector2.zero;

if (!weaponHideTriggered)
{
    player.HideWeapon();
}
```

### 2.2 Free Look Automático com o Mouse na Escada
No método `OnPlayerInput(Player player, ref float[] axes)`:
Em Tarkov, `Class1728.TranslateAxes(ref float[] axes)` passa `axes[4]` (Look Y) e `axes[5]` (Look X) para `Player.Look()`. Quando o scroll do mouse não está sendo pressionado, `axes[4]` e `axes[5]` são `0.0f` e o mouse delta vai para `axes[2]` e `axes[3]`.
Como na escada `IsAxesIgnored = true`, `axes[2]` e `axes[3]` são ignorados pelo corpo. Redirecionando-os para `axes[4]` e `axes[5]`, o movimento natural do mouse vira rotação da cabeça:
```csharp
if (!isTransitioning && axes.Length >= 6)
{
    if (Mathf.Approximately(axes[4], 0f) && Mathf.Approximately(axes[5], 0f))
    {
        axes[4] = axes[2];
        axes[5] = axes[3];

        if (Mathf.Abs(axes[4]) > 0.0001f && Mathf.Abs(axes[5]) < 0.0001f)
        {
            axes[5] = 0.0001f;
        }
        else if (Mathf.Abs(axes[5]) > 0.0001f && Mathf.Abs(axes[4]) < 0.0001f)
        {
            axes[4] = 0.0001f;
        }
    }
}
```

No método `OnDestroy()`:
Recentralizar a cabeça suavemente ao sair da escada:
```csharp
player.ResetLookDirection();
```

### 2.3 Ancoragem Ativa no `PlayerLadderController.cs`
(Mantido conforme implementado inicialmente para garantir zero queda livre).

## 3. Conformidade com Anti-Padrões e Regras do Repo

- **Zero-alloc no `Update()`:** O campo `transitionAnchorPos` é um `struct` anulável (`Vector3?`), sem alocação em heap.
- **Não interferência com `ApproachState`:** Enquanto `ApproachState` estiver em execução, `transitionAnchorPos` é `null`, permitindo que o `MovementContext` guie o personagem até o ponto de interação sem contenção.
- **Isolamento de Versão:** Bump SemVer no `tarkin.ladders.bep` de `1.0.12` para `1.0.13`.

