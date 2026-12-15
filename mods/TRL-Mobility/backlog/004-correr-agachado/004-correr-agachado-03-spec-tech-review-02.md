# 004 · Review técnica 02 (independente)

**Mod:** TRL-Mobility
**Data:** 2026-12-14
**Revisor:** subagente independente, só leitura, sobre os itens 003 a 005 juntos (código 0.9.0); correções no 0.10.1

**Contadores deste item:** 🔴 1 · 🟡 2 · 🟢 0

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| R-01 | 🔴 | `EFT/MovementContext.cs:1957`, `EFT/Player.cs:30283` | Limite de peso ou de colete recalculado durante a corrida agachada guardava a velocidade acelerada e ficava inflado depois | ✅ Ao fim de cada corrida agachada (e ao desligar), os limites são recalculados com a velocidade normal |
| R-02 | 🟡 | `EFT/MovementContext.cs:2529-2532` | O jogo desliga a corrida ao andar de lado, mas a aceleração e os braços continuavam, sem gasto de stamina | ✅ A aceleração exige a corrida ligada no jogo (`IsSprintEnabled`) |
| R-04 | 🟡 | `Features/CrouchRunFeature.cs`, `Features/ProneRunFeature.cs` | Deitar no meio da corrida agachada: o correr agachado podia desligar a animação de corrida que o rastejar rápido tinha acabado de ligar | ✅ Deitado, o correr agachado não mexe nessa animação |

Conferido certo pelo revisor: o limite de corrida recomeça em 1 a cada recálculo (não acumula); a cópia do `EnableSprint` bate com o jogo sem levantar; nenhum tipo do FIKA é carregado sem o FIKA; o envelope do pacote é simétrico e o anfitrião repassa aos outros; o ajuste de velocidade custa no máximo duas comparações e uma busca por leitura, sem alocar.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada e correções aplicadas (0.10.1) |
