# 016 — Desync de inventário de jogadores que já estavam na raid ao invadir raid em andamento

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

Ao invadir uma raid já em andamento, o jogador que invade recebe operações de inventário em tempo real (mover, adicionar, juntar itens) referentes a jogadores que já estavam na raid antes dele — mas essas operações partem do princípio de que o cliente que as recebe já tem uma cópia local correta e completa do inventário daquele jogador, coisa que só é verdade pra quem estava presente desde o início. Como resultado, várias dessas operações falham ao processar, porque o cliente do invasor não tem a mesma visão do inventário que o host tem.

Confirmado em log real de uma invasão de raid: falhas desse tipo aconteceram para **6 jogadores diferentes** do mesmo esquadrão (não foi um caso isolado), com mensagens indicando posições de grade já ocupadas por outro item, tentativas de mover um item pro lugar onde ele já estava, e falhas ao juntar itens empilháveis. Existe um mecanismo parcial que já detecta e corrige alguns casos de posição desatualizada (quando o item mudou de container em relação ao que o cliente esperava), mas ele não cobre todos os casos — algumas operações continuam falhando de forma definitiva mesmo com esse mecanismo ativo.

## Comportamento atual

- Jogadores que já estão numa raid trocam operações de inventário entre si e com bots normalmente (mover item, equipar, juntar munição, etc.), e essas operações são replicadas pra todo mundo conectado.
- Um jogador que invade a raid depois de ela já estar em andamento não recebe, no momento de entrar, uma cópia atualizada e completa do inventário de cada jogador que já estava presente — sua cópia local desses inventários fica incompleta ou desatualizada em relação ao que realmente existe no host.
- Quando uma operação de inventário referente a um desses jogadores já-presentes chega depois da entrada do invasor, ela é processada contra a cópia local incompleta/desatualizada dele, e pode falhar de várias formas: a posição de destino já está ocupada (porque o invasor não sabia que aquele espaço tinha ficado livre, ou vice-versa), o item já está no lugar esperado (porque o invasor não sabia que ele já tinha sido movido), ou dois itens não conseguem se juntar (porque a quantidade/identidade que o invasor tem registrada está errada).
- Existe hoje um mecanismo que detecta quando a localização esperada de um item não bate com a localização real no host, e corrige automaticamente usando a localização real — mas esse mecanismo só resolve parte dos casos observados; outras operações continuam falhando sem correção.
- O jogador que invade fica com uma visão do inventário de quem já estava na raid que pode continuar incorreta/incompleta pelo resto da sessão, mesmo depois da janela inicial de entrada.
<!-- review: investigação adicional (2026-10-13) confirmou que o conhecimento de cada jogador já presente não chega todo de uma vez no momento da entrada — é por jogador, em momentos diferentes (depende de ordem de requisição/tamanho do inventário de cada um). Uma operação referente a um jogador específico que chegue ANTES do invasor conhecê-lo completamente é hoje descartada sem nenhum registro específico (fica indistinguível de ruído de rede genérico nos logs) — não é só "a cópia inicial está incompleta", é "o que chega nessa janela se perde sem rastro". Refletido no corner case novo abaixo e no critério de aceite novo sobre rastro de falha. -->
- Falhas de processamento causadas por esse descompasso de timing não deixam hoje nenhum rastro específico — aparecem (quando aparecem) como alertas genéricos de pacote malformado, indistinguíveis de ruído de rede real, sem indicar qual jogador ou operação foi afetada.

## Comportamento desejado

- Um jogador que invade uma raid já em andamento precisa começar com uma cópia local do inventário de cada jogador já presente que seja fiel o suficiente pra que operações futuras (mover, juntar, adicionar itens) processem corretamente, sem depender de sorte de timing.
- Operações de inventário recebidas depois da entrada, referentes a jogadores já presentes, devem processar corretamente na grande maioria dos casos — não apenas nos casos já cobertos pelo mecanismo de correção de localização existente.

## Critérios de aceite

