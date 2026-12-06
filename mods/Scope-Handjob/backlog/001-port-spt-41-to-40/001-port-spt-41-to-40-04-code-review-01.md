# 001 — Port do Scope Handjob do SPT 4.1.6 para o SPT 4.0.13 · Code Review 01

**Mod:** Scope-Handjob
**Spec funcional:** [001-port-spt-41-to-40-01-spec.md](001-port-spt-41-to-40-01-spec.md)
**Spec técnica:** [001-port-spt-41-to-40-02-spec-tech.md](001-port-spt-41-to-40-02-spec-tech.md)
**Asbuild:** [001-port-spt-41-to-40-05-asbuild.md](001-port-spt-41-to-40-05-asbuild.md)
**Data:** 2026-12-05

> Review da conversão feita pelo Antigravity ([antigravity-conversion.patch](antigravity-conversion.patch): 108 linhas trocadas em 11 arquivos) contra a tabela da spec técnica §2. 33 das 36 trocas estão corretas; 3 apontam para o membro errado. O "0 erros, 0 avisos" do relato dele não pega nenhuma das 3: duas são nomes em texto e a terceira troca dois membros do mesmo tipo.

## Resumo

> 🔴 Bloqueadores: 1 · 🟠 Fortes: 2 · 🟡 Médios: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 3 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| CR-01-01 | B — Bug latente | 🟠 | Exceção do 2º estágio de porta compara `"ExecuteInteraction"`, nome que não existe no 4.0 | ✅ |
| CR-01-02 | B — Bug latente | 🟠 | Tiro automático tratado como "arma ocupada" | ✅ |
| CR-01-03 | A — Crítico | 🔴 | `MinFov`/`MaxFov` invertidos: anel de zoom gira ao contrário | ✅ |
| CR-01-04 | E — Legibilidade | 🟢 | Log de interação segurada mostra `vmethod_0`/`vmethod_1` | ✅ Aplicado |

## Pontos

### CR-01-01 · B — Bug latente · 🟠 Forte — ✅ Aplicado em 2026-12-05

**Exceção do 2º estágio de porta compara `"ExecuteInteraction"`, nome que não existe no 4.0**

