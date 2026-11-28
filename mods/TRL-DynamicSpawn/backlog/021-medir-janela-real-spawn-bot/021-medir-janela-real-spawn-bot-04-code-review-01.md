# 021 — medir-janela-real-spawn-bot · Code Review 01

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [021-medir-janela-real-spawn-bot-01-spec.md](021-medir-janela-real-spawn-bot-01-spec.md)
**Spec técnica:** [021-medir-janela-real-spawn-bot-02-spec-tech.md](021-medir-janela-real-spawn-bot-02-spec-tech.md)
**Asbuild:** [021-medir-janela-real-spawn-bot-05-asbuild.md](021-medir-janela-real-spawn-bot-05-asbuild.md)
**Data:** 2026-10-23

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 (1 deferido) · ✅ Resolvidos: 3 · Total: 4

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04, sem entrada sobre 018/021) · pendências que afetam: nenhuma.

Verificado e **sem achado**: `OnBotCreated` é de fato invocado em `BotSpawner.cs:1007`, depois do `await` do `method_2` (`BotCreatorClass.cs:151-163`); a correlação por `Profile.Id` bate com o padrão de esquadrão já existente; o `foreach` do dicionário no `Update()` não aloca (a lista `expired` só nasce na expiração); `ClearStaticState()` limpa `_materializingWindows`; a assinatura do patch BUILD é resolvida por predicado, sem nome ofuscado.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟠 Forte | Rótulo `OurWave` do BUILD é lido na continuação, não no disparo | ✅ Aplicado |
| CR-01-02 | D — Arquitetura | 🟡 Médio | Assinatura em `OnBotCreated` não é gated pela instrumentação e pode ficar órfã | ✅ Aplicado |
| CR-01-03 | B — Bug latente | 🟡 Médio | Duração da janela só sai com `enableDebugLogs`; `safety-timeout` fica mudo | ✅ Aplicado |
| CR-01-04 | F — Melhoria opcional | 🟢 Menor | Esquadrão não abre janela: `MaterializingBots=0` pode ser mal interpretado | ⏭️ Rejeitado |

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

