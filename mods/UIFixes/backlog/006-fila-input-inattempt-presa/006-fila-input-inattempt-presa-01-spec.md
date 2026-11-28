# 006 — Fila de input não trava após exceção

**Mod:** UIFixes
**Status:** Backlog
**Criado:** 2026-10-31

## Visão geral

A opção "Fila de Inputs Segurados" (`Queue Held Inputs`) repete a ação de Mirar ou Recarregar enquanto a tecla está segurada, até a ação ser aceita pelo jogo. Para não reentrar em si mesma, cada uma dessas duas filas liga uma marca interna antes de repetir e a desliga logo depois. Se a repetição lançar exceção entre as duas linhas, a marca nunca é desligada e aquela fila para de funcionar até o jogo ser reiniciado. A correção é garantir que a marca sempre volte ao estado desligado, qualquer que seja o resultado da repetição, sem enfraquecer a proteção contra reentrada que a marca existe para dar. É a mesma classe de bug corrigida no LoadAmmoAnim 1.8.19 (estado "em andamento" preso por um caminho de saída que pula a limpeza).

## Comportamento atual

- Com `Queue Held Inputs` ligada, segurar Mirar ou Recarregar enquanto outra ação ocupa as mãos faz o mod repetir o comando a cada ~0,1 s até o jogo aceitar ou a tecla ser solta.
- Cada fila (Mirar, Recarregar) tem sua própria marca de "tentativa em andamento", ligada antes de reenviar o comando e desligada depois. Enquanto está ligada, a fila ignora novos pedidos — é a proteção contra a repetição disparar a si mesma em laço.
- Se o reenvio lançar exceção (ex.: o controlador de mãos foi destruído no meio da troca, ou o jogo rejeita o comando com erro), a marca fica ligada. O repetidor captura o erro, registra no log e para a tentativa corrente, mas **não** desliga a marca.
- Depois disso, toda tentativa daquela fila é ignorada pelo resto da sessão do jogo (não só da raid): segurar Mirar/Recarregar ocupado deixa de enfileirar. O jogador só nota que "a fila parou de funcionar".
- Não foi reproduzido em jogo; o defeito foi encontrado por leitura de código.

## Comportamento desejado

- Uma exceção durante a repetição não deixa nenhuma fila desabilitada: a marca de "tentativa em andamento" é sempre desligada ao fim da tentativa, com sucesso, falha ou exceção.
- Enquanto uma tentativa está de fato em curso, a proteção contra reentrada continua valendo exatamente como hoje (a repetição não dispara a si mesma).
- A exceção continua sendo registrada no log e a tentativa corrente continua sendo encerrada, como hoje.
- Sem exceção, a fila se comporta exatamente como hoje.

## Critérios de aceite

- [ ] Se o reenvio de Mirar lança exceção, a próxima vez que o jogador segurar Mirar enquanto outra ação está em andamento a fila volta a repetir o comando normalmente (sem reiniciar o jogo).
- [ ] O mesmo vale para Recarregar.
- [ ] A exceção continua registrada no log do BepInEx com a tecla correspondente, e a tentativa corrente para (sem laço de repetição infinito).
- [ ] Sem exceção, Mirar e Recarregar enfileirados se comportam como hoje: repetem até aceitar ou até soltar a tecla, e o resultado final é o mesmo.
- [ ] Durante uma tentativa em curso, o reenvio não consegue disparar a si mesmo (a proteção contra reentrada segue ativa); verificável em tentativa normal sem exceção, sem laço nem pilha de chamadas crescente.
- [ ] Verificação do cenário de exceção: como não há como provocá-lo de forma confiável em jogo, é feita por injeção de falha em build de teste (forçar o reenvio a falhar uma vez) ou por teste que simule a exceção; a injeção não pode permanecer no build entregue.
- [ ] **Fika/multiplayer:** N/A com justificativa a confirmar na spec técnica: as duas filas só reagem ao jogador local e não enviam nada pela rede; a correção não altera nenhum pacote. <!-- review: N/A frágil em Fika — a fila de Mirar filtra o jogador local, mas a de Recarregar não mostra filtro explícito; a spec técnica deve provar que só o tradutor de input do jogador local chega ali (AP-02) e que a marca estática não é compartilhada com peers/host. -->
- [ ] **Estado entre raids:** a marca é de vida da sessão do jogo, não da raid; depois da correção ela nunca fica ligada ao fim de uma tentativa, então raid1 (com exceção na fila) → saída → raid2, morte ou alt-F4/MIA começam com a fila habilitada.

## Corner cases

- [ ] O controlador de mãos é destruído entre o início do reenvio e a chamada do comando (troca de arma, comer, granada).
- [ ] Exceção na primeira tentativa e sucesso na seguinte, com a tecla ainda segurada.
- [ ] Mirar e Recarregar disparando ao mesmo tempo (as marcas são independentes; uma exceção em uma não pode afetar a outra).
- [ ] Opção `Queue Held Inputs` desligada e ligada no meio da sessão depois de uma exceção.
- [ ] Interação com outros mods que reenviam os mesmos comandos (ex.: mods de recarga/animação): a marca não pode ficar presa por causa de uma exceção vinda deles.
- [ ] Exceção lançada exatamente no frame em que a tecla é solta.
- [ ] Exceção lançada dentro de uma chamada que, por sua vez, tenta reenviar o comando (reentrada): continua bloqueada, e a marca do nível externo é desligada uma única vez, ao sair dele.

## Fora de escopo

- [ ] A definir <!-- review: decisão humana — candidatos: (a) a marca `IsReloading` da recarga pelo menu de contexto, que só é desligada se a ação original terminar sem exceção; (b) varrer o resto do UIFixes por outras marcas estáticas ligadas/desligadas sem proteção; (c) qualquer mudança no tempo (~0,1 s) ou nas teclas da fila. Não inferi; marcar o que vale. -->

## Referências

- Mesma classe de bug: LoadAmmoAnim 1.8.19 / ContinuousLoadAmmo 1.2.1 (estado preso após um caminho de saída que pula a limpeza).
- Memória do mod: snapshot de 2026-10-28 (Sessão 12); sem pendência 🔴; relacionadas só validações 🟡 de outros itens (P-8.2, P-9.2).
- Auditoria de origem: conversa de 2026-10-31 (verificação de proteção contra troca externa de mãos em Stances, ICM e UIFixes).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-31 | Item criado via `/add-backlog-item` |
| 2026-10-31 | Revisão `/review-spec` — 4 gaps + 1 corner case corrigidos (proteção contra reentrada explicitada como invariante, critério de reentrada, forma de verificar o cenário de exceção, N/A de Fika marcado como frágil, causa do bug detalhada); 2 trechos marcados com `<!-- review: -->` |
