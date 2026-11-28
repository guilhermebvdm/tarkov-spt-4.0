# 028 — Bot acorda do desmaio desorientado · Code Review 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [028-bot-acorda-desorientado-01-spec.md](028-bot-acorda-desorientado-01-spec.md)
**Spec técnica:** [028-bot-acorda-desorientado-02-spec-tech.md](028-bot-acorda-desorientado-02-spec-tech.md)
**Asbuild:** [028-bot-acorda-desorientado-05-asbuild.md](028-bot-acorda-desorientado-05-asbuild.md)
**Data:** 2026-11-10

> Análise crítica do código implementado por `/code-mod` (build 1.16.0). Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 3 · Total: 4

Memória consultada: snapshot de 2026-09-12 (Sessão 13) · pendências que afetam: nenhuma. Docs técnicos lidos: `spt-antipatterns.md` (gatilho permanente); nenhum outro gatilho do roteamento dispara (sem pacote FIKA, sem inventário).

## Verificações que confirmaram o código (não são achados)

- **Ciclo de vida (AP-01):** `TraumaBotDaze.ResetAll()` roda em `TraumaState.ResetAll()` (início de raid em `Plugin.cs:529` e fim/troca de mundo em `BandAidController.cs:1345`); `End` é idempotente e só remove a entrada **do próprio objeto** (`ReferenceEquals`), então um `Begin` novo do mesmo bot nunca é apagado por um `End` atrasado; `+=`/`-=` de `OnPlayerDeadOrUnspawn` são simétricos.
- **Filtro de dono (AP-02):** `Begin`/`Tick` exigem `IsAI && !IsYourPlayer && AIData.BotOwner != null`; humano e espelho Fika nunca entram.
- **Caminho quente:** `MainLoopPatch` só paga um `ActiveCount > 0` por jogador; o Prefix de granada só uma comparação; sem LINQ, sem reflexão e sem alocação por tick (`Modif` é um objeto por entrada, reaproveitado).
- **Ordem `Dismiss → Set → Apply`** em `TraumaBotDaze.cs:117-120` está correta (`Dismiss` divide pelos valores atuais — `GClass615.cs:133-147`).
- **Granada:** `GClass274.UpdateTryThrow` e `GClass286.UpdateNodeByBrain` chamam `DoThrow()` e seguem em frente mesmo quando ele devolve `false` (`DoThrow` já tem 6 caminhos de `return false` no original, `BotGrenadeController.cs:154-175`); o Prefix é compatível com essa semântica.
- **Spec funcional:** AC de multiplicador 0, liga/desliga, logs de sorteio/restauração, opções documentadas em `PROPRIEDADES.md` e "vale no próximo despertar" estão implementados.
- **Build:** `dotnet build -c Release`: 0 erros, 0 avisos.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟠 Forte | Bots do SAIN podem seguir em sprint na fase 1 (a trava só cobre o caminho vanilla) | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟡 Médio | `Tick` para se o master do ICM for desligado no meio do efeito | ✅ Aplicado |
| CR-01-03 | B — Bug latente | 🟡 Médio | Exceção recorrente no `Tick` inunda o log 60×/s e mantém a entrada viva | ✅ Aplicado |
| CR-01-04 | F — Melhoria opcional | 🟢 Menor | Calibração exige recompilar a cada ajuste das constantes | Pendente |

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

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-11-10

**Bots do SAIN podem seguir em sprint na fase 1 (a trava só cobre o caminho vanilla)**

