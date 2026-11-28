# 022 — pausar-ondas-durante-join-peer · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [022-pausar-ondas-durante-join-peer-02-spec-tech.md](022-pausar-ondas-durante-join-peer-02-spec-tech.md)
**Data:** 2026-10-23

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 1 · 🟡 Importantes: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 1 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | Watcher nunca inicia se o peer conectar antes do `Init()` — pausa trava pra sempre | ✅ Resolvido em 2026-10-23 |
| PA-01-02 | B — Edge Case | 🟢 Menor | Morte + join no mesmo tick de 1s pode mascarar a detecção por contagem | Pendente |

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

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador

**Watcher nunca inicia se o peer conectar antes do `Init()` terminar — pausa trava pra sempre**

**Problema:** `OnPeerJoinStarted()` (§5 da spec técnica) só tenta iniciar `JoinPauseWatcherCoroutine` com a guarda `if (!_joinPauseWatcherRunning && Instance != null)`. A própria spec funcional já previa esse corner case ("jogador conecta muito cedo na raid, antes do próprio mod terminar de se inicializar") e exigia que o evento "não pode ser perdido silenciosamente" — mas a spec técnica só trata a parte de não dar erro; não trata a parte de não perder o evento. Se `FikaServer.OnPeerConnected` dispara (e `PeerConnectedPausePatch` roda) antes de `DynamicSpawnManagerPatch.TryInjectImmediate` injetar o componente (janela documentada de até 30s, `DynamicSpawnManagerPatch.cs:69`), `Instance` é `null` no momento da chamada: `_pendingPeerJoins` incrementa normalmente, mas a condição `Instance != null` falha, o watcher nunca inicia, e **nada mais no sistema jamais tenta iniciá-lo de novo** para aquele incremento.

**Por que importa:** `IsJoinPauseActive` (`_pendingPeerJoins > 0`) fica permanentemente `true` pelo resto da raid inteira, porque só o `JoinPauseWatcherCoroutine` (que nunca chegou a rodar) decrementa `_pendingPeerJoins` ou aplica o teto de segurança de 90s. A guarda inserida em `SpawnHordeLoop` (`:558-560`) vê `IsJoinPauseActive == true` para sempre e **nenhuma onda nova nasce pelo resto da raid** — uma regressão muito mais grave do que o problema que este item tenta resolver, e silenciosa (sem exception, sem crash, só bots parando de nascer).

**Sugestão:** Adicionar `TryStartJoinPauseWatcherIfNeeded()` como método estático compartilhado, chamado em dois pontos: (1) dentro de `OnPeerJoinStarted()`, no lugar da checagem inline atual; (2) no fim de `DynamicSpawnManager.Init()` (depois de `Instance = this;`), cobrindo o caso em que o peer já conectou antes da injeção terminar. Isso garante que, assim que o componente existir, qualquer `_pendingPeerJoins` já pendente é pego e o watcher inicia — pior caso, alguns segundos do teto de 90s já passaram, nunca trava pra sempre.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada na spec técnica (seção 5): `TryStartJoinPauseWatcherIfNeeded()` extraído como método compartilhado, chamado por `OnPeerJoinStarted()` e por `Init()`.
**Aplicação:** `022-pausar-ondas-durante-join-peer-02-spec-tech.md` §5, blocos de stub de `OnPeerJoinStarted`/`TryStartJoinPauseWatcherIfNeeded`/trecho de `Init()` atualizados; checklist (§8) ganhou item correspondente.

---

### PA-01-02 · B — Edge Case · 🟢 Menor

**Morte + join no mesmo tick de 1s pode mascarar a detecção por contagem**

**Problema:** `JoinPauseWatcherCoroutine` detecta "jogador terminou de entrar" comparando `GetAliveHumanCount()` antes/depois de cada tick de 1s. Se, no mesmo intervalo de 1s, um humano existente morre **e** o peer que estava entrando aparece vivo, a contagem líquida pode não subir (ex: 2→2), e esse join específico não é detectado como concluído por esse caminho.

**Por que importa:** Nesse cenário raro, a pausa não libera pela via "jogador apareceu vivo" — só libera pelo teto de 90s (ou por desconexão, que não se aplica aqui). Não trava pra sempre (diferente do PA-01-01), só demora até 90s a mais que o ideal num cenário específico e raro (morte + join coincidindo na mesma janela de 1s).

**Por que importa:** Já é parcialmente reconhecido em §7 da spec técnica ("Correlação por contagem, não por identidade de peer"), mas o texto atual não cobre explicitamente o caso de morte simultânea mascarando um join — só o caso de dois joins simultâneos.

**Sugestão:** Opcional — ampliar a nota de risco em §7 pra mencionar explicitamente esse sub-caso, deixando claro que é uma limitação aceita (não um bug), já coberta pelo teto de segurança. Não requer mudança de código.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

## Status

Item **NÃO** estava pronto pra `/code-mod` até o PA-01-01 ser resolvido — já foi, nesta mesma rodada. PA-01-02 é opcional (🟢), pode ficar pendente sem bloquear.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Review técnica 01 criada via `/review-technical-spec` — 1 bloqueador + 1 menor; bloqueador resolvido na mesma sessão |
