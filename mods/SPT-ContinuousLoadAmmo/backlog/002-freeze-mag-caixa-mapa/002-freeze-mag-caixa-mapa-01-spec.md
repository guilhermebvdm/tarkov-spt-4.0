# 002 — Freeze ao mexer em mag de caixa do mapa

**Mod:** SPT-ContinuousLoadAmmo
**Status:** Backlog
**Criado:** 2026-11-13

## Visão geral

No fork modded-V2 (plugin 1.2.1), o jogo congela por completo — sem erro, sem log, só "Application Hang" do Windows — quando o jogador carrega ou descarrega um carregador que está dentro de uma caixa do mapa (container fixo, como a caixa militar). Com o carregador no inventário do próprio jogador ou no de um corpo, o problema não ocorre. O mod verifica se o carregador está "ao alcance" subindo pela cadeia de contêineres; numa caixa do mapa essa subida nunca chega a um ponto de parada e repete para sempre. A correção faz a verificação sempre terminar, tratando o carregador de uma caixa do mapa como "fora de alcance" (como o fork já faz para o que não está no colete/bolsos/seguro), sem mudar o comportamento dos casos que funcionam hoje.

## Comportamento atual

- Ao começar uma carga ou descarga de carregador, o mod decide se o carregador (e, na carga, a munição) está ao alcance do jogador, para permitir continuar carregando com o inventário fechado.
- Para decidir, o fork V2 sobe do carregador por seus contêineres até achar o slot de equipamento do jogador. No inventário do jogador e no de um corpo, esse slot é encontrado e a subida termina.
- Numa caixa do mapa não existe slot de equipamento no caminho. A subida chega ao topo (a própria caixa) e, em vez de sair, volta a considerar a mesma caixa, repetindo sem fim na thread principal: o jogo trava e só fecha à força.
- O mesmo ocorre para qualquer item cujo topo não seja equipamento, como item solto no chão e carregador dentro de mochila ou casaco largados no mapa (inferido da mesma estrutura; não testado).
- A versão anterior do mod (modded/) e o original verificam o alcance de outro jeito e não têm esse laço — o defeito é só do modded-V2.
- Ocorreu duas vezes em jogo (carregar e descarregar na caixa militar, 2026-11-13); a causa foi encontrada por leitura de código e ainda não foi reproduzida com instrumentação.

## Comportamento desejado

- Carregar ou descarregar um carregador que está numa caixa do mapa (ou em qualquer lugar fora do equipamento do jogador) **nunca trava o jogo**: a verificação de alcance sempre termina.
- Nesse caso, o carregador conta como **fora de alcance** — o mesmo resultado que o mod já dá a um carregador que está, por exemplo, na mochila com "Apenas Locais Acessíveis" ligado. A carga/descarga com o inventário aberto continua funcionando normalmente; só o prosseguir com o inventário fechado não é oferecido para itens fora de alcance.
- Nos casos que funcionam hoje (carregador no colete, bolsos, contêiner seguro, braçadeira, mochila, inventário de corpo), o resultado da verificação não muda.
- Se uma subida inesperada ainda não terminar depois de um limite fixo e curto de passos (o número exato é definido na spec técnica), ela é interrompida, devolve "fora de alcance" e deixa um aviso no log uma única vez (rede de segurança contra qualquer outra estrutura de contêiner que ainda não conheçamos).
- A verificação nunca lança exceção para o evento de carga/descarga: se algum item do caminho estiver sem endereço (removido/movido no meio), o resultado é "fora de alcance".

## Critérios de aceite

