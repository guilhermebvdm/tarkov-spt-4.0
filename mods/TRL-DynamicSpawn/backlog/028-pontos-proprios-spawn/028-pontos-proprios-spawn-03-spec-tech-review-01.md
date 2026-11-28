# 028 — pontos-proprios-spawn · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [028-pontos-proprios-spawn-02-spec-tech.md](028-pontos-proprios-spawn-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** `CustomSpawnPoint : ISpawnPoint` existe com `CorePointId` e `IsSnipeZone` (`CustomSpawnPoint.cs`); o motor só lê `Position` e `CorePointId` do ponto ao spawnar sobre uma lista (`BotSpawner.cs:908-911`); com `forcedSpawn` o `IsValidSpawn` é pulado (`:527-537`); as chaves das listas (`bigmap`, `factory4_day`, ...) batem com `MapNameHelper.Normalize`; `Patches.cs:672` usa `botZone.SpawnPoints`; as quatro chaves `enableCustom*` estão `true` e as listas de Labs, Streets, Labyrinth e Sniper estão vazias.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟡 Importante | A atribuição de zona por `GetClosestZone` usa pontos de patrulha, não pontos de spawn | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟢 Menor | Mudança de comportamento na primeira raid depois da atualização sem aviso ao usuário | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-09

**A atribuição de zona por `GetClosestZone` usa pontos de patrulha, não pontos de spawn**

**Problema:** O §1.1 atribui cada ponto próprio à zona devolvida por `BotSpawner.GetClosestZone(pos, out dist)`. Esse método mede a distância até os **pontos de patrulha** (`GetClosestZone(position, ZonesPatrols, out dist)`, `BotSpawner.cs:445-447`), não até os pontos de spawn da zona. O mesmo §1.1 copia o `CorePointId` do ponto do jogo mais próximo **dentro dessa zona**. Se a zona de patrulha mais próxima não for a zona do ponto de spawn mais próximo, o ponto próprio cai numa zona cujos pontos de spawn estão longe, e o `CorePointId` copiado vem de um vizinho distante. O filtro `(kind == Sniper) != zone.SnipeZone` descartaria ainda pontos comuns legítimos que caem perto de uma zona de sniper.

**Por que importa:** O bot pode nascer com o grupo de caminho (`StartCorePoint`) errado e andar mal, ou o ponto próprio ser descartado sem motivo; fica difícil de diagnosticar.

**Sugestão:** Atribuir pela **cercania de pontos de spawn**: percorrer `zones[i].SpawnPoints` uma vez por ponto próprio e escolher o ponto do jogo mais próximo que seja do tipo compatível (comum para PMC/Scav, de sniper para Sniper, com `SpawnPointHelper.IsSniperSpawnPoint`). A zona do ponto vencedor vira a zona do ponto próprio e o `CorePointId` do mesmo ponto vira o dele. Remove a dependência de `GetClosestZone` e do filtro `SnipeZone`. Descartar o ponto próprio se a distância ao vizinho passar de um teto (sugestão: 60 m) com aviso único.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Atribuição pelo ponto de spawn do jogo mais próximo e compatível (até 60 m), com zona e `CorePointId` herdados; `GetClosestZone` e o filtro `SnipeZone` saem.

---

### PA-01-02 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Mudança de comportamento na primeira raid depois da atualização sem aviso ao usuário**

**Problema:** As quatro chaves já estão `true` (§7 reconhece). A spec não diz como o usuário percebe que os pontos próprios passaram a valer, e o log só registra `Pontos próprios carregados` com `LogInfo` por tipo.

**Por que importa:** Quem não lembra que as chaves estavam ligadas vê bots nascerem em lugares novos sem explicação.

**Sugestão:** Registrar, no início de cada raid com a chave ligada, um `LogInfo` único com a contagem somada por tipo e uma frase fixa ("pontos próprios ativos: X de PMC, Y de Scav"), e citar o rollout no asbuild do item.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `LogInfo` único de rollout por raid e registro no asbuild.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-02 resolvidos na spec técnica (todos aceitos pelo usuário) |
