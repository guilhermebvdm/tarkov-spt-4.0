# 031 — grupo-fechado-faccao-mista · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [031-grupo-fechado-faccao-mista-02-spec-tech.md](031-grupo-fechado-faccao-mista-02-spec-tech.md)
**Data:** 2026-11-10

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma. Docs: `spt-antipatterns.md`.

**Pergunta do usuário (delay entre membros + grupo fechado):** pelo desenho, o seguidor entra no grupo dele mesmo depois de o líder já ter fechado o grupo. O fechamento só esconde o grupo da **busca** do jogo (`BotZoneGroupsDictionary.cs:66`), e o patch entrega ao seguidor o grupo do próprio ticket sem passar por essa busca. Ao conferir esse caminho achei o furo **PA-01-01**: a checagem de "grupo com membro vivo" falha enquanto o líder ainda não foi ativado. Isso partiria o grupo justamente no cenário do delay.

**Conferido e correto (sem achado):**
- `Locked` só é lido na busca da zona.
- `GetGroupAndSetEnemies` é o único ponto de atribuição de grupo (`BotCreatorClass.cs:203`).
- `AddEnemy` recusa membros (`BotsGroup.cs:643-649`) e `RemoveEnemy` também limpa `Neutrals` e a memória dos membros (`:733-748`).
- O SAIN não trata membro do próprio grupo como inimigo (`SAIN/Classes/Bot/EnemyControllers/EnemyListController.cs:331-334`) e decide inimigo pela lista do grupo do jogo (`:354`). Com a `RemoveEnemy` do §1.D, o risco de fogo amigo pelo SAIN cai para o intervalo antes da primeira remoção.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | "Grupo com membro vivo" lido de `Members`, que só é preenchido na ativação: o seguidor criaria outro grupo | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🔴 Bloqueador | Grupo novo de Scav substitui o grupo registrado da zona e deixa grupos órfãos | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟡 Importante | Líder de grupo misto morre: a troca do jogo só promove seguidor da mesma facção | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟢 Menor | `ModGroupTicket` privado em método público não compila | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-11-10

**"Grupo com membro vivo" lido de `Members`, que só é preenchido na ativação: o seguidor criaria outro grupo**

**Problema:** o stub decide entre "entrar no grupo do ticket" e "criar grupo novo" com `HasAliveMember(ticket.Group)`, que percorre `BotsGroup.Members`. Mas o bot só entra em `Members` quando é **ativado**: `AddMember` recusa bot que não está `Active` (`BotsGroup.cs:953-956`), e a ativação (`BotOwner.cs:960-990`, `BotState = Active` em `:980`) vem depois do `PreActivate` que recebe o grupo (`BotCreatorClass.cs:203`). Com o espaçamento de 0,8 a 1,8 s entre membros, e mais ainda com FIKA, o segundo membro chega com o líder ainda não ativado: `Members` vazio → "sem membro vivo" → `ForceNewGroup` → grupo novo e travado. O grupo se parte em vários grupos de um.

**Por que importa:** quebra o objetivo do item no cenário mais comum (esquadrão com espaçamento) e é exatamente a dúvida do usuário.

**Sugestão:** o ticket guarda a própria lista de bots que já receberam aquele grupo (`ticket.Bots`, preenchida no Prefix/Postfix do patch). "Tem membro vivo" passa a ser: algum bot dessa lista com `!IsDead` e (`HealthController == null` ou `IsAlive`). Bot ainda não ativado conta como vivo. `BotsGroup.Members` não é usado para essa decisão.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário; incorporado à spec técnica (§10): o ticket guarda os próprios bots e "tem membro vivo" é lido dessa lista, nunca de `BotsGroup.Members`.

---

### PA-01-02 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-11-10

**Grupo novo de Scav substitui o grupo registrado da zona e deixa grupos órfãos**

**Problema:** quando o jogo cria um grupo comum (não boss/follower, que é o caso do Scav), ele o registra com `Groups.Add(zone, side, group, false)` (`BotSpawner.cs:362`). Esse registro **substitui** o grupo anterior do mesmo papel na zona: `Data[initialBotType] = gr` (`GClass575.cs:118-122`). Para PMC, Raider, Rogue e bosses (boss/follower), o registro vai para um `HashSet` e não substitui nada (`:113-116`). Forçando um grupo novo para cada grupo ou Scav sozinho do mod, cada grupo anterior de Scav da zona some do registro e vira órfão. O registro é o que o jogo percorre para:
- cadastrar inimigos de cada bot novo (`method_4`, `BotSpawner.cs:861-877`);
- avisar todos os grupos de um jogador novo (`method_6` → `AddPlayer`, `:888-893`), por exemplo um convidado FIKA que entra no meio da raid.

