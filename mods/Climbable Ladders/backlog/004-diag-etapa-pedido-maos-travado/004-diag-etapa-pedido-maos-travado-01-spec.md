# 004 — diag-etapa-pedido-maos-travado

**Mod:** Climbable Ladders
**Status:** Backlog
**Criado:** 2026-10-27

## Visão geral

Dois logs de jogadores diferentes (host e convidado) mostram a mesma trava ao sair da escada: o pedido para devolver a arma é aceito, o jogo fica com o estado "agendado" e nunca responde, e as mãos continuam vazias. Os diagnósticos do item 002 dizem que o pedido travou, mas não em qual etapa interna. Este item é **somente diagnóstico**: acrescenta logs para descobrir em qual etapa o pedido para, sem mudar nenhum comportamento da escada. O resultado alimenta a correção do item 003.

## Comportamento atual

- Depois do pedido, os logs `[Hands-Diag:Ladders]` mostram o estado de mãos e do processo em três momentos (logo após o pedido, +1,5 s e a ausência de resposta em 3 s).
- Não há registro de se o jogo chegou a dispensar o controle de mãos vazio nem de se chegou a criar o controle da arma.
- Evidências: host (saída pelo topo, vault em andamento) e convidado Sivan (soltou com Space no topo e caiu, sem vault), ambos com a mesma arma e `SEM RESPOSTA` em 3 s.

## Comportamento desejado

- Em cada saída de escada do jogador local, registrar no log, com a mesma etiqueta `[Hands-Diag:Ladders]` e um número de saída (`saida=N`, sequencial na sessão) em cada linha, os marcos do pedido da arma, nesta ordem: (1) pedido aceito, (2) início da dispensa do controle de mãos vazio, (3) fim da dispensa, (4) início da criação do controle da arma, (5) controle da arma criado, (6) fim do processo com resultado. Cada marco leva o tempo desde o pedido em ms.
- Registrar nos instantes 0,25 s, 0,5 s e 1 s após o pedido (além do +1,5 s existente) se o controle de mãos atual é o vazio, se já foi destruído, qual é o próximo controle e qual o estado do processo.
- Ao detectar falta de resposta em 3 s, escrever uma linha-resumo dizendo qual foi o último marco alcançado ("travou depois de <marco>").
- Registrar também se o reset externo (HandsAreNotBusy) ou um pedido de arma de terceiros aconteceu durante a janela, para não confundir a leitura.
- Limitar o volume: no máximo 12 linhas **novas** deste item por saída de escada (6 marcos, 3 fotos, 2 mudanças de operação, 1 resumo), além das linhas do item 002.
- Nada muda no comportamento da escada ou das mãos; versão do plugin sobe para 1.0.10.

## Critérios de aceite

- [ ] Em uma saída normal sem bug, o log mostra os marcos 1 a 6 na ordem, com `resultado-reequip OK`, e no máximo 12 linhas novas do item 004 por saída (as linhas do item 002 não entram na conta).
- [ ] Em uma saída com o bug (`SEM RESPOSTA` em 3 s), o log termina com a linha-resumo `travou depois de <marco N>`, a lista dos marcos que não ocorreram, o tipo do jogador local e se a arma nova está ativa na cena.
- [ ] O diagnóstico é gerado só para o jogador local e só durante a janela de 3 s depois de cada saída; nada por frame fora disso.
- [ ] O comportamento da escada e das mãos é idêntico ao da versão 1.0.9 (mesmos tempos, mesmas condições, nenhuma configuração nova).
- [ ] Uma falha dentro do diagnóstico nunca interrompe a escada nem a devolução da arma.
- [ ] **Fika/multiplayer:** nenhuma linha é gerada para jogadores observados; host e convidado geram as próprias linhas apenas no seu cliente; sem pacote de rede novo.
- [ ] **Estado entre raids:** raid1 → saída → raid2, morte na escada e alt-F4 não deixam observação ativa nem erro novo no log; toda observação do diagnóstico é encerrada ao fim da janela de 3 s ou na saída/morte do jogador, o que vier primeiro.

## Corner cases

- [ ] O jogador sai de duas escadas em sequência rápida: as janelas de diagnóstico não podem se misturar (cada linha identifica a saída a que pertence).
- [ ] O jogador morre ou a raid termina durante a janela: o diagnóstico encerra sem erro, mesmo com o logger do plugin já desligado.
- [ ] Outro mod ou o próprio jogo inicia um pedido de arma durante a janela: o log distingue o pedido do mod dos pedidos de terceiros.
- [ ] Mão legitimamente vazia (sem arma anterior): não há pedido e o diagnóstico não registra falsa trava.
- [ ] Saída com a mão vazia por escolha do jogador, ou com o pedido cancelado por morte: nenhuma linha-resumo de trava é escrita.
- [ ] O jogo termina o processo antes de todos os marcos serem observados (por exemplo, mesmo controle já nas mãos): o log registra "pulado" em vez de acusar trava.
- [ ] Dois jogadores com o diagnóstico instalado na mesma raid: cada cliente numera as saídas só das suas escadas.

## Fora de escopo

- [ ] A definir

## Referências

- [002-diag-maos-travadas-escada-05-asbuild.md](../002-diag-maos-travadas-escada/002-diag-maos-travadas-escada-05-asbuild.md) — diagnóstico anterior
- [003-reequip-apos-vault-saida-escada-01-spec.md](../003-reequip-apos-vault-saida-escada/003-reequip-apos-vault-saida-escada-01-spec.md) — correção que depende deste resultado
- Logs: `E:\Tarkov Red Line\BepInEx\LogOutput.log` (host) e `LogOutput (28).log` (convidado Sivan)

## Histórico

| Data | Evento |
|---|---|
| 2026-10-27 | Item criado via `/add-backlog-item` |
| 2026-10-27 | Revisão `/review-spec` — 6 gaps + 3 corner cases corrigidos (marcos numerados, instantes fixos, limite de 12 linhas, resumo de trava, saída numerada) |
| 2026-10-27 | Ajuste pós-review técnica (PA-01-05): o limite de 12 linhas conta só as linhas novas do 004 |
