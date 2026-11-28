# 029 — grupos-lider-chefe-guardas · Review Técnica 02

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [029-grupos-lider-chefe-guardas-02-spec-tech.md](029-grupos-lider-chefe-guardas-02-spec-tech.md) (reescrita de 2026-11-09, regra de liderança do usuário)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-02-MM` (review 02, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 6 · Total: 6

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma. Docs técnicos: `spt-antipatterns.md` (obrigatório).

Os pontos da review 01 foram tratados na versão anterior da spec e, com a reescrita, deixaram de existir: PA-01-01 (espera de 20 s) foi substituído pela regra "quem nasce primeiro lidera", PA-01-03 (`_lastSpawnDeferred`) por `CancelForming`, e PA-01-04 (fase 2C dependente de log) pela decisão do usuário de aplicar a 2C. PA-01-02 (`_hadPeerThisRaid`) continua na spec.

**Conferido e correto (sem achado):**
- `OnBotCreated` (`BotSpawner.cs:1007`) dispara antes de `SetBoss` (`:1012-1016`).
- `StopSpawn()` (`BotCreationDataClass.cs:142-146`) cancela o token; um bot criado depois do cancelamento é retirado do mapa sem `OnBotCreated` (`BotSpawner.cs:981-995`); a fila de atraso também respeita o cancelamento (`:919`).
- `IamBoss` só é escrito por `SetBoss` (`BotBoss.cs:155`).
- O prefix do mod preenche uma lista vazia (`Patches.cs:658`, `:790-791`).
- Chefe e seguidor do mesmo lado na mesma zona caem no mesmo `BotsGroup` (`BotSpawner.cs:320-343`, `Groups.TryGetValue(zone, side, role, …, isBossOrFollower)`).
- As linhas do mod citadas na §0 conferem por busca no código atual (depois de 024 a 026).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-02-01 | A — Gap | 🟡 Importante | A corrotina do chefe precisa criar perfil e pré-carregar como o grupo comum, sem duplicar ~100 linhas | ✅ Resolvido |
| PA-02-02 | B — Edge Case | 🟡 Importante | `finally` de corrotina parada não roda: handler do chefe fica assinado | ✅ Resolvido |
| PA-02-03 | B — Edge Case | 🟢 Menor | Guardas precisam nascer na zona real do chefe e ser ligados mesmo se chegarem tarde | ✅ Resolvido |
| PA-02-04 | B — Edge Case | 🟢 Menor | A segunda tentativa repete a mesma zona que pode ter sido a causa da falha | ✅ Resolvido |
| PA-02-05 | A — Gap | 🟢 Menor | Pedidos do chefe e dos guardas sem `IsGeneratingDynamicWave` e sem a instrumentação do 021 | ✅ Resolvido |
| PA-02-06 | A — Gap | 🟢 Menor | Seguidor com ponto escolhido pelo mod pula a checagem de bolha/visão do prefix (afeta o 030) | ✅ Resolvido |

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

### PA-02-01 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**A corrotina do chefe precisa criar perfil e pré-carregar como o grupo comum, sem duplicar ~100 linhas**

**Problema:** o stub de `SpawnBossWithGuardsCoroutine` diz "cria o perfil do chefe" e "cada guarda", mas hoje isso só existe dentro de `SpawnGroupBotsCoroutine`. São cerca de 100 linhas (`DynamicSpawnManager.cs:1458-1578`): `BotCreationDataClass.Create`, nova tentativa em 0,1 s, recuo para dificuldade normal, pré-carregamento de bundles e instrumentação PERF. Copiar esse bloco duas vezes (chefe e guarda) cria três cópias divergentes.

**Por que importa:** o chefe e os guardas perderiam o pré-carregamento (travada ao nascer) ou o recuo de dificuldade (perfil nulo vira falha de tentativa à toa), conforme o que fosse esquecido na cópia.

**Sugestão:** extrair de `SpawnGroupBotsCoroutine` uma corrotina `CreateBotDataCoroutine(role, diff, count, spawnParams, Action<BotCreationDataClass> onDone)` com criação, nova tentativa, recuo e pré-carregamento. `SpawnGroupBotsCoroutine` passa a chamá-la, com o mesmo comportamento de hoje. `SpawnBossWithGuardsCoroutine` usa a mesma corrotina para o chefe e para cada guarda. Perfil nulo do chefe conta como tentativa falha.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

### PA-02-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-09

**`finally` de corrotina parada não roda: handler do chefe fica assinado**

**Problema:** o stub desassina `onBoss` no `finally` da espera, mas a Unity não executa o `finally` de um iterador parado por `StopCoroutine`/`StopAllCoroutines`. É a mesma lição do 026, onde a reserva teve de ser reatribuída. Se a raid acabar durante a espera (`StopSpawnLoops` → `StopAllCoroutines`), o handler continua em `BotSpawner.OnBotCreated`. O mesmo vale para o handler de guardas, se for mantido (PA-02-03).

**Por que importa:** o `BotSpawner` morre com a raid, então não vaza para a próxima. Mas o padrão do repositório (AP de ciclo de vida) exige um ponto de desassinatura explícito, e o handler seguraria a instância até o fim da cena.

**Sugestão:** guardar os handlers ativos de chefe e de guarda numa lista de instância (`_bossUnitHandlers`). Remover da lista ao desassinar normalmente. Em `StopSpawnLoops`, desassinar todos os da lista, junto com os `g.Handler` de `_forming`, e limpar a lista.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

### PA-02-03 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Guardas precisam nascer na zona real do chefe e ser ligados mesmo se chegarem tarde**

**Problema:**
- **Zona:** o stub usa a `zone` da unidade para os guardas. O chefe pode ter nascido em outra `BotZone`, se o prefix ou a fila de atraso o moveram. Chefe e seguidor só caem no mesmo `BotsGroup` se estiverem na mesma zona (`BotSpawner.cs:327`), e a busca do seguidor exige a mesma `BotZone` (`BotFollower.cs:215`).
- **Ligação:** o ligador do stub só liga o guarda que nasce dentro do `staggerDelay`. Com o FIKA, um guarda pode chegar depois.

**Por que importa:** guarda em zona diferente não encontra o chefe e fica solto, que é justamente o defeito que o item corrige.

**Sugestão:**
- Usar `boss.BotsGroup.BotZone` (recuo para `zone`) como zona de todos os guardas.
- Manter o handler dos guardas assinado até o prazo da unidade (30/150 s), registrado em `_bossUnitHandlers` (PA-02-02). Quando um guarda nascer, rodar `AddMember` + `OfferSelf` se o chefe estiver vivo e com `IamBoss`.
- O detector roda no fim desse prazo, ou quando todos os guardas tiverem nascido.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

### PA-02-04 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**A segunda tentativa repete a mesma zona que pode ter sido a causa da falha**

**Problema:** o stub repete a tentativa na mesma `zone`. Se a falha foi da zona (sem ponto válido, ponto bloqueado), a segunda tentativa falha pelo mesmo motivo.

**Por que importa:** a segunda tentativa vira só espera, sem chance real de sucesso.

**Sugestão:** na 2ª tentativa, escolher a zona de novo com a mesma regra do `ProcessWave` para elites: `GetZoneFromConfig(unit.Info, mapa, unit.Role)`, com recuo para a zona da 1ª tentativa. Registrar a zona de cada tentativa no aviso e no erro.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

### PA-02-05 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Pedidos do chefe e dos guardas sem `IsGeneratingDynamicWave` e sem a instrumentação do 021**

**Problema:** todo pedido de spawn do mod é feito com `IsGeneratingDynamicWave = true` em volta da chamada (`DynamicSpawnManager.cs:1604-1612`, `:1642-1650`). Os patches de bloqueio e o prefix dependem dessa flag para reconhecer um spawn do mod. O stub da corrotina do chefe não a menciona. O bot único também abre a janela de materialização do 021 quando a instrumentação está ligada (`:1586-1602`).

**Por que importa:** sem a flag, o pedido do chefe pode ser tratado como spawn do jogo pelos patches do próprio mod.

**Sugestão:** encapsular o pedido num método `RequestModSpawn(zone, data, points)` que liga e desliga a flag em `try/finally` e chama `TryToSpawnInZoneAndDelay(zone, data, false, true, points, true)`. Usar esse método no líder, nos seguidores, no chefe e nos guardas. Abrir a janela do 021 no chefe e nos guardas como no bot único, quando a instrumentação estiver ligada.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

### PA-02-06 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Seguidor com ponto escolhido pelo mod pula a checagem de bolha/visão do prefix (afeta o 030)**

**Problema:** quando o mod passa um ponto ao pedir o seguidor (o ponto da zona mais perto da referência), o prefix desvia logo no começo (`Patches.cs:658`, `if (pointsToSpawn != null && pointsToSpawn.Count > 0) return true;`) e não aplica a checagem de visão nem de bolha. O líder passou por ela, mas o ponto vizinho pode estar à vista. Esse comportamento já existe hoje; a mudança do 029 é só a referência, que passa a ser o primeiro nascido ou `groupPoint`. A spec do 030 cita a pré-escolha "no bot único e no líder" (`030-...-02-spec-tech.md:187`) e não menciona os seguidores.

**Por que importa:** o 030 promete "nunca à vista". Sem tratar o ponto do seguidor, um membro de grupo pode nascer à vista mesmo com o líder escondido.

**Sugestão:** sem código neste item. Registrar na §7 do 029 que o ponto do seguidor não passa pela checagem do prefix, e acrescentar à spec técnica do 030 (antes do `/code-mod` dele) que a escolha do ponto do seguidor também usa `Choose(...)` com a referência do grupo como preferência.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo (descrever)

**Resolução:** aceito pelo usuário em 2026-11-09; incorporado à spec técnica (§10).

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 02 criada via `/review-technical-spec` (após reescrita da spec pela regra de liderança do usuário) |
| 2026-11-09 | Usuário aceitou os 6 pontos; spec técnica atualizada (§10) |
