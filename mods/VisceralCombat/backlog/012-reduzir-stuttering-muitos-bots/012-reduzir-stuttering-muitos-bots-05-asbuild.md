# 012 — Reduzir Stuttering em Troca de Tiro com Muitos Bots · As-Built

**Mod:** VisceralCombat
**Spec funcional:** [012-reduzir-stuttering-muitos-bots-01-spec.md](012-reduzir-stuttering-muitos-bots-01-spec.md)
**Data da entrega:** 2026-10-23

> Documentação **pós-implementação**. Este item não passou pelo ciclo completo `/create-technical-spec`
> → `/review-technical-spec` → `/code-mod` — foi investigação e correção diretas em chat (mesmo padrão
> já usado nos fixes pontuais desta sessão), dado o caráter exploratório (auditoria de performance
> sem repro determinístico) e o pedido do usuário por iteração rápida.

## Investigação (read-only, antes de qualquer alteração)

Auditoria de todas as ~25 classes de patch do mod (`VisceralEntry.cs`), seguindo a skill
`spt-performance-analysis`, sob o cenário de 20 bots em troca de tiro simultânea. Panorama completo
na conversa que originou este item (não reproduzido aqui — repo-workflow-best-practices §4, memória
não duplica artefato). Resumo dos suspeitos **confirmados** por leitura direta do código (os outros —
rede, áudio, sangue/decalque, passos, estojo de bala, item físico — foram auditados e descartados;
blood/decalque em especial já tem gate por `PointOfView` do atirador, só processa tiro seu, não de bot).

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [KillPatch.cs](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs) | Corrigida lógica invertida do gate de ragdoll ativo por IA (2 call sites, linhas ~321 e ~408). |
| MODIFICADO | [VisceralEntry.cs](../../modded/VisceralCombat/VisceralCombat/VisceralEntry.cs) | `OnlyPlayersCanActiveRagdollEnemies` renomeado para `AllowAIActivateRagdolls` (chave do `.cfg` não muda). Novo `ConfigEntry<int> ShotProcessingMaxDistance` (default 100m). |
| MODIFICADO | [VisceralShotProcessor.cs](../../modded/VisceralCombat/VisceralCombat.Combined.Classes/VisceralShotProcessor.cs) | Novo helper `IsWithinProcessingRange(Vector3)`. |
| MODIFICADO | [BodiesImpulsePatch.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/BodiesImpulsePatch.cs) | `ProcessImpulse` sai cedo se o tiro estiver fora do raio de processamento. |
| MODIFICADO | [LimbKillPatch.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/LimbKillPatch.cs) | Seção 2 (`PuppetMaster`/loop de músculos/interrupção de agonia) de `ProcessLimbKill` só roda dentro do raio de processamento. Seção 3 (desmembramento, vivo e pós-morte) **não** foi tocada — decisão explícita do usuário. |
| MODIFICADO | [RagdollHelperClass.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs) | `SleepCorpseWhenAtRest`: intervalo de poll da fase 2 (velocidade dos ossos) de 0.2s → 0.5s (`RestPollInterval`), mais jitter aleatório na espera inicial pra dessincronizar corrotinas de corpos que morrem na mesma janela. |
| MODIFICADO | [VisceralCombat.csproj](../../modded/VisceralCombat/VisceralCombat.csproj) / [VisceralEntry.cs](../../modded/VisceralCombat/VisceralCombat/VisceralEntry.cs) | Versão `3.13.3` → `3.13.6`. |
| MODIFICADO | [PROPRIEDADES.md](../../PROPRIEDADES.md) | Entrada "Allow AI to Activate Ragdolls" corrigida (default real `false`, comportamento documentado); nova entrada "Shot Processing Max Distance". |
| MODIFICADO | [RagdollHelperClass.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs) | AUD-01-05 (ver abaixo): `SchedulePuppetMasterDestroy`/`DestroyPuppetMaster` — destrói o rig do PuppetMaster 30s+jitter após o `SetActive(false)` pós-agonia. |
| MODIFICADO | [LimbKillPatch.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/LimbKillPatch.cs) | AUD-01-04 (ver abaixo): seção 2 de `ProcessLimbKill` gateada por `dismemberedPlayers.Contains(player)` antes da busca de `PuppetMaster`; loop de enfraquecimento muscular por músculo removido por completo (decisão do usuário). |

## Achados e correções

### AUD-01-01 · PATCH — 🔴 Forte — Gate de ragdoll ativo por IA invertido

**Local:** [`KillPatch.cs:321`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L321) e [`:408`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L408) (antes do fix).