- [ ] Descarregar um carregador que está dentro de uma caixa do mapa (ex.: caixa militar) termina normalmente, sem congelar o jogo.
- [ ] Carregar munição num carregador que está dentro de uma caixa do mapa termina normalmente, sem congelar o jogo.
- [ ] Regressão: o mesmo carregador/munição no inventário do jogador (colete, bolsos, contêiner seguro, mochila) e no inventário de um corpo carrega e descarrega como antes, incluindo continuar com o inventário fechado quando permitido.
- [ ] Regressão: com "Apenas Locais Acessíveis" **ligado** e **desligado**, o resultado "ao alcance / fora de alcance" é o mesmo de antes para todos os locais que funcionavam (a mochila só conta como alcançável com a opção desligada).
- [ ] Para um carregador numa caixa do mapa, o mod trata como fora de alcance: ao fechar o inventário no meio da ação, a carga/descarga **não** continua fora do inventário (comportamento já vigente para qualquer item fora de alcance), mas a ação com o inventário aberto conclui sem erro e sem mensagem nova.
- [ ] Se a subida de verificação exceder o limite de segurança, ela termina com "fora de alcance" e registra um único aviso no log por sessão do jogo (não um por tentativa); verificável por teste que force uma estrutura de contêiner circular sem depender de uma caixa real.
- [ ] A verificação continua tendo custo constante por evento de carga/descarga (sem varrer o inventário inteiro nem alocar coleções), como o V2 se propõe desde o item 001.
- [ ] **Fika/multiplayer:** a verificação roda apenas para o jogador local, sobre o inventário local; testar como host e como convidado a carga e a descarga numa caixa do mapa, sem congelar nenhum dos dois, e sem efeito sobre a caixa para os outros jogadores além do que o próprio jogo já sincroniza. <!-- review: confirmar na spec técnica que o evento de carga/descarga só dispara o código do mod para o jogador local (AP-02). -->
- [ ] **Estado entre raids:** nenhum estado novo de gameplay persiste entre raids (o aviso "uma única vez" é por sessão do jogo; não é estado de raid); raid1 (com mag em caixa do mapa) → saída → raid2, morte e alt-F4/MIA começam sem estado preso e sem travar.

## Corner cases

- [ ] Caixa do mapa pesquisada ou ainda não pesquisada: o resultado é "fora de alcance" e não trava, nos dois casos — a verificação não depende de a caixa ter sido pesquisada (hoje as duas travam).
- [ ] Caixa do mapa dentro de outra estrutura (container aninhado) e carregador em grade de um item dentro da caixa (mochila/casaco dentro da caixa).
- [ ] Carregador solto no chão, ou em mochila/casaco largados no mapa.
- [ ] Carregador instalado numa arma que está dentro da caixa do mapa.
- [ ] Item cujo endereço some durante a verificação (movido/removido por outra ação) — não pode lançar exceção que derrube o evento nem travar.
- [ ] Carga e descarga iniciadas com o inventário já aberto e com o inventário fechado (atalho Quick Load).
- [ ] Munição ao alcance e carregador fora de alcance (e o contrário) na carga: o resultado combinado continua sendo "fora de alcance" se qualquer um dos dois estiver fora.
- [ ] Interação com o LoadAmmoAnim (animação de carregar) e o UIFixes ativos ao mesmo tempo: nenhum deles pode reintroduzir o travamento.

## Fora de escopo

- [x] Alterar outros mods do repositório (LoadAmmoAnim, UIFixes, Stances etc.) que tenham estrutura parecida: só reportar o que se encontrar; qualquer mudança neles pede autorização à parte (instrução do usuário em 2026-11-13).
- [x] Compilar com instalação no jogo ou copiar DLL para as pastas de teste: o build é entregue em `builds/` com versão e tamanho informados; a instalação é decisão do usuário.
- [ ] Demais itens: A definir <!-- review: decisão humana — candidatos: (a) permitir carregar fora do inventário a partir de caixas do mapa próximas (hoje fora de alcance por definição); (b) refatorar o modded-V2 para reutilizar a verificação de alcance do próprio jogo em vez de uma própria. Não inferi; marcar o que vale. -->

## Referências

- Evidência de origem: dois "Application Hang" do EscapeFromTarkov.exe em 2026-11-13 (20:34 e 20:41), sem exceção no log do BepInEx — coerente com laço infinito na thread principal.
- Memória do mod: Sessão 6 (2026-10-28) introduziu a verificação "O(1)" que subiu a cadeia de contêineres no V2. Pendência 🟡 relacionada: o item 001 (que trouxe essa verificação) segue aguardando teste in-raid; este item corrige um defeito dele e deve ser validado junto.
- Pedido original: sessão de 2026-11-13 (relato do usuário + investigação por outra sessão).

## Histórico

| Data | Evento |
|---|---|
| 2026-11-13 | Item criado via `/add-backlog-item` |
| 2026-11-13 | Corner case "caixa não pesquisada" corrigido após `/review-technical-spec` 01 (PA-01-01) |
| 2026-11-13 | Revisão `/review-spec` — 4 gaps + 1 corner case corrigidos (critério do inventário fechado reescrito com comportamento verificável, limite de passos e aviso único por sessão, custo constante, verificação sem exceção, escopo já definido pelo usuário); 2 trechos marcados com `<!-- review: -->` |
