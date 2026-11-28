# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · Review Técnica 01

**Mod:** SAIN
**Spec técnica revisada:** [002-bots-atiram-sem-linha-visao-02-spec-tech.md](002-bots-atiram-sem-linha-visao-02-spec-tech.md)
**Data:** 2026-09-24

> Memória consultada: snapshot de 2026-09-07 (Sessão 2) · pendências que afetam: nenhuma.
> Docs técnicos lidos (gatilho disparado): `docs/technical/spt-antipatterns.md` (obrigatório).
> Assembly EFT: N/A — item 100% código do mod, sem Harmony. Todas as citações abaixo foram reconferidas por leitura direta dos arquivos atuais em `mods/SAIN/modded-multithread/`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 7 · Total: 7

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🔴 | 3º caller de `ReportEnemyPosition` não atualizado — quebra de compilação | ✅ Resolvido |
| PA-01-02 | C | 🔴 | Raycast de terreno preso dentro do gate `members.Count > 1` — bots solo continuam sem checagem | ✅ Resolvido |
| PA-01-03 | C | 🔴 | Branch de desengajamento usa `Enemy.Seen` (histórico permanente) — nunca dispara no cenário central do bug | ✅ Resolvido |
| PA-01-04 | C | 🟡 | Mesmo erro de "histórico vs. recência" repetido no 4º branch de `CanSuppressEnemy` | ✅ Resolvido |
| PA-01-05 | B | 🟡 | Jitter de supressão recalculado todo tick, sem throttle — inconsistente com o padrão do `BlindFireController` | ✅ Resolvido |
| PA-01-06 | A | 🟢 | Guarda `fromBot != null` falha aberto em vez de fechado | ✅ Resolvido |
| PA-01-07 | A | 🟢 | Stub de `clearAllPlaces()` incompleto (só comentário, não método inteiro) | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Confirmações positivas (não são pontos de correção)

- **`CanSuppressEnemy` é de fato o único ponto de controle real de fogo de supressão.** Grep exaustivo de `TrySuppressEnemy(`/`TrySuppressAnyEnemy(` em todo `modded-multithread/` encontra 8 call sites (`BotAction.cs:75`, `FollowSearchParty.cs:38`, `RegroupAction.cs:46`, `SuppressAction.cs:31`, `ShiftCoverAction.cs:39`, `SeekCoverAction.cs:52`, `RushEnemyAction.cs:52`, `SearchAction.cs:82`) — **todos** chamam com `withBehaviorChecks` no default (`true`), nenhum passa `false`. A estratégia da spec técnica de concentrar a correção em `CanSuppressEnemy` (§3.4) em vez de também tocar `SquadDecisionClass.shallSuppressEnemy` está correta: mesmo sem exigir `Seen` para *entrar* na decisão `ESquadDecision.Suppress`, o disparo real do tiro sempre passa por `CanSuppressEnemy` — entrar na decisão sem conseguir atirar só faz o bot se deslocar até a posição (comportamento de "investigar" desejado pela spec funcional).

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-09-24

**3º caller de `Squad.ReportEnemyPosition` não foi atualizado — quebra de compilação garantida**

**Problema:** A spec técnica (§3.2, §5) atualiza só 2 dos 3 call sites de `ReportEnemyPosition` para o novo parâmetro `fromBot` — `Enemy.cs:630` (`UpdateLastSeenPosition`) e `Enemy.cs:639` (`UpdateCurrentEnemyPos`). Existe um **terceiro** call site, não mencionado em nenhum lugar da spec: `EnemyHearing.cs:143` — `Bot.Squad?.SquadInfo?.ReportEnemyPosition(Enemy, place, false, currentTime);` (dentro de `UpdateHeardPosition`, o caminho de relato por **som**, exatamente o outro meio de detecção citado na spec funcional "por visão ou por som").

**Por que importa:** Se a assinatura de `ReportEnemyPosition` mudar para `(BotComponent fromBot, Enemy reportedEnemy, EnemyPlace place, bool seen, float currentTime)` como proposto em §5, esta chamada em `EnemyHearing.cs:143` **não compila** (4 argumentos para um método de 5 parâmetros, com tipos incompatíveis na posição). O item para inteiro no primeiro build.