**Problema:** `if (!OnlyPlayersCanActiveRagdollEnemies.Value || !damageInfo.Player.IsAI)`. Com o
valor real do `.cfg` do usuário (`false`, igual ao default no código — `PROPRIEDADES.md` dizia
`true`, estava desatualizado), a condição sempre dava `true` independente de quem atirou —
**qualquer morte bot-vs-bot acionava a pipeline cara de `DeathSetup`** (busca de `PuppetMaster`,
carregamento de animação, 2 corrotinas, `SendRagdollSync`), não só mortes causadas pelo jogador. O
rótulo F12 "Allow AI to Activate Ragdolls" desligado não desligava nada na prática.

**Por que importa:** numa troca de tiro com 20 bots, toda morte bot-vs-bot (potencialmente várias
por segundo) rodava a pipeline inteira em vez de só as mortes do jogador — multiplicador de custo
direto no pior momento (combate ativo).

**Correção:** invertida a condição (`AllowAIActivateRagdolls.Value || !damageInfo.Player.IsAI`) e
renomeada a config pra refletir o comportamento real. Com o `.cfg` atual do usuário (`false`), o
efeito passa a ser "só morte causada por você aciona a pipeline".

### AUD-01-02 · ENT — 🔴 Forte — Processamento de tiro sem filtro de distância

