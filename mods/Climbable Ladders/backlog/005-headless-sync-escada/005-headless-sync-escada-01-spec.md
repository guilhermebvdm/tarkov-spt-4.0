# 005 — headless-sync-escada

**Mod:** Climbable Ladders
**Status:** Backlog
**Criado:** 2026-10-28

## Visão geral

Num servidor headless ninguém vê a tela, então o headless não precisa desenhar nem calcular o corpo procedural (mãos e pés nos degraus) de quem sobe uma escada. Mas o headless é o host da partida: ele recebe os avisos de escada de cada jogador e os repassa aos outros. Esse repasse e o aviso de entrar/sair/ângulo da barra têm que continuar funcionando exatamente como hoje, para que **todos os jogadores vejam a animação de subir escada de quem a usa**. Este item faz duas coisas: (1) o headless deixa de gastar CPU com o corpo procedural de escalador remoto, sem tocar no repasse; (2) audita a estrutura da nossa classe de sincronização de escada (não existe no mod original) contra o headless e contra o guia de pacotes do FIKA, e registra o que precisa ser corrigido.

## Comportamento atual

- Quem sobe a escada envia ao host os avisos de **entrar**, **sair** e **ângulo da barra**, marcados para repasse a todos os outros jogadores. O host (inclusive o headless) repassa esses avisos aos demais clientes e também os processa localmente (`FikaServer.OnNetworkReceive`).
- Em todo cliente e no host, cada aviso de **entrar** cria o corpo procedural do escalador remoto; ele atualiza a cada frame até o aviso de **sair**.
- No headless isso também acontece, apesar de ninguém ver. O código do mod não consulta se está rodando como headless.
- O estado "quem está em qual escada" só é enviado nas bordas (entrar/sair): quem entra na raid depois não recebe o estado de quem já está na escada (item 001 do backlog).
- Os pacotes de escada são structs simples, sem o envelope de comprimento nem o marcador de validade que o guia de pacotes do FIKA pede.

## Comportamento desejado

- No headless, o aviso de **entrar** de um escalador remoto não cria o corpo procedural nem nenhum cálculo por frame para ele. Nada no headless é visual.
- O repasse dos avisos aos outros jogadores continua idêntico: quem usa a escada continua sendo visto subindo por todos os outros jogadores, com e sem headless.
- O headless continua sabendo **quem está em qual escada** (estado mantido sem custo visual), para que esse dado possa servir ao item 001 (entrada tardia na raid).
- A auditoria da classe de sincronização de escada produz uma lista de achados classificados (bloqueador, importante, menor) contra: o guia de pacotes do FIKA (envelope, leitura segura, marcador de validade, registro por instância do gerenciador, nenhum cancelamento de registro), o comportamento com headless e a entrada tardia. Cada achado vira correção neste item ou item novo, decidido na spec técnica.

## Critérios de aceite

- [ ] Com um headless na raid, o jogador A sobe uma escada e o jogador B vê A subindo (corpo procedural animado), do primeiro degrau à saída, sem diferença para uma raid sem headless.
- [ ] O mesmo vale para B subindo e A vendo, e para dois jogadores em escadas diferentes ao mesmo tempo.
- [ ] No log do headless, nenhum erro `tarkin.ladders` ao entrar e sair de escadas; nenhum corpo procedural é criado para escaladores remotos (uma linha de log única por raid ou por entrada informa que foi pulado por ser headless).
- [ ] O custo por frame do headless com um jogador na escada é igual ao de sem jogador na escada (nenhuma atualização por frame para escalador remoto).
- [ ] Sem headless (host normal), o comportamento é idêntico ao da versão atual: o host vê os clientes subindo.
- [ ] A auditoria está registrada (relatório ou review) com cada achado, sua severidade e a decisão (corrigir aqui, item novo ou descartar).
- [ ] **Fika/multiplayer:** a mudança vale só para o headless; cliente e host normal não mudam. Nenhum pacote novo, nenhuma mudança de formato dos pacotes existentes sem renomear o tipo (regra de compatibilidade de pacotes).
- [ ] **Estado entre raids:** raid1 → saída → raid2 no mesmo headless não acumula estado de escalador, e não sobra referência a jogador da raid anterior.

## Corner cases

- [ ] Jogador que cai ou morre na escada: o aviso de sair pode nunca chegar; o headless não pode ficar com estado de escalador preso, e os outros clientes continuam recebendo o fim da animação como hoje.
- [ ] Jogador que desconecta na escada com o headless: mesmo tratamento.
- [ ] Aviso de entrar com identificador de escada desconhecido no headless (cena de escadas não carregada, por exemplo): registra um aviso e segue, sem travar nem perder o repasse.
- [ ] Headless sem o bundle de cena das escadas instalado: o mod avisa uma vez e o headless segue; clientes continuam vendo as escadas deles.
- [ ] Versões diferentes do mod entre jogadores e headless: um cliente com versão antiga não derruba a raid nem os pacotes dos outros.
- [ ] Dois avisos de entrar seguidos para o mesmo jogador (reenvio): não cria dois corpos nem dois estados.
- [ ] Entrada tardia de jogador na raid com alguém já na escada: continua como hoje (item 001); este item só garante que o headless guarda o estado necessário.

## Fora de escopo

- [ ] A definir

## Referências

- [001-sync-escada-invasao-raid-01-spec.md](../001-sync-escada-invasao-raid/001-sync-escada-invasao-raid-01-spec.md) — entrada tardia na raid
- `docs/technical/fika-packet-desync-prevention-plan.md` — guia de pacotes do FIKA (AP-11)
- Repasse de pacotes no host: `references/fika-plugin/Fika.Core/Networking/FikaServer.cs` (`OnNetworkReceive`) e `FikaClient.cs` (`SendData`)
- Plugin do headless: `references/fika-headless/Fika.Headless/`

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Item criado via `/add-backlog-item` |
