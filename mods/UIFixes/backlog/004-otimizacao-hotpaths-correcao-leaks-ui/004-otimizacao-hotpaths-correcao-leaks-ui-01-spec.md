# 004 — Otimização de hot-paths e correção de leaks de UI

**Mod:** UIFixes
**Fork:** `modded-V2`
**Status:** Em progresso
**Criado:** 2026-10-28

## Visão geral

Otimiza 5 caminhos quentes executados a cada quadro de imagem (hot-paths de atalhos de teclado no inventário, confirmação de missão, rolagem de listas, seleção múltipla de itens e fila de comandos segurados) e corrige 6 problemas de ciclo de vida de interface e escopo de personagem (acúmulo de avisos de hover na barra rápida, duplicação de componentes de rolagem no modelo 3D, atualização da lista de presets de armas, ativação imediata do zoom na tela de modificação de armas, acúmulo de tarefas vazias no menu de reparo, instanciação duplicada no menu de seguro e filtro de jogador local na corrida), mantendo 100% do objetivo e das funcionalidades originais do mod.

## Comportamento atual

1. **Atalhos de teclado sobre itens no inventário (`P-01`):** A cada quadro da interface, mesmo quando nenhuma tecla foi pressionada, o mod aloca objetos auxiliares na memória para consultar qual item está sob o cursor e verifica 18 atalhos de teclado em sequência.
2. **Atalho de confirmar missão com Enter (`P-02`):** Na tela de missões, o mod busca e aloca referências para janelas secundárias em todos os quadros antes de verificar se a tecla `Enter` foi pressionada.
3. **Rolagem de listas com teclado (`P-03`):** Com o inventário aberto, o mod realiza consultas por reflexão em todos os quadros para descobrir o tipo da tela e se há caixa de texto ativa antes de checar se alguma tecla (`Home`, `End`, `PageUp`, `PageDown`) foi pressionada.
4. **Seleção de todos os itens do mesmo tipo (`P-04`):** Cada item visível na grade (frequentemente 100 a 300 itens simultâneos) avalia individualmente o atalho de teclado em todos os quadros, mesmo sem nenhuma tecla pressionada.
5. **Repetição de recarga segurada em Coop (`P-05`):** Ao segurar a tecla de recarga durante outra animação em partida cooperativa, o mod busca repetidamente os metadados do controlador do jogador a cada quadro sem guardar em cache.
6. **Nomes abreviados na barra de atalho rápido (`B-01`):** Quando um atalho longo é abreviado para `...`, cada atualização da barra adiciona novos ouvintes de passar o mouse sobre os anteriores sem limpá-los, disparando a exibição da dica de tela múltiplas vezes seguidas.
7. **Zoom no modelo 3D do personagem (`B-02`):** Sempre que o modelo 3D do personagem recarrega na tela de inventário/status (ex.: ao trocar de traje), um novo componente de leitura de rolagem do mouse é anexado ao mesmo painel sem reaproveitar o existente.
8. **Alternância de presets padrão de armas (`B-03`):** Ao abrir a tela de presets com a opção de ocultar presets padrão ativada, a rotina de auto-expansão de categorias é disparada duas vezes seguidas; além disso, o vínculo do botão com a configuração não verifica se o componente visual já foi destruído.
9. **Zoom na tela de modificação de arma (`B-04`):** Se o jogo inicia com a opção de zoom de arma desligada e o jogador a ativa pelo menu `F12` com a tela já inicializada, o zoom na tela de modificação continua inoperante até reiniciar o jogo (diferente da tela de edição de preset).
10. **Submenu de reparo (`B-05`):** Cada vez que o usuário abre o submenu de reparo no clique direito, uma nova função vazia anônima é anexada permanentemente ao controlador de reparo da sessão.
11. **Menu de seguro e comando de corrida (`B-06`):** No menu do comerciante, a lista de interações de seguro é instanciada duas vezes seguidas (descartando a primeira). Na fila de comandos segurados em raid, as funções de início e aceleração de corrida não verificam se o personagem que disparou o método é o jogador local, podendo reagir à corrida de bots ou outros jogadores na sessão.

## Comportamento desejado

