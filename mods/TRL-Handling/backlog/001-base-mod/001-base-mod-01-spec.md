# 001 — Base do mod

**Mod:** TRL-Handling
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

Base do TRL-Handling, ainda sem mecânica de jogo. O item cobre:
- a identidade TRL;
- o carregamento sem efeito no menu;
- recursos que ligam ao entrar na raid ou no hideout e desligam ao sair;
- o estado da sessão guardado num lugar só e descartado inteiro no fim;
- um cronômetro de custo por quadro;
- a lista de ajustes no F12 do TRL-StancesAndMobility que desligam a parte de arma dele.

Todos os itens seguintes (H-002 em diante) se apoiam nesta base para cumprir as regras da [reanálise](../../docs/01-reanalise-e-arquitetura.md) §5.1. As regras são: rodar só na raid e no hideout, reagir a eventos, guardar o que já buscou e caber em 0,05 ms por quadro para a pose, sem alocar memória nova a cada quadro (D-12).

## Comportamento atual

- O TRL-Handling não existe. A parte de arma (postura, movimento, mira, stamina de braço, Manual Chambering) está no TRL-StancesAndMobility.
- O StancesAndMobility liga 78 patches no carregamento do jogo, sem conferir se há raid (reanálise PL-03). A rotina principal dele roda a cada quadro também no menu (PL-04); o item 024 dele mediu 0,50 ms por quadro só nessa rotina.
- As cinco telas dele (oxigênio e quatro de depuração) ficam presentes o tempo todo, inclusive no menu (PL-13).
- O estado da raid dele está espalhado em cerca de 25 valores em 6 lugares, zerados um a um no fim da raid (ST-05).
- Uma chave de configuração com `=` no nome já derrubou o carregamento inteiro dele (incidente de 12/07/2026, PL-01). Depois disso, ele registra a config antes dos patches e, se a config falhar, fica inerte.
- A parte de arma dele só se desliga pelo F12 dele, sem lista definida (reanálise §5.4).

## Comportamento desejado

- **Identidade TRL** (skill `trl-mod-publishing` §4): nome `TRL-Handling`, identificador `com.trl.handling`, pasta `BepInEx/plugins/TRL-Handling/`, configuração `com.trl.handling.cfg`, versão inicial `0.1.0`, igual em todos os lugares que a declaram.
- **Sessão de jogo** = raid ou hideout (reanálise §5.1 item 1). Daqui em diante, "raid" nesta spec vale também para o hideout.
- **Fora da sessão de jogo** (menu, telas de carregamento), o mod só escuta o início e o fim da sessão. Nenhum recurso dele roda, nada é desenhado e nada é lido a cada quadro.
- **Configuração primeiro:** o mod registra a configuração antes de qualquer outro passo. Se a configuração falhar, o mod fica inerte, com um aviso claro no log, e não derruba o jogo.
- **No início da raid**, o mod cria o estado da sessão num lugar só: a referência ao jogador local e os valores de configuração em uso. Depois liga só os recursos ativos no F12.
- **No fim da raid**, o mod desliga todos os recursos e descarta o estado da sessão inteiro. Vale para todos os jeitos de terminar: sair, morrer, MIA, sair pelo menu, fim da sessão FIKA, sair do hideout.
- **Mudança no F12 durante a raid** liga ou desliga o recurso na hora. Mudança feita fora da raid fica guardada e vale na próxima.
- **Recursos desta base:** só o cronômetro de custo. Para conferir o ligar, o desligar e a falha isolada, há um recurso de teste que só existe na build de desenvolvimento e não aparece no F12 da build publicada. As mecânicas dos itens seguintes entram como recursos novos sobre esta base.
- **Isolamento de falhas:** um recurso que falha ao ligar registra um aviso no log e não impede os demais. Erros repetidos são registrados com limite de repetição, para não inundar o log.
- **Cronômetro de custo**, desligado por padrão. Ligado, mostra numa tela, para cada recurso, o custo médio e o pico em ms por quadro, o total do mod e a meta de 0,05 ms. Desligado, a tela não existe na cena e não desenha nada.
- **Convivência com o TRL-StancesAndMobility** (D-3, decidida): o item entrega um guia com a lista exata de ajustes no F12 do StancesAndMobility que desligam a parte de arma dele, sem mexer no código dele. A lista é separada pela parte que o Handling vai assumir (postura, movimento, mira), porque a troca é gradual. A stamina de braço fica fora: não tem chave no F12 dele e vai precisar de uma chave nova no código, com autorização, no H-025.
- **Interruptor geral** (decidido pelo Guilherme em 14/12/2026, 21:35: "O geral também"): o F12 tem a chave `Enable Mod (Global)` (nome pedido às 21:37 de 14/12/2026; mesmo nome no TRL-Mobility), além da chave de cada mecânica. Desligada, nenhuma mecânica age no próprio personagem; o jogador continua vendo os outros usarem as mecânicas (a parte de "ver os outros" não depende dela). Ligada, vale a chave de cada mecânica. Mudar a chave no meio da raid liga ou desliga na hora, como qualquer recurso.
- **Independência entre mods:** carrega e funciona sem TRL-StancesAndMobility, TRL-Mobility, CustomClasses e BodyCamera, e no solo sem FIKA. No FIKA o mod é obrigatório para todos na raid (reanálise §5.1 item 7). Cada mecânica é opcional por jogador; esta base ainda não tem mecânica.

