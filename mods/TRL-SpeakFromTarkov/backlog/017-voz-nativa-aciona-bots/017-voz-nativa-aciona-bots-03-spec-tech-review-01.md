# 017 — Voz Nativa Aciona Bots · Review Técnica 01

**Mod:** TRL-SpeakFromTarkov
**Spec técnica revisada:** [017-voz-nativa-aciona-bots-02-spec-tech.md](017-voz-nativa-aciona-bots-02-spec-tech.md)
**Data:** 2026-10-21

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

Nenhum ponto levantado nesta rodada — ver seção "O que foi verificado" abaixo para o que foi conferido antes de chegar a essa conclusão.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| — | — | — | Nenhum achado nesta rodada | — |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## O que foi verificado

Memória consultada: `mods/TRL-SpeakFromTarkov/memory/sessions.md`, snapshot Sessão 17 (2026-09-09) — sem pendência que afete especificamente este item (item 017 não existia naquele snapshot).

- **Assembly re-confirmado linha a linha:** `GamePlayerOwner.cs:614-624` (`QuickMumbleStart`), `GesturesQuickPanel.cs:262-264,381-391,393-411` (`EPhraseTrigger_0`, `ActivateCommand`, `method_1`) — todas as citações da spec batem com o dump real. Namespace `EFT.UI.Gestures` confirmado na declaração do arquivo (não só pelo nome da pasta), então `typeof(EFT.UI.Gestures.GesturesQuickPanel)` no stub compila.
- **Caller único de `ActivateCommand()` re-confirmado por grep em todo `references/eft-decompiled/Assembly-CSharp`** — só `GamePlayerOwner.cs:618`. A correção de ponto de patch que o usuário pediu na sessão (mover de `QuickMumbleStart` pra `ActivateCommand`, filtrando `__result == MumblePhrase`) está bem fundamentada e resolve exatamente o problema de sensibilidade a contexto identificado.
- **Conflito de patch:** busquei em `mods/SAIN/modded-multithread/` e no restante de `mods/` por qualquer patch Harmony existente em `GesturesQuickPanel`/`ActivateCommand` — nenhum encontrado. Sem risco de dois mods patcheando o mesmo método.
- **Todos os 11 checks da seção 9** têm evidência verificável (arquivo:linha real ou justificativa de N/A que se sustenta) — nenhum ✅ sem evidência, nenhum N/A frágil nos checks 2/5/11 (os três que a review-technical-spec trata com mais rigor): o check 11 (pacote FIKA) é N/A legítimo porque não há pacote novo — `SftBotVoicePowerPacket` do item 010 é reaproveitado sem alteração; o check 5 (estado entre raids) tem evidência própria (campo de instância, mesmo padrão já validado nos itens 010/011); o check 2 (MainPlayer/Fika) cita o guard real do stub.
- **Todos os critérios de aceite e corner cases da spec funcional** (`01-spec.md`) têm uma linha correspondente na spec técnica ou são herdados explicitamente de código já existente do item 010/011 (oclusão, não-escalada de combate, dupla checagem de `EnableBotInteraction`) sem precisar de código novo — nenhum critério ficou sem resposta.
- **A independência do bloqueador `CR-01-01`** (item 010) — alegação forte da spec — resolvida sob escrutínio adversarial: `TriggerNativeShout` → `SendVoicePowerToHost`/`NotifyBotsOfVoice` nunca passa por `VoipController.Update()` nem pelo guard `Singleton<IBotGame>.Instantiated` (que só afeta `ProcessVoiceFrame`, chamado de um ponto diferente). Alegação se sustenta.

## Pontos

(nenhum)

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Review técnica 01 criada via `/review-technical-spec`. Nenhum bloqueador encontrado. |
