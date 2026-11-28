# 011 — Fix 01 · Decaimento muscular fixo de 1.2s suprimia a agonia visível + ausência de fallback em 2 call sites de DeathSetup

**Mod:** VisceralCombat
**Item raiz:** [011-corrigir-bots-congelados-morte-01-spec.md](011-corrigir-bots-congelados-morte-01-spec.md)
**Asbuild:** [011-corrigir-bots-congelados-morte-05-asbuild.md](011-corrigir-bots-congelados-morte-05-asbuild.md)
**Criado:** 2026-10-20
**Disparado por:** usuário relatou, após o build do item 011 (ainda não commitado/testado em raid), que não via mais bots agonizando antes de morrer, e que o bug original do item 011 (bot morrendo duro em pé) ainda ocorria, mais raro.

## Contexto

Item 011 introduziu `RagdollHelperClass.DecayMuscleWeight` — uma corrotina de decaimento muscular
progressivo, disparada em `KillPatch.DeathSetup` logo após `PlayDeathAnimation`, como rede de
segurança contra o bug original (corpo sustentado em pé pelos pesos musculares de spawn quando a
animação de agonia não tocava). O usuário pediu pra verificar coerência da rotina de ragdoll +
agonia antes de validar em raid, suspeitando que a agonia parou de aparecer e que o bug antigo
ainda acontece (raro).

## Causa raiz

**Issue A — decaimento desacoplado da duração real da animação.** `PlayDeathAnimation`
([RagdollHelperClass.cs:225-341](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L225-L341))
já define `pm.stateSettings.killDuration` por animação sorteada — entre 2.5s (`Flail_Loop` curto)
e ~10s (`Flail_Loop`/`Death_Stomach1` longos, dependendo do calibre da parte do corpo). Mas
`DeathSetup` ([KillPatch.cs:787-792](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L787-L792),
antes do fix) chamava `DecayMuscleWeight(componentInChildren, p, componentInChildren.muscleWeight, 1.2f)`
com duração **fixa de 1.2 segundos**, sem relação com `killDuration`. Resultado: mesmo quando o
clipe de agonia carregava e tocava normalmente, a musculatura do `PuppetMaster` perdia toda a
tensão em ~1.2s — a animação continuava "rodando" no Animator, mas sem musculatura pra sustentar a
pose, o corpo virava ragdoll mole quase imediatamente. O "struggle" visível de vários segundos que
o próprio mod já estava desenhando (via `killDuration`) nunca chegava a ser percebido.

**Issue B — `triggeredActiveRagdoll`/fallback não refletiam o resultado real de `DeathSetup`.**
`DeathSetup` era `void` — o chamador não tinha como saber se ela de fato configurou o
`PuppetMaster` ou falhou internamente (ex.: "Still no PuppetMaster found",
[KillPatch.cs:763-767](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L763-L767)).
No call site principal ([KillPatch.cs:328-330](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L328-L330),
antes do fix), `triggeredActiveRagdoll = true` era setado **incondicionalmente** só por ter chamado
a função — pulando o próprio fallback que o item 011 criou pra esse cenário (desligar músculo/
animator quando a agonia não foi de fato montada). No segundo call site, de agonia por
desmembramento de membro vivo ([KillPatch.cs:409-411](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L409-L411),
antes do fix), não existia fallback **nenhum**. Isso explica o bug original do item 011 ainda
ocorrer (raro): nos casos em que `DeathSetup` falha internamente (PuppetMaster não encontrado),
nada desliga a musculatura de spawn, e o corpo fica em pé.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs` | `DeathSetup` passa a retornar `bool` (verdadeiro só quando o setup completo rodou; falso em qualquer early-return/exceção; `IsPlayerDowned` — já agonizando — retorna `true`, não é falha). `DecayMuscleWeight` agora recebe `componentInChildren.stateSettings.killDuration` em vez de `1.2f`. Extraído `ApplyDeathSetupFallback(Player p)` (desliga `PuppetMaster`/animator) reaproveitado pelos 3 call sites. Os 2 call sites em `KillPatch.cs` (morte inicial e desmembramento de membro vivo) agora usam o retorno de `DeathSetup` pra decidir se chamam o fallback — o segundo não tinha fallback nenhum antes. |
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | `OnRagdollSyncPacketClient` (replay de rede do `RagdollSyncPacket`) também usa o retorno de `DeathSetup` + `ApplyDeathSetupFallback`, pela mesma razão — a réplica local do `PuppetMaster` em cada peer pode falhar independente do peer que originou o pacote. Versão `3.13.2` → `3.13.3`. |
| `modded/VisceralCombat/VisceralCombat.csproj` | Versão `3.13.2` → `3.13.3`. |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via build manual (`dotnet build -c Release`) sem erros
- [ ] **In-raid:** bots voltam a agonizar visivelmente (struggle de vários segundos, não ragdoll mole quase instantâneo) antes de morrer
- [ ] **In-raid:** bug de bot "congelado em pé" não reaparece, inclusive nos 2 call sites que antes não tinham fallback (desmembramento de membro vivo, replay de rede em coop)
- [ ] **Fika/multiplayer:** sem regressão com outros players — fallback adicionado no replay de rede (`OnRagdollSyncPacketClient`) precisa ser validado em coop
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids (nenhum novo estado estático adicionado neste fix)
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-20 | Fix criado — decaimento muscular passa a acompanhar `killDuration` real da animação (em vez de 1.2s fixo) e os 3 call sites de `DeathSetup` passam a aplicar fallback de verdade quando o setup falha internamente. |
| 2026-10-21 | Feedback inicial do usuário em raid: animações de agonia voltaram a aparecer, nenhum bot morreu duro em pé até agora. Resultado promissor, mas o próprio usuário pediu mais tempo de jogo antes do veredito final (mod complexo) — checklist de validação permanece pendente até confirmação mais extensa. |