1. **Curto-circuito por entrada de teclado (`P-01`, `P-02`, `P-03`, `P-04`):** Nos quadros em que nenhuma tecla ou botão do mouse foi pressionado, os verificadores por quadro devem encerrar imediatamente na primeira linha com custo zero de alocação. Quando uma tecla configurada for pressionada, a ação correspondente deve disparar no mesmo quadro, sem qualquer atraso ou mudança de comportamento.
2. **Cache de metadados na recarga segurada (`P-05`):** A referência de leitura do dono do jogador deve ser guardada em cache na primeira consulta por tipo de partida, eliminando buscas repetidas por quadro.
3. **Ciclo de vida limpo de componentes e eventos (`B-01`, `B-02`, `B-04`, `B-05`, `B-06.1`):**
   - Na barra rápida (`B-01`), substituir os ouvintes de mouse existentes em vez de acumulá-los, e limpar os ouvintes antes de remover o componente quando o atalho voltar a ser curto.
   - No modelo 3D (`B-02`) e nas telas de arma (`B-04`), reaproveitar o componente de rolagem caso já exista no objeto, e avaliar a opção de zoom dentro do evento de rolagem para que alterações no `F12` tenham efeito imediato.
   - No reparo (`B-05`), usar uma única instância estática de função vazia sem acumular inscrições repetidas.
   - No menu de seguro (`B-06.1`), instanciar o objeto apenas uma vez.
4. **Estabilidade na árvore de presets (`B-03`):** Executar a auto-expansão de categorias apenas uma vez por abertura da árvore, proteger a leitura de presets nulos e validar se o botão visual ainda existe antes de atualizá-lo.
5. **Isolamento do jogador local na corrida (`B-06.2`):** Garantir que a interceptação de início e aceleração de corrida só atue quando o personagem for o jogador controlado localmente.

## Critérios de aceite

- [ ] Acionar qualquer um dos 18 atalhos de teclado sobre um item no inventário (`I`, `O`, `R`, `T`, `U`, `F`, etc.), `Ctrl+A` para selecionar todos do mesmo tipo, `Home`/`End`/`PageUp`/`PageDown` nas barras de rolagem ou `Enter` na tela de missões executa a ação imediatamente no mesmo quadro, sem alocar objetos auxiliares nos quadros em que nenhuma tecla foi pressionada.
- [ ] Atualizar repetidamente os atalhos da barra rápida (com nomes maiores que 2 caracteres) ou trocar de roupa na tela de personagem não duplica componentes de rolagem nem acumula ouvintes de dica de tela.
- [ ] Habilitar ou desabilitar o zoom de arma pelo menu `F12` aplica o efeito imediatamente tanto na tela de edição de preset quanto na tela de modificação de arma, sem exigir reinício do jogo.
- [ ] Passar o mouse repetidas vezes sobre a opção de reparo no menu de contexto mantém o tamanho da lista de ouvintes do controlador de reparo constante ao longo de toda a sessão.
- [ ] **Fika/multiplayer:** Bots ou outros jogadores correndo na mesma raid (Host, Convidado ou Headless) não interferem nem disparam a fila de comandos de corrida do jogador local; segurar `R` durante outra ação continua enfileirando a recarga do jogador local sem buscas reflexivas repetidas por quadro.
- [ ] **Estado entre raids:** Executar `raid1 → extração/saída → menu → raid2` e encerramentos abruptos (`alt-F4`, morte ou MIA) não retém referências a objetos destruídos da raid anterior nem gera exceções no log ao alternar configurações no menu.

## Corner cases

- [ ] **Atalhos mapeados para botões extras do mouse (`Mouse3`, `Mouse4`):** O curto-circuito de entrada deve considerar tanto teclas do teclado quanto botões do mouse (cobertos nativamente pela detecção de qualquer tecla/botão pressionado no quadro), garantindo que atalhos atribuídos a botões laterais do mouse continuem funcionando.
- [ ] **Troca de atalho longo para atalho curto na barra rápida:** Quando um slot da barra rápida passa de um nome longo (ex.: `MOUSE4` → `...`) para um nome curto (ex.: `4`), os ouvintes de dica de tela devem ser esvaziados antes da destruição do componente para não disparar dica residual durante o mesmo quadro.
- [ ] **Preset de arma órfão ou removido na árvore de builds:** Se um nó da árvore referenciar um identificador ausente no armazenamento de builds, a filtragem de presets padrão não deve lançar erro de referência nula.
- [ ] **Destruição da janela de presets antes de alterar configuração no F12:** Se a janela de abertura de preset já tiver sido destruída quando a opção de exibir presets padrão for alterada no `F12`, o ouvinte não deve tentar acessar o componente visual destruído.

## Fora de escopo

- [ ] Alterações no comportamento de troca de carregadores ou fechamento de janelas de saque (tratados nos fixes específicos dos itens `001`, `002` e `003`).

## Referências

- Diagnóstico estático inicial via `scripts/il-index` (`patches`, `find`, `callees`, `cross`).
- Memória do mod: [`mods/UIFixes/memory/sessions.md`](../../memory/sessions.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Item criado via `/add-backlog-item` e `/create-spec` |
| 2026-10-28 | Revisão `/review-spec` — 0 nomes de classes internas na spec funcional, critérios Fika e entre-raids detalhados e 4 corner cases verificáveis adicionados |
