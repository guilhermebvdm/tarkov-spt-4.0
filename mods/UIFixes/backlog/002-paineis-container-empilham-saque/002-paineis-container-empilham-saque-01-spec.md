# 002 — Painéis de container se empilham ao saquear corpos, vaza pro stash

**Mod:** UIFixes
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

O mod tem um recurso que lembra quais painéis de container (ex.: o colete/rig de um corpo saqueado) estavam abertos, para restaurá-los depois. Ao saquear corpos repetidamente numa raid coop (host + convidado, sem headless), esse recurso não está distinguindo "painel que ainda deveria existir" de "painel de um saque já encerrado" — os painéis se acumulam na tela em vez de serem substituídos, e esse acúmulo sobrevive até fora de raid, vazando pro stash do menu principal.

## Comportamento atual

- Saquear o corpo A abre o painel do rig dele normalmente (um único painel, mostrando só o rig — capacete/fone/máscara/arma do corpo não aparecem nessa mesma tela).
- Fechar o saque do corpo A e reabrir o **mesmo** corpo A faz o painel do rig aparecer **duas vezes** empilhado (o painel antigo não some quando um novo é aberto pro mesmo item).
- Saquear em seguida um corpo B diferente soma mais um painel à pilha, sem remover os anteriores — a lista de painéis na tela só cresce, nunca encolhe, para qualquer combinação de corpos (o mesmo corpo repetido ou corpos diferentes).
- Ao sair da raid e voltar pro menu principal (stash, fora de raid), aparecem rótulos de slot de equipamento (ex.: "ARMBAND", "ON SLING") vazando por trás da tela de personagem — resquício visual de painéis de corpos saqueados na raid anterior que nunca foram descartados.
- Investigação já descartou como causa: o mecanismo de sincronização de container órfão do FIKA (item `018` do backlog do FIKA — zero ocorrências no log da sessão) e o componente nativo de itens dobráveis do EFT (`SPT-Foldables`/`FoldableComponent`, já serializado corretamente, sem relação).

## Comportamento desejado

- Reabrir o mesmo corpo/container não deixa nenhum painel antigo remanescente na tela — no máximo um painel por container **atualmente aberto e relevante** (isso não proíbe múltiplos painéis legítimos simultâneos, como os vários slots de equipamento de um único corpo sendo examinados ao mesmo tempo, ou a própria tela de inventário do jogador aberta junto com o container que ele está saqueando — a regra é sobre painéis de saques **já encerrados**, não sobre quantos painéis podem coexistir num saque em andamento).
- Encerrar o saque de um corpo descarta a memória desse painel específico (não só substitui a referência internamente) — saques de corpos diferentes, em sequência, nunca acumulam painéis de saques já encerrados.
- Voltar pro menu principal (fora de raid) nunca exibe rótulo de slot ou painel remanescente de corpos saqueados durante a raid anterior.
- O recurso original de "lembrar o que estava aberto" continua funcionando para o caso que ele foi feito (ex.: reabrir a própria tela de inventário do jogador após sair e voltar a uma raid) — a correção não pode remover essa funcionalidade legítima, só parar de aplicá-la incorretamente ao saque de containers de terceiros (corpos).

## Critérios de aceite

- [ ] Saquear o corpo A, fechar o painel, saquear o corpo A de novo → aparece só um painel do rig de A, nunca dois empilhados.
- [ ] Saquear o corpo A, fechar, saquear o corpo B → aparece só o(s) painel(is) de B; nenhum resquício do painel de A continua na tela.
- [ ] Saquear 5+ corpos diferentes em sequência (fechando entre cada um) não deixa nenhum painel acumulado visível — a tela sempre reflete só o container atualmente aberto.
- [ ] Sair de uma raid em que vários corpos foram saqueados e voltar ao menu principal (stash) não mostra nenhum rótulo de slot nem painel remanescente por trás da tela de personagem.
- [ ] **Fika/multiplayer:** o comportamento acima (sem empilhamento, sem vazamento pro stash) se confirma numa sessão host + convidado via Fika, sem headless — cenário exato do relato original.
- [ ] **Estado entre raids:** entrar numa nova raid depois de uma raid em que vários corpos foram saqueados não carrega nenhum painel/estado remanescente da raid anterior para a nova raid nem para o stash antes de entrar.

