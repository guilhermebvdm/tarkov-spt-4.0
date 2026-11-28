# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/` (já entregue anteriormente em `modded-V2-instavel` e `modded-V3-instavel`, ambos históricos/congelados — ver Histórico)
**Status:** Backlog (reaberto pra port pro fork ativo)
**Criado:** 2026-09-26

## Visão geral

O mod usa uma área de memória compartilhada (um "buffer" único, reaproveitado por todas as chamadas) para montar temporariamente os dados de qualquer jogador ou corpo antes de mandar isso pela rede, e para desmontar esses dados quando recebidos. Essa área é sempre esvaziada logo depois de cada uso — mas só no caminho normal, sem problema nenhum no meio do processo. Se alguma coisa der errado durante a montagem dos dados de um jogador ou corpo específico (um erro inesperado, de qualquer causa), essa limpeza nunca acontece, e a área compartilhada fica com resíduo do que estava sendo montado antes. A próxima vez que qualquer outro jogador ou corpo precisar usar essa mesma área (o que acontece o tempo todo, é praticamente universal), a montagem começa em cima desse resíduo em vez de começar limpa — misturando dados de duas entidades diferentes.

Já existe um mecanismo de detecção parecido no mesmo trecho de código, mas ele foi desenhado pra pegar um problema diferente (duas montagens acontecendo ao mesmo tempo, uma por cima da outra) — e continua funcionando bem pra esse caso. O problema descrito aqui é outro: não é sobre duas coisas acontecendo ao mesmo tempo, é sobre uma coisa que deu errado e nunca terminou de limpar depois de si mesma, então o mecanismo de detecção existente não é acionado — ele só percebe sobreposição em tempo real, não resíduo deixado por uma falha anterior.

## Comportamento atual

- Uma área de memória compartilhada é usada, uma de cada vez, toda vez que os dados de um jogador ou corpo precisam ser montados pra envio pela rede, ou desmontados ao serem recebidos.
- No caminho normal (sem erro nenhum), essa área é sempre esvaziada logo depois de cada uso, antes do próximo uso começar.
- Se algo der errado durante a montagem ou desmontagem de um jogador/corpo específico, o processo é interrompido, mas a etapa de esvaziar a área nunca chega a rodar.
- A próxima vez que a mesma área for usada — por um jogador ou corpo completamente diferente — a montagem/desmontagem começa em cima do que sobrou da vez anterior, em vez de começar de uma área realmente vazia.
- Isso pode fazer com que dados de um jogador/corpo apareçam misturados com os de outro, sem nenhum aviso — porque o mecanismo de detecção existente só percebe quando duas montagens tentam usar a área ao mesmo tempo, não quando uma sobra suja de uma tentativa anterior (já encerrada) contamina a próxima.

## Comportamento desejado

- A área de memória compartilhada é sempre esvaziada antes de qualquer novo uso, mesmo que o uso anterior tenha terminado com erro no meio do processo — garantindo que toda montagem/desmontagem sempre comece de um estado limpo, independente do que aconteceu antes.
- Se uma montagem ou desmontagem específica falhar, o erro continua sendo reportado normalmente (não deve ser escondido) — só a limpeza da área compartilhada é que precisa acontecer sempre, com erro ou sem erro.

## Critérios de aceite

- [ ] Uma falha durante a montagem dos dados de um jogador/corpo não deixa nenhum resíduo que afete a montagem do próximo jogador/corpo — confirmável simulando/forçando uma falha uma vez e confirmando que a próxima montagem normal continua correta.
- [ ] Nenhuma mudança visível no caminho normal (sem erro nenhum) — a correção só muda o que acontece quando algo dá errado no meio.
- [ ] **Fika/multiplayer:** O comportamento correto se aplica à serialização/escrita (`PutItemDescriptor` e `PutProfile`) para envio de dados de qualquer jogador ou corpo, host ou convidado. *(Nota: O lado de leitura foi confirmado como imune a este problema, pois `SetSource` no `NetDataReader` reinicializa incondicionalmente todos os ponteiros a cada leitura).*
- [ ] **Estado entre raids:** N/A — a área compartilhada é reutilizada continuamente durante toda a execução do processo, sem relação com início/fim de raid especificamente.

