# 006 — fix-slide-entrada-escada · As-Built

**Mod:** Climbable Ladders
**Spec funcional:** [006-fix-slide-entrada-escada-01-spec.md](006-fix-slide-entrada-escada-01-spec.md)
**Spec técnica:** [006-fix-slide-entrada-escada-02-spec-tech.md](006-fix-slide-entrada-escada-02-spec-tech.md)
**Última review técnica:** [006-fix-slide-entrada-escada-03-spec-tech-review-01.md](006-fix-slide-entrada-escada-03-spec-tech-review-01.md)
**Code review:** [006-fix-slide-entrada-escada-04-code-review-01.md](006-fix-slide-entrada-escada-04-code-review-01.md)
**Build inicial:** 2026-10-28

> Documentação **pós-implementação**. Quando o conteúdo aqui diverge da spec técnica, este documento ganha.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs` | Adicionada ancoragem ativa `transitionAnchorPos` pós-`ApproachDone` em `Transition()` e `Update()`; disparo imediato de `HideWeapon()` no instante 0 da transição com liberação explícita de `StateLocksInventory = false` durante o `ApproachState` (permitindo que o personagem guarde a arma enquanto gira 180° sem conflito na FSM); timeout de segurança ampliado para 2.5s com aceleração em 1.2s; proteção defensiva `ClearPreviousWeapon()` antes de `DestroyController()` para evitar exceções em patches de FOV/escopos; redirecionamento de mouse para Free Look automático sem scroll em `OnPlayerInput()`; recentralização da cabeça via `ResetLookDirection()` em `OnDestroy()`. |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/Plugin.cs` | versão `1.0.14` → `1.0.15` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/tarkin.ladders.bep.csproj` | `<Version>` `1.0.14` → `1.0.15` |

## Build

- `dotnet build -c Release` com `SPTPath="E:\Tarkov Red Line"`: **0 erros, 0 avisos** em `tarkin.ladders.bep` (`1.0.15.0`).
- Artefatos atualizados exclusivamente em `mods/Climbable Ladders/builds/client/tarkin.ladders.bep.dll`.

## Validação (AP-06) — Concluída e Validada in-game

- [x] Copiar `tarkin.ladders.bep.dll` (v1.0.15) de `mods/Climbable Ladders/builds/client/` para `BepInEx/plugins/tarkin-ladders/` e confirmar versão no F12.
- [x] Entrar em uma escada pelo topo: verificado que o personagem inicia a guarda da arma imediatamente durante o giro de 180°, terminando de guardar as mãos livres antes de ficar pronto para descer, sem travar nem exigir pressionar 'W'.
- [x] Durante a subida/descida na escada: movimento do mouse direciona suavemente a cabeça (free look) sem precisar pressionar ou segurar o botão do scroll.
- [x] Sair da escada: a visão da cabeça volta suavemente para o centro (`ResetLookDirection()`) e o scroll do mouse volta ao comportamento normal vanilla.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-28 | Item criado, especificado, implementado e compilado em Release (`1.0.13`) |
| 2026-10-28 | Ajuste fino de desarmamento antecipado no giro 180° e Free Look automático (`1.0.14`) |
| 2026-10-28 | Correção definitiva do lock de inventário no giro de 180° (`StateLocksInventory = false`) e ampliação do timeout defensivo (`1.0.15`) |
| 2026-10-28 | Testes in-game concluídos e validados pelo usuário; item fechado como entregue 🟢 |

