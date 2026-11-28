# 029 — Barreira de registro do invasor no handshake de entrada · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [029-passaporte-sincronizacao-invasor-02-spec-tech.md](029-passaporte-sincronizacao-invasor-02-spec-tech.md)
**Data:** 2026-10-22

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

Memória consultada: snapshot de 2026-10-21 (Sessão 18) · pendências que afetam: P-16.1 (016 sem validação in-game — a barreira muda o uso da fila do 016 pelo invasor), P-17.1 (026 sem validação in-game — o fallback muda neste item).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🔴 | `TimeoutException` na carga não tem saída provada; pode prender o jogador na tela de carregamento | ✅ Resolvido |
| PA-01-02 | B — Edge case | 🟢 | Fallback da proteção de spawn ainda pode disparar se a barreira passar de 90 s | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟢 | Marcador da spec funcional sobre a origem do equipar automático pode ser fechado por evidência | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟢 | Teste T5 (timeout) precisa de um meio concreto | ✅ Resolvido |

Pontos verificados e **não** levantados:
- **Reconexão (risco §7):** o host reusa o `NetId` cacheado (`FikaServer.Callbacks.cs:293-310`) e devolve o personagem que já existe em `HumanPlayers` (`:508-523`), então `IsPlayerFullyRegistered` deve ser `true` na primeira pergunta. Risco rebaixado; o teste T4 continua.
- **`_localPlayer` definido antes da barreira:** `SetLocalPlayer` é chamado em `CoopGame.cs:555` (dentro de `CreateLocalPlayer`), antes de `vmethod_1` (`CoopGame.cs:386`).
- **Sem deadlock no início normal:** o registro do convidado no host (`_spawnQueue`, `CoopHandler.cs:199-204`) não depende de nenhuma etapa posterior à barreira do cliente; o cliente continua processando a própria `_spawnQueue` (bots) durante a espera, porque `ShouldSync` já é `true` (`CoopGame.cs:372`, antes de `vmethod_1`).
- **`GameWorld.OnGameStarted`** citado a partir da skill: conferido no dump, `EFT/GameWorld.cs:2584`.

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

### PA-01-01 · C — Erro de lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-10-22

**`TimeoutException` na carga não tem saída provada; pode prender o jogador na tela de carregamento**

**Problema:** a spec (§1 item 3, §5 `WaitForHostRegistration`) lança `TimeoutException` aos 60 s, alegando o mesmo padrão de `TarkovApplication_LocalGameCreator_Patch.cs:164-167`. A exceção sobe por `CoopGame.InitPlayer` → `CreateFikaGame` → `__result` do Prefix, que substitui `TarkovApplication.method_49` (`TarkovApplication_LocalGameCreator_Patch.cs:31-48`). No EFT, `method_49` é aguardado **sem** `try/catch` (`EFT/TarkovApplication.cs:2626-2629`); o tratamento de erro do método chamador (`:2590-2622`) cobre só a fase de matching, antes dessa chamada. Não há evidência de que a falha leve de volta ao menu nem de que a conexão com o host seja fechada.

**Por que importa:** o jogador pode ficar preso na tela de carregamento, com o personagem "meio registrado" no host. É pior que esperar com uma mensagem.

**Sugestão:** não lançar. Aos 60 s, registrar `LogError` e mostrar a notificação de erro, e **continuar esperando** com o mesmo texto de status, repetindo a notificação a cada 30 s. É a convenção do próprio Fika: as outras esperas de carga do cliente não têm timeout (`ClientGameController.cs:74-80` `RaidStarted`, `:99-103` humanos, `:119-123` prontos, `:157-164` clima); o jogador sai por alt-F4 como em qualquer carga travada do Fika. A invariante da spec ("nunca entra no jogo sem confirmação") continua valendo. Atualizar spec funcional (item 4 do comportamento desejado e o critério de 60 s), §1, §5, §7 e o teste T5.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** spec técnica §1/§5/§7/§8 e spec funcional atualizadas: aos 60 s, erro + notificação, a espera continua e a notificação se repete a cada 30 s; nenhuma exceção é lançada.

### PA-01-02 · B — Edge case · 🟢 Menor · ✅ Resolvido em 2026-10-22

**Fallback da proteção de spawn ainda pode disparar se a barreira passar de 90 s**

**Problema:** com o PA-01-01, a barreira deixa de ter teto. Se ela passar de 90 s, o fallback de `SpawnProtectionController` (`SpawnProtectionController.cs:122-131`) ativa a proteção antes do `OnGameStarted` e o MegaMod volta a poder capturar o `DamageCoeff = 0` (cenário do Fix 02).

**Por que importa:** só acontece num caso já anormal (host sem registrar o jogador por mais de 90 s, com aviso de erro na tela). Amarrar o fallback à barreira criaria API nova entre componentes por um caso de erro.

**Sugestão:** aceitar o risco residual e registrá-lo na §7 e no `06-fix-03` do item 026.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** registrado na §7 da spec técnica; será repetido no `026-...-06-fix-03.md`.

### PA-01-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-10-22

**Marcador da spec funcional sobre a origem do equipar automático pode ser fechado por evidência**

**Problema:** a spec funcional deixou em aberto se o primeiro pedido de equipar (ids 1 e 2 recusados) acontece antes ou depois do carregamento. No log do cliente da raid `7ACIPL`, o `GameStartedPatch` do Visceral Combat e o `Raid session started` do Career Log (L92683–L92684) vêm **antes** do primeiro `Could not execute callback with id 1` (L92710). Logo, o pedido sai depois do início do jogo, portanto depois da barreira.

**Por que importa:** confirma que a barreira cobre o pedido que falhou primeiro. Não importa quem o emite.

**Sugestão:** fechar o marcador na spec funcional citando as linhas do log, e manter o critério T2 (arma na mão sem ação) como verificação.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** marcador da spec funcional substituído pela evidência do log.

### PA-01-04 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-10-22

**Teste T5 (timeout) precisa de um meio concreto**

**Problema:** o T5 pede um "host com o handler desligado em build de teste", sem dizer como.

**Por que importa:** sem um meio concreto, o caminho de 60 s nunca é exercitado antes da raid real.

**Sugestão:** build local temporário do host em que `OnPlayerRegistrationPacketReceived` responde sempre `IsRegistered = false` (uma linha, não versionada, revertida logo depois). Verificar: notificação aos 60 s e a cada 30 s, cliente continua na carga, log do host sem exceção. Com o PA-01-01, não há mais "voltar ao menu" para testar.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** T5 reescrito na §8 da spec técnica.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-22 | Review 01 criada via `/review-technical-spec`: 1 🔴, 3 🟢. Todos resolvidos na própria rodada (decisões aceitas com o "pode seguir" do usuário). |
