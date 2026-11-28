# 005 — Prevenção de race condition na inicialização do Hideout

**Mod:** UIFixes  
**Fork:** `modded-V2`  
**Status:** Backlog  
**Criado:** 2026-10-28  

## Visão geral

Prevenção de falha por condição de corrida (*race condition*) durante a inicialização do jogo quando o esconderijo (*Hideout*) ainda está carregando seus modelos de área assincronamente em segundo plano e o menu principal tenta sincronizar controladores prematuramente. Evita o erro de referência nula (`NullReferenceException`) capturado no callback assíncrono do UIFixes e garante que o jogo inicialize com estabilidade mesmo sob alta concorrência de CPU ou I/O (multitarefa com navegadores, vídeos ou compilação).

## Comportamento atual

Ao iniciar o jogo em um ambiente sob carga de multitarefa (como vídeos em *picture-in-picture*, abas de navegador ativas ou ferramentas de edição de código em segundo plano), a tarefa assíncrona responsável por buscar e processar as definições de áreas do esconderijo sofre atrasos de agendamento de threads de alguns milissegundos.

A thread principal do jogo prossegue com a inicialização do Menu Principal e dispara a vinculação do controlador de inventário com o esconderijo. Durante essa vinculação, o jogo tenta ler a lista de modelos de área antes que ela tenha sido instanciada, disparando uma exceção de referência nula (`NullReferenceException`). Como o patch de atalhos rápidos do UIFixes aguarda assincronamente a conclusão do menu principal, a falha do método nativo é propagada e capturada no seu callback de erro, resultando em travamento do menu, tela preta ou falha na inicialização do cliente.

## Comportamento desejado

A sincronização entre o menu principal e o controlador do esconderijo deve ser resiliente a carregamentos assíncronos pendentes. Caso o menu tente iterar sobre os modelos de área enquanto a lista ainda estiver nula/não inicializada, a operação prematura deve ser interceptada com segurança ou aguardar a resolução dos dados, sem lançar exceções não tratadas e permitindo que o menu principal conclua sua inicialização normalmente. Quando o carregamento do esconderijo finalizar, todas as áreas e funcionalidades devem estar íntegras e os atalhos do UIFixes devem se registrar sem registrar erros no console.

## Critérios de aceite

- [ ] O jogo inicializa e alcança o menu principal com sucesso mesmo quando o computador está executando outras tarefas concorrentes que geram disputa de CPU/disco.
- [ ] O console não registra nenhum erro de `NullReferenceException` capturado por `InitQuickBindsPatch` ou pela rotina de inicialização do esconderijo durante o carregamento do jogo.
- [ ] O acesso posterior ao Esconderijo exibe todas as estações, níveis de aprimoramento e receitas normalmente, sem inconsistências visuais ou perda de dados.
- [ ] Os atalhos rápidos de teclado gerenciados pelo UIFixes registram-se e operam normalmente assim que o menu principal é carregado.
- [ ] **Fika/multiplayer:** N/A: A inicialização do esconderijo e do menu principal ocorre localmente no cliente antes de qualquer sessão de raid multiplayer ou sincronização de rede com outros jogadores.
- [ ] **Estado entre raids:** A proteção atua durante a inicialização do jogo e permanece válida em transições pós-raid (retorno ao menu após extração, morte ou desconexão forçada), prevenindo falhas de ciclo de vida.

## Corner cases

- [ ] **Atraso extremo de resposta (latência de I/O):** Se o carregamento das áreas demorar vários segundos para retornar da persistência/servidor, o menu principal não deve travar nem abortar o loop da interface.
- [ ] **Sincronizações repetidas ou reentrantes:** Se o menu principal tentar vincular o inventário mais de uma vez durante o processo de boot, a proteção não deve instanciar ouvintes duplicados nem gerar efeitos colaterais.
- [ ] **Navegação imediata para o Esconderijo:** Se o jogador clicar imediatamente no botão do Esconderijo assim que os botões do menu aparecerem, a interface deve aguardar a carga terminar graciosamente em vez de falhar.
- [ ] **Desconexão ou cancelamento antecipado:** Se o jogo for encerrado antes de o Esconderijo concluir o carregamento, inscrições de eventos pendentes não devem gerar vazamento de memória (*leak*).

## Fora de escopo

- [ ] Modificar o servidor SPT ou a estrutura de schemas das áreas do esconderijo.
- [ ] Alterar o layout visual, animações ou lógica de crafts internos das estações do esconderijo.

## Referências

- Relato de log do usuário: `NullReferenceException at HideoutClass.method_13 () [0x000c8] ... at MainMenuControllerClass.method_5 ()` capturado em `UIFixes.TacticalBindsPatches+InitQuickBindsPatch.Postfix`.
- Análise de concorrência em `EFT.TarkovApplication.InitHideout` vs `MainMenuControllerClass.method_5`.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Item criado e especificação funcional elaborada via `/add-backlog-item` e `/create-spec` |
| 2026-10-28 | Revisão `/review-spec` — refinamento de corner cases de ciclo de vida e confirmação de critérios de aceite |
