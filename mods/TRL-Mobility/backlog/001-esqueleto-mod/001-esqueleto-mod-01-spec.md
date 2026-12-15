# 001 — Esqueleto do mod

**Mod:** TRL-Mobility
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

Base do TRL-Mobility, sem nenhuma mecânica de jogo: identidade TRL, carregamento sem efeito no menu, recursos que ligam ao entrar na raid ou no hideout e desligam ao sair, chave geral no F12 e uma tela de depuração única que mede quanto o mod custa por quadro. Todos os itens seguintes (002 a 009) se apoiam nesta base para cumprir as regras da [reanálise aprovada](../../docs/01-reanalise-corpo-stancesandmobility.md) §5.1: rodar só na sessão de jogo (raid ou hideout), reagir a eventos, guardar o que já buscou e caber em 0,05 ms por quadro (D6).

## Comportamento atual

- O TRL-Mobility não existe. As mecânicas de corpo estão no TRL-StancesAndMobility.
- No StancesAndMobility, a rotina principal roda a cada quadro também no menu, sem conferir se há raid; o item 024 dele mediu 0,50 ms por quadro só nessa rotina.
- As três telas de depuração dele (limite de velocidade, stamina, rastejar rápido) ficam ativas o tempo todo, mesmo com a chave desligada.
- Vários patches dele procuram o jogador local de novo a cada chamada, várias vezes por quadro.
- Uma chave de configuração com `=` no nome já derrubou o carregamento inteiro dele (registro em `mods/TRL-StancesAndMobility/memory/sessions.md`). Na v2.3.0 ele passou a ler toda a configuração **antes** de ligar qualquer patch, para que uma configuração quebrada deixe o jogo vanilla em vez de patches ligados sem configuração (mesmo arquivo).

## Comportamento desejado

- **Identidade TRL** (skill `trl-mod-publishing` §4): nome `TRL-Mobility`, identificador `com.trl.mobility`, pasta `BepInEx/plugins/TRL-Mobility/`, configuração `com.trl.mobility.cfg`, versão inicial `0.1.0` no F12 e nas propriedades do arquivo da DLL.
- **Sessão de jogo** = raid ou hideout: o mod funciona nas duas ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D9). Daqui em diante, "raid" nesta spec vale também para o hideout.
- **Fora da sessão de jogo** (menu, telas de carregamento), o mod só escuta o início e o fim da sessão. Nenhum recurso dele roda.
- **No início da raid**, o mod guarda a referência ao jogador local e os valores de configuração em uso, e liga só os recursos que estão ativos no F12.
- **No fim da raid** (sair, morrer, MIA, sair pelo menu, fim da sessão FIKA, sair do hideout), o mod desliga todos os recursos e descarta tudo o que guardou. O desligamento acontece **uma vez só**, mesmo que o jogo sinalize o fim mais de uma vez.
- **Mudança no F12 durante a raid** liga ou desliga o recurso na hora; mudança fora da raid fica guardada e vale na próxima raid.
- **Chaves do F12 deste item** (nomes em inglês, como o resto do F12):
  - **"Enable Mod (Global)"** no topo ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D12), acima da chave de cada mecânica, **ligada por padrão**. Desligada, desliga de uma vez todas as mecânicas do próprio personagem, mesmo as que estão ligadas individualmente; religada, volta ao que cada chave individual indica **naquele momento** (inclusive mudanças feitas enquanto ela estava desligada). O que serve para ver os outros jogadores usarem as mecânicas continua ligado.
  - **Chave da tela de depuração "Debug Overlay"**, desligada por padrão, independente da chave geral (serve para conferir que o mod desligado custa zero). Nome: **"Debug Overlay"** (Guilherme, 2026-12-14 21:54, por voz na sessão BodyCamera: "Sim").
