# 028 — Bot acorda do desmaio desorientado · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [028-bot-acorda-desorientado-02-spec-tech.md](028-bot-acorda-desorientado-02-spec-tech.md)
**Data:** 2026-11-08

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 9 · Total: 9

Memória consultada: snapshot de 2026-09-12 (Sessão 13) · pendências que afetam: nenhuma. Docs técnicos lidos: `spt-antipatterns.md` (gatilho permanente) e o roteamento de `docs/technical/README.md` (nenhum outro gatilho dispara: sem pacote FIKA, sem itens/inventário).

## Verificações que confirmaram a spec (não são pontos)

- **Isolamento por bot do modificador:** `GetSettings` devolve `Copy()` ([GClass620.cs:97](../../../../references/eft-decompiled/Assembly-CSharp/GClass620.cs)), que faz `MemberwiseClone` e chama `method_0()`, criando um `GClass615` novo por bot ([BotDifficultySettingsClass.cs:137-143, 269-272](../../../../references/eft-decompiled/Assembly-CSharp/BotDifficultySettingsClass.cs)). `Apply`/`Dismiss` em um bot não vaza para outro.
- **Composição com o SAIN comprovada:** o próprio SAIN aplica seus modificadores de dificuldade pela mesma API (`current.Apply(...)`/`Dismiss(...)` em `BotDifficultyClass.cs:125-142`) e lê `Settings.Current.CurrentAccuratySpeed` ([AimDataPatches.cs:276](../../../../mods/SAIN/modded-multithread/SAIN/Patches/Shoot/AimDataPatches.cs)).
- **Gargalo de tiro:** `ShootData.Shoot()` é chamado por vanilla e SAIN (`il-index callers`); `BlockFor` ([ShootData.cs:339](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L339)) é consultado em [:206](../../../../references/eft-decompiled/Assembly-CSharp/ShootData.cs#L206).
- **Ordem do `Dismiss`→`Set`→`Apply`** do stub está correta: `Dismiss` divide pelos valores atuais do objeto ([GClass615.cs:133-147](../../../../references/eft-decompiled/Assembly-CSharp/GClass615.cs#L133)), então os campos só podem ser alterados depois dele.
- **§9 (11 linhas):** evidências dos checks 1 (`Plugin.cs:529`, `BandAidController.cs:1345`), 2, 4, 5, 6 e 8 conferem; os N/A 7, 10 e 11 têm razão válida (nenhum pacote, nenhum método reinvocado, nenhuma skill).
- **Tabela de deofuscação:** `GClass615 -> BotCurrentSettings` e `GClass429 -> BotData` batem com `consolidated-mappings.txt`.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro | 🟡 Importante | Stub nomeia o tipo ofuscado `GClass615` | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Janela de 1 frame no despertar: `Begin` não bloqueia o tiro | ✅ Resolvido |
| PA-01-03 | B — Edge | 🟡 Importante | `LoseTarget` a cada 0,25 s não garante "não sobe a mira" | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | "Não persegue/flanqueia" não é garantido pela mecânica | ✅ Resolvido |
| PA-01-05 | B — Edge | 🟡 Importante | Bot sai do desmaio deitado: levantar durante a fase 1 não é tratado | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 Menor | TODO do scatter do SAIN pode ser fechado com a evidência | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟢 Menor | Compatibilidade com o Cortex vira requisito, não TODO | ✅ Resolvido |
| PA-01-08 | C — Erro | 🟢 Menor | TODO do campo `BotOwner_0` está respondido | ✅ Resolvido |
| PA-01-09 | A — Gap | 🟢 Menor | Corpos de `End`/`ResetAll` ficaram só em comentário | ✅ Resolvido |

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

### PA-01-01 · C — Erro · 🟡 Importante

**✅ Resolvido em 2026-11-08 — Stub nomeia o tipo ofuscado `GClass615`**

**Problema:** O stub da §5 declara `private static void BotCurrentSettings(BotOwner bo, out GClass615 s)`. A skill `spt-mod-best-practices` §1 e AP-03/AP-09 proíbem fixar `GClassNNNN` no código: o número muda entre builds do EFT. O tipo já é alcançável sem nomeá-lo: `BotOwner.Settings.Current` ([BotDifficultySettingsClass.cs:71](../../../../references/eft-decompiled/Assembly-CSharp/BotDifficultySettingsClass.cs#L71)).

**Por que importa:** Após uma atualização do EFT o mod deixa de compilar/carregar com `TypeLoadException` no ponto mais sensível (cura de bots), e ninguém sabe por quê pelo nome.

**Sugestão:** Remover o helper `BotCurrentSettings(..., out GClass615)` e escrever em `Tick`: `var settings = bo.Settings?.Current; if (settings == null) { End(e, "sem Settings.Current"); return; }`. Manter `GClass615` apenas em comentário/prosa (conceito "BotCurrentSettings, nome 4.1 projetado").

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-02 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-11-08 — Janela de 1 frame no despertar: `Begin` não bloqueia o tiro**

**Problema:** A §6 afirma que o `Begin` roda "antes de qualquer `Shoot()` do bot acordado", mas o stub de `Begin` só registra a entrada e aplica o cap de velocidade. O bloqueio de tiro (`BlockFor`) está apenas em `Tick`, que roda no `LateUpdate` do frame **seguinte**. Ordem real: o despertar acontece no `LateUpdate` do frame N (MovementPatches.cs, CASO 2, `UnpauseBot`); no frame N+1 o `BotOwner.UpdateManual` (Update) roda **antes** do `LateUpdate` e do `Tick` de N+1. Resultado: `Shoot()` do frame N+1 não vê nenhum bloqueio.

**Por que importa:** O item inteiro existe para eliminar o "levantou atirando". Um bot que já tinha alvo e mira pronta pode disparar nesse frame.

**Sugestão:** Em `Begin`, depois de `ApplySpeedCap(e)`, chamar o mesmo conjunto de supressão do `Tick` (extrair para `SuppressIdle(bo, e, now)`: `ShootData.BlockFor(BlockPeriod)`, `Mover.SprintPause(BlockPeriod)`, `LoseTarget()` e o primeiro `MovementPause`). Corrigir a frase da §6 para "o `Begin` já bloqueia o tiro no frame do despertar; o `Tick` renova a cada `LateUpdate`".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-03 · B — Edge · 🟡 Importante

**✅ Resolvido em 2026-11-08 — `LoseTarget` a cada 0,25 s não garante "não sobe a mira"**

**Problema:** O critério funcional exige que o bot não suba a mira na fase 1. `AimingManager.CurrentAiming.LoseTarget()` coloca `Status = NoTarget`, `HardAim = false` e chama `ShootController.SetAim(false)` ([BotAimingClass.cs:377-382](../../../../references/eft-decompiled/Assembly-CSharp/BotAimingClass.cs#L377)). O stub (`LoseTargetEvery = 0.25f`, `NextLoseTarget`) só repete a cada 0,25 s; entre as chamadas a IA pode voltar a escolher alvo e levantar a mira (ADS), deixando o bot "mirando" parcialmente da fase.

**Por que importa:** O jogador vê o bot "apontando" para ele durante a desorientação — o oposto da leitura que o item quer passar —, mesmo sem disparo.

**Sugestão:** Chamar `LoseTarget()` em **todo** `Tick` da fase 1 (só há poucos bots por vez; custo desprezível) e remover `LoseTargetEvery`/`NextLoseTarget` do stub. Se o teste mostrar flicker de animação, voltar a 0,1 s. Registrar o critério "mira baixada" no teste 2 do checklist.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-04 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-11-08 — "Não persegue/flanqueia" não é garantido pela mecânica**

**Problema:** O critério funcional diz que, na fase 1, o bot "não se aproxima ativamente do jogador nem procura posição de tiro". A spec técnica só reduz a velocidade a 30% e insere `MovementPause` aleatório. `MovementPause` apenas interrompe o seguimento do caminho atual ([BotMover.cs:835-848](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L835): `if (!Pause && HavePath) …`); a IA continua escolhendo destinos. Nada impede o bot de caminhar devagar **em direção** ao jogador.

**Por que importa:** Em 2–4 s a 30% o deslocamento é pequeno, mas o critério não está ligado a nenhuma medição. Sem medição, a implementação "passa" sem provar que o objetivo foi cumprido.

**Sugestão:** (1) Acrescentar à §8 um teste mensurável: "deslocamento total na fase 1 ≤ 3 m" (posição no `Begin` vs no fim da fase 1 registrada no log `[Daze]` com a distância percorrida). (2) Definir o plano B na própria spec: se o teste falhar, reduzir o padrão de `Bot Daze Stagger Speed Percent` para 15 e aumentar o tempo de pausa (`MovementPause` 0,5–1,0 s com intervalo 0,3–0,8 s). (3) Reescrever a frase do critério funcional como "não avança mais que 3 m", via `/review-spec` se o usuário concordar.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-05 · B — Edge · 🟡 Importante

**✅ Resolvido em 2026-11-08 — Bot sai do desmaio deitado: levantar durante a fase 1 não é tratado**

**Problema:** Durante o desmaio o ICM força `IsInPronePose = true` a cada frame ([MovementPatches.cs:37-40](../../modded-V5/Patches/Trauma/MovementPatches.cs)). No despertar ele só deixa de forçar; quem levanta o bot é a IA/`BotMover`. Com `MovementPause` ativo e o cap de velocidade, não há garantia de que a pose volte ao normal durante a fase 1. Pode acontecer de o bot ficar deitado até o fim da fase 1 e "levantar de uma vez" na fase 2, ou andar deitado.

**Por que importa:** A spec funcional descreve "levanta desorientado". Um bot arrastando-se deitado (ou dando um salto de pose no meio da recuperação) é incoerente e pode ser lido como bug.

**Sugestão:** Adicionar ao teste 2 do checklist: "bot fica em pé (ou agachado) dentro de 1 s do despertar". Se falhar, no `Begin` chamar `bo.Mover.SetPose(1f)` ([BotMover.cs:427](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L427), canônico) e `bo.BotLay.IsLay = false` (mesmo campo que `TraumaBotFall` usa no sentido inverso, `TraumaBotFall.cs:390`). Registrar a decisão final no as-build.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-06 · A — Gap · 🟢 Menor

**✅ Resolvido em 2026-11-08 — TODO do scatter do SAIN pode ser fechado com a evidência**

**Problema:** A §7 deixa "TODO confirmar se o scatter do SAIN lê `Settings.Current`". A evidência já existe: o SAIN aplica `ScatteringCoef` por personalidade/dificuldade **pela mesma API** (`BotDifficultyClass.cs:119-142`, `current.Apply(...)`), então o espalhamento do SAIN passa pelo mesmo `ScatteringCoef`. Só o tempo de mira (`AccuratySpeed`) tem leitura direta (`AimDataPatches.cs:276`).

**Por que importa:** O TODO parece um risco aberto, mas o ponto restante é de calibração, não de viabilidade.

**Sugestão:** Reescrever o item da §7: "Viabilidade confirmada (SAIN usa `Apply`/`Dismiss` com `ScatteringCoef`); o que resta é calibrar os coeficientes de §5 contra o AC (≤10% a 10 m) no teste 3".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-07 · A — Gap · 🟢 Menor

**✅ Resolvido em 2026-11-08 — Compatibilidade com o Cortex vira requisito, não TODO**

**Problema:** A §7 manda "confirmar com a spec do Cortex". Hoje `mods/TRL-Cortex` tem só `docs/` e `backlog/` (sem código), então a confirmação não é possível agora.

**Por que importa:** O TODO ficaria aberto indefinidamente e não bloqueia nada, mas também não cria obrigação para quem fizer o Cortex.

**Sugestão:** Trocar o TODO por um **contrato**: "o ICM depende de (a) `ShootData.Shoot()` ser o gargalo de tiro e (b) `BotOwner.Settings.Current.Apply/Dismiss` serem respeitados". Registrar os dois pontos como requisito no backlog do Cortex (anotação em `mods/TRL-Cortex`, fora deste item).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-08 · C — Erro · 🟢 Menor

**✅ Resolvido em 2026-11-08 — TODO do campo `BotOwner_0` está respondido**

**Problema:** A §5 usa `AccessTools.FieldRefAccess<BotGrenadeController, BotOwner>("BotOwner_0")` e marca "TODO confirmar visibilidade". O campo é **público** e vem da classe base: `BotGrenadeController : GClass429` ([BotGrenadeController.cs:10](../../../../references/eft-decompiled/Assembly-CSharp/BotGrenadeController.cs#L10)), `public BotOwner BotOwner_0;` em [GClass429.cs:8](../../../../references/eft-decompiled/Assembly-CSharp/GClass429.cs#L8) (`GClass429 -> BotData`).

**Por que importa:** O `FieldRefAccess` é desnecessário e acrescenta um ponto de falha por nome em tempo de execução.

**Sugestão:** Substituir por acesso direto `BotOwner bo = __instance.BotOwner_0;`, remover o `FieldRef` do stub e fechar o item pendente do check 9 da §9.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-09 · A — Gap · 🟢 Menor

**✅ Resolvido em 2026-11-08 — Corpos de `End`/`ResetAll` ficaram só em comentário**

**Problema:** Os métodos que garantem limpeza (AP-01) — `End`, `OnBotGone`, `ResetAll`, `ApplySpeedCap`, `RemoveSpeedCap` — estão descritos em comentários. Dois detalhes ficaram implícitos: `End` remove da coleção, então `ResetAll` precisa iterar sobre uma **cópia** das chaves (`_scratch`), e `End` precisa ser idempotente (chamado pelo `Tick`, pela morte e pelo reset).

**Por que importa:** É o ponto clássico de `InvalidOperationException` ("coleção modificada") e de modificador preso se `End` rodar duas vezes.

**Sugestão:** Escrever os corpos completos no stub, na ordem: `Dismiss` (se `ModifApplied`) → `RemoveSpeedCap` (se `CapApplied`) → `OnPlayerDeadOrUnspawn -= OnBotGone` → `_entries.Remove` → log "restaurado". Em `ResetAll`: `_scratch.Clear(); _scratch.AddRange(_entries.Keys); foreach … End(…)`, tudo em `try/catch` (bot destruído).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-08 | Review 01 criada via `/review-technical-spec` — 0 🔴 · 5 🟡 · 4 🟢 |
| 2026-11-08 | Todos os 9 pontos aceitos e aplicados na spec técnica (ver Histórico da `02-spec-tech`) |
