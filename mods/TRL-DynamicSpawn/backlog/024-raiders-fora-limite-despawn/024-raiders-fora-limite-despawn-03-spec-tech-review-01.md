# 024 — raiders-fora-limite-despawn · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [024-raiders-fora-limite-despawn-02-spec-tech.md](024-raiders-fora-limite-despawn-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 6 · Total: 6

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendência que afeta: **P-6.2** (aquecimento que não converge), tratada no PA-01-03. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; o item não declara pacote FIKA, não toca itens/inventário nem cita `GClassNNNN` novo além de `GClass1885/1889/1890`, já com conceito anexado).

**Conferido e correto (sem achado):** as linhas citadas de `BossSpawnerClass.cs` (251, 260-263, 287-302, 520, 551), `BotSpawner.cs` (367-373, 417, 467-506, 749), `BossLocationSpawn.cs` (58, 82, 150), `BotWaveDataClass.cs:22`, `WildSpawnType.cs` (14, 29, 39, 45-46), `GClass1885.cs`, `GClass1889/1890.cs` batem com o que a spec afirma. A afirmação "atraso de boss nunca expira e o de sniper expira em 15 s" está provada: `CanBeRemoved = creationData.IsValidSpawnType(marksman)` (`GClass1882-1.cs:89`) delega a `wildSpawnType == WildSpawnType_0` (`BotProfileDataClass.cs:106-109`), e `GClass1885.smethod_1` só expira modelos removíveis (`:119-132`); o "indício" do §0.6 pode virar fato. Os tipos usados no stub (`BossSpawnerClass`, `BotSpawnParams`, `BotCreationDataClass`) existem e já são usados pelo mod. O mapa de deofuscação tem `BossSpawnerClass -> BotBossSpawn` (`consolidated-mappings.txt:548`), batendo com o §1.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🟡 Importante | Isentar cultista do teto remove a lógica do jogo que abre espaço para ele | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Log de isenção só na troca falso→verdadeiro não prova o critério da raid2 | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟡 Importante | Corner cases do teto/aquecimento (P-6.2) não endereçados | ✅ Resolvido |
| PA-01-04 | B — Edge Case | 🟢 Menor | Tamanho da onda depende da opção "quantidade de bots" da raid | ✅ Resolvido |
| PA-01-05 | C — Erro de Lógica | 🟢 Menor | O guard `IsGeneratingDynamicWave` do prefix B não é o que protege os spawns do mod | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 Menor | Stub do `Plugin.cs` sem a guarda de existência do método que o checklist exige | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Isentar cultista do teto remove a lógica do jogo que abre espaço para ele**