**Sugestão:** Adicionar `EnemyHearing.cs` à tabela §3 (arquivo tocado) e ao stub §5, trocando a linha 143 para `Bot.Squad?.SquadInfo?.ReportEnemyPosition(Bot, Enemy, place, false, currentTime);` — mesmo padrão dos outros 2 sites (`Bot` já é acessível nesta classe, confirmado pelo uso em `Bot.Squad.SquadInfo.UpdateSharedEnemyStatus(...)` na linha 133 do mesmo arquivo).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §3.2 e §5 atualizados — `EnemyHearing.cs` adicionado como 3º call site, stub completo incluído, linha 143 trocada exatamente como sugerido.

---

### PA-01-02 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-09-24

**Raycast de terreno fica dentro de `CheckFriendlyFire`, que é inalcançável para esquadrão ≤1 — bots solo continuam sem nenhuma checagem de obstrução**

**Problema:** O stub §5 para `SAINFriendlyFireClass.CheckFriendlyFire` adiciona o `Physics.Raycast(..., HighPolyWithTerrainMask)` **dentro** do método `CheckFriendlyFire`. Mas as duas sobrecargas de `CheckFriendlyFireStatus` (`SAINFriendlyFireClass.cs:44-57` e `:59-72`, ambas citadas e confirmadas em §2 da própria spec) fazem `if (members == null || members.Count <= 1) { return FriendlyFireStatus.None; }` **antes** de chamar `CheckFriendlyFire` — ou seja, para um bot sem esquadrão (ou esquadrão de 1), `CheckFriendlyFire` **nunca é chamado**, e o novo raycast de terreno nunca roda.

**Por que importa:** A própria spec técnica confirma isso em §2, pista #2: *"se o esquadrão tem ≤1 membro, retorna `None` sem nem raycastar — bots solo nunca passam por nenhuma checagem aqui"*. A correção proposta **não resolve esse caso** — um bot solo continua podendo disparar através de qualquer obstáculo sólido sem nenhuma checagem, contradizendo o critério de aceite da spec funcional ("Nenhum bot consegue abrir fogo mirado... se existir um obstáculo sólido" — não é um critério condicionado a ter esquadrão).

**Sugestão:** Mover o raycast de terreno para **antes** do early-return de tamanho de esquadrão, dentro das duas sobrecargas de `CheckFriendlyFireStatus` (não dentro de `CheckFriendlyFire`, que deve continuar cuidando só de fogo amigo). Ex.: no início de `CheckFriendlyFireStatus(float distance, ...)` e `CheckFriendlyFireStatus(Vector3 target, ...)`, checar `Physics.Raycast(weaponFirePort, weaponPointDirection, distance, LayerMaskClass.HighPolyWithTerrainMask)` e retornar `ObstructedBlock` imediatamente se bloqueado — só então seguir para o `members.Count <= 1` early-return e a lógica de fogo amigo existente.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 reescrito — raycast de terreno movido para as 2 sobrecargas de `CheckFriendlyFireStatus`, antes do gate `members.Count <= 1`; `UpdateFriendlyFireStatus` (ambas sobrecargas) e `ClearShot` atualizados para tratar `ObstructedBlock` como bloqueio. §3/§6/§7/§8 atualizados de acordo.

---

### PA-01-03 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-09-24

**Branch de desengajamento em `EnemyKnownChecker` usa `Enemy.Seen` (flag permanente "já vi alguma vez") em vez de recência — nunca dispara no cenário central do próprio relatório de bug**

**Problema:** O stub §5 para `EnemyKnownChecker.ShallKnowEnemy` só aplica o novo corte de 20s (`DisengageWithoutContactTime`) quando `!Enemy.Seen && !Enemy.Status.ShotAtMe && !Enemy.Status.ShotMe` — ou seja, só para um bot que **nunca, em nenhum momento**, teve qualquer sinal pessoal daquele inimigo específico. Mas `Enemy.Seen` (`EnemyVisionClass.cs:36`, setado em `UpdateVisibleState`) é **permanente**: uma vez `true`, nunca volta a `false` (só é resetado no `Dispose()`/esquecimento total do inimigo). O mesmo vale por natureza para `Status.ShotAtMe`/`ShotMe` enquanto a janela deles não expirar via `TimeSinceShotAtToSuppress`/`TimeSinceShotToSuppress` — mas a condição do stub não checa a janela, checa só o booleano.