## Corner cases

- [ ] A falha acontece bem no início da montagem (antes de quase nada ser escrito) — a limpeza ainda precisa rodar, mesmo com pouco ou nada de resíduo real.
- [ ] A falha acontece bem no fim da montagem (quase tudo já escrito) — a limpeza ainda precisa rodar, mesmo com bastante resíduo.
- [ ] Falhas acontecem em sequência, uma atrás da outra, sem nenhum uso bem-sucedido no meio — a limpeza precisa rodar de novo a cada falha, sem acumular resíduo de várias tentativas.
- [ ] **Defesa de Entrada (Defesa em Profundidade):** Se por qualquer anomalia anterior o buffer não tiver sido zerado, a próxima montagem executa `Reset()` antes de começar a escrever, garantindo estado limpo duplamente.

## Fora de escopo

- [ ] Investigar ou corrigir a causa raiz de qualquer falha específica que aconteça durante a montagem/desmontagem em si (por exemplo, um item com dado inválido) — este item é só sobre garantir que a área compartilhada não fique suja depois, independente da causa da falha.
- [ ] O item 018 deste mesmo backlog (container dropado/órfão não sincroniza) — mecanismo diferente, investigado e confirmado separadamente por evidência de log própria.

## Referências

- Comentário de diagnóstico pré-existente (`[DIAG-BUFFER-RACE]`), deixado numa investigação anterior sobre itens de corpo acumulando entre corpos diferentes ao invadir raid em andamento — mecanismo de detecção de uso simultâneo, desenhado pra pegar um caso diferente deste item (sobreposição em tempo real, não resíduo de falha anterior). Esse comentário existe só em `modded-V2-instavel` (fork original da investigação, `FikaSerializationExtensions.cs:29-46`) — **não existe** em `modded-V3-instavel` (onde o item foi de fato implementado, fork "limpo") nem em `modded-V4` (fork alvo deste port), confirmado por grep nos três. É puramente contexto histórico da origem da suspeita, não um artefato vivo no fork de destino — citação de linha removida nesta revisão por estar desatualizada pros forks relevantes.
- Nota "Fora de escopo" do item 013 deste backlog (`013-canal-qos-dono-inventario-01-spec.md`) — registra a suspeita original, aguardando confirmação em raid real antes de virar item formal.
- Investigação desta sessão: revisão direta do código de limpeza da área compartilhada (`FikaSerializationExtensions.cs`) confirmou que a limpeza só acontece no caminho sem erro — não foi encontrada evidência de log de uma falha real acontecendo ainda, mas o problema de código em si foi confirmado por leitura direta, independente de reprodução em raid.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de leitura de código durante a investigação do item 018 — confirma e formaliza a suspeita registrada como "fora de escopo" no item 013 |
| 2026-09-26 | Revisão `/review-spec` — nenhum gap bloqueador; corner cases cobrem falha no início/fim/sequência da montagem e os dois lados (escrever/ler) do mesmo problema |
| 2026-09-27 | Revisão `/review-spec` (v2) — Alinhamento para o fork limpo `modded-V3-instavel`; escopo confirmado restrito à escrita (lado de leitura imune via `SetSource`); adicionado corner case de Defesa de Entrada |
| 2026-10-14 | Revisão `/review-spec` (v3) — Reaberto pra port pro fork ativo `modded-V4`. 1 gap corrigido: citação do comentário `[DIAG-BUFFER-RACE]` estava desatualizada (existe só em `modded-V2-instavel`, nunca em `modded-V3-instavel` nem `modded-V4`) — texto ajustado pra não sugerir que é um artefato vivo no fork de destino. Confirmado por grep que `_bufferWriter` só é usado em `FikaSerializationExtensions.cs` nos dois forks, sem uso adicional introduzido pelos itens exclusivos do `modded-V4` (010/014/015/016/023/024/025/026). |
