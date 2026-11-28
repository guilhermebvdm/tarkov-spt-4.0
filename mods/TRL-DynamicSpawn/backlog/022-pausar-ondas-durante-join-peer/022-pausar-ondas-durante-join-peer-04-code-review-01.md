# 022 — pausar-ondas-durante-join-peer · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [022-pausar-ondas-durante-join-peer-01-spec.md](022-pausar-ondas-durante-join-peer-01-spec.md)
**Spec técnica:** [022-pausar-ondas-durante-join-peer-02-spec-tech.md](022-pausar-ondas-durante-join-peer-02-spec-tech.md)
**Asbuild:** [022-pausar-ondas-durante-join-peer-05-asbuild.md](022-pausar-ondas-durante-join-peer-05-asbuild.md)
**Data:** 2026-10-23

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 (2 aceitos como dívida) · ✅ Resolvidos: 2 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04, sem entrada sobre 022) · pendências que afetam: nenhuma.

Verificado e **sem achado**: todo disparo de onda nova passa pelo `StartCoroutine(ProcessWave(...))` do Estágio A (`DynamicSpawnManager.cs:716`), então a guarda em `:703` cobre também a onda que sai do cooldown longo do Estágio B (`:770`, que volta ao topo do Estágio A); o `continue` em `:709` retorna ao topo do `while` interno sem incrementar `warmupAttempt`; `FikaServer.OnPeerConnected(NetPeer)` e `OnPeerDisconnected(NetPeer, DisconnectInfo)` existem sem overload (`FikaServer.cs:760`, `:856`); `ClearStaticState()` zera contador, flag do watcher e contagem de adiadas; os patches têm `try/catch` e o mesmo guard de soft-dependency do `CoopGameStopPatch`.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟠 Forte | Peers que conectam na tela de carregamento do início da raid também pausam as ondas | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟡 Médio | Qualquer desconexão de peer encerra uma pausa, inclusive de peer já estabelecido | ⏭️ Rejeitado |
| CR-01-03 | B — Bug latente | 🟢 Menor | Detecção por variação da contagem de vivos pode ser mascarada por uma morte simultânea | ⏭️ Rejeitado |
| CR-01-04 | D — Arquitetura | 🟢 Menor | Guard de soft-dependency checa só o tipo, não a existência dos métodos alvo | ✅ Aplicado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-10-23

