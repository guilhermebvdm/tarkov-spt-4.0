# 025 — Invasor sempre spawna no mesmo ponto do host · Code Review 01

**Mod:** FIKA
**Spec funcional:** [025-invasor-mesmo-ponto-spawn-01-spec.md](025-invasor-mesmo-ponto-spawn-01-spec.md)
**Spec técnica:** [025-invasor-mesmo-ponto-spawn-02-spec-tech.md](025-invasor-mesmo-ponto-spawn-02-spec-tech.md)
**Asbuild:** [025-invasor-mesmo-ponto-spawn-05-asbuild.md](025-invasor-mesmo-ponto-spawn-05-asbuild.md)
**Data:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16. Nenhuma pendência 🔴.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-01-01](#cr-01-01--f--melhoria-opcional--🟢-menor) | F | 🟢 | Ciclo de vida do `RaidSettings` compartilhado em `MatchMakerUIScript` não foi 100% confirmado entre múltiplas aberturas da tela | ✅ Aplicado 2026-10-14 |

## Categorias

- **A — Crítico** · **B — Bug latente** · **C — Gap vs. spec** · **D — Arquitetura** · **E — Legibilidade/manutenção** · **F — Melhoria opcional**

## Impacto

- 🔴 Bloqueador · 🟠 Forte · 🟡 Médio · 🟢 Menor

---

## Pontos

### CR-01-01 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-10-14

**Ciclo de vida do `RaidSettings` compartilhado em `MatchMakerUIScript` não foi 100% confirmado entre múltiplas aberturas da tela**

**Local:** [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:810-816`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs#L810-L816)

**Problema:** O fix setа `RaidSettings.PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces` no campo de instância `RaidSettings` de `MatchMakerUIScript`, confirmado (durante esta revisão) como a MESMA referência que o patch [`MatchmakerAcceptScreen_Show_Patch.cs:21-26`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs#L21-L26) recebe via `ref RaidSettings raidSettings` do método nativo `MatchMakerAcceptScreen.Show` — ou seja, o fix realmente afeta o objeto que a tela nativa usa (não é um no-op). O que não foi confirmado: se esse `RaidSettings` é recriado do zero toda vez que a tela de aceite é reaberta, ou se é um objeto persistente reaproveitado pelo `TarkovApplication` entre visitas à tela.

**Por que importa:** Se for persistente, um jogador que invade uma vez (ganhando `DifferentPlaces` nesse objeto) e depois, na mesma sessão de jogo, abre a tela pra **hospedar** sua própria raid com "mesmo lugar" meant to ser usado, poderia herdar `DifferentPlaces` por engano, sem ter escolhido isso. Risco baixo (a tela de configuração do host provavelmente reseta esse campo pela própria UI nativa ao configurar uma nova raid), mas não confirmado nesta sessão.

**Sugestão:** Adicionar aos passos de validação manual (já listados na spec técnica §8): depois de invadir uma raid pelo MatchMaker, abrir a tela de criação de raid própria (hospedar) na MESMA sessão de jogo e confirmar que a opção de "mesmo lugar"/"lugares diferentes" aparece do jeito que o jogador escolher, não herdada da invasão anterior.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — passo de validação adicionado ao checklist da spec técnica §8.

---

## Notas de verificação (sem achado — confirmação positiva)

- **`MainMenuUIScript.cs:362-369`** — fix aplicado exatamente como a spec técnica especificou; `EPlayersSpawnPlace` resolvido sem using novo (`using EFT;` já presente, linha 6).
- **`MatchMakerUIScript.cs` — confirmado que o fix é efetivo** (não um no-op): rastreado até `MatchmakerAcceptScreen_Show_Patch.cs`, que recebe o mesmo `RaidSettings` por `ref` do método nativo — mutar o campo de instância de `MatchMakerUIScript` mutou corretamente o objeto real.
- **Gate `if (isInvade)`** — confirmado que só afeta o fluxo de invasão de fato (`entry.Status == IN_GAME && !localPlayerInRaid`), não o join normal de pré-raid; `isInvade` é capturado pelo mesmo closure por-linha já usado por `entryServerId` nesta mesma função (lição já aplicada no item 010 desta sessão) — sem risco de captura errada entre linhas da lista de servidores.
- **Build:** `Fika.Core` — 0 erros em `modded-V4` após a implementação.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Code review 01 criada via `/code-review` — 1 achado menor (CR-01-01, checklist de validação manual); fix confirmado efetivo nos dois pontos de entrada |
