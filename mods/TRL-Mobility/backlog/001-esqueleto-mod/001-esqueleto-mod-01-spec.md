# 001 — Esqueleto do mod

**Mod:** TRL-Mobility
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

Base do TRL-Mobility, sem nenhuma mecânica de jogo: identidade TRL, carregamento sem efeito no menu, recursos que ligam ao entrar na raid ou no hideout e desligam ao sair, e uma tela de depuração única que mede quanto o mod custa por quadro. Todos os itens seguintes (002 a 009) se apoiam nesta base para cumprir as regras da [reanálise aprovada](../../docs/01-reanalise-corpo-stancesandmobility.md) §5.1: rodar só na raid, reagir a eventos, guardar o que já buscou e caber em 0,05 ms por quadro (D6).

## Comportamento atual

- O TRL-Mobility não existe. As mecânicas de corpo estão no TRL-StancesAndMobility.
- No StancesAndMobility, a rotina principal roda a cada quadro também no menu, sem conferir se há raid; o item 024 dele mediu 0,50 ms por quadro só nessa rotina.
- As três telas de depuração dele (limite de velocidade, stamina, rastejar rápido) ficam ativas o tempo todo, mesmo com a chave desligada.
- Vários patches dele procuram o jogador local de novo a cada chamada, várias vezes por quadro.
- Uma chave de configuração com `=` no nome já derrubou o carregamento inteiro dele (registro em `mods/TRL-StancesAndMobility/memory/sessions.md`).

## Comportamento desejado

- **Identidade TRL** (skill `trl-mod-publishing` §4): nome `TRL-Mobility`, identificador `com.trl.mobility`, pasta `BepInEx/plugins/TRL-Mobility/`, configuração `com.trl.mobility.cfg`, versão inicial `0.1.0`, igual em todos os lugares que a declaram.
- **Sessão de jogo** = raid ou hideout: o mod funciona nas duas ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D9). Daqui em diante, "raid" nesta spec vale também para o hideout.
- **Fora da sessão de jogo** (menu, telas de carregamento), o mod só escuta o início e o fim da sessão. Nenhum recurso dele roda.
- **No início da raid**, o mod guarda a referência ao jogador local e os valores de configuração em uso, e liga só os recursos que estão ativos no F12.
- **No fim da raid** (sair, morrer, MIA, sair pelo menu, fim da sessão FIKA, sair do hideout), o mod desliga todos os recursos e descarta tudo o que guardou.
- **Mudança no F12 durante a raid** liga ou desliga o recurso na hora; mudança fora da raid fica guardada e vale na próxima raid.
- **Chave geral "Enable Mod (Global)"** no topo do F12 ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D12), acima da chave de cada mecânica. Desligada, desliga de uma vez todas as mecânicas do próprio personagem, mesmo as que estão ligadas individualmente; religada, volta ao que cada chave individual indica. O que serve para ver os outros jogadores usarem as mecânicas continua ligado.
- **Isolamento de falhas:** um recurso que falha ao ligar registra um aviso único no log e não impede os demais.
- **Tela de depuração única**, desligada por padrão. Ligada, mostra para cada recurso o custo médio e o pico em ms por quadro, o total do mod e a meta de 0,05 ms. Desligada, não existe na cena e não desenha nada.
- **Independência entre mods:** carrega e funciona sem TRL-StancesAndMobility, TRL-WeaponHandling e BodyCamera, e no solo sem FIKA. No FIKA, o mod é obrigatório para todos na raid (D10), mas cada mecânica é opcional por jogador.

## Critérios de aceite