**Por que importa:** O próprio §0 "Achado principal" da spec técnica descreve o cenário central do bug como: contato visual real breve → cada lado registra `ShotAtMe`/`ShotMe` → os bots se separam atrás de 3 prédios → supressão mútua por 12-60s sem visão. **Esses dois bots têm `Enemy.Seen = true` para sempre** depois do contato inicial (ainda que breve) — a guarda `!Enemy.Seen` do novo branch é `false` para ambos, então o branch de desengajamento de 20s **nunca se aplica a eles**, e eles continuam "travados" pelo `forgetEnemyTime` normal (20-90s+, renovado a cada relato do esquadrão) exatamente como antes da correção. A funcionalidade mais visível pedida pela spec funcional ("bots que perdem contato visual por 20s... se desengajam") não é entregue para o caso que motivou o item.

**Sugestão:** Trocar a guarda por uma medida de **recência**, não de histórico: algo como
```csharp
bool noRecentPersonalSignal =
    !Enemy.IsVisible
    && (!Enemy.Seen || Enemy.TimeSinceSeen > disengageTime)
    && (!Enemy.Status.ShotAtMe || Time.time - Enemy.Status.TimeLastShotAtMe > disengageTime)
    && (!Enemy.Status.ShotMe || Time.time - Enemy.Status.TimeLastShotMe > disengageTime);
if (noRecentPersonalSignal && places.TimeSinceSquadPositionUpdated > disengageTime)
{
    return false;
}
```
calculando `disengageTime` antes do bloco. Isso cobre tanto quem nunca teve contato quanto quem teve contato real mas já é antigo — o caso que a spec funcional realmente descreve.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 (`EnemyKnownChecker.ShallKnowEnemy`) reescrito com a condição de recência exatamente como sugerido.

---

### PA-01-04 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-24

**Mesmo erro de "histórico permanente vs. recência" repetido no 4º branch de `CanSuppressEnemy`**

**Problema:** O novo branch em §5 (`SAINBotSuppressClass.CanSuppressEnemy`) é `if (!Enemy.Seen && Enemy.KnownPlaces.TimeSinceSquadPositionUpdated <= TimeSinceSquadReportToSuppress) return true;`. A exigência `!Enemy.Seen` é desnecessária e restritiva pela mesma razão do PA-01-03: `Seen` é permanente, então um bot que viu o inimigo uma vez há muito tempo (sem visão recente) e agora só tem relatos frescos do esquadrão **não** se qualifica para a "Exceção — fogo de supressão" da spec funcional, mesmo sendo exatamente o cenário que ela descreve (bot sem confirmação visual própria recente, dependendo do relato do esquadrão).

**Por que importa:** Sub-entrega da "Exceção" da spec funcional pra qualquer bot que tenha tido qualquer contato visual pregresso com aquele perfil específico — um caso comum (esquadrões que já cruzaram com o mesmo inimigo antes na raid).

