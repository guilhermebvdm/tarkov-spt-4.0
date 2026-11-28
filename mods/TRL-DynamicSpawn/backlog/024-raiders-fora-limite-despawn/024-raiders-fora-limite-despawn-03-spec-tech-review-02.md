# 024 — raiders-fora-limite-despawn · Review Técnica 02

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [024-raiders-fora-limite-despawn-02-spec-tech.md](024-raiders-fora-limite-despawn-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-02-MM` (review 02, ponto MM). Esta rodada cobre a **adição posterior à review 01**: elegibilidade do grupo inteiro no teleporte (§0.8, §1.C, stub do `BotDespawnManager`, §7, §8). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nada de pacote FIKA nem de itens).

✅ Os seis pontos da review 01 (PA-01-01 a PA-01-06) estão resolvidos na spec e não voltam.

**Conferido e correto (sem achado):** as linhas citadas no §0.8 batem com `BotDespawnManager.cs` (`GetGroupMembers` `:689-760`, `AttemptToTeleportGroup` `:766-872`, ponto único `:806`/`:427`, cooldown do grupo `:779-790`, desvio de ±1,5 m e movimentação `:816-865`, ajuste ao NavMesh `:836-839` com raio 1 m e mantendo a posição bruta quando falha). `IsBotVisibleToPlayer` (`:287-312`) existe, é de instância e só devolve verdadeiro quando o jogador olha para o bot (`dot > 0.5`) e não há obstáculo no `Linecast`, e `Vector3.Distance(bot.Position, human.Position)` da varredura (`:220`) equivale ao `sqrMagnitude < bubbleSq` do stub. O representante continua sendo `groupMembers[0]` (`bot` é adicionado primeiro em `GetGroupMembers`), então "um membro exato no ponto" é coerente.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-02-01 | C — Erro de Lógica | 🟡 Importante | O critério "≤ 1,5 m do ponto" não é cumprido pelo stub | ✅ Resolvido |
| PA-02-02 | C — Erro de Lógica | 🟡 Importante | A reconferência usa outra fonte de bolha e de mapa que a varredura | ✅ Resolvido |
| PA-02-03 | A — Gap | 🟢 Menor | `CollectAliveHumans` e `_humansBuffer` sem definição completa | ✅ Resolvido |
| PA-02-04 | B — Edge Case | 🟢 Menor | Reconferência sem nenhum humano vivo devolve "elegível" | ✅ Resolvido |
| PA-02-05 | A — Gap | 🟢 Menor | `IsGroupEligibleForTeleport` é o ponto de extensão dos itens 027 e 029 | ✅ Resolvido |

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

### PA-02-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-09

**O critério "≤ 1,5 m do ponto" não é cumprido pelo stub**

**Problema:** a spec funcional 024 exige que, depois do teleporte, "nenhum membro esteja a mais de 1,5 m do ponto do grupo". O código atual sorteia o desvio por eixo, `Range(-1.5, 1.5)` em X e em Z (`BotDespawnManager.cs:823`), o que dá até 1,5·√2 ≈ 2,1 m no plano. Em cima disso o §5 do stub aplica `NavMesh.SamplePosition` com raio de 1 m e, se falhar, de 2,5 m, e cada ajuste pode deslocar o bot para fora do raio de 1,5 m. O pior caso do stub fica perto de 4,6 m (2,1 + 2,5).

**Por que importa:** o critério de aceite não pode ser verificado como escrito, e um seguidor a 4 m do líder fica fora de vista e longe do grupo, que é justamente o efeito que a regra quer evitar.

**Sugestão:** (1) trocar o desvio por eixo por um desvio em disco de raio 1,5 m (`Random.insideUnitCircle * 1.5f`); (2) no §5 e no §1.C, retirar o passo de 2,5 m: tentar `SamplePosition` a 1 m e, se falhar, usar `spawnPoint.Position` (ponto do jogo, sabidamente válido); o pior caso passa a ser 1,5 + 1,0 = 2,5 m; (3) ajustar o texto e o critério da spec funcional para "no máximo 2,5 m do ponto do grupo" (a mudança de 1,5 m para 2,5 m é só de medida, o comportamento "junto, no mesmo ponto" é o mesmo).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Desvio em disco de 1,5 m, ajuste de NavMesh de 1 m e queda para o ponto exato; teto de 2,5 m nas duas specs.

---

### PA-02-02 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-09

**A reconferência usa outra fonte de bolha e de mapa que a varredura**

**Problema:** a varredura obtém `mapSettings` com `_currentLocation` (`BotDespawnManager.cs:146`) e usa `despawnDist = SpawnBubbleDistance` (com queda para 300 m, `:184-185`). O stub da reconferência, dentro de `AttemptToTeleportGroup`, calcula `bubble` a partir de `mapSettings`, que lá vem de `gameWorld.MainPlayer?.Location` (`:792, :798`). No host headless, ou em qualquer momento em que `MainPlayer` for nulo ou sem `Location`, `mapName` fica vazio, `mapSettings` vem nulo e a bolha da reconferência vira 300 m, enquanto a varredura usou, por exemplo, 600 m na Labs.

**Por que importa:** a reconferência pode aprovar um grupo que a varredura reprovaria (ou o contrário) pela simples diferença de fonte, e o critério "reconferida na hora de teleportar" fica inconsistente.

**Sugestão:** guardar a bolha usada na varredura em um campo de instância (`_lastBubbleDist`, escrito junto de `despawnDist`) e usá-lo na reconferência, em vez de recalcular a partir de `MainPlayer`. Registrar no §5 e no §7 que a fonte é única. Não alterar o restante de `AttemptToTeleportGroup` (que continua usando o próprio `mapName` para a distância mínima e o `GetValidTeleportPoint`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Campo `_lastBubbleDist` escrito pela varredura e lido pela reconferência.

---

### PA-02-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**`CollectAliveHumans` e `_humansBuffer` sem definição completa**

**Problema:** o stub chama `CollectAliveHumans(gameWorld, _humansBuffer)` e usa `_humansBuffer`, sem declarar o campo nem a função, e o texto diz "mesma lógica do início da varredura (~linhas 160-176)". Há, na verdade, três variantes dessa coleta: a da varredura (`:162-171`, `p.IsYourPlayer || !p.IsAI`, sem headless, com queda para `MainPlayer` em `:173-176`), a de `GetValidTeleportPoint` (`:436-450`, `p.IsAI && !p.IsYourPlayer` fora, sem headless) e a do `TryToSpawnInZoneAndDelayPatch`.

**Por que importa:** quem codar a função sem esse detalhe pode divergir da varredura (esquecer o filtro de headless ou a queda para `MainPlayer`).

**Sugestão:** declarar no §5 `private readonly List<Player> _humansBuffer = new List<Player>(8);` e `CollectAliveHumans(GameWorld gw, List<Player> into)` com a lógica **idêntica à da varredura** (incluindo `IsHeadlessPlayer` e a queda para `MainPlayer`), e fazer a própria varredura chamar essa função no lugar do trecho `:162-176` para existir uma só cópia. `GetValidTeleportPoint` fica como está (fora de escopo).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `CollectAliveHumans` e `_humansBuffer` definidos no stub, com a lógica idêntica à da varredura (inclusive headless e queda para `MainPlayer`); a varredura passa a chamar a função.

---

### PA-02-04 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Reconferência sem nenhum humano vivo devolve "elegível"**

**Problema:** com a lista de humanos vazia, os laços internos de `IsGroupEligibleForTeleport` não rodam e a função devolve `true`. A varredura já descarta o caso (`alivePlayers.Count == 0 → continue`, `:178-179`), mas a reconferência acontece depois, na vez do grupo, e todos os jogadores podem ter morrido nesse intervalo.

**Por que importa:** o grupo seria teleportado numa raid sem humano vivo, sem motivo, e `GetValidTeleportPoint` com `players.Count == 0` não tem critério de bolha.

**Sugestão:** no stub da reconferência, tratar `_humansBuffer.Count == 0` como "não elegível" e sair sem cooldown, com o mesmo log de debug.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Sem humano vivo a reconferência devolve não elegível, sem cooldown.

---

### PA-02-05 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**`IsGroupEligibleForTeleport` é o ponto de extensão dos itens 027 e 029**

**Problema:** o item 027 vai exigir "nenhum membro em combate" e o 029 "grupo não está em formação" na mesma decisão. Se cada item inserir as condições onde achar melhor (varredura, reconferência, função), as regras se espalham. O stub também usa `NavMesh`/`NavMeshHit` sem o prefixo `UnityEngine.AI` que o arquivo usa (`BotDespawnManager.cs:836`).

**Por que importa:** manutenção; risco de a reconferência não aplicar uma das regras que a varredura aplica.

**Sugestão:** registrar no §7 que `IsGroupEligibleForTeleport` é o **único** ponto de decisão (varredura e reconferência chamam a mesma função) e que os itens 027 e 029 acrescentam as condições dentro dela, na ordem: especial → formação (029) → combate (027) → bolha → visão (mais barato primeiro). Usar `UnityEngine.AI.NavMesh` e `UnityEngine.AI.NavMeshHit` no stub.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `IsGroupEligibleForTeleport` registrada como ponto único de decisão no §7, com a ordem das condições; stub com prefixo `UnityEngine.AI`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 02 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-02-01 a PA-02-05 resolvidos na spec técnica |
