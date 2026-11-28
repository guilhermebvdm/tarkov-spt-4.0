# 003 — Compatibilidade com FIKA e Resiliência em Rotinas de Loot

**Mod:** ORBIT  
**Target:** modded-V2  
**Fork:** modded-V2  
**Status:** Em progresso  
**Criado:** 2026-11-02  

## Visão geral

Durante investigações de partidas reais em ambiente cooperativo (FIKA / SPT 4.0), foram identificados múltiplos pontos de falha que levam a exceções em cascata, perda definitiva de equipamentos de bots e loops infinitos de execução por frame. Essas falhas ocorrem quando um bot é abatido ou descartado enquanto executava uma sessão de saque, quando tenta interagir com itens ou componentes destruídos pelo motor de jogo (objetos "fake null"), quando tenta saquear itens soltos cujo item interno foi corrompido ou removido, e quando tenta trocar coletes táticos modulares contendo placas balísticas sem transação atômica. O objetivo desta especificação é blindar completamente o ciclo de vida das rotinas de saque e de gerenciamento de inventário do ORBIT contra esses estados anômalos.

## Comportamento atual

1. **Falha assíncrona ao morrer durante o saque:** Se um bot morre enquanto está realizando uma transação de inventário, a rotina de sincronização de rede do FIKA falha imediatamente porque o despachante de pacotes do bot já foi descartado. Além disso, as rotinas de finalização de saque do ORBIT tentam manipular posturas e componentes de movimentação de um bot já morto/descartado, gerando erros repetitivos.
2. **Loop infinito em itens soltos inválidos:** Quando um bot decide pegar um item solto no chão, mas o item físico subjacente já não existe ou seu dado interno é nulo, a rotina de saque encerra imediatamente sem remover o ponto de interesse nem penalizar o objetivo. No frame seguinte, o planejador tático reavalia o mesmo ponto como o mais próximo e prioritário, gerando repetições ininterruptas a cada frame e impedindo o bot de seguir qualquer outro comportamento.
3. **Exceção de objeto destruído no motor Unity:** Nas rotinas que avaliam gatilhos de extração do esquadrão e de membros individuais, checagens de propriedades do objeto do jogador utilizam acessos encadeados convencionais que não respeitam a sobrecarga de operadores de nulidade do Unity. Quando um bot do esquadrão é eliminado e seu objeto destruído, essas propriedades lançam exceções não tratadas durante o tick do despachante.
4. **Classificação incorreta de coletes com placas (Plate Carriers):** O sistema de avaliação de coletes identifica como "armadura" apenas coletes com atributos legados de proteção, ignorando coletes táticos modulares que utilizam placas balísticas (padrão introduzido nas versões modernas do jogo). Por causa disso, o bot considera um plate carrier avançado como um "colete simples não blindado" e tenta equipá-lo enquanto ainda usa uma armadura corporal, resultando em rejeição pelo sistema de regras de vestimenta do jogo.
5. **Perda de itens por falta de reversão (Rollback) no swap de coletes:** Antes de tentar equipar um novo colete, o bot transfere todos os itens contidos em seu colete atual para o colete candidato localizado no cadáver. Se a posterior operação de troca do colete falhar (por incompatibilidade, falta de espaço ou erro de inventário), os itens do bot permanecem abandonados no cadáver, seu colete atual fica completamente vazio e o bot não consegue se recuperar.

## Comportamento desejado