- **Isolamento de falhas:** um recurso que falha ao ligar registra um aviso único no log e não impede os demais.
- **Configuração quebrada no boot:** se a leitura da configuração falhar, o mod não liga nenhum recurso em nenhuma raid, registra um aviso no log e o jogo segue vanilla.
- **Tela de depuração única.** Ligada, mostra para cada recurso o custo médio e o pico em ms por quadro, o total do mod e a meta de 0,05 ms. O custo de desenhar a própria tela não entra no total. Desligada, a tela não existe e **o mod não mede nada** (medir também custa).
- **Independência entre mods:** carrega e funciona sem TRL-StancesAndMobility, TRL-WeaponHandling e BodyCamera, e no solo sem FIKA. No FIKA, o mod é obrigatório para todos na raid (D10), mas cada mecânica é opcional por jogador.
- **Documentação do F12:** toda chave criada neste item consta em `mods/TRL-Mobility/PROPRIEDADES.md` com padrão, unidade e efeito (regra do `AGENTS.md`).

## Critérios de aceite

- [ ] Com só o TRL-Mobility instalado (sem outros mods TRL), o jogo inicia, o F12 mostra a seção do TRL-Mobility na versão 0.1.0, as propriedades do arquivo da DLL mostram 0.1.0 e o arquivo `com.trl.mobility.cfg` é criado em `BepInEx/config/`.
- [ ] O F12 mostra "Enable Mod (Global)" como primeira chave do mod, ligada, e a chave da tela de depuração, desligada.
- [ ] No menu, o log do mod informa 0 recursos ligados; ao entrar na raid ou no hideout, informa quais recursos ligou; ao sair, volta a informar 0. Confirmado no menu, no hideout, numa raid e no menu depois de cada um.
- [ ] Ligar a tela de depuração em raid e no hideout faz o log informar que ela foi criada e ela mostra custo médio, pico por recurso e o total em ms por quadro; desligar faz o log informar que ela foi removida e nada aparece na tela. Com só o esqueleto (sem mecânicas), o total mostrado fica abaixo de 0,05 ms.
- [ ] Desligar um recurso no F12 no meio da raid faz o log informar o desligamento no mesmo instante; religar informa o religamento.
- [ ] Desligar a chave geral no meio da raid faz o log informar que todas as mecânicas do próprio personagem foram desligadas, mesmo com as chaves individuais ligadas; religar volta exatamente às mecânicas cujas chaves individuais estão ligadas naquele momento. Num FIKA com dois jogadores, quem desligou a chave geral continua vendo o outro usar as mecânicas (verificável a partir do primeiro item com mecânica visível para os outros).
- [ ] Um recurso preparado para falhar ao ligar (teste de desenvolvimento) gera um único aviso no log, e os outros recursos ligam normalmente.
- [ ] `mods/TRL-Mobility/PROPRIEDADES.md` existe e descreve as duas chaves deste item.
- [ ] **Fika/multiplayer:** o TRL-Mobility consta na lista de mods obrigatórios do FIKA ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D10): raid FIKA com host/headless e todos os jogadores com o mod roda sem erro no log de nenhum lado, inclusive com um jogador de chave geral desligada. O esqueleto ainda não registra nem envia pacote de rede (o primeiro pacote vem no item 005). Configuração do teste ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D10): `com.trl.mobility` em `client.mods.required` do servidor FIKA e os outros mods de cliente do grupo em `client.mods.optional`, todos com as mesmas DLLs. Um jogador sem o TRL-Mobility, ou com outra DLL dele, é recusado pelo FIKA no boot.
- [ ] **Estado entre raids:** raid 1 → sair → raid 2 começa com 0 recursos ligados antes do início e nenhum valor guardado da raid 1 (log de início mostra o jogador novo). Repetir terminando a raid 1 por morte, por MIA e saindo pelo menu, e com hideout → raid e raid → hideout. Alt-F4 encerra o processo e não deixa estado para trás.

## Corner cases

