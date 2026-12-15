# 005 · Review técnica 02 (independente)

**Mod:** TRL-Mobility
**Data:** 2026-12-14
**Revisor:** subagente independente, só leitura, sobre os itens 003 a 005 juntos (código 0.9.0); correções no 0.10.1

**Contadores deste item:** 🔴 0 · 🟡 1 · 🟢 3

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| R-03 | 🟡 | `Features/ProneRunFeature.cs` | Com a corrida alternada em pé, a marca da tecla ficava ligada e o rastejo rápido começava sozinho ao deitar | ✅ Só conta aperto da tecla deitado; aperto em pé zera a marca. Muda o corner case da spec: deitar correndo exige apertar de novo |
| R-06 | 🟢 | `Net/ProneRunNet.cs` | O envio podia usar o gerenciador de rede que o FIKA já destruiu | ✅ Só envia pelo gerenciador vivo; sem gerenciador, a referência é solta |
| R-09 | 🟢 | `Features/ProneRunFeature.cs` | Morrer rastejando rápido não devolvia o ritmo normal das animações | ✅ Volta ao normal no evento de morte do próprio personagem |
| R-10 | 🟢 | `Net/ProneRunNet.cs` | Identificador do pacote (CRC de 16 bits do nome) pode colidir com outro pacote | ➖ Conferido contra 119 pacotes do FIKA, sem colisão; refazer se outro mod com pacote entrar |

Conferido certo pelo revisor: o limite de corrida recomeça em 1 a cada recálculo (não acumula); a cópia do `EnableSprint` bate com o jogo sem levantar; nenhum tipo do FIKA é carregado sem o FIKA; o envelope do pacote é simétrico e o anfitrião repassa aos outros; o ajuste de velocidade custa no máximo duas comparações e uma busca por leitura, sem alocar.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada e correções aplicadas (0.10.1) |
