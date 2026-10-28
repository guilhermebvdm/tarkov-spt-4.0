# 002 — diag-maos-travadas-escada

**Mod:** Climbable Ladders
**Status:** Backlog
**Criado:** 2026-10-24

## Visão geral

Ao subir ou descer uma escada o jogador local guarda a arma (correto). Ao terminar a ação, a arma deveria voltar à mão, mas às vezes a mão fica vazia e travada: nenhuma tecla de arma funciona e só o reset do mod HandsAreNotBusy (tecla END) destrava. Esse reset resolve várias causas diferentes, então o fato de funcionar não diz qual delas ocorreu. Esta rodada é **somente diagnóstico**: registrar no log o estado real das mãos no fim da ação, para descobrir qual trava fica presa. A correção vem num item seguinte, com base no log.

## Comportamento atual

- Ao entrar na escada o mod guarda a arma; ao sair (destruição do controlador de escada) agenda a devolução da arma, depois de esperar o fim de vaulting/interação e de normalizar o estado de mãos (limpa eventos de inventário pendentes e o status de processo do jogador).
- Mesmo com essa normalização, a mão às vezes continua vazia e travada. O log do mod hoje só avisa quando normaliza o status de processo (sem dizer o valor anterior nem o que estava na fila) e quando o reequip falha (sem logar o sucesso nem a ausência de resposta).
- Não existe registro do estado real das mãos no fim da ação, nem do que acontece nos segundos seguintes. Não dá para distinguir entre as causas candidatas: troca de arma presa, mão ainda em ação, reequip rodando cedo demais (animação de sair da escada ainda ativa) ou algo religando a "zona de buffer" depois.

## Comportamento desejado

Nenhuma mudança de comportamento. O mod passa a escrever, só para o jogador local, linhas de log com a etiqueta `[Hands-Diag:Ladders]`:

1. **Snapshot do fim da ação**, em três momentos: (a) antes de qualquer normalização que o mod já faz, (b) logo depois de pedir a devolução da arma, (c) 1,5 s depois. Cada snapshot informa a ação que terminou (subiu, desceu, saiu pelo topo, saiu pela base, caiu, interrompido) e o estado das mãos e dos travamentos relevantes do jogo.
2. **Resultado do reequip:** o resultado do pedido de devolver a arma; se a resposta não vier em 3 s, uma linha dizendo isso.
3. **Mão vazia:** se 1,5 s depois a mão continuar vazia, uma linha extra `MÃO VAZIA após <ação>`.
4. **Normalização de status:** quando o mod normalizar o status de processo, o aviso passa a incluir o valor anterior e o que estava na fila.

O diagnóstico nunca pode quebrar a escada (qualquer erro dentro dele é engolido), não roda por frame e não cria opção nova no F12.

## Critérios de aceite

- [ ] Ao terminar uma ação de escada do jogador local, o log do BepInEx contém um snapshot `[Hands-Diag:Ladders]` capturado **antes** das normalizações, com a ação (`acao=`) e todos os campos pedidos (tipo do controlador de mãos e item, última arma equipada, zona de buffer e permissão de manipular na zona, status de processo e fila pendente, troca de arma em andamento com os tipos dos eventos de inventário, mão em ação, animação de interação ativa, estado propício a input de mão, e se o componente de escada ainda existe no jogador).
- [ ] Existem mais dois snapshots com os mesmos campos: um logo após pedir a devolução da arma e outro 1,5 s depois, identificáveis como tais no texto da linha.
- [ ] O resultado do pedido de devolver a arma (sucesso/falha e erro) aparece no log; se nenhuma resposta chegar em 3 s, aparece uma linha informando a ausência de resposta.
- [ ] Se 1,5 s depois do fim a mão estiver vazia, aparece a linha `MÃO VAZIA após <ação>`; se a arma voltou, essa linha não aparece.
- [ ] O aviso "Normalizando ProcessStatus" passa a mostrar o valor anterior e o conteúdo da fila pendente.
- [ ] Nenhum comportamento de escada muda (subir, descer, sair, devolver arma, tempos e ordem das operações iguais às da versão anterior) e nenhuma ConfigEntry nova é criada; versão do plugin sobe um patch.
- [ ] **Fika/multiplayer:** apenas o jogador local gera linhas `[Hands-Diag:Ladders]`; jogadores observados (remotos) nunca geram. Nada novo é enviado pela rede; nenhum pacote, estado ou componente do lado Fika é alterado.
- [ ] **Estado entre raids:** nenhum estado do diagnóstico sobrevive ao fim do raid/morte/alt-F4; tarefas pendentes (o snapshot de 1,5 s e o timeout de 3 s) terminam sozinhas se o jogador sumir ou a raid acabar, sem gerar log errado na raid seguinte.

## Corner cases

- [ ] Jogador morre na escada ou logo depois de sair: nenhum snapshot/reequip é feito para jogador morto, e nenhum erro vaza.
- [ ] Jogador entra em outra escada (ou reentra na mesma) antes dos 1,5 s: os snapshots atrasados da ação anterior continuam rotulados com a ação anterior, sem se misturar com a nova.
- [ ] Mão vazia **de propósito** (o jogador não tinha arma equipada, ou guardou a arma à mão durante a escada): a linha `MÃO VAZIA` não deve ser tratada como falha sem contexto — o snapshot informa se havia "última arma" para devolver.
- [ ] A saída acontece por morte do componente (cena trocada, escada destruída) com o jogador ainda vivo: a `acao=` vira `interrompido` e o diagnóstico ainda registra o estado.
- [ ] O estado interno consultado não existe/muda de nome numa versão futura do jogo: o campo aparece como indisponível no log, sem exceção.
- [ ] Callback do reequip chega depois dos 3 s: o log mostra primeiro a ausência de resposta e depois o resultado tardio, sem duplicar mensagens nem lançar erro.
- [ ] Interação com o reset do HandsAreNotBusy (END) no meio da janela de 1,5 s: o snapshot mostra o estado resultante sem interferir no reset.

## Fora de escopo

- [ ] Qualquer correção do bug (mudar ordem, tempos ou normalizações do reequip) — vem no item seguinte, depois do log.
- [ ] Alterar o componente do jogador observado (mod `TRL-FikaSync-ClimbableLadders`), o FIKA ou qualquer outro mod.
- [ ] Opção de ligar/desligar o diagnóstico no F12.
- [ ] Mudar o formato `[Hands-Diag:<Mod>]` usado em outros mods.

## Referências

- [001-sync-escada-invasao-raid-01-spec.md](../001-sync-escada-invasao-raid/001-sync-escada-invasao-raid-01-spec.md) — outro item do mesmo mod
- Memória do mod: [sessions.md](../../memory/sessions.md) — Sessões 2 e 3 já tentaram corrigir "Busy Hands" (CR-01-01 a CR-01-03); o bug persiste.
- Log nativo do jogo: `Logs/log_*/*traces.log` ("error null take to hands").

## Histórico

| Data | Evento |
|---|---|
| 2026-10-24 | Item criado via `/add-backlog-item` |