- [ ] O início da raid chega antes de o jogador local existir (ex.: entrada tardia no FIKA): o mod espera o jogador existir antes de ligar recursos e não age sobre referência vazia.
- [ ] A raid termina de forma abrupta (desconexão do host, raid encerrada pelo servidor): o desligamento acontece mesmo assim, pelo fim do mundo da raid.
- [ ] O jogo sinaliza o fim da raid duas vezes (por caminhos diferentes, conforme o tipo de saída): o segundo sinal não faz nada e não gera erro.
- [ ] A raid é cancelada durante o carregamento (o fim chega sem ter havido início): nada a desligar, nenhum erro.
- [ ] Primeiro boot sem `com.trl.mobility.cfg`: o carregamento não aborta; os valores padrão são usados e o arquivo é criado.
- [ ] `com.trl.mobility.cfg` com valor inválido ou corrompido: o valor afetado volta ao padrão; se a leitura da configuração inteira falhar, vale a regra "configuração quebrada no boot" (jogo vanilla, aviso no log).
- [ ] Chaves individuais mudadas enquanto a chave geral está desligada: nada liga até a chave geral voltar; ao voltar, valem os valores atuais.
- [ ] Mudança no F12 durante a tela de carregamento (entre o menu e o início da raid): vale no início da raid.
- [ ] TRL-StancesAndMobility instalado junto: o esqueleto não muda nenhuma mecânica de jogo, então não há conflito; os dois carregam sem erro.
- [ ] Headless do FIKA (sem tela): o mod carrega; a tela de depuração não tenta desenhar. A chave geral do headless vale só para o que o headless simula (bots), nunca para o personagem de um jogador.
- [ ] No hideout o jogador local é de outro tipo que na raid e não há bots nem FIKA: os recursos ligam para ele do mesmo jeito, e os que dependem de bots ou de rede ficam sem efeito, sem erro.
- [ ] Ligar e desligar a tela de depuração várias vezes seguidas na mesma raid não cria telas duplicadas nem deixa medição presa.

<!-- review: para a spec técnica — a skill spt-mod-best-practices §2 diz para NÃO registrar/remover patches por raid (manter ligados e conferir o contexto), enquanto a reanálise §5.1 regra 1 manda ligar no início e desligar no fim, como o SyncPatches do BodyCamera. Decidir na spec técnica com o custo medido das duas formas; o comportamento funcional desta spec vale para as duas. -->

## Fora de escopo

- [ ] Qualquer mecânica de jogo (itens 002 a 009).
- [ ] A definir

## Referências

- [Reanálise das partes de corpo do StancesAndMobility](../../docs/01-reanalise-corpo-stancesandmobility.md) — §5.1 regras 1 a 9, §5.4, D6, D9, D10, D12.
- `mods/BodyCamera/modded-V2/Plugin.cs` — modelo de recursos que ligam e desligam conforme raid e F12 (`SyncPatches`).
- `.claude/skills/trl-mod-publishing/SKILL.md` §4 — identidade TRL.
- `.claude/skills/spt-mod-best-practices/SKILL.md` §2 — ciclo de raid, fim sinalizado mais de uma vez, hideout.
- `mods/TRL-StancesAndMobility/backlog/024-custo-fixo-stancemanager-update/` — medição de 0,50 ms por quadro.
- `mods/TRL-StancesAndMobility/memory/sessions.md` — `=` em chave derruba o carregamento; ordem "configuração antes dos patches" (v2.3.0).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado via `/add-backlog-item` |
| 2026-12-14 | Spec funcional criada via `/create-spec` |
| 2026-12-14 | Hideout passa a contar como sessão de jogo (D9) |
| 2026-12-14 | FIKA: mod obrigatório para todos na raid (D10) |
| 2026-12-14 | Chave geral "TRL-Mobility ligado" (D12) |
| 2026-12-14 | Chave geral renomeada para "Enable Mod (Global)" (D12) |
| 2026-12-14 | Revisão `/review-spec` — 6 gaps + 5 corner cases corrigidos; 2 marcações `review` |
| 2026-12-14 | Chave da tela de depuração: "Debug Overlay" |
| 2026-12-14 | FIKA: obrigatoriedade pela lista `required`/`optional` do servidor (D10) |