1. **Resiliência e cancelamento no ciclo de vida de morte/descarte:** Toda operação de saque deve abortar graciosamente assim que o bot deixar de estar vivo e ativo. Nenhuma transação assíncrona deve ser despachada para o controlador de inventário se o bot já foi desativado ou eliminado, e as rotinas de ajuste de postura e movimento devem verificar a higidez do bot antes de tentar qualquer manipulação.
2. **Consumo definitivo ou invalidação de itens soltos com dados nulos:** Ao identificar que um item solto no cenário não possui dados válidos de item, o ponto de interesse associado deve ser purgado do sistema de navegação e da memória do esquadrão, impedindo reentrância e loops de frame.
3. **Checagem estrita de objetos Unity destruídos:** Todos os pontos de acesso aos objetos de jogadores de esquadrão no despachante e no cálculo de extração devem utilizar checagens de nulidade seguras para o motor de jogo (`IsUnityNull`), evitando qualquer acesso a componentes descartados.
4. **Reconhecimento universal de coletes blindados:** O avaliador de equipamentos deve reconhecer como colete blindado tanto aqueles que possuem armadura intrínseca quanto os que comportam placas balísticas modulares, respeitando integralmente as regras de incompatibilidade com armaduras corporais.
5. **Transação atômica ou rollback garantido no swap de coletes:** Antes de transferir itens para o colete no cadáver, o sistema deve simular e validar a viabilidade completa da troca. Caso qualquer etapa falhe, todos os itens já movidos devem ser restaurados ao colete de origem do bot, ou a operação deve ser abortada previamente sem esvaziar os bolsos e compartimentos do bot.

## Critérios de aceite

- [ ] Se um bot for eliminado enquanto estiver no meio de uma transação assíncrona de inventário ou contêiner, nenhuma exceção não tratada deve ser propagada pelo despachante ou pelas rotinas assíncronas, e nenhum comando de postura/movimentação deve ser executado no bot morto.
- [ ] Um item solto no chão com dados nulos/inválidos não deve gerar mais de 1 aviso no log e o ponto de navegação deve ser descartado imediatamente, permitindo que o bot prossiga para seu próximo objetivo sem loop de 1 frame.
- [ ] A eliminação de membros de um esquadrão não lança exceções de objetos destruídos durante a reavaliação de extração por limite de valor saqueado.
- [ ] Coletes táticos com suporte a placas balísticas não são classificados como "coletes simples", evitando tentativas inválidas de sobreposição sobre coletes de proteção corporal.
- [ ] Uma falha no procedimento de troca de coletes (swap) nunca deixa os itens do bot retidos no cadáver; o bot mantém todos os seus itens no colete original.
- [ ] **Fika/multiplayer:** Em sessões com múltiplos jogadores e clientes cooperativos (FIKA), operações de saque de bots mortos no momento da transação não causam erro de descarte de pacote de rede no host cooperativo nem travamento do ciclo de IA.
- [ ] **Estado entre raids:** Todo o estado transitório de sessões de saque, listas de itens e caches de troca de equipamento é contido na vida útil da raid e é reinicializado do zero entre raids consecutivas, sem retenção em variáveis estáticas globais.

## Corner cases

- [ ] Bot sofre dano letal exatamente entre a validação de espaço e a chamada assíncrona da transação de inventário.
- [ ] Esquadrão inteiro morre simultaneamente enquanto um dos membros avaliava o gatilho de extração por loot acumulado.
- [ ] O colete candidato no cadáver possui compartimentos menores do que o necessário ou itens travados que impedem o retorno dos itens em caso de rollback.
- [ ] Cadáver despawna (limpeza de entidades do servidor/host) enquanto o bot estava no meio da transferência de itens.
- [ ] Item solto no chão é pego por um jogador humano no mesmo instante de frame em que o bot inicia a ação de pegar.

## Fora de escopo

- [ ] Reformulação completa da árvore de decisão do SAIN ou do BigBrain para combate.
- [ ] Alteração das tabelas de preços de itens ou de regras de loot do SPT servidor.

## Referências

- Relatório de investigação: `D:\Projetos\GITHUB TARKOV\gemini-investigacao\relatorio-1-orbit-fika.md`
- Log de evidência: `LogOutput-lighthouse-2026-11-02.log`
- Código base: `mods/ORBIT/modded/`

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Item criado e especificação funcional elaborada direcionada ao fork `modded-V2`. |