- [ ] Invadir uma raid já em andamento com múltiplos jogadores no mesmo esquadrão não produz falhas de processamento de operação de inventário referentes a itens desses jogadores, no período imediatamente após a entrada.
- [ ] Operações de mover, adicionar e juntar itens envolvendo jogadores que já estavam na raid antes da invasão continuam funcionando corretamente pelo resto da raid, depois da janela inicial de entrada.
- [ ] Jogadores que já estavam na raid desde o início continuam com sincronização de inventário funcionando exatamente como hoje — a correção não pode regredir esse caminho já validado.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores já estão presentes no momento da invasão e de quão complexo é o inventário de cada um (mochila, colete, bolsos, contêineres aninhados).
- [ ] **Estado entre raids:** N/A — o inventário de cada jogador é reconstruído do zero a cada raid a partir do estado real, sem herdar nada de raids anteriores.
- [ ] Toda falha de processamento de operação referente a um jogador já presente deixa um rastro identificável (pelo menos em modo de diagnóstico) que indica qual jogador/operação foi afetado — mesmo quando a operação em si não é recuperável retroativamente, ela não pode ficar indistinguível de ruído de rede genérico.

## Corner cases

- [ ] Jogador que já estava na raid morre ou é extraído logo depois da invasão, antes de qualquer operação de inventário dele ser processada pelo invasor — não deve haver erro nem estado travado referente ao inventário desse jogador.
- [ ] Múltiplos jogadores invadindo a mesma raid em sequência — cada um precisa receber uma cópia correta do inventário de todo mundo já presente, não só o primeiro invasor.
- [ ] Jogador já presente na raid estava no meio de uma operação de inventário (ex.: movendo um item) exatamente no instante em que o invasor conecta — o invasor precisa acabar com um estado final consistente, não uma mistura do estado antigo com o novo.
- [ ] Container aninhado (item dentro de mochila dentro de outro item) pertencente a um jogador já presente — a cópia inicial recebida pelo invasor precisa refletir a estrutura completa, não só o nível mais externo.
- [ ] Operação de inventário referente a um jogador já presente específico chega **antes** do invasor terminar de conhecer esse jogador (o conhecimento de cada jogador já presente não chega todo de uma vez — é individual, em momentos diferentes) — essa operação não pode ser perdida silenciosamente sem nenhum rastro; jogadores já plenamente conhecidos pelo invasor não podem ser afetados por essa janela de outro jogador específico ainda não conhecido.

## Fora de escopo

- [ ] A definir

## Referências

- Confirmado em log real de uma invasão de raid pelo usuário (BepInEx `LogOutput.log`, sessão de 2026-09-26): falhas de processamento de operação de inventário (`HandleInventoryPacket::Unable to process descriptor`) para 6 jogadores diferentes do esquadrão (netIds distintos), com mensagens de posição de grade ocupada, item já no lugar de destino, e falha ao juntar itens.
- O mecanismo existente de correção automática de localização (que já resolve parte destes casos, detectando quando a localização esperada diverge da localização real no host) está documentado no item 012 deste mesmo backlog — este item cobre os casos que esse mecanismo **não** resolve.
- Mesma classe de problema (estado de jogador/objeto assumido como sincronizado desde o início, exposto especificamente por invasão de raid em andamento) já identificada e corrigida no item 014 deste mesmo backlog, e relacionada ao item 015 (crash por handler de sala não pronto) aberto na mesma investigação.
- Investigação técnica realizada em auditoria de compatibilidade mais ampla com a feature de invasão de raid em andamento (item 010 deste backlog).
- Investigação de código em `mods/FIKA/modded-V4/` (2026-10-13, antes do `/create-technical-spec`) confirmou que a lacuna segue presente e identificou o mecanismo exato de perda (canal de rede que descarta pacote com falha sem distinguir tipo, sem retry) — ver `mods/FIKA/memory/sessions.md`, entrada de sessão com data 2026-10-13, pra retomar os `arquivo:linha` exatos na spec técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de log real de uma invasão de raid reportada pelo usuário — falhas confirmadas para 6 jogadores diferentes do esquadrão |
| 2026-09-26 | Revisão `/review-spec` — nenhum gap bloqueador identificado. A decisão entre reconstruir o inventário completo de cada jogador já presente na entrada vs. tornar operações individuais mais resilientes a contexto ausente fica para a spec técnica (decisão de arquitetura, não de comportamento). Pendência `P-10.1` (validação in-game do item 010) segue aberta na memória do mod, sem bloquear este item |
| 2026-10-13 | Revisão `/review-spec` 02 — 1 gap + 2 corner cases corrigidos, após investigação de código confirmar que a lacuna é estrutural e segue ativa em `modded-V4` (sem nome de classe/método, que é escopo da spec técnica): o conhecimento de cada jogador já presente chega ao invasor de forma individual/escalonada, não tudo de uma vez; operações que chegam antes disso se perdem hoje sem rastro específico |