**Sugestão:** Remover a exigência `!Enemy.Seen`. Os 4 branches são independentes (união lógica — "elegível se QUALQUER um for verdadeiro"), não mutuamente exclusivos; não há necessidade de excluir bots com `Seen = true`. Trocar por:
```csharp
if (Enemy.KnownPlaces.TimeSinceSquadPositionUpdated <= TimeSinceSquadReportToSuppress)
{
    return true;
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 (`CanSuppressEnemy`) — removida a exigência `!Enemy.Seen` do 4º branch, exatamente como sugerido.

---

### PA-01-05 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-09-24

**Jitter de supressão recalculado a cada tick, sem throttle — inconsistente com o padrão já usado pelo `BlindFireController` no mesmo subsistema**

**Problema:** O stub §5 de `UpdateSuppressionVector` chama `Vector.RandomRange(spreadAngle)` (3x) a cada invocação. `UpdateSuppressionVector` é chamado de dentro de `CheckEndSuppression` (`SAINBotSuppressClass.cs:57-78`, branch `else { UpdateSuppressionVector(); }`), que roda em `ManualUpdate()` — ou seja, a cada tick do `SAINBotSuppressClass` enquanto `SuppressingTarget == true`. Isso recalcula um novo ponto aleatório a cada frame/tick. O `BlindFireController`, que já implementa exatamente esse tipo de imprecisão (`BlindFireTargetPos`, `BlindFireController.cs:117-127`), só recalcula o jitter quando `_nextUpdateAimTargetTime < Time.time` (throttle de 1.5s) — precisamente para evitar esse problema.

**Por que importa:** Recalcular o desvio a cada tick faz a mira do bot "vibrar"/saltar visualmente a cada frame em vez de manter um ponto impreciso, mas estável, por um tempo — o oposto do padrão que o próprio mod já usa pra essa mesma classe de problema (fogo impreciso). Dependendo de como o motor de disparo consome `ShootPosition` entre chamadas, pode inclusive resultar num padrão de tiro que médias-se de volta pro ponto exato (anulando o propósito do jitter) ou parecer um bug visual de "arma tremendo".

**Sugestão:** Introduzir um throttle no mesmo padrão do `BlindFireController` — um campo `_nextSuppressionJitterTime` e um `_cachedJitteredShootPosition`, recalculando o `Vector.Rotate(...)` só quando o timer expirar (sugestão: reusar o mesmo valor ~1-1.5s, ou tornar configurável), e reusando o valor cacheado nos ticks intermediários.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 (`UpdateSuppressionVector`) — throttle de 1.5s adicionado com os 2 campos sugeridos; `ResetSuppressing` também atualizado para zerar o cache (achado extra durante a correção, evita reusar jitter do alvo/posição anterior).

---

### PA-01-06 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-09-24

**Guarda `fromBot != null` no novo gate de `ReportEnemyPosition` falha aberto em vez de fechado**

**Problema:** O stub §5 usa `if (fromBot != null && !isInCommunicationRange(fromBot, member)) { continue; }`. Se `fromBot` for `null` por qualquer motivo futuro (ex.: um novo caller adicionado sem seguir o padrão), a checagem de alcance é **inteiramente pulada** e o relato é entregue sem validação — regredindo exatamente para o comportamento que este item corrige.

**Por que importa:** Risco baixo hoje (os 3 call sites conhecidos, incluindo o de PA-01-01, sempre passam `Bot`/`this.Bot`, nunca `null`), mas é uma direção de falha perigosa para manutenção futura — um novo caller que esqueça de popular `fromBot` corretamente reintroduziria o bug silenciosamente, sem erro de compilação.

**Sugestão:** Inverter para falhar fechado: `if (fromBot == null || !isInCommunicationRange(fromBot, member)) { continue; }`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 (`ReportEnemyPosition`) — condição invertida exatamente como sugerido.

---

### PA-01-07 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-09-24

**Stub de `EnemyKnownPlaces.clearAllPlaces()` incompleto — só um comentário, não o método inteiro**

**Problema:** §5 mostra `TimeLastSquadPositionUpdate = -1000f;` apenas como comentário de instrução ("dentro de clearAllPlaces() (:153), adicionar a linha: ..."), não como parte de um bloco de código compilável, ao contrário de todos os outros stubs da spec.

**Por que importa:** Baixo risco de ambiguidade real (é uma inserção de 1 linha, óbvia), mas é uma inconsistência com a regra "stubs devem compilar se copiados num projeto vazio" e com o padrão do resto da própria spec.

**Sugestão:** Substituir o comentário por um bloco completo do método `clearAllPlaces()` (linhas 153-162 atuais) com a nova linha já inserida, igual ao tratamento dado a `UpdateSquadSeenPlace`/`UpdateSquadHeardPlace` na mesma seção.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `002-...-02-spec-tech.md` §5 — stub completo de `clearAllPlaces()` adicionado.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Review 01 criada via `/review-technical-spec`. 3 bloqueadores (2 deles comprometem diretamente o objetivo central do item: PA-01-02 deixa bots solo sem checagem de obstrução, PA-01-03 faz o desengajamento nunca disparar no cenário que motivou o bug report), 2 importantes, 2 menores. 1 confirmação positiva registrada (estratégia de concentrar em `CanSuppressEnemy` está correta, validada por grep exaustivo de todos os callers de `TrySuppressAnyEnemy`/`TrySuppressEnemy`). |
| 2026-09-24 | Usuário aceitou as 7 sugestões. Todos os pontos aplicados em `002-...-02-spec-tech.md` e marcados ✅ Resolvido. 0 bloqueadores restantes — item liberado para `/code-mod`. |