**Problema:** o §1.A grava `IgnoreMaxBots = true` em toda onda de papel especial, e a spec funcional lista cultista entre os especiais. Mas o bloco `if (!wave.IgnoreMaxBots)` de `BossSpawnerClass.Spawn` não é só a checagem: quando não há vaga **e o papel é seita** ele também desbloqueia a zona, chama `BlockAllZonesSimpleTypes()` e `ClearForPlaces(escoltas + 1)` ([`BossSpawnerClass.cs:264-277`](../../../../references/eft-decompiled/Assembly-CSharp/BossSpawnerClass.cs#L264)). `ClearForPlaces` manda bots comuns saírem do mapa (excluindo boss e seguidor) para criar vaga ([`ZoneLeaveControllerClass.cs:260-300`](../../../../references/eft-decompiled/Assembly-CSharp/ZoneLeaveControllerClass.cs#L260)).

**Por que importa:** hoje o cultista **não fica preso ao teto**: o jogo expulsa Scavs/PMCs comuns para ele entrar. Com a isenção, o ramo é pulado: o cultista nasce em cima do teto sem abrir espaço e sem bloquear os tipos simples na zona, mudando o comportamento noturno e acrescentando um bot a mais no mapa. O resultado contraria o objetivo (a isenção não resolve nada para ele e remove um mecanismo que já funcionava).

**Sugestão:** no prefix A (§5), excluir seita: `if (BotSettingsRepoClass.IsSectant(wave.BossType)) return;` (`BotSettingsRepoClass.cs:523`, método de extensão sobre `WildSpawnType`). Ajustar o §1.A, a tabela do §2 e o texto da spec funcional (cultista continua tratado pelo jogo, que já o isenta do problema do teto expulsando bots comuns). A exclusão do **teleporte** para cultista continua (já é especial no `IsSpecialBot`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Cultista fica fora da isenção do teto (o jogo já abre espaço para ele); continua fora do despawn/teleporte. Aplicado no §1.A e no stub do prefix A.

---

### PA-01-02 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Log de isenção só na troca falso→verdadeiro não prova o critério da raid2**

**Problema:** o prefix A (§5) loga apenas quando troca `false → true` (`if (wave.IgnoreMaxBots) return;` antes do log). A spec funcional pede que o log da raid2 "mostre a isenção aplicada de novo" e que registre "quais ondas receberam a isenção e quais já a tinham de origem". Duas falhas: (1) se o objeto da onda vier reaproveitado de uma raid anterior (`LocalGame.cs:142` usa `location.BossLocationSpawn` e `smethod_8` o muta no lugar, `:280-327`; a spec não prova que o objeto é novo a cada raid), o log da raid2 não aparece; (2) a linha ampliada do `AdjustVanillaBossWaves` roda ~30 s depois do início e já vê `IgnoreMaxBots=true` em onda que o prefix virou no instante zero, apresentando-a como "de origem".

**Por que importa:** o critério de aceite de estado entre raids fica sem prova no log, e o usuário não consegue separar "veio isenta do SPT" de "o mod isentou".

**Sugestão:** logar a cada chamada de `Spawn` de onda especial (são poucas por raid; com `enableDebugLogs`), com o valor antes e depois: `... IgnoreMaxBots(antes)={antes} -> true`. No `Native wave found` do `AdjustVanillaBossWaves`, rotular como `IgnoreMaxBots(snapshot)={...}` e registrar no §5 que é um instantâneo. Assim "de origem" = valor `antes=True` no log do `Spawn`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aprovada. O prefix A loga a cada `Spawn` com `IgnoreMaxBots(antes)`; o `Native wave found` passa a rotular o valor como `snapshot`.

---

### PA-01-03 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Corner cases do teto/aquecimento (P-6.2) não endereçados**

**Problema:** a spec funcional exige (a) "o mod não pode entrar em laço de disparar ondas de PMC só porque o teto subiu e depois desceu" (pendência P-6.2 da memória) e (b) "depois que um bot especial nasce, o teto dos PMCs aumenta pelo número de especiais vivos". A spec técnica não trata nenhum dos dois. Fatos do código: `aliveRealBots` conta **todos** os bots vivos, especiais inclusos (`DynamicSpawnManager.cs:453-469`), e `dynamicCap = playerCap + especiais vivos` (`:593-598`), então os dois lados sobem e descem juntos e a diferença que o aquecimento compara é sempre "bots comuns vivos < playerCap" — não há laço. Já `ApplyDynamicMaxBot` só roda no topo do laço (a cada 1 s no aquecimento, `:689`); no cooldown (`secondsBetweenWaves`, 900 s na Labs) o `MaxBots` do motor fica defasado até o próximo ciclo. O log novo "Special bot created" também não conta o próprio bot (ainda não está em `RegisteredPlayers`).

**Por que importa:** quem implementar não sabe se precisa de código para o laço/atualização; e o critério "o log de teto mostra bots especiais ≥ Raiders vivos" pode falhar na validação por defasagem, não por bug.

**Sugestão:** acrescentar ao §7 o raciocínio acima (sem laço: cap e contagem se movem juntos) e declarar a defasagem aceita: o teto do motor só é recalculado no próximo ciclo (≤ 1 s no aquecimento; ≤ `secondsBetweenWaves` no cooldown), sem efeito porque nenhum spawn do mod depende dele (o mod usa `withCheckMinMax:false, forcedSpawn:true`, `DynamicSpawnManager.cs:1507,1545,1608`). Ajustar o critério de validação do §8 para "o log de teto do próximo ciclo mostra especiais ≥ Raiders vivos" e fazer o log de nascimento imprimir `specialBots` somando 1 (ou omitir a contagem). Sem código novo de refresh.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: verificar e corrigir no código (refresh do teto no nascimento)

**Resolução:** Caminho do usuário: verificar e corrigir no código, não só documentar. Laço verificado inexistente (cap e contagem incluem especiais); defasagem do teto corrigida com `RefreshDynamicCapNextFrame` no frame seguinte ao nascimento do especial (§1.D, §5, §7).

---

### PA-01-04 · B — Edge Case · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Tamanho da onda depende da opção "quantidade de bots" da raid**

**Problema:** `LocalGame.smethod_8` reescreve `BossEscortAmount` conforme a opção de bots da raid: Low = mínimo, Medium = `(máx−mín)/2`, High/Horde = máximo ([`LocalGame.cs:308-324`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/LocalGame.cs#L308)); em PVE offline também mantém a chance original (`:299`). A spec funcional cita "2 a 4 bots por onda" e o §0.2 usa `escoltas + 1` sem dizer de onde vem `EscortCount`.

**Por que importa:** só afeta a leitura dos logs e a estimativa de carga ("muitos Raiders vivos"): com Horde cada onda tem o máximo de escoltas.

**Sugestão:** uma frase no §0 e no §7: "o tamanho real da onda é `EscortCount+1`, definido por `smethod_8` conforme a opção de bots da raid; o prefix lê o valor já resolvido".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aprovada. Frase sobre `EscortCount+1` e a opção de quantidade de bots no §7.

---

### PA-01-05 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-11-09

**O guard `IsGeneratingDynamicWave` do prefix B não é o que protege os spawns do mod**

**Problema:** o §1.B e o stub dizem que o guard `DynamicSpawnManager.IsGeneratingDynamicWave` mantém o fluxo do próprio mod. Os spawns do mod chamam `TryToSpawnInZoneAndDelay(..., withCheckMinMax: false, ..., forcedSpawn: true)` (`DynamicSpawnManager.cs:1507, 1545, 1608`), então o prefix já sai em `if (!withCheckMinMax) return;`. O guard só cobriria uma reentrada via fila de atraso (`BotSpawner.cs:923` reexecuta `Inner` com `withCheckMinMax: true`), caso em que a flag já voltou a `false` (ela só vale durante a chamada síncrona).

**Por que importa:** o comentário induz a crer numa proteção que não existe e esconde que um sniper do mod devolvido à fila de atraso seria isentado (efeito praticamente nulo: zona vazia, sniper).

**Sugestão:** reescrever o comentário/§1.B: "os spawns do mod já saem por `withCheckMinMax:false`; o guard é redundante e mantido por defesa". Opcional: remover o guard para não sugerir cobertura.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: remover o guard e documentar

**Resolução:** Decisão: remover o guard redundante de `IsGeneratingDynamicWave` do prefix B e documentar que os spawns do mod saem por `withCheckMinMax:false`; sniper do mod reexecutado pela fila de atraso com zona vazia fica isentado (aceito, é sniper). Aplicado no §1.B e no stub.

---

### PA-01-06 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Stub do `Plugin.cs` sem a guarda de existência do método que o checklist exige**

**Problema:** o stub do §5 faz `new SpecialWaveCapExemptPatch().Enable();` direto, enquanto o §8 e o §7 pedem habilitar só se `AccessTools.Method` do alvo existir. Mesmo risco já corrigido no item 022 (CR-01-04): alvo nulo faz `Enable()` lançar no `Awake`.

**Por que importa:** quem copiar o stub ignora a guarda e o `Awake` pode abortar (patches seguintes e componentes não registrados) se o jogo renomear `BossSpawnerClass` (já mapeado para `BotBossSpawn` no 4.1).

**Sugestão:** colocar a guarda no stub: `if (AccessTools.Method(typeof(BossSpawnerClass), "Spawn", new[]{ typeof(BossLocationSpawn), typeof(BotSpawnParams), typeof(BotCreationDataClass) }) != null) new SpecialWaveCapExemptPatch().Enable();` e equivalente para o prefix B, com `LogWarning` quando faltar.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aprovada. Stub do `Plugin.cs` com guarda de existência dos dois alvos e `LogWarning`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-06 resolvidos na spec técnica |
