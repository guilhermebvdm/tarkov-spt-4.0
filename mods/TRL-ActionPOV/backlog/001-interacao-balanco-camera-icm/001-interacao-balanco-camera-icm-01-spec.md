# 001 — Interação com o balanço de câmera do ICM

**Mod:** TRL-ActionPOV
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

Item de **estudo**, a ser executado só quando o TRL-ActionPOV voltar a ser usado no jogo. O TRL-ImmersiveCombatMedicine (ICM) está criando um efeito de concussão próprio que balança a câmera nos três eixos (item 029 do ICM, em protótipo). O ActionPOV também mexe na rotação da câmera (movimento da cabeça, inclinação orgânica e tranco de tiro). Os dois mexem no mesmo ponto da câmera; este item define o que verificar, em jogo, para saber se convivem bem, e o que ajustar se não conviverem.

## Comportamento atual

- O ActionPOV assume o controle do movimento da cabeça: soma ao movimento nativo da câmera seus próprios deslocamentos (movimento contínuo, inclinação orgânica, tranco de disparo e offsets de diagnóstico do F12) e **substitui** a atualização nativa da cabeça enquanto esses efeitos estão ativos. Também grava o resultado no valor de rotação da cabeça que o FIKA lê para sincronizar com outros jogadores.
- O balanço de concussão do ICM (protótipo) **soma** sua oscilação ao movimento da cabeça **depois** que a atualização nativa terminou, sem passar pelo ponto que o ActionPOV substitui e sem gravar no valor que o FIKA lê.
- Não há teste nem registro de como os dois se comportam juntos: ao somar, o efeito total da câmera pode ficar exagerado, anulado em algum quadro ou diferente do esperado na mira.

## Comportamento desejado

- Quando o ActionPOV voltar ao jogo, executar uma **bateria de testes com os dois mods ativos** e registrar o resultado em um relatório curto neste item: o que soma, o que se anula, o que fica exagerado, e se há erro no log.
- Concluir com uma **decisão** para cada ponto: *nada a fazer*, *ajustar o ICM* (ex.: reduzir a amplitude quando o ActionPOV está ativo) ou *ajustar o ActionPOV* (ex.: expor o seu deslocamento atual para o ICM compensar). Qualquer ajuste vira item próprio (no ICM ou no ActionPOV), não é feito dentro deste estudo.
- O estudo cobre: ordem em que os dois aplicam seus efeitos no mesmo quadro, soma das inclinações e amplitudes (incluindo com o tranco de tiro), comportamento ao mirar (ADS), valor de rotação da cabeça enviado ao FIKA e funcionamento de cada mod isoladamente (nenhum pode piorar o outro).

## Critérios de aceite

- [ ] Com os dois mods ativos e o efeito de concussão do ICM acionado pela tecla de teste, o jogo roda 5 minutos sem nenhum erro nos logs do BepInEx atribuído a um dos dois mods.
- [ ] A inclinação lateral total medida em gravação (ou no log de debug de cada mod) durante o efeito do ICM com o ActionPOV ativo é, no pior instante, no máximo a soma das duas amplitudes configuradas; o relatório registra o valor máximo observado.
- [ ] Com o efeito do ICM ligado, o movimento próprio do ActionPOV (inclinação ao girar o mouse, movimento ao andar) continua visível e proporcional ao que é sem o efeito: o relatório registra, em gravação, se algum deles some ou muda de intensidade.
- [ ] Ao disparar com o efeito do ICM ligado, o tranco de tiro do ActionPOV continua acontecendo; o relatório registra se soma, anula ou distorce o balanço do ICM.
- [ ] Em mira (ADS) com ponto vermelho e com luneta, com os dois efeitos ligados, a imagem permanece utilizável com a intensidade padrão do ICM; o relatório registra a intensidade em ADS que fica confortável.
- [ ] O relatório conclui, para cada um dos pontos acima, uma decisão (*nada a fazer*, *ajustar o ICM* ou *ajustar o ActionPOV*) e cria os itens de backlog correspondentes para qualquer ajuste.
- [ ] **Fika/multiplayer:** com os dois mods ativos em sessão com outro jogador, o outro jogador vê o movimento de cabeça do ActionPOV como antes (comportamento de hoje) e **não** vê o balanço de concussão do ICM; o relatório registra o valor de rotação da cabeça enviado antes e depois do efeito do ICM.
- [ ] **Estado entre raids:** ao sair de uma raid com o efeito do ICM ligado, a câmera volta ao movimento normal do ActionPOV na raid seguinte, sem inclinação residual nem efeito preso de nenhum dos dois mods, em 3 raids seguidas.

## Corner cases

- [ ] Efeito do ICM ligado e ActionPOV desligado no F12 durante o efeito (e o contrário): sem erro e sem inclinação residual.
- [ ] Jogador desmaia, cai ou morre com os dois mods ativos: o ICM encerra o efeito na hora e o ActionPOV não deixa deslocamento preso.
- [ ] Mira em arma estacionária ou em estado em que o ActionPOV não assume a cabeça: o balanço do ICM continua funcionando sem erro.
- [ ] Combinação com outros mods que também alteram a cabeça/câmera (ex.: TarkovIRL, se voltar ao jogo): o relatório registra a ordem em que os três aplicam e se algum anula outro.
- [ ] Amplitudes máximas dos dois somadas (ex.: inclinação do ICM no máximo + inclinação do ActionPOV no máximo): a imagem não passa do limite aceitável de inclinação definido no relatório.

## Fora de escopo

- [ ] A definir

## Referências

- Item 029 do TRL-ImmersiveCombatMedicine (protótipo de concussão visual própria) — spec técnica, seção de riscos.
- `mods/TRL-ActionPOV/README.md` e `memory/sessions.md` (descrição do motor cinético e decisões do mod).

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` (deixado no backlog para estudo quando o ActionPOV voltar ao jogo) |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