- [ ] Com só o TRL-Mobility instalado (sem outros mods TRL), o jogo inicia, o F12 mostra a seção do TRL-Mobility na versão 0.1.0 e o arquivo `com.trl.mobility.cfg` é criado em `BepInEx/config/`.
- [ ] No menu, o log do mod informa 0 recursos ligados; ao entrar na raid ou no hideout, informa quais recursos ligou; ao sair, volta a informar 0. Confirmado no menu, no hideout, numa raid e no menu depois de cada um.
- [ ] Com a tela de depuração ligada em raid e no hideout, ela mostra custo médio e pico por recurso e o total em ms por quadro; com ela desligada, nada aparece na tela e ela não consta como objeto ativo da cena.
- [ ] Desligar um recurso no F12 no meio da raid faz o log informar o desligamento no mesmo instante; religar informa o religamento.
- [ ] Desligar a chave geral no meio da raid faz o log informar que todas as mecânicas do próprio personagem foram desligadas, mesmo com as chaves individuais ligadas; religar volta exatamente às mecânicas cujas chaves individuais estão ligadas. Num FIKA com dois jogadores, quem desligou a chave geral continua vendo o outro usar as mecânicas (verificável a partir do primeiro item com mecânica visível para os outros).
- [ ] Um recurso preparado para falhar ao ligar (teste de desenvolvimento) gera um único aviso no log, e os outros recursos ligam normalmente.
- [ ] **Fika/multiplayer:** o TRL-Mobility consta na lista de mods obrigatórios do FIKA ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D10): raid FIKA com host/headless e todos os jogadores com o mod roda sem erro no log de nenhum lado, inclusive com um jogador de mecânicas todas desligadas no F12. O esqueleto ainda não registra nem envia pacote de rede (o primeiro pacote vem no item 005).
- [ ] **Estado entre raids:** raid 1 → sair → raid 2 começa com 0 recursos ligados antes do início e nenhum valor guardado da raid 1 (log de início mostra o jogador novo). Repetir terminando a raid 1 por morte, por MIA e saindo pelo menu, e com hideout → raid e raid → hideout. Alt-F4 encerra o processo e não deixa estado para trás.

## Corner cases

- [ ] O início da raid chega antes de o jogador local existir (ex.: entrada tardia no FIKA): o mod espera o jogador existir antes de ligar recursos e não age sobre referência vazia.
- [ ] A raid termina de forma abrupta (desconexão do host, raid encerrada pelo servidor): o desligamento acontece mesmo assim, pelo fim do mundo da raid.
- [ ] Primeiro boot sem `com.trl.mobility.cfg`, ou com o arquivo corrompido: o carregamento não aborta; os valores padrão são usados e o arquivo é recriado.
- [ ] TRL-StancesAndMobility instalado junto: o esqueleto não muda nenhuma mecânica de jogo, então não há conflito; os dois carregam sem erro.
- [ ] Headless do FIKA (sem tela): o mod carrega; a tela de depuração não tenta desenhar.
- [ ] No hideout o jogador local é de outro tipo que na raid e não há bots nem FIKA: os recursos ligam para ele do mesmo jeito, e os que dependem de bots ou de rede ficam sem efeito, sem erro.
- [ ] Ligar e desligar a tela de depuração várias vezes seguidas na mesma raid não cria telas duplicadas nem deixa medição presa.

## Fora de escopo

- [ ] Qualquer mecânica de jogo (itens 002 a 009).

## Referências

- [Reanálise das partes de corpo do StancesAndMobility](../../docs/01-reanalise-corpo-stancesandmobility.md) — §5.1 regras 1 a 9, §5.4, D6.
- `mods/BodyCamera/modded-V2/Plugin.cs` — modelo de recursos que ligam e desligam conforme raid e F12 (`SyncPatches`).
- `.claude/skills/trl-mod-publishing/SKILL.md` §4 — identidade TRL.
- `mods/TRL-StancesAndMobility/backlog/024-custo-fixo-stancemanager-update/` — medição de 0,50 ms por quadro.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado via `/add-backlog-item` |
| 2026-12-14 | Spec funcional criada via `/create-spec` |
| 2026-12-14 | Hideout passa a contar como sessão de jogo (D9) |
| 2026-12-14 | FIKA: mod obrigatório para todos na raid (D10) |
| 2026-12-14 | Chave geral "TRL-Mobility ligado" (D12) |
| 2026-12-14 | Chave geral renomeada para "Enable Mod (Global)" (D12) |