**Por que importa:** grupos de Scav órfãos deixam de receber, na criação, os PMCs e jogadores que chegam depois. O efeito provável é Scav sem reagir a quem entrou depois até ser atacado ou ver o alvo. Isso não acontece hoje: o jogo reaproveita o grupo de Scav da zona em vez de criar outro.

**Sugestão:** para papel não boss/follower, o Prefix guarda o grupo registrado do mesmo papel na zona antes da chamada. No Postfix, se havia um diferente do novo, o mod devolve esse anterior ao registro e registra o novo pela lista sem chave (`BotZoneGroupsDictionary.AddNoKey`, `:91-`, que o jogo usa no modo todos contra todos; `GetGroups` percorre essa lista também). Assim nenhum grupo some do registro e o novo continua fechado (`Locked`). Para papéis boss/follower nada muda.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário; incorporado à spec técnica (§10): para papel não boss/follower, o grupo registrado anterior é devolvido ao registro e o novo entra pela lista sem chave (`AddNoKey`).

---

### PA-01-03 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-10

**Líder de grupo misto morre: a troca do jogo só promove seguidor da mesma facção**

**Problema:** quando o chefe morre, o jogo sorteia um seguidor para chefe só se houver mais de um seguidor **e** só entre os de **mesmo papel** do chefe morto (`BossGroup.cs:20-26`, `botOwner.IsRole(boss.Role)`). Num grupo misto, se o líder BEAR morre e sobram só USEC (ou se o sorteado for de outra facção), ninguém vira chefe. O 029 decidiu que, fora do nascimento, o mod não mexe na liderança. A spec funcional deste item diz que "o novo líder pode ser de outra facção", o que hoje não aconteceria.

**Por que importa:** o grupo continua aliado entre si, mas sem chefe os membros deixam de seguir alguém (cada um patrulha sozinho). Isso é visível em grupos mistos depois da primeira baixa.

**Sugestão (decisão do usuário):**
- **(a)** Aceitar: sem chefe depois da morte do líder num grupo misto, como o jogo já faz com grupos de 2. Corrigir a spec funcional para dizer isso.
- **(b)** Exceção restrita ao 029: só nos grupos do próprio mod, quando o chefe morre e o jogo não promove ninguém em até 2 s, o mod nomeia o seguidor vivo mais próximo, de qualquer facção, aplicando a mesma regra de checar antes de nomear e nunca rebaixar.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever) — opção (b)

**Resolução:** usuário escolheu **(b)** (recomendação): nos grupos do mod, se o jogo não promover ninguém em até 2 s após a morte do chefe, o mod nomeia o seguidor vivo mais próximo, de qualquer facção, checando antes e nunca rebaixando. Spec funcional e técnica (§10) atualizadas.

---

### PA-01-04 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-10

**`ModGroupTicket` privado em método público não compila**

**Problema:** o stub declara `private sealed class ModGroupTicket` e um `public bool TryGetGroupTicket(..., out ModGroupTicket t)`, chamado pelo patch. O C# recusa um tipo privado na assinatura de um método público (acessibilidade inconsistente).

**Por que importa:** é erro de compilação; trivial, mas a spec deve refletir o desenho real.

**Sugestão:** o patch chama dois métodos do `DynamicSpawnManager` que escondem o ticket: `internal bool TryGetModGroup(string profileId, out BotsGroup group, out bool hasAliveBot)` e `internal void OnModGroupAssigned(string profileId, BotOwner bot, BotsGroup group, bool created)`. A classe do ticket continua privada.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário; incorporado à spec técnica (§10): `TryGetModGroup`/`OnModGroupAssigned` internos, ticket privado.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-10 | Review técnica 01 criada via `/review-technical-spec` (inclui a pergunta do usuário sobre delay entre membros e grupo fechado) |
| 2026-11-10 | Usuário aceitou os 4 pontos (PA-01-03 opção b); spec técnica atualizada (§10) |