**Local:** [`modded-V5/Patches/Trauma/TraumaBotDaze.cs:133-136`](../../modded-V5/Patches/Trauma/TraumaBotDaze.cs#L133) e [`SpeedLimitPatches.cs:21`](../../modded-V5/Patches/Trauma/SpeedLimitPatches.cs#L21)

**Problema:** O corte de sprint da fase 1 usa `bo.Mover?.SprintPause(BlockPeriod)` (`BotMover.cs:412`), que só vale quando o sprint passa por `BotMover.Sprint()`. O SAIN decide sprint pelo getter `MovementContext.CanSprint` (`il-index callers get_CanSprint`: `SAIN…PlayerMovementController::SetTargetMoveDirection`, `BotPathDataManual::GetSprintStatus`, `SAINCoverClass::CheckStartRun`, `ExtractAction::Update`). O `CanSprintPatch` do ICM só devolve `false` quando há linha de perna (`SpeedLimitPatches.cs:21`: `if (!TraumaEngine.AnyLegsSprintGate) return;`), e `TraumaBotDaze` não participa dele. O cap de 30% limita a velocidade, mas a flag/animação de sprint pode continuar ligada em velocidade baixa.

**Por que importa:** O critério da spec funcional é "o bot não corre (sem sprint)". Com SAIN (ou Cortex) o bot desorientado pode aparecer "correndo devagar" — visualmente incoerente com o cambaleio.

**Sugestão:** Fazer o `CanSprintPatch` conhecer o Daze. Em `SpeedLimitPatches.cs`: trocar a linha 21 por `if (!TraumaEngine.AnyLegsSprintGate && TraumaBotDaze.ActiveCount == 0) return;` e, depois de resolvido `player`, acrescentar `if (TraumaBotDaze.IsInIdlePhase(player.ProfileId, Time.time)) { __result = false; return; }` antes dos ramos de perna. Custo no caminho quente: uma comparação de inteiro quando não há bot desorientado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `SpeedLimitPatches.cs`: o early-out do `CanSprintPatch` agora é `!AnyLegsSprintGate && TraumaBotDaze.ActiveCount == 0`, e, depois de resolver o `player`, devolve `false` quando `TraumaBotDaze.IsInIdlePhase(...)`. Custo no caminho quente: uma comparação de inteiro sem bot desorientado.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-10

**`Tick` para se o master do ICM for desligado no meio do efeito**

**Local:** [`modded-V5/Patches/Trauma/MovementPatches.cs:16,23`](../../modded-V5/Patches/Trauma/MovementPatches.cs#L16)

**Problema:** O `Tick` fica depois de `if (!ConfigMasterEnabled.Value) return;` (linha 16). Desligar o master no F12 com um bot em fase 1 ou 2 interrompe a condução: o modificador de precisão e o cap de velocidade 1002 ficam aplicados até o bot morrer ou a raid acabar (`ResetAll`).

**Por que importa:** Um bot fica lento/impreciso indefinidamente por causa de uma configuração mexida durante a raid — fora do que a spec ("vale a partir do próximo despertar") prevê.

**Sugestão:** Mover a chamada do `Tick` para antes do master, com guarda própria: no topo do Postfix, `if (TraumaBotDaze.ActiveCount > 0 && __instance != null && __instance.IsAI && __instance.HealthController.IsAlive) TraumaBotDaze.Tick(__instance, Time.time);`, e remover a linha 23. Assim o efeito sempre termina, mesmo com o mod desligado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `MovementPatches.cs`: a chamada do `Tick` subiu para o topo do Postfix, antes do `ConfigMasterEnabled`, com guarda própria (`__instance != null && IsAI && IsAlive`); a linha antiga foi removida.

---

### CR-01-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-10

**Exceção recorrente no `Tick` inunda o log 60×/s e mantém a entrada viva**

**Local:** [`modded-V5/Patches/Trauma/TraumaBotDaze.cs:126-129`](../../modded-V5/Patches/Trauma/TraumaBotDaze.cs#L126)

**Problema:** O `catch` do `Tick` só faz `LogError(...)`. Se um membro do bot ficar inválido (por exemplo `bo.Settings.Current` nulo depois de um reinício do bot), a exceção se repete a cada `LateUpdate` daquele bot, e a entrada continua em `_entries`:
```csharp
catch (Exception ex)
{
    TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Daze] Tick: {ex.Message}");
}
```

**Por que importa:** Inunda o console do BepInEx (a skill proíbe log por frame em nível alto) e o efeito nunca termina; é o tipo de falha que esconde outras no mesmo log.

**Sugestão:** No `catch`, encerrar a entrada daquele bot: `if (_entries.TryGetValue(bot.ProfileId, out Entry bad)) End(bad, "erro: " + ex.Message);` (o `End` já é idempotente e protegido por `try/catch`). Resultado: no máximo uma linha de erro por bot, e os valores originais são restaurados.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `TraumaBotDaze.cs`: o `catch` do `Tick` registra o erro uma vez e chama `End(bad, "erro no Tick")` (restaura valores), com `try/catch` interno para o próprio `End`.

---

### CR-01-04 · F — Melhoria opcional · 🟢 Menor

**Calibração exige recompilar a cada ajuste das constantes**

**Local:** [`modded-V5/Patches/Trauma/TraumaBotDaze.cs:20-24`](../../modded-V5/Patches/Trauma/TraumaBotDaze.cs#L20)

**Problema:** Os 5 coeficientes do "pior nível" são `const`. O teste 3 da spec técnica (≤10% de acerto a 10 m) é uma calibração iterativa; cada tentativa custa uma compilação e uma cópia de DLL.

**Por que importa:** Atrasa a única etapa que provavelmente vai precisar de várias rodadas.

**Sugestão (opcional, só durante a calibração):** transformar os 5 valores em `ConfigEntry<float>` com `IsAdvanced`, na seção 13, lidos em `Begin`. Depois de calibrar, fixar os números finais de volta em constantes e remover as opções (decisão original: não são opção do F12).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-10 | Code review 01 criada via `/code-review` — 0 🔴 · 1 🟠 · 2 🟡 · 1 🟢 |
| 2026-11-10 | Aplicação de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03; pendente (opcional): CR-01-04 |
