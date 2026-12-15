# 003 · Review técnica 02 (independente)

**Mod:** TRL-Mobility
**Data:** 2026-12-14
**Revisor:** subagente independente, só leitura, sobre os itens 003 a 005 juntos (código 0.9.0); correções no 0.10.1

**Contadores deste item:** 🔴 1 · 🟡 0 · 🟢 3

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| R-01 | 🔴 | `EFT/MovementContext.cs:1954-1959`, `EFT/Player.cs:30281-30285` | Os limites de peso e de colete guardam fração × velocidade máxima no momento do cálculo; ligar, desligar ou ajustar o andar no meio da raid não os recalculava. Ao ligar com colete, o andar ficava igual ao do jogo até a próxima troca de equipamento; ao desligar, ficava mais lento que o do jogo | ✅ `WalkSprint.Recompute` refaz o limite de peso (sem recalcular a arma) e chama `RecalculateEquipmentParams` do jogo, ao ligar, desligar, ajustar e ao incluir bot |
| R-05 | 🟢 | `Features/WalkSprintFeature.cs` | Uma falha entre os dois `Acquire` deixava um patch contado para sempre | ✅ Uma marca por conjunto de patches |
| R-07 | 🟢 | `Features/WalkSprintFeature.cs` | O conjunto de bots não soltava bots mortos | ✅ Bots mortos saem quando o conjunto passa de 64 (mesmo critério do 009 e do 006) |
| R-08 | 🟢 | `Plugin.cs` | O aviso de convivência com o StancesAndMobility dependia da ordem de carga | ✅ Dependência fraca do StancesAndMobility: ele carrega antes |

Conferido certo pelo revisor: o limite de corrida recomeça em 1 a cada recálculo (não acumula); a cópia do `EnableSprint` bate com o jogo sem levantar; nenhum tipo do FIKA é carregado sem o FIKA; o envelope do pacote é simétrico e o anfitrião repassa aos outros; o ajuste de velocidade custa no máximo duas comparações e uma busca por leitura, sem alocar.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada e correções aplicadas (0.10.1) |