**Rótulo `OurWave` do BUILD é lido na continuação, não no disparo**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Patches/PerfInstrumentationPatches.cs:75`](../../modded/Client/Patches/PerfInstrumentationPatches.cs#L75)

**Problema:** o log do BUILD agora sai dentro do `ContinueWith`, que roda no thread pool só quando o `Task` de `method_2` termina:

```csharp
__result.ContinueWith(_ =>
{
    __state.Stop();
    ... (OurWave={DynamicSpawnManager.IsGeneratingDynamicWave})");
}, TaskScheduler.Default);
```

`IsGeneratingDynamicWave` só fica `true` durante a chamada **síncrona** de `TryToSpawnInZoneAndDelay` (`DynamicSpawnManager.cs` ~`:1497-1503`, `try/finally`). Quando a continuação roda (depois da espera do peer FIKA, até 120 s depois), a flag já voltou a `false`. O valor impresso passa a ser quase sempre `OurWave=False`, mesmo para bots que o mod spawnou.

**Por que importa:** o objetivo do item 021 é correlacionar o custo do BUILD com spawns do próprio mod. Com esse rótulo, uma linha `BUILD phase (completo...): 8000ms (OurWave=False)` parece dizer "spawn vanilla", e o diagnóstico sai errado. Antes da mudança (Postfix síncrono) o valor era correto.

**Sugestão:** capturar a flag no Postfix, antes do `ContinueWith`, que roda sincronamente quando `method_2` devolve o `Task`:

```csharp
bool ourWave = DynamicSpawnManager.IsGeneratingDynamicWave; // capturado no disparo, não na conclusão
__result.ContinueWith(_ =>
{
    ...
    ... (OurWave={ourWave})");
```

Aplicar o mesmo no ramo `__result == null` não é necessário (já síncrono).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `PerfInstrumentationPatches.cs`: `bool ourWave` capturado no Postfix antes do `ContinueWith`; o log usa `ourWave`.

---

### CR-01-02 · D — Arquitetura · 🟡 Médio · ✅ Aplicado em 2026-10-23

**Assinatura em `OnBotCreated` não é gated pela instrumentação e pode ficar órfã**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:1478-1493`](../../modded/Client/Components/DynamicSpawnManager.cs#L1478)

**Problema:** `OpenMaterializationWindow` tem o gate `enablePerfInstrumentation`, mas o bloco que cria o closure e faz `OnBotCreated += onMaterialized` roda sempre que `targetProfileId != null`:

```csharp
string targetProfileId = botResult.Profiles[0]?.Id;
Action<BotOwner> onMaterialized = null;
if (targetProfileId != null)
{
    OpenMaterializationWindow(targetProfileId);   // gated por dentro
    onMaterialized = (b) => { ... -= onMaterialized; };
    _botsController.BotSpawner.OnBotCreated += onMaterialized;   // NÃO gated
}
```

Duas consequências: (1) com a instrumentação desligada (uso normal), todo spawn de bot único aloca um closure e assina o evento sem necessidade, contra o texto do próprio comentário "zero custo em uso normal"; (2) se o bot nunca for criado (spawn cancelado/erro), o handler só se desassina quando esse mesmo `Profile.Id` aparecer, ou seja, nunca. O sweep de 150 s em `Update()` remove só a entrada do dicionário, não o delegate. O `BotSpawner` é raid-scoped (`OnBotCreated = null` em `BotSpawner.cs:638`), então não vaza entre raids, mas acumula dentro da raid.

**Por que importa:** custo pequeno, mas é a única parte do item 021 que toca o caminho normal de spawn sem estar sob o gate. Handler órfão é lixo que roda a cada bot criado até o fim da raid.

**Sugestão:** usar a variável `perfInstr` já declarada no mesmo método (`DynamicSpawnManager.cs:1389`):

```csharp
if (perfInstr && targetProfileId != null)
```

Isso zera o custo em uso normal. O handler órfão residual fica restrito a sessões com instrumentação ligada e a spawns cancelados; aceitar como dívida documentada (instrumentação é temporária, item 018).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs` (caminho de bot único): condição passou a `perfInstr && targetProfileId != null`. Handler órfão residual (spawn cancelado com instrumentação ligada) aceito como dívida.

---

### CR-01-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-10-23

**Duração da janela só sai com `enableDebugLogs`; `safety-timeout` fica mudo**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:47-54`](../../modded/Client/Components/DynamicSpawnManager.cs#L47)

**Problema:** a janela só abre com `enablePerfInstrumentation`, mas o log com a duração (`Bot materialization window closed ... ms`) está dentro de `if (Settings.enableDebugLogs.Value)`. Quem liga só a instrumentação (como os demais logs `[PERF-INSTR]` de Profile gen, Pre-warm, BUILD e REVEAL, que saem sem depender de debug) vê `MaterializingBots=N` no hitch, mas nunca o tempo medido. O caso `safety-timeout`, que é anomalia, também só loga com debug.

**Por que importa:** a medição que dá nome ao item (quanto dura a janela real) some do log no cenário mais provável de teste. Com o log de 2026-10-21 já tendo parado sem explicação, perder a única linha de duração prejudica a validação.

**Sugestão:** remover o gate `enableDebugLogs` em `CloseMaterializationWindow` (o dicionário só tem entradas se a instrumentação estiver ligada, então o gate de custo já existe). Logar o `safety-timeout` em `LogWarning`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `DynamicSpawnManager.cs` `CloseMaterializationWindow`: removido o gate `enableDebugLogs`; `safety-timeout` agora sai em `LogWarning`.

---

### CR-01-04 · F — Melhoria opcional · 🟢 Menor · ⏭️ Rejeitado em 2026-10-23

**Esquadrão não abre janela: `MaterializingBots=0` pode ser mal interpretado**

**Local:** [`mods/TRL-DynamicSpawn/modded/Client/Components/DynamicSpawnManager.cs:1472`](../../modded/Client/Components/DynamicSpawnManager.cs#L1472)

**Problema:** a janela só é aberta no ramo `squadCount == 1` (escopo da spec técnica). Em spawn de esquadrão, o hitch sai com `MaterializingBots=0` e `SyncCall` provavelmente `false`, parecendo "nenhum spawn em voo".

**Por que importa:** na hora de ler o log, uma travada causada por esquadrão pode ser descartada como "não foi spawn".

**Sugestão:** sem mudar código funcional, acrescentar um comentário em `MaterializingBotCount` (`:35`) dizendo "só cobre bot único; esquadrão não é contado". Opcional: abrir janela também para `leader`/`followers` reaproveitando `onLeaderCreated`/`onFollowerCreated`, mas isso fica para um item futuro se o teste mostrar necessidade.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[x]` Rejeitar (deferir / aceitar como dívida): deferido — limitação conhecida (janela só cobre bot único, escopo da spec técnica); reavaliar se o teste em raid mostrar hitch de esquadrão com `MaterializingBots=0`.

**Resolução:** Rejeitado — deferido — limitação conhecida (janela só cobre bot único, escopo da spec técnica); reavaliar se o teste em raid mostrar hitch de esquadrão com `MaterializingBots=0`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Code review 01 criada via `/code-review` |
| 2026-10-23 | Aplicação de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03; rejeitados (deferidos): CR-01-04 |