## Critérios de aceite

- [ ] Com só o TRL-Handling instalado (sem outros mods TRL), o jogo inicia, o F12 mostra a seção do TRL-Handling na versão 0.1.0 e o arquivo `com.trl.handling.cfg` é criado em `BepInEx/config/`.
- [ ] No menu, o log do mod informa 0 recursos ligados. Ao entrar na raid ou no hideout, informa quais recursos ligou; ao sair, volta a informar 0. Conferir no menu, no hideout, numa raid e no menu depois de cada um.
- [ ] Com o cronômetro ligado em raid e no hideout, a tela mostra o custo médio e o pico por recurso e o total em ms por quadro. Com ele desligado, nada aparece e a tela não consta como objeto ativo da cena.
- [ ] Desligar um recurso no F12 no meio da raid faz o log informar o desligamento no mesmo instante; religar informa o religamento.
- [ ] Um recurso preparado para falhar ao ligar (teste de desenvolvimento) gera um aviso no log, e os outros recursos ligam normalmente.
- [ ] Com a chave geral desligada no meio da raid, o log informa que todos os recursos de mecânica do próprio personagem desligaram; religada, voltam os que estão ligados na chave própria. Nesta base, o recurso de teste da build de desenvolvimento serve para conferir.
- [ ] Uma configuração que falha ao registrar (teste de desenvolvimento, por exemplo uma chave com `=` no nome) deixa o mod inerte: o jogo inicia, o log mostra um aviso claro de que o TRL-Handling não ligou, e nenhum recurso liga na raid.
- [ ] O guia de convivência fica em `mods/TRL-Handling/docs/02-convivencia-stancesandmobility.md` e lista as chaves do F12 do StancesAndMobility e os valores de cada uma. Com os ajustes de uma parte aplicados (por exemplo, postura), o comportamento dessa parte com o StancesAndMobility instalado fica igual ao do jogo sem ele. Conferido em raid pelo Guilherme.
- [ ] **Fika/multiplayer:** o TRL-Handling consta na lista de mods obrigatórios do FIKA (reanálise §5.1 item 7). Com o TRL-Handling em `Required` e os demais mods do grupo em `Optional` na config do servidor FIKA (decisão de 14/12/2026), um jogador sem o TRL-Handling, ou com uma DLL diferente, é recusado **no boot do jogo**, com a tela de erro de instalação do FIKA. Uma raid FIKA com host ou headless e todos os jogadores com o mod roda sem erro no log de nenhum lado, inclusive com um jogador que desligou no F12 tudo o que for desligável. Esta base ainda não registra nem envia pacote de rede; o primeiro pacote vem no H-007.
- [ ] **Estado entre raids:** raid 1 → sair → raid 2 começa com 0 recursos ligados antes do início e nenhum valor guardado da raid 1 (o log de início mostra o jogador novo). Repetir terminando a raid 1 por morte, por MIA e saindo pelo menu, e com hideout → raid e raid → hideout. Alt-F4 encerra o processo e não deixa estado para trás.

