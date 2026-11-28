# 027 — teleporte-combate-limpeza · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [027-teleporte-combate-limpeza-02-spec-tech.md](027-teleporte-combate-limpeza-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** `WipeMemoryResidue` procura campo e `LastEnemy` é propriedade pública com setter (`BotMemoryClass.cs:267-280`), então `memory.LastEnemy = null` compila e funciona; `ComeToPatrol` não existe no dump; `SafeResetBotForTeleport` já zera `GoalEnemy` (`BotDespawnManager.cs:659-686`), o que corrige a premissa das notas do 023. `LeaveData.WannaLeave`, `StartCorePoint { get; set; }`, `PatrollingData.Unpause/RefreshStatus` e `AICorePointsHolder.GetCorePoint(id)` existem. `ISpawnPoint.CorePointId` é `int { get; set; }`.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | O sinal de combate do jogo pode não enxergar o combate quando o SAIN está instalado | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🟡 Importante | A definição de "combate" da spec funcional promete mais do que os sinais entregam | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟢 Menor | Contadores de pulados contam duas vezes e sem ponto de reinício definido | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟢 Menor | Ordem entre `StartCorePoint` e o reset do bot | ✅ Resolvido |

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

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-09

**O sinal de combate do jogo pode não enxergar o combate quando o SAIN está instalado**

**Problema:** `IsBotInCombat` lê `Memory.HaveEnemy`, `IsUnderFire`, `LastTimeHit` e `LastEnemyTimeSeen` (§1.1). O mod do usuário roda com o SAIN (`me.sol.sain` no log do cliente) e o próprio `BotDespawnManager` já trata o SAIN por reflection (`ResetExternalAI`, `:399-425`, com `EnemyController`/`ClearEnemy`). O SAIN mantém seu próprio controle de inimigos; a spec não diz se o `GoalEnemy` do jogo continua refletindo o combate com o SAIN ativo.

**Por que importa:** Com o SAIN, um bot em tiroteio pode devolver "não está em combate" e ser teleportado no meio da luta, que é justamente o que o item evita.

**Sugestão:** Acrescentar ao §1.1 um segundo sinal opcional via reflection cacheada no mesmo padrão do `ResetExternalAI`: se o componente do SAIN existir, consultar o inimigo ativo de `EnemyController` (nome exato da propriedade com `// TODO confirmar`), e tratar "tem inimigo ativo" como combate. Sem o SAIN, o comportamento é o do jogo. Incluir na validação em raid: bot do SAIN em tiroteio longe do jogador não teleporta.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `IsSainEnemyActive` por reflection cacheada, nome da propriedade com `TODO confirmar`; entra no `IsBotInCombat` e na validação em raid.

---

### PA-01-02 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-09

**A definição de "combate" da spec funcional promete mais do que os sinais entregam**

**Problema:** A spec funcional diz "atirou, foi atingido ou ouviu tiro próximo nos últimos 15 s". Os sinais reais: `IsUnderFire` dura `UNDER_FIRE_PERIOD = 2,5 s` (`BotGlobalsMindSettings.cs:314`, aplicado em `BotMemoryClass.cs:935-938`), sem janela de 15 s; "atirou" não tem sinal próprio (quem atira tem alvo); só `LastTimeHit` e `LastEnemyTimeSeen` ganham a janela de 15 s. O §1.1 reconhece o `TODO confirmar`, mas o critério de aceite continua escrito como 15 s para tudo.

**Por que importa:** O critério "volta a ser elegível quando nenhum membro está em combate há pelo menos 15 s" não é verificável para o tiro ouvido (2,5 s) e pode ser dado como falho por engano.

**Sugestão:** Alinhar a spec funcional e a técnica: combate = inimigo atual, ou tiro ouvido (janela do jogo, 2,5 s), ou levou dano ou viu um inimigo há menos de 15 s. Registrar a janela de cada sinal no §1.1 e ajustar o critério para "15 s sem dano nem avistamento e sem inimigo atual".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Janelas por sinal registradas na spec técnica e na funcional (tiro ouvido 2,5 s; dano e avistamento 15 s).

---

### PA-01-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Contadores de pulados contam duas vezes e sem ponto de reinício definido**

**Problema:** Os contadores `_skippedCombat/_skippedForming/_skippedLeaving` são incrementados dentro de `IsGroupEligibleForTeleport`, que roda também na reconferência de `AttemptToTeleportGroup` (item 024, PA-02-05). O resumo "zerado no começo da varredura" não diz onde a reconferência (que ocorre depois, no esvaziamento da fila) é contada.

**Por que importa:** O log do resumo mistura varredura e reconferência e o número não bate com o de grupos pulados.

**Sugestão:** Passar um parâmetro `bool count` (ou contar só na varredura) e zerar os contadores no começo de cada ciclo de varredura, antes do laço de `allBots`; a reconferência loga a própria linha de debug de "cancelado na vez".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Parâmetro `count`; contadores zerados no começo do ciclo; a reconferência não conta.

---

### PA-01-04 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Ordem entre `StartCorePoint` e o reset do bot**

**Problema:** O §5 grava `m.StartCorePoint` depois de teleportar cada membro (~linhas 856-862), mas `SafeResetBotForTeleport` e `ForceBackToPatrol` rodam logo depois e dependem do estado do bot para escolher o novo trecho de patrulha.

**Por que importa:** Se a patrulha for reescolhida com o `StartCorePoint` antigo, o bot pode ainda escolher um caminho do grupo de conexão errado antes do ajuste.

**Sugestão:** Gravar `StartCorePoint` **antes** de `SafeResetBotForTeleport(m)` (logo após `GetPlayer.Teleport(...)`), e registrar o `ConnectionGroupId` antes/depois no log de debug.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `StartCorePoint` gravado logo depois de `Teleport` e antes de `SafeResetBotForTeleport`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-04 resolvidos na spec técnica (todos aceitos pelo usuário) |
