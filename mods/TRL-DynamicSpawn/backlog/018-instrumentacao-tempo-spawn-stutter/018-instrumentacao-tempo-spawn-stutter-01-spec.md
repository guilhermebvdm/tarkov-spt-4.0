# 018 — instrumentacao-tempo-spawn-stutter

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

Antes de investir em qualquer mudança estrutural na forma como bots são criados (ex: pré-montar e revelar depois), precisamos medir — não estimar — quanto cada fase da criação de um bot custa hoje, e se os engasgos de tela (quadros anormalmente longos) ainda ocorrem mesmo com o escalonamento já configurado entre bots de um esquadrão. Este item adiciona uma camada temporária de medição, ativada só por uma configuração de depuração, sem mudar nenhum comportamento de jogo.

## Comportamento atual

Hoje não existe nenhuma medição de tempo das fases de criação de um bot (geração de perfil, pré-carregamento de itens, montagem visual, ativação/revelação), nem um jeito de detectar quando um quadro do jogo demorou anormalmente (engasgo perceptível ao jogador). As estimativas de custo usadas até agora (ex: "~80ms por bot", "300ms+ quando vários nascem juntos") vêm de documentação de diagnóstico anterior, não de medição real em uma raid — não sabemos com certeza qual fase pesa mais hoje, nem se o escalonamento entre bots de um esquadrão (já configurado e ativo) já é suficiente pra evitar o engasgo, ou se ele ainda ocorre mesmo bot a bot, isolado.

## Comportamento desejado

O mod ganha uma camada de instrumentação temporária, ativada só por uma configuração de depuração (desligada por padrão), que:
1. Registra o início e o fim de cada fase da criação de um bot — geração de perfil, pré-carregamento de itens, montagem visual e ativação/revelação — com um identificador que permite saber de qual bot/esquadrão/papel se trata.
2. Detecta quadros do jogo anormalmente longos (engasgos) e registra a duração exata e o instante em que ocorreram.
3. Permite, lendo o registro de uma única raid, cruzar os dois tipos de informação acima pra saber qual fase de qual bot estava em andamento no momento de cada engasgo detectado.

Com a instrumentação desligada, não deve haver custo perceptível nem geração de log nenhuma.

## Critérios de aceite

- [ ] Com a instrumentação ativada, cada fase da criação de um bot (geração de perfil, pré-carregamento, montagem visual, ativação/revelação) tem início e fim registrados com timestamp e um identificador do bot (papel, posição no esquadrão).
- [ ] O intervalo de tempo entre o início da fase de montagem do primeiro bot de um esquadrão e o início da mesma fase do segundo bot aparece no registro, permitindo confirmar se o escalonamento configurado está realmente acontecendo na prática.
- [ ] Um quadro cuja duração passe de um limite configurável (padrão sugerido: 50ms — cerca de 3 quadros perdidos a 60fps) é detectado e registrado com a duração exata e o instante em que ocorreu, mesmo sem nenhum bot sendo criado naquele momento (pra detectar engasgos de outras causas também).
- [ ] É possível, lendo o registro de uma raid, identificar qual fase de qual bot estava em andamento quando cada engasgo detectado ocorreu (ou concluir que não havia correlação).
- [ ] Com a instrumentação desligada (padrão de fábrica), não há log gerado nem custo de CPU perceptível além de uma verificação simples de configuração.
- [ ] Com a instrumentação **ativada**, a verificação de quadro travado (que roda todo quadro, não só quando um bot está sendo criado) não aloca memória nem formata texto a não ser no raro momento em que um engasgo é de fato detectado — a instrumentação não pode, ela mesma, se tornar uma nova causa de engasgo.
- [ ] Todo trecho de código desta instrumentação é claramente identificável como temporário e removível (ex: marcação padrão já usada em instrumentações anteriores do mod), para que não seja confundido com uma feature permanente nem esquecido ligado em produção.
- [ ] **Fika/multiplayer:** N/A: a criação de bots já roda só no host (cliente convidado não gera bots); a instrumentação mede um processo que já é host-only, sem abrir nenhuma superfície de rede nova.
- [ ] **Estado entre raids:** a cada raid nova, o registro recomeça do zero — não precisa acumular entre raids, é uma ferramenta de diagnóstico de sessão, não um histórico permanente.

## Corner cases

- [ ] Raid sem nenhum bot com equipamento pesado — o monitor de engasgo não deve atribuir erroneamente um engasgo causado por outro motivo (ex: carregamento de mapa, rede) a uma fase de criação de bot que não tinha nenhuma relação temporal real; o cruzamento deve deixar claro quando não há correlação, não forçar uma.
- [ ] Dois esquadrões sendo processados em paralelo na mesma onda (ex: Raiders + outro grupo ao mesmo tempo) — os identificadores de bot/fase não devem se confundir entre esquadrões diferentes no registro.
- [ ] Falha na geração do perfil de um bot (perfil nulo, já tratado hoje com nova tentativa) — a instrumentação deve continuar registrando corretamente mesmo quando esse caminho de nova tentativa é acionado, sem duplicar nem perder a marcação de tempo da fase.
- [ ] Sessão Fika como convidado — o cliente convidado não gera bots; a instrumentação não deve tentar rodar nada do lado dele (evitar inicialização ou log vazio sem sentido).
- [ ] Raid termina (extração, morte, MIA ou alt-F4) enquanto uma fase de criação está em andamento — o monitor de quadro travado e os registros de fase devem parar junto com o resto do sistema de spawn, sem continuar rodando nem sobreviver pra próxima raid.
- [ ] Algum dos pontos de medição que dependem de métodos internos do próprio jogo (não públicos do mod) não consegue ser localizado — por exemplo, depois de uma atualização do jogo que muda esses métodos. A instrumentação deve degradar graciosamente (seguir sem essa medição específica, com um aviso no log) e nunca travar o spawn de bots nem quebrar a raid por conta disso.

## Fora de escopo

- [ ] A definir

## Referências

- [docs/diagnostico-stutter-e-otimizacao-spawn.md](../../docs/diagnostico-stutter-e-otimizacao-spawn.md) — diagnóstico original (com estimativas, não medições) que motivou este item.
- Investigação desta sessão: o motor do jogo já separa internamente "montar o bot" de "revelar/ativar o bot" em dois momentos distintos — a instrumentação deste item mede essas duas fases separadamente pra confirmar quanto cada uma custa de fato, antes de decidir se vale a pena intervir nessa separação.
- Item 012 (otimizacao-stutter-spawn) e sessão de memória de 2026-09-04 — já aplicaram escalonamento e pré-carregamento; este item mede se isso já é suficiente.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item` |
| 2026-10-21 | Revisão `/review-spec` — 2 gaps corrigidos (limite de engasgo sem valor padrão sugerido; falta de garantia de zero-alocação na verificação por quadro) + 2 corner cases adicionados (degradação graciosa se um ponto de medição interno do jogo não for encontrado; marcação explícita de código temporário/removível) |