**Local:** [`modded/source/src/HandDriver.Grip.cs:260`](../../modded/source/src/HandDriver.Grip.cs#L260)

**Problema:** o Antigravity trocou o alvo do patch de `ExecuteInteraction` para `vmethod_1` (`Patches.cs:60`), mas `HandDriver.HoldInteraction` (que decide se uma porta / saque espera a mão voltar) continuou comparando `method.Name == "ExecuteInteraction"`. No 4.0 o nome recebido é `vmethod_1`, então a comparação nunca é verdadeira.

**Por que importa:** o 4.1 nunca segura o 2º estágio de uma porta que o jogo já começou (`DoorInteraction`, `BreachDoor`). No port, esse estágio passa a ser segurado e reexecutado depois, com a porta já no meio da animação.

**Resolução:** `method.Name == "vmethod_1"`. Prova: A40 `EFT/Player.cs:26082` (`vmethod_1(WorldInteractiveObject door, InteractionResult)` chama `ExecuteDoorInteraction`).

### CR-01-02 · B — Bug latente · 🟠 Forte — ✅ Aplicado em 2026-12-05

**Tiro automático tratado como "arma ocupada"**

**Local:** [`modded/source/src/HandTurns.cs:151-156`](../../modded/source/src/HandTurns.cs#L151)

**Problema:** o 4.1 testa `op is FireOperationBase`. O Antigravity trocou por `GenericFireOperationClass`, que é o `FireOperation` do 4.1, **filho** de `FireOperationBase`. O `FireOperationBase` do 4.0 é `GClass2028` (A41 `EFT/Player.cs:4622` × A40 `:4612`). O tiro automático (`AutomaticFireOperation` = `GClass2029`, A40 `:2639`) herda direto de `GClass2028` e ficou de fora.

**Por que importa:** durante rajada automática, `FreeOperation` retorna falso. Efeitos: `HandFree` recusa trocar zoom ("the gun is busy (GClass2029)") e `GunNeedsHand` (`HandDriver.cs:1113`) manda a mão de volta pelo caminho "the gun needs the left hand", em vez do caminho de tiro (`FiringOnRing`).

**Resolução:** `op is Player.FirearmController.GClass2028`. O próprio jogo usa esse teste para "está atirando" em `FirearmController.CanInteract` (A40 `EFT/Player.cs:13573`).

### CR-01-03 · A — Crítico · 🔴 Bloqueador — ✅ Aplicado em 2026-12-05

**`MinFov`/`MaxFov` invertidos: anel de zoom gira ao contrário**

**Local:** [`modded/source/src/KnobStrokes.cs:79-81`](../../modded/source/src/KnobStrokes.cs#L79), [`HandDriver.cs:460-461`](../../modded/source/src/HandDriver.cs#L460), `KnobStrokes.cs:415`, `HandDriver.Grip.cs:349-352`

**Problema:** o Antigravity mapeou `MaxFov → Single_0` e `MinFov → Single_1`. O certo é o contrário:

| | 4.1 | 4.0 |
|---|---|---|
| `.x` | `MinFov` (`_global/ScopeZoomHandler.cs:87`) | `Single_0` (`ScopeZoomHandler.cs:115`) |
| `.y` | `MaxFov` (`:89`) | `Single_1` (`:117`) |
| uso no jogo | `Clamp(v, MaxFov, MinFov)` (`:281`) | `Clamp(v, Single_1, Single_0)` (`:309`) |

**Por que importa:** `KnobStrokes.KnobT` (posição do anel de 0 a 1) sai espelhada (`1 − t`). Ela vai para o `Slerp` do jogo em `KnobStrokes.cs:181`, que desenha o anel; o jogo calcula o mesmo `t` como `InverseLerp(Single_0, Single_1, …)` (A40 `ScopeZoomHandler.cs:426`). Resultado: o anel desenhado gira no sentido oposto ao da ampliação e a mão segue o anel errado. `HandDriver.cs:460` olha a ponta oposta para decidir se o zoom já chegou ao fim. As linhas `HandDriver.Grip.cs:349-352` e `KnobStrokes.cs:415` são simétricas e não mudavam o resultado, mas foram trocadas juntas para o código ficar fiel ao 4.1.

**Resolução:** `MinFov → Single_0`, `MaxFov → Single_1` nos três arquivos (troca dos dois nomes em `HandDriver.cs`, `HandDriver.Grip.cs`, `KnobStrokes.cs`). `diff` contra `original/` mostra agora `MinFov`↔`Single_0` e `MaxFov`↔`Single_1` em todas as linhas.

### CR-01-04 · E — Legibilidade · 🟢 Menor — ✅ Aplicado em 2026-12-06

**Log de interação segurada mostra `vmethod_0`/`vmethod_1`**

**Local:** [`modded/source/src/HandDriver.Grip.cs:267`](../../modded/source/src/HandDriver.Grip.cs#L267)

**Problema:** o texto do log usa `method.Name`; no 4.0 sai `vmethod_0 (Door) waits for the hand` em vez de `StartInteraction (Door) …`.

**Sugestão:** traduzir `vmethod_0`→`StartInteraction` e `vmethod_1`→`ExecuteInteraction` só no texto. Só afeta o log.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (usuário, 2026-12-06)
- `[ ]` Rejeitar

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Code review 01 criada; CR-01-01 a 03 aplicados no mesmo dia (defeitos com prova nos dois Assemblies) |
| 2026-12-06 | CR-01-04 aceito pelo usuário e aplicado (`HandDriver.Grip.cs:267-269`); ainda sem build |