## Corner cases

- [ ] O início da raid chega antes de o jogador local existir (por exemplo, entrada tardia no FIKA): o mod espera o jogador existir antes de ligar recursos e não age sobre referência vazia.
- [ ] A raid termina de forma abrupta (desconexão do host, raid encerrada pelo servidor): o desligamento acontece mesmo assim, pelo fim do mundo da raid.
- [ ] Primeiro boot sem `com.trl.handling.cfg`, ou com o arquivo corrompido: o carregamento não aborta; os valores padrão são usados e o arquivo é recriado.
- [ ] TRL-StancesAndMobility instalado junto, sem os ajustes de convivência: a base não muda nenhuma mecânica de jogo, então não há conflito; os dois carregam sem erro.
- [ ] TRL-Mobility instalado junto: os dois carregam e ligam os próprios recursos sem depender um do outro.
- [ ] Headless do FIKA (sem tela): o mod carrega e a tela do cronômetro não tenta desenhar.
- [ ] No hideout não há bots nem FIKA, e o jogador local pode ser de outro tipo que na raid: os recursos ligam para ele do mesmo jeito, e os que dependem de bots ou de rede ficam sem efeito, sem erro.
- [ ] No headless do FIKA não há jogador humano local: o mod inicia a sessão sem jogador local, não liga recursos que dependem dele e não registra erro.
- [ ] O jogador local morre e a raid continua (no FIKA, assistindo os amigos até o fim): os recursos seguem ligados até o fim da sessão, mas não agem sobre o personagem morto.
- [ ] Mudança no F12 entre o início da sessão e o momento em que o jogador local passa a existir: vale a configuração do momento em que os recursos ligam, sem ligar o mesmo recurso duas vezes.
- [ ] Ligar e desligar o cronômetro várias vezes seguidas na mesma raid não cria telas duplicadas nem deixa medição presa.
- [ ] Entrar no hideout direto do menu, sair para o menu e entrar na raid em seguida: cada sessão liga e desliga os recursos uma vez, sem sobra da anterior.

## Fora de escopo

- [ ] Qualquer mecânica de jogo (postura, pose, curvas, rede, stamina de braço, checagens, Manual Chambering): itens H-002 em diante.
- [ ] Chave nova no código do TRL-StancesAndMobility (fica para o H-025, com autorização).
- [ ] Ponto público para o CustomClasses (vem com o H-002, junto com a postura).

## Referências

- [Reanálise e arquitetura do TRL-Handling](../../docs/01-reanalise-e-arquitetura.md): §4.2 (PL-01, 02, 03, 04, 08, 11, 13), §5.1 itens 1, 5 e 7, §5.4, D-3 e D-12.
- [Spec 001 do TRL-Mobility](../../../TRL-Mobility/backlog/001-esqueleto-mod/001-esqueleto-mod-01-spec.md): mesma base do outro mod, para manter os dois iguais na forma.
- `mods/BodyCamera/modded-V2/Plugin.cs`: modelo de recursos que ligam e desligam conforme a raid e o F12 (`SyncPatches`).
- `.claude/skills/trl-mod-publishing/SKILL.md` §4: identidade TRL.
- `mods/TRL-StancesAndMobility/backlog/024-custo-fixo-stancemanager-update/`: medição de 0,50 ms por quadro.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado via `/add-backlog-item` |
| 2026-12-14 | Spec funcional criada via `/create-spec` |
| 2026-12-14 | Revisão `/review-spec` — 4 gaps + 3 corner cases corrigidos; 1 decisão marcada (interruptor geral) |
| 2026-12-14 | Interruptor geral decidido: chave geral + chave por mecânica |
| 2026-12-14 | Chave geral renomeada para `Enable Mod (Global)` |
| 2026-12-14 | Recusa do FIKA é no boot (lista Required/Optional, PA-01-01) |
