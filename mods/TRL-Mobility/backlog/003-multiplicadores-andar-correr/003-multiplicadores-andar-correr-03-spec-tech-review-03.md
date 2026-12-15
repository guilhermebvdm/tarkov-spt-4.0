# Item 003 — Revisão 03: itens 003 e 006, versões 0.11.1 a 0.12.1

> **Mod:** TRL-Mobility · **Data:** 2026-12-14 · Revisão independente por subagente, só leitura de código. Nada medido em jogo.

**Veredito:** um defeito curto (R-21), corrigido. Não sobrou código do andar pela lista `SpeedLimits` da 0.12.0. Ligar e desligar as duas chaves em qualquer ordem devolve o jogo normal.

| ID | Achado | Desfecho |
|---|---|---|
| R-21 🔴 | Correr logo depois de pular recebia o multiplicador duas vezes (×0,64 no lugar de ×0,8, por cerca de 0,6 s) | Corrigido na 0.12.2 (`JumpEndPatch`) |
| R-22 🟡 | Os ×0,8 não agem quando o jogo usa um limite fixo menor: mirando, perna quebrada, pântano, arame | Mantido, como no mod antigo; o Guilherme decide depois do teste (003-9) |
| R-23 🟡 | A IA grava a velocidade de corrida cheia direto na animação do bot, e os ×0,8 podiam não chegar a ele | Corrigido na 0.12.2 (`BotSprintPatch`); o efeito é conferido na 003-4 |
| R-24 🟡 | FIKA: para os outros jogadores, os passos de quem anda no máximo tocam como os de quem anda a 80% no jogo normal: mais baixos | Mantido; o Guilherme decide depois do teste (003-10) |
| R-25 🟡 | Os padrões novos não valem para quem já tem o `.cfg` de uma versão anterior | Aviso na preparação da lista de testes; o mod nunca foi instalado |
| R-26 🟢 | Desligar a chave recalculava limites também em bots mortos | Corrigido na 0.12.2 |
| R-27 🟢 | `Walk Speed Adjust` ia até 2,5, mas o jogo corta antes disso | Máximo 1,75 (×1,4 do jogo); mínimo do F12 igual ao do servidor |
| R-28 🟢 | Comentário antigo; `Bots Too` não dizia que depende da chave principal | Corrigido na 0.12.2 |
