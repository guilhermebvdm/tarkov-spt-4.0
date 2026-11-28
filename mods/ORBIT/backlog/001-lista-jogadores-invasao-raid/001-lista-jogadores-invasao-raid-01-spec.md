# 001 — Lista de jogadores humanos da IA tática não atualiza pra quem invade a raid em andamento

**Mod:** ORBIT
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O mod adiciona uma camada tática de IA por cima do comportamento padrão de bots (movimentação de esquadrão, teleporte de resgate quando um bot fica preso, atração de esquadrões na direção de jogadores humanos, ajuste de frequência de atualização da IA conforme distância de jogadores). Todos esses sistemas dependem de uma lista de "quais jogadores são humanos" que é montada **uma única vez**, no momento em que os bots da raid são inicializados — bem no início da raid. Essa lista nunca é atualizada depois. Um jogador que invade a raid depois desse momento nunca entra nessa lista, pelo resto da raid inteira, ficando invisível pra todos os sistemas do mod que dependem dela — o mais impactante é o teleporte de resgate de bot preso, que só evita teleportar um bot na frente de um jogador humano se esse jogador estiver na lista; um invasor pode ver um bot literalmente se teleportar bem na sua frente.

## Comportamento atual

- No início da raid, quando os bots são inicializados, o mod monta uma lista de todos os jogadores humanos presentes naquele momento.
- Essa lista é usada por três sistemas do mod: bloqueio de teleporte de resgate perto de jogadores humanos (sempre ativo), atração de esquadrões na direção de jogadores humanos (recurso opcional, hoje desligado por padrão), e ajuste de frequência de atualização de IA conforme proximidade de jogadores humanos (recurso opcional, hoje desligado por padrão).
- A lista nunca é atualizada depois desse momento inicial — jogadores que entram na raid depois (invasão) nunca são adicionados a ela.
- Como o bloqueio de teleporte de resgate está sempre ativo (não é uma opção configurável), esse é o único dos três sistemas que realmente afeta qualquer partida com invasão, independente de configuração.

## Comportamento desejado

- A lista de jogadores humanos usada pela IA tática do mod precisa refletir corretamente todos os jogadores humanos presentes na raid a qualquer momento, incluindo os que entram depois do início (invasão) — não só um snapshot do momento de inicialização dos bots.

## Critérios de aceite

- [ ] Um bot preso (candidato a teleporte de resgate) não é teleportado a menos de 10 metros ou dentro do campo de visão de um jogador humano que invadiu a raid depois do início, exatamente como já acontece hoje para jogadores presentes desde o início.
- [ ] Se o recurso de atração de esquadrão na direção de jogadores humanos estiver ativado, ele considera corretamente jogadores que invadiram a raid, não só os presentes desde o início.
- [ ] Se o recurso de ajuste de frequência de IA por proximidade estiver ativado, ele considera corretamente jogadores que invadiram a raid ao calcular a distância mais próxima.
- [ ] Jogadores que já estavam na raid desde o início continuam funcionando exatamente como hoje em todos os três sistemas — a correção não pode regredir o caso já validado.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início da inicialização dos bots.
- [ ] **Estado entre raids:** N/A — a lista de jogadores humanos é reconstruída do zero a cada raid, sem herdar estado de raids anteriores.

## Corner cases

- [ ] Jogador invade a raid e imediatamente um bot precisa ser teleportado por estar preso — o sistema precisa já reconhecer esse jogador como presente nesse exato momento, sem atraso perceptível.
- [ ] Jogador que estava na raid desde o início desconecta (sai/morre) — a lista precisa parar de considerá-lo, pra não bloquear teleporte de resgate baseado num jogador que não está mais lá.
- [ ] Múltiplos jogadores invadindo em sequência rápida — todos precisam ser reconhecidos corretamente pelos três sistemas, não só o primeiro.
- [ ] Interação com o SAIN (o mod de IA que o ORBIT complementa) — a correção não deve exigir nenhuma mudança no SAIN nem depender de comportamento específico dele além do que já é consumido hoje.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: a lista de jogadores humanos é montada uma única vez no momento de inicialização dos bots da raid (evento que dispara uma vez, no início), e nunca mais atualizada pelo resto da raid.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois) — aqui o efeito é diferente (não afeta se os bots atacam o invasor via SAIN/vanilla, só a camada tática de polimento por cima), mas a causa raiz é estruturalmente a mesma.
- Mod recém-adicionado ao repositório, sem histórico de backlog anterior — este é o primeiro item formal.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) |

## Anotação da reanálise do Cortex (2026-11-04)

Confirmado no bloco O01 (`mods/TRL-Cortex/docs/ORBIT/O01-entrada-gestor.md`): a lista é montada uma vez no construtor de `OrbitManager` (`Core/OrbitManager.cs:74`, com `AllAlivePlayersList`) e passada para `WaypointSystem` e `MovementSystem`. Nenhum fork corrige isso até a 1.2.3. O usuário pediu para manter este item aberto e trabalhar nele mais tarde.

**Anotação (2026-11-05):** falta confirmar se o convidado comum do FIKA, que entra junto no início, já está na lista. Ela é montada em `BotsController.Init`. Se ele não estiver, o problema vale para todo coop, não só para invasão.