**Local:** [`VisceralShotProcessor.cs:32-56`](../../modded/VisceralCombat/VisceralCombat.Combined.Classes/VisceralShotProcessor.cs#L32-L56) (coroutine), [`LimbKillPatch.cs:83-114`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/LimbKillPatch.cs#L83-L114) (antes do fix), [`BodiesImpulsePatch.cs:38`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/BodiesImpulsePatch.cs#L38) (antes do fix).

**Problema:** `LimbKillPatch.Postfix` (em `BallisticsCalculator.Shoot`) registra **todo** tiro de
**qualquer** atirador em `VisceralShotProcessor`, sem checar distância ao jogador. Cada tiro abre
uma corrotina com polling por frame (até 3s) e, ao resolver, roda `ProcessImpulse` (física) e a
seção de interrupção de agonia de `ProcessLimbKill` (busca de `PuppetMaster` + loop sobre todos os
músculos com `string.Contains`) — pra tiros que o jogador não está vendo.

**Por que importa:** com 20 bots trocando tiro (armas automáticas inclusas), isso é bastante
corrotina + busca de componente + loop de string rodando em paralelo pra eventos sem relevância
visual pro jogador.

**Correção:** novo `ConfigEntry<int> ShotProcessingMaxDistance` (default 100m) + helper
`VisceralShotProcessor.IsWithinProcessingRange(Vector3)`. Aplicado em `BodiesImpulsePatch.ProcessImpulse`
(sai cedo) e na seção 2 de `LimbKillPatch.ProcessLimbKill` (músculos/agonia). **Decisão do usuário:**
desmembramento (seção 3, vivo e pós-morte) fica **de fora** do filtro — é consequência de jogo, não
efeito puramente visual, e continua acontecendo em qualquer distância.

### AUD-01-03 · GROW/UNITY — 🟠 Forte (análise aprofundada por pedido do usuário) — `SleepCorpseWhenAtRest` em lockstep

**Local:** [`RagdollHelperClass.cs:718-808`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L718-L808).

**Problema:** corrotina por cadáver que faz poll a cada 0.2s de `rb.velocity`/`rb.angularVelocity`
de ~15-20 ossos até considerar o corpo "parado" e setar `isKinematic = true`. Com várias mortes na
mesma janela (20 bots), várias dessas corrotinas rodam em paralelo, **todas no mesmo intervalo
fixo** — sem dessincronização, o custo de todas elas se concentra nos mesmos frames, a cada 0.2s.
Unity/PhysX já tem sleep nativo de rigidbody (sem polling C#); o ganho de ir além disso pra
`isKinematic` é real mas pequeno, e só importa numa raid longa com dezenas de corpos acumulados
**parados** — não durante o combate, que é exatamente quando esse polling está mais ativo. O
mecanismo também já teve um bug de correção real (item 011: tratava "parado porque o PuppetMaster
travou em pé" como repouso válido, cimentando o corpo no ar) corrigido empilhando MAIS uma
verificação cara (`IsPelvisCloseToGround`, com raycast) em vez de simplificar.

**Por que importa:** o mecanismo paga seu custo mais alto durante o próprio combate (pior momento)
pra render um benefício que só importa no silêncio pós-combate (onde o custo evitado não faria
diferença perceptível de qualquer jeito).

**Correção aplicada (mínima, sem remover a mecânica):** intervalo de poll da fase 2 aumentado de
0.2s → 0.5s (`RestPollInterval`), mais jitter aleatório de fase na espera inicial, pra espalhar as
leituras ao longo do tempo em vez de todas as corrotinas convergirem no mesmo frame. Reduz a
frequência total de leitura em ~60% sem diferença perceptível (o corpo já está visualmente parado
nesse ponto).

**Não aplicado nesta rodada (decisão em aberto, ver Pendências):** teto de corrotinas simultâneas
(ex.: 6-8 cadáveres sendo vigiados ao mesmo tempo, excedente fica dinâmico/sleep nativo até liberar
vaga) — mudança mais estrutural, considerada mas não implementada; e abandonar o mecanismo custom
em favor só do sleep nativo — rejeitado porque `isKinematic` também dá controle deliberado de
QUANDO o corpo desperta (só via `WakeCorpse()`, não por qualquer contato incidental como o sleep
nativo faria), então não é só uma questão de performance.

### AUD-01-04 · ENT — 🔴 Forte — Loop de enfraquecimento muscular rodava em todo tiro em bot vivo

**Local:** [`LimbKillPatch.cs:83-114`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/LimbKillPatch.cs#L83-L114) (antes deste achado — já estava com filtro de distância do AUD-01-02, faltava este).

**Problema:** mesmo com o filtro de distância do AUD-01-02, a seção 2 de `ProcessLimbKill` ainda
rodava a busca de `PuppetMaster` (`GetRootGameObject` + `GetComponentInChildren`) e um `foreach`
sobre todos os músculos (`string.Contains` por músculo) em **todo tiro que acerta um bot vivo**
dentro do raio — a imensa maioria dos tiros de um tiroteio, já que só uma fração pequena desses
tiros realmente mata.

**Investigação com o usuário revelou duas coisas combinadas no mesmo loop:**
1. **Enfraquecimento muscular acumulado** (`muscle.props.muscleWeight *= 0.5f` por tiro, confirmado
   em [`Muscle.cs:1421`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.RootMotion.Dynamics/Muscle.cs#L1421)
   que esse valor se multiplica com o peso global da agonia, não é sobrescrito por ele — então
   persiste até a morte) — um "efeito de memória de dano" visual (membro baleado várias vezes fica
   mais mole que um ileso no corpo morto). **Decisão do usuário: não importa, remover.**
2. **Interrupção de agonia + colapso instantâneo em headshot durante agonia** — só possível quando
   `pm.mappingWeight > 0.05f`, condição que **só existe depois que o bot já começou a morrer**
   (`SetupPuppetMaster` zera `mappingWeight` no spawn; só `PlayDeathAnimation`/`LerpMappingWeight`
   sobem esse valor, e só após `DeathSetup`). **Precisa continuar funcionando.**

Confirmado via grep que `dismemberedPlayers` (`List<Player>`) só recebe `Add` em
[`KillPatch.cs:744`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L744)
(dentro de `DeathSetup`, sempre pós-morte) — nunca para bot vivo. É exatamente o flag "este corpo
está na janela de agonia agora", sem falso positivo pra bot vivo.

**Por que importa:** a maioria dos tiros de qualquer troca de tiro acerta bot que não vai morrer
daquele tiro — processava música/componente cara pra um efeito (o enfraquecimento) que o usuário
decidiu não querer, e checava uma condição (`mappingWeight > 0.05f`) que estatisticamente é `false`
quase sempre fora da janela de agonia.

**Correção:** `dismemberedPlayers.Contains(player)` checado **antes** de buscar o `PuppetMaster`
(mais barato — list pequena, sem alocação). Loop de músculos removido por completo: o check de
headshot (`rbName.Contains("Head")`) não precisava iterar músculos pra começo, só precisava do
nome do rigidbody atingido. `InterruptAgony` já tem seu próprio guard interno pra `pm.muscles`
([`RagdollHelperClass.cs:456`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L456)),
então removi a checagem externa `pm.muscles != null` que ficou vestigial.

**Validação aplicada (checklist `csharp-mod-best-practices`, sem `/code-review` formal — pedido
explícito do usuário de rigor na implementação):**
- Sem alocação nova no hot path (só comparações, sem LINQ/string.Format).
- Sem estado estático novo (`dismemberedPlayers` já tem `Clear()` em `GameStartedPatch`).
- Nenhuma mudança de threading/reentrância.
- `player`/`pm`/`VisceralEntry.Instance` checados contra null antes de uso.
- Confirmado por grep que nenhum outro ponto do mod faz enfraquecimento muscular por tiro (só este,
  já removido) — sem inconsistência deixada em outro arquivo.
- Build local (`dotnet build -c Release`) limpo, 0 erros, mesmos 20 warnings pré-existentes (nenhum novo).

### AUD-01-05 · LIFE — 🟡 Melhoria preventiva (memória, não stutter) — Rig do PuppetMaster nunca destruído

**Problema:** `DisableLiveActiveRagdoll` e `InterruptAgony` só faziam `pm.gameObject.SetActive(false)`.
O clone do rig (`activeRagdollBase` instanciado em `Utils.SetupPuppetMaster`) ficava na memória até o
cadáver despawnar. CPU já era zero (objeto desativado sai do PhysX); o ganho é só memória, mais
relevante em raids longas / headless.

**Correção** ([RagdollHelperClass.cs](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs)):
`SchedulePuppetMasterDestroy(pm)` é chamado logo após cada `SetActive(false)` e agenda
`DestroyPuppetMaster(pm)` em **30s + jitter aleatório 0–10s** (decisão do usuário: 30s). O jitter evita
que vários bots mortos na mesma onda destruam seus rigs no mesmo frame.

`DestroyPuppetMaster` (idempotente, try/catch com log `Warn`, fail-safe = PM segue só desativado):
- sai se `pm == null`, se `GameWorld` não existe mais, ou se o PM voltou a estar ativo;
- destrói o contêiner `"Behaviours"` (só se o pai de `behaviours[0]` tiver esse nome — guarda contra
  destruir `"<nome> Root"`, que na hierarquia do `SetUpTo` é pai também do esqueleto do Player) e
  `pm.gameObject` — espelha o que o próprio `PuppetMaster` faz em `freezePermanently`
  (`PuppetMaster.cs:1225-1227`, `:3903-3905`);
- **não** toca no contêiner `"Root"` nem em nada do Player.

**Por que 30s e não 3–5s:** a agonia dura até ~17s (clipe `Death_Neck2`); o PM só é desativado ao fim
dela (`totalDuration = max(3, killDuration + 1)`, `RagdollHelperClass.cs:348`), então o destroy ocorre
≥ 30s **depois** disso. Não corta animação.

**Consumidores do PM pós-destroy (verificados por grep):** buscas `GetComponentInChildren<PuppetMaster>()`
sem `includeInactive` já não achavam o PM desativado; as 3 com `(true)` (`LimbKillPatch.cs:99`,
`KillPatch.cs:308`, `KillPatch.cs:868`) tratam `pm == null`. `PuppetMaster.OnDestroy` só faz
`Singleton<PuppetMasterSettings>.Unregister(this)`. Os `BehaviourBase` são dirigidos pelo PM
(`UpdateB/FixedUpdateB/LateUpdateB`), não têm Update próprio — inertes com o PM desativado.

**Sem `ConfigEntry` nova** (constantes `private const`): PROPRIEDADES.md inalterado.

**Validação estática:** build limpo 3.13.6, 0 erros, 20 warnings pré-existentes. Não validado in-raid.

## Pendências

- [ ] Validação in-raid do AUD-01-05: cadáver continua com a pose final correta ~30–40s após a morte
      (nenhum corpo "sumindo"/teleportando ao destruir o rig), sem `Warn` de `DestroyPuppetMaster`
      no `LogOutput.log`, sem `MissingReferenceException`.
- [ ] Validação in-raid do usuário: ausência de stutter numa troca de tiro com ~20 bots, arma/
      capacete/óculos e desmembramento continuando a funcionar normalmente.
- [ ] Validação in-raid específica do AUD-01-04: agonia continua tocando normalmente (parte do
      corpo certa), tiro de misericórdia durante agonia ainda interrompe/colapsa como antes.
- [ ] Decidir se vale a pena implementar o teto de corrotinas simultâneas de `SleepCorpseWhenAtRest`
      (AUD-01-03) caso o throttle atual não seja suficiente.
- [ ] Rede, áudio, sangue/decalque, passos, estojo de bala e item físico foram auditados e
      descartados como suspeitos primários nesta rodada — não há achado pendente lá, mas não houve
      medição numérica, só leitura de código.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Auditoria read-only de performance (todas as mecânicas, cenário de 20 bots) + 3 correções aplicadas (AUD-01-01, AUD-01-02, AUD-01-03) após aprovação do usuário. Rebuild 3.13.3 → 3.13.4. |
| 2026-10-23 | AUD-01-04: aprofundamento do AUD-01-02 a pedido do usuário — removido loop de enfraquecimento muscular por tiro (efeito que o usuário decidiu não precisar) e gateado o restante da seção 2 por `dismemberedPlayers.Contains`. Validado contra checklist `csharp-mod-best-practices` a pedido explícito do usuário. Rebuild 3.13.4 → 3.13.5. |
| 2026-10-23 | AUD-01-05: destruição do rig do PuppetMaster 30s (+0–10s jitter) após a desativação pós-agonia, a pedido do usuário (otimização de memória). Rebuild 3.13.5 → 3.13.6. |
