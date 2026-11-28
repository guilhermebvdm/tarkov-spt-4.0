# 032 — Cambaleio, sprint, tropeção, mãos e atraso da arma · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [032-cambaleio-sprint-tropecao-01-spec.md](032-cambaleio-sprint-tropecao-01-spec.md)
**Spec técnica:** [032-cambaleio-sprint-tropecao-02-spec-tech.md](032-cambaleio-sprint-tropecao-02-spec-tech.md)
**Última review técnica:** [032-cambaleio-sprint-tropecao-03-spec-tech-review-01.md](032-cambaleio-sprint-tropecao-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha. **Parte 3 de 4 do build conjunto** (033 → 034 → 032 → 031): compilado sem erros em pasta temporária (`dotnet build -c Release`, nada instalado; 1 aviso esperado `AudioLayerAvailable`, que some com a parte 031). A versão e o `builds/` saem no fim da parte 031 com `/compile-mod`. **Nenhum teste em jogo foi feito.**

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionMove.cs` | Movimento do jogador local dirigido por `MoveLevel`: nível/pose/suspensão, strafe digital por pulsos, teto de velocidade (causa 1003, reserva 1004), sprint com histerese, tropeço (sorteio a cada 3 s), `Bind` a cada `Tick`, log por segundo |
| CRIADO | `…/Trauma/ConcussionMovePatches.cs` | Prefix de `Player.Move` (desvio lateral), Postfix de `BreathEffector.Initialize` (balanço das mãos) e Prefix/Finalizer de `MotionEffector.Process` (peso/atraso da arma) |
| CRIADO | `…/Trauma/ConcussionMoveCfg.cs` | Seção 16 do F12 (19 entradas, 1 avançada) + cache por `SettingChanged` |
| MODIFICADO | `…/Trauma/ConcussionBotShock.cs` | Tropeço do bot (1 sorteio por concussão, retenção de 2 s com `IsLay`/`IsInPronePose` re-aplicado a cada 0,25 s), `TickAll` no topo do `ConcussionMove.Tick`, tecla de teste de bot (raycast de 100 m ou o mais próximo ≤ 30 m; o teste força o tropeço) |
| MODIFICADO | `…/Trauma/TraumaPose.cs` | `IsOnLadder`, `StumbleDown`, `BotStumbleDown`, marca comum das quedas forçadas (`NoteForcedFall`/`LastForcedFallAt`/`HasPendingFall`; `ExecuteFall` e `ExecuteProneOnce` também a marcam; `CancelAll` a limpa) |
| MODIFICADO | `…/Trauma/SpeedLimitPatches.cs` | `CanSprintPatch`: ramo do `MovementContext` do jogador local (sprint cortado) |
| MODIFICADO | `…/Trauma/TraumaState.cs`, `TraumaPurge.cs` | `ResetAll` chama `ConcussionMove.ResetAll`; auditoria conta as retenções de bot |
| MODIFICADO | `…/TRLImmersiveCombatMedicinePlugin.cs` | `ConcussionMoveCfg.Init`; `ConcussionMove.Tick` depois do esforço (034) e antes do protótipo |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seção 16 (gerada a partir do código) |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | O comando de andar é digital (`Math.Sign`): o desvio é feito por **pulsos de strafe** (`θ = sin((1−f)·π/2)`, `f = A/0,7`) e `direction.x = Clamp(x + sinal)`, sem frações e sem normalizar; sem comando, sem movimento |
| PA-01-02 | B — Edge Case · 🟡 | `ConcussionBotShock.TickAll` no topo do `Tick`; o teste de bot força o tropeço |
| PA-01-03 | B — Edge Case · 🟡 | Tropeção respeita o ciclo 004 e quedas pendentes e divide o intervalo mínimo com as quedas forçadas (marca comum) |
| PA-01-04 | B — Edge Case · 🟡 | `Bind(me)` a cada `Tick`; `ResetState` nula as referências e remove o teto de velocidade |
| PA-01-05 | A — Gap · 🟡 | Log por segundo com nível, fração do strafe, lateral médio, teto, sprint, `mao-real`, `mao-efetiva`, `lag-mult` e `rot-vel` |
| PA-01-06 | A — Gap · 🟢 | "Nadando/água" removido (o EFT 0.16.x não tem nado) |
| PA-01-07 | A — Gap · 🟢 | Giro do corpo **não** implementado (decisão delegada: viola "a mira nunca é alterada"); ADS = mesmo multiplicador do quadril |
| PA-01-08 | A — Gap · 🟢 | Ordem 033 → 034 → 032; causa de reserva 1004 se a 1003 tiver outro dono |

## Desvios da spec técnica (decididos na implementação)

- `ConcussionMoveCfg.MaxLateral` já fica em fração (0,30), então `StrafeSign` não divide por 100.
- O teto de velocidade só reaplica `Remove+Add` quando o valor muda mais de 1% de `MaxSpeed` (menos recomputes do jogo); a atualização continua em no máximo 10 Hz.
- No bot, o limiar de tropeço usa `pico × multiplicador de bots (028)` e o teste de bot o ignora.
- **A confirmar em jogo:** a topologia real do `MotionEffector` (o atraso da arma só aparece na arma, não na câmera), a força de `LagMax = 3`, a calibração do strafe, e se o SAIN levanta o bot antes dos 2 s.

## Mudanças posteriores

### 2026-11-11 — mergulho ao deitar (v1.19.1)
- `TraumaPose.PlayDive`: depois de o prone ser aceito (readback), força o estado do animador **`Run0_Prone`** (o mergulho do jogo, só alcançável vindo do estado `Sprint` com `Prone=true` e `Direct_Y>0,5`) nas camadas 0, 4 e 7, pelo mesmo caminho do `PlayerAnimator.SetProneStateForce` (reflexão, pois `IAnimator` está em `AnimationSystem.Types`). Usado em: tropeço (jogador e bot), queda das pernas (004), perna quebrada (one-shot) e desmaio. Opção `Dive Into Prone` (seção 2, padrão ligado). **A confirmar em jogo:** se o animador do jogador aceita o `Play` nas 3 camadas, o deslizar para a frente e o estalo de 1 quadro.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` (parte 3 de 4 do build conjunto; compilado em pasta temporária, sem erros; **sem teste em jogo**) |