**Peers que conectam na tela de carregamento do início da raid também pausam as ondas**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:68-77`](../../modded/Client/Components/DynamicSpawnManager.cs#L68) e [`:170`](../../modded/Client/Components/DynamicSpawnManager.cs#L170)

**Problema:** `OnPeerConnected` dispara para todo peer, e em uma partida coop normal os convidados conectam durante o carregamento do início da raid (`FikaServer.cs:774` já usa `LoadingScreenUI` nesse método). Nesse momento `Instance == null`, o contador sobe, e o `TryStartJoinPauseWatcherIfNeeded()` que a PA-01-01 colocou no fim de `Init()` inicia o watcher:

```csharp
_pendingPeerJoins++;
_joinPauseDeadline = Time.time + JoinPauseSafetyTimeoutSeconds;   // contado desde a conexão
...
// fim de Init():
TryStartJoinPauseWatcherIfNeeded();
```

No `Init()` os jogadores já estão na partida, então o `lastAliveHumans` da coroutine já inclui todos eles e a contagem de vivos não sobe. O contador só zera pelo teto de 90 s, e como o prazo conta desde a conexão, a pausa dura o que sobrar até lá (com conexão há mais de 90 s, termina no primeiro tick com `LogWarning "Pausa de join excedeu 90s"`).

**Por que importa:** a spec pede "início normal sem peer entrando: nenhuma mudança de comportamento". Em coop normal isso gera (a) um `LogWarning` falso a cada raid, e (b) onda adiada no início, visível quando o atraso da primeira onda do mapa é curto ou zero (`DynamicSpawnManager.cs:635-638` pula a espera inicial com delay 0). Ainda confunde a leitura dos logs de validação do 021/022.

**Sugestão:** peers que conectam antes de o componente existir não são "join em raid em andamento". No fim de `Init()`, trocar a chamada de catch-up por um reset documentado, mantendo o objetivo da PA-01-01 (não deixar contador preso):

```csharp
// ref: PA-01-01 + CR-01-01 — conexões anteriores à injeção são peers do início da raid, não join em andamento.
_pendingPeerJoins = 0;
_joinPauseDeadline = 0f;
```

`OnPeerJoinStarted()` continua iniciando o watcher normalmente (agora com `Instance != null`) para quem entra depois. `TryStartJoinPauseWatcherIfNeeded()` permanece chamado de lá.

**Ressalva (conflito com a spec funcional):** a spec 022 §corner cases (`-01-spec.md:45`) pede que a conexão antes da injeção do componente "não pode ser perdida silenciosamente". O reset acima descarta esse evento. Para respeitar a spec, o reset deve ser acompanhado de um log (`LogInfo`: "N peer(s) conectado(s) antes da inicialização — tratados como início de raid, sem pausa"). Se o usuário preferir manter a pausa também nesse caso, a alternativa é limitar o teto dos peers pré-`Init()` a ~15 s em vez de 90 s (`_joinPauseDeadline = Time.time + 15f` no `Init()` quando `_pendingPeerJoins > 0`), o que reduz o atraso e mantém a pausa. Decisão do usuário entre as duas.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Aplicada a opção 1 da ressalva (zerar o contador com log explícito), escolhida pelo usuário.
**Aplicação:** `DynamicSpawnManager.cs`: fim de `Init()` troca `TryStartJoinPauseWatcherIfNeeded()` por reset de `_pendingPeerJoins`/`_joinPauseDeadline` com `LogInfo` informando quantos peers foram tratados como início de raid; comentário do helper atualizado.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ⏭️ Rejeitado em 2026-10-23

**Qualquer desconexão de peer encerra uma pausa, inclusive de peer já estabelecido**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Patches/PeerJoinPausePatches.cs:56-61`](../../modded/Client/Patches/PeerJoinPausePatches.cs#L56)

**Problema:** o Postfix de `OnPeerDisconnected` chama `OnPeerJoinEnded("peer-disconnected")` sem saber qual peer saiu. Se o peer A (já jogando) cai enquanto o peer B ainda está carregando, `_pendingPeerJoins` vai de 1 para 0 e a pausa de B termina cedo; as ondas voltam durante o carregamento de B.

**Por que importa:** reproduz justamente o cenário que o item quer evitar (bots nascendo enquanto o jogador novo carrega), embora só quando dois eventos coincidem. Raro, mas plausível em sessão com 3+ jogadores e conexão instável.

**Sugestão:** rastrear os peers em pausa por identidade. No Postfix de conexão, injetar o argumento (`object __0`) e ler `Id` por reflection cacheada (sem referência a LiteNetLib); guardar num `HashSet<int>` raid-scoped em vez de contador; no de desconexão, só encerrar se o `Id` estiver no conjunto. Alternativa mais barata, se o usuário preferir não mexer na estrutura: aceitar como dívida e registrar no asbuild que desconexão de terceiros pode encerrar a pausa antes da hora (o teto de 90 s e a detecção por vivo continuam como limite).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[x]` Rejeitar (deferir / aceitar como dívida): aceito como dívida — desconexão de terceiro pode encerrar a pausa antes da hora; limite continua sendo o teto de 90 s e a detecção por jogador vivo.

**Resolução:** Rejeitado — aceito como dívida — desconexão de terceiro pode encerrar a pausa antes da hora; limite continua sendo o teto de 90 s e a detecção por jogador vivo.

---

### CR-01-03 · B — Bug latente · 🟢 Menor · ⏭️ Rejeitado em 2026-10-23

**Detecção por variação da contagem de vivos pode ser mascarada por uma morte simultânea**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:105-121`](../../modded/Client/Components/DynamicSpawnManager.cs#L105)

**Problema:** o watcher compara `aliveHumans > lastAliveHumans` a cada 1 s. Se um jogador morre no mesmo segundo em que o joiner aparece, a contagem líquida não sobe e a pausa só termina pelo teto de 90 s.

**Por que importa:** o impacto é limitado: pausa mais longa que o necessário, nunca travada, e o teto garante a retomada.

**Sugestão:** sem mudança de código. Se quiser fechar o caso, o tick pode comparar o conjunto de `ProfileId` humanos vivos em vez da contagem, mas isso adiciona alocação por segundo; não vale pelo risco.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[x]` Rejeitar (deferir / aceitar como dívida): sem mudança de código; pausa só dura até o teto de 90 s no caso raro de morte simultânea.

**Resolução:** Rejeitado — sem mudança de código; pausa só dura até o teto de 90 s no caso raro de morte simultânea.

---

### CR-01-04 · D — Arquitetura · 🟢 Menor · ✅ Aplicado em 2026-10-23

**Guard de soft-dependency checa só o tipo, não a existência dos métodos alvo**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Plugin.cs:56-60`](../../modded/Client/Plugin.cs#L56)

**Problema:** o guard `PeerConnectedPausePatch.TargetType != null` não cobre o caso de uma versão futura do FIKA renomear `OnPeerConnected`/`OnPeerDisconnected`. `AccessTools.Method` devolveria `null` e, como no precedente do `CoopGameStopPatch` (PA-02-03), `Enable()` lançaria dentro do `Awake()`, impedindo o registro dos patches seguintes e dos componentes em `:62-72`.

**Por que importa:** é o mesmo risco já aceito no `CoopGameStopPatch`; aqui a falha seria causada por um recurso opcional (pausa de ondas) derrubando o mod inteiro.

**Sugestão:** acrescentar um `static readonly MethodBase` resolvido uma vez e testar ambos antes de habilitar:

```csharp
if (PeerConnectedPausePatch.TargetType != null
    && AccessTools.Method(PeerConnectedPausePatch.TargetType, "OnPeerConnected") != null
    && AccessTools.Method(PeerDisconnectedPausePatch.TargetType, "OnPeerDisconnected") != null)
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Plugin.cs`: guard dos patches de pausa agora exige também `OnPeerConnected` e `OnPeerDisconnected` resolvidos via `AccessTools.Method`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Code review 01 criada via `/code-review` |
| 2026-10-23 | Aplicação de 2 achados via `/apply-code-review` — IDs aplicados: CR-01-01 (opção 1), CR-01-04; rejeitados (dívida): CR-01-02, CR-01-03 |
