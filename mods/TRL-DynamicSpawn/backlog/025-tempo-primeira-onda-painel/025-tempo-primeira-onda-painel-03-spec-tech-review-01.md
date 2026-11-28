# 025 — tempo-primeira-onda-painel · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [025-tempo-primeira-onda-painel-02-spec-tech.md](025-tempo-primeira-onda-painel-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** o diagnóstico do §0 bate com o código: o slider grava em `mapConfigs[bigmap]` (`Index.razor:2251-2254`), o painel lê `mapTimers.bigmap` com 60 fixo (`:1399-1400`), `GetDelayBeforeFirstWaveForMap` cai em 30 fixo (`DynamicSpawnManager.cs:447-451`), o `warmupInterval` usa o mesmo valor (`:663-664`, `:700-701`, conferidos por busca) e a espera é pulada com 0 (`:644`). `MapSettings` do servidor ainda não tem o campo e o `WaveTimerConfig` ainda tem padrão 60 (`Server/Models/TRLConfig.cs:113`). `collectUI()` não relê os sliders de mapa, então valor fora do passo não é regravado. A cópia de mapa usa `Object.assign` do objeto inteiro (`:1662`). `formatSliderVal` devolve o valor cru para ids desconhecidos (`:1439-1444`), então o slider novo não precisa de caso especial.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A — Gap | 🟡 Importante | Nada garante que o aviso de "salvo" corresponda ao valor gravado | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟢 Menor | Linhas do `SpawnHordeLoop` citadas no §7 estão deslocadas | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟢 Menor | Apelidos de mapa: o texto "compartilham configuração" não descreve o painel | ✅ Resolvido |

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

### PA-01-01 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Nada garante que o aviso de "salvo" corresponda ao valor gravado**

**Problema:** A spec funcional exige que o aviso de sincronizado só apareça quando o valor mudou de fato no servidor. O §0 e o §8 só preveem um teste manual de round-trip. O painel hoje mostra sucesso quando o servidor responde `status: success` (`Index.razor:1278-1283`), e foi exatamente isso que ocultou o defeito: o servidor respondeu sucesso e descartou o campo desconhecido. Nada na spec impede que um campo novo futuro volte a ser descartado em silêncio.

**Por que importa:** O defeito original (valor perdido com aviso de sucesso) pode reaparecer em qualquer campo novo por mapa, inclusive o `minAliveBots` do item 026.

**Sugestão:** Em `saveConfig` (`Index.razor:1254-1291`), depois do sucesso, fazer uma releitura silenciosa de `/trldynamicspawn/getConfig` e comparar os campos por mapa do perfil ativo que o painel acabou de gravar (`delayBeforeFirstWave` e, quando existir, `minAliveBots`); se algum diferir, trocar o toast por aviso de erro ("o servidor não guardou X") e manter o painel como "alterado". Acrescentar o passo ao §5 e ao §8.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `verifySavedFields` relê `getConfig` após gravar e compara os campos por mapa; aviso de erro se o servidor não guardou. Registrado no §1, §5 e §8.

---

### PA-01-02 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Linhas do `SpawnHordeLoop` citadas no §7 estão deslocadas**

**Problema:** O §7 cita `GetAliveHumanCount() > 0` em `:668` e a espera de 5 s em `:673`. Pela busca de hoje estão em `:677` e `:682` (o resto, `:644`, `:663-664`, `:700-701`, confere). O deslocamento vem da inserção de ~9 linhas no `Init()` pelo code-review do item 022.

**Por que importa:** Link quebrado na spec; quem for implementar confere a linha errada.

**Sugestão:** Corrigir para `:677` e `:682` e conferir de novo as linhas do mesmo bloco antes do `/code-mod`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Linhas do §7 corrigidas para `:677` e `:682`.

---

### PA-01-03 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Apelidos de mapa: o texto "compartilham configuração" não descreve o painel**

**Problema:** O corner case da spec funcional diz que Factory dia/noite e Customs "usam o mesmo valor, como já acontece com o tempo entre ondas". `ensureMapConfig` cria uma entrada própria para cada aba visitada (`Index.razor:1686-1701`); `GetMapSettings` só aplica o apelido quando a entrada do mapa **não existe** (`MapNameHelper.cs:62-69`).

**Por que importa:** Quem edita a aba da Factory noite e não a do dia espera um comportamento diferente do real.

**Sugestão:** Reescrever o corner case: "usa a entrada do próprio mapa se existir; senão a do apelido (Factory noite → dia; Customs bigmap ↔ customs)".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Corner case da spec funcional reescrito: entrada do mapa se existir, senão a do apelido.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-03 resolvidos na spec técnica (todos aceitos pelo usuário) |