## Corner cases

- [ ] Reabrir o mesmo corpo várias vezes em sequência rápida (spam de abrir/fechar) não deixa painéis extras nem quebra o painel atual.
- [ ] Encerrar a raid (extração, morte, ou o jogador ficar MIA) com o painel de saque de um corpo ainda aberto na tela — não deve deixar estado pendurado que apareça no próximo retorno ao menu ou na próxima raid.
- [ ] Fechamento anormal do jogo (alt-F4) com um painel de corpo aberto — o próximo início do jogo não deve restaurar/mostrar esse painel indevidamente.
- [ ] Em coop, um jogador saqueando um corpo enquanto outro jogador mexe no mesmo corpo ou num item dele ao mesmo tempo — a atividade concorrente de outro jogador no mesmo container não deve interferir na contagem/limpeza de painéis do jogador local.
- [ ] Containers que não são corpos (baús, caixas, cofres estáticos do mapa) — confirmar se sofrem do mesmo acúmulo ou se o problema é específico de corpos; a correção deve cobrir qualquer container de terceiro, não só corpos, a menos que a spec técnica confirme que o mecanismo é realmente exclusivo de corpos.
- [ ] Abrir containers fora de raid (baú do hideout, mesa de modificação de arma) — confirmar se o mesmo acúmulo ocorre nesse contexto ou se é exclusivo de raid; a correção não pode quebrar a restauração legítima de painéis do hideout/stash se esse recurso depender do mesmo mecanismo.
- [ ] Reabrir a própria tela de inventário do jogador (não um corpo) continua restaurando corretamente os painéis que o recurso original foi feito para lembrar — a correção não pode quebrar esse caso legítimo.
- [ ] Ter a própria tela de inventário aberta **ao mesmo tempo** que o painel de um corpo sendo saqueado (cenário normal de drag-and-drop entre os dois) não é tratado como "painel remanescente" e fechado indevidamente pela correção — só painéis de saques já encerrados devem ser descartados.

## Fora de escopo

- [x] Mudanças no item `018` do backlog do FIKA (sincronização de container órfão) — já descartado como causa por evidência de log; nenhuma relação com este item.
- [x] Investigar por que só o painel do rig aparece ao abrir um corpo (sem fone/capacete/máscara/arma simultaneamente) — comportamento observado no relato original, mas é uma questão separada de "quais painéis abrem"; não é o bug de empilhamento/vazamento deste item. Só entra em escopo se a spec técnica confirmar que tem a mesma causa raiz.
- [ ] A definir (demais itens)

## Referências

- Relato original: 2 usuários em sessão Fika host + convidado, sem headless, saqueando corpos repetidamente.
- Evidência que descartou outras causas: `LogOutput.log` do host (89.086 linhas) sem nenhuma ocorrência de sincronização de container órfão do item `018` do FIKA durante a sessão relatada.
- [mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/](../../../FIKA/backlog/018-container-orfao-dropado-sem-refresh/) — mecanismo relacionado do FIKA, já descartado como causa deste item, mas relevante como contexto de containers de corpo em coop.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de relato de 2 usuários e investigação de código já realizada na mesma sessão (causa raiz identificada, a formalizar na spec técnica) |
| 2026-09-26 | Revisão `/review-spec` — 3 corner cases adicionados (hideout/mesa de modificação, painel de inventário próprio simultâneo a um saque, reforço do caso de spam) + 2 esclarecimentos aplicados ("no máximo um painel" explicitamente não proíbe múltiplos painéis legítimos simultâneos de um saque em andamento) + 1 item de fora de escopo adicionado ("só o rig aparece ao abrir corpo" não é este bug) — nenhum gap bloqueador nem contradição interna encontrado; critérios Fika/multiplayer e estado-entre-raids já preenchidos de forma verificável, sem `N/A` |
