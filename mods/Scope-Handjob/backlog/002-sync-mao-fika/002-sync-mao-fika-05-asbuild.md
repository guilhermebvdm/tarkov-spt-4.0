# 002 — Mão visível para outros jogadores no FIKA · As-Built

**Mod:** Scope-Handjob
**Spec funcional:** [002-sync-mao-fika-01-spec.md](002-sync-mao-fika-01-spec.md)
**Spec técnica:** [002-sync-mao-fika-02-spec-tech.md](002-sync-mao-fika-02-spec-tech.md)
**Última review técnica:** [002-sync-mao-fika-03-spec-tech-review-01.md](002-sync-mao-fika-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-06

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/Scope-Handjob/modded/source/ScopeHandjob.csproj` | Passa a `netstandard2.1` (o `Fika.Core.dll` exige), referencia o `Fika.Core.dll` sem copiá-lo; versão 1.4.0 |
| MODIFICADO | `mods/Scope-Handjob/modded/source/src/Plugin.cs` | Versão 1.4.0; com FIKA instalado, liga o envio/recepção no `Start` e registra os pacotes de novo a cada sessão no `Update`; `RemoteHands.Tick` no `Update` |
| MODIFICADO | `mods/Scope-Handjob/modded/source/src/Patches.cs` | O prefixo do IK das mãos (`Player.method_20`) também desenha a mão recebida de outro jogador |
| MODIFICADO | `mods/Scope-Handjob/modded/source/src/HandDriver.cs` | A parte de desenho do `Step` saiu para `HandDraw.cs`; `TurnNow` calcula o giro na peça; `Begin` usa `PoseInputs`/`PlanFrom`; avisa a rede no início (roda e tecla de modo), a cada frame e no `Stop`; `BasePose` recebe o estado por parâmetro |
| MODIFICADO | `mods/Scope-Handjob/modded/source/src/HandDriver.Path.cs` | `RoundTheGun` e `GunFrame` recebem tudo por parâmetro, sem ler o estado do jogador local |
| MODIFICADO | `mods/Scope-Handjob/modded/source/src/GunShake.cs` | A tabela de trancos virou `Kick`, usada pelo jogador local e pela mão recebida; tranco local também é enviado |
| CRIADO | `mods/Scope-Handjob/modded/source/src/HandDraw.cs` | Desenho da mão a partir de peso, giro e elevação, igual para a mão local e a recebida; busca de pose (`PoseInputs`) e montagem do plano (`PlanFrom`) |
| CRIADO | `mods/Scope-Handjob/modded/source/src/HandNet.cs` | Números enviados (`HandVisual`), interface sem tipo do FIKA e regras de envio (no máximo 20 por segundo, só quando muda); log de pacotes por segundo no fim do movimento |
| CRIADO | `mods/Scope-Handjob/modded/source/src/FikaHands.cs` | Pacotes `HandEventPacketV1` (início, tranco, fim) e `HandPosePacketV1` (números da mão), com envelope de tamanho, leitura só por `TryGet*` e flag `Valid`; registro por instância do gerenciador de rede |
| CRIADO | `mods/Scope-Handjob/modded/source/src/RemoteHands.cs` | Mão de cada outro jogador: acha a mesma peça e pose neste PC, suaviza os números (0,08 s), desenha e solta (fim, morte, troca de arma, escada, raid nova, 3 s ou mais sem pacote), com log de início e motivo de soltar |
| MODIFICADO | `mods/Scope-Handjob/PROPRIEDADES.md` | Versão 1.4.0 e nota: sem opção no F12, mod obrigatório em todos os PCs |
| MODIFICADO | `mods/Scope-Handjob/README.md` | Seção "Multiplayer (FIKA)" |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de lógica · 🔴 | Sem `mods.required`; regra do grupo escrita no README e no PROPRIEDADES |
| PA-01-02 | B — Edge case · 🟡 | `HandPosePacketV1` sai em `ReliableSequenced` (`FikaHands.Pose`) |
| PA-01-03 | C — Erro de lógica · 🟡 | `RemoteHands.Start` grava o `GameWorld` antes de inserir a mão |
| PA-01-04 | C — Erro de lógica · 🟡 | `Begin` e `PlanForRemote` usam o mesmo `PoseInputs` + `PlanFrom` (alavanca achada por `saved.Part`) |
| PA-01-05 | A — Gap · 🟢 | `NetStart(..., viaRing)` chamado com `true` no caminho da roda e `false` no da tecla de modo |
| PA-01-06 | A — Gap · 🟢 | Espera máxima = maior entre `HoldSeconds`, 0,3 s e 0,15 s, mais 2 s (mínimo 3 s) |
| PA-01-07 | B — Edge case · 🟢 | Início novo reaproveita a mão e o peso atuais do mesmo jogador, sem voltar à empunhadura |
| PA-01-08 | A — Gap · 🟢 | `TurnNow` segue a tabela da spec técnica |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-06 | Build concluído via `/code-mod` (0 erros, 0 avisos); testes em raid solo e com dois jogadores pendentes |
