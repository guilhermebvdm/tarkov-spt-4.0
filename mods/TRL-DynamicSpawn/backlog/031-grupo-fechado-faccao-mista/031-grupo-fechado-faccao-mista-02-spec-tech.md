# 031 — grupo-fechado-faccao-mista · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [031-grupo-fechado-faccao-mista-01-spec.md](031-grupo-fechado-faccao-mista-01-spec.md)
**Criado:** 2026-11-10

> Fonte primária: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) para a formação de grupos e a hostilidade; o resto é código do mod depois dos itens 024 a 030 (build 3.8.0). Linhas conferidas em 2026-11-10.

## 0. Diagnóstico confirmado no código

1. **Um único ponto decide o grupo do bot.** Na criação, `BotCreatorClass.method_3` chama `groupAction(bot, zone)` e passa o resultado ao `PreActivate` ([`BotCreatorClass.cs:193-206`](../../../../references/eft-decompiled/Assembly-CSharp/BotCreatorClass.cs#L193)). O `groupAction` do spawner é `BotSpawner.GetGroupAndSetEnemies(BotOwner bot, BotZone zone)` ([`BotSpawner.cs:318-365`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L318), entregue em `:973`).
2. **Regra de junção.** PMC (`pmcBEAR`/`pmcUSEC`) é tipo "boss/follower" ([`BotSettingsRepoClass.cs:93-98`](../../../../references/eft-decompiled/Assembly-CSharp/BotSettingsRepoClass.cs#L93)). Para esse tipo, o bot entra num grupo existente da zona se `Groups.TryGetValue(zone, side, role, out group, true)` achar um, e se `(ShallBeGroup == null || (!IamBoss && !group.IsFull))` (`:327`). Senão, cria um grupo novo e o registra (`:332-343`). Scav (não boss/follower) entra no grupo existente da zona sem condição (`:345-349`). Um grupo criado por bot sozinho tem `TargetMembersCount = 0` e nunca fica cheio (`BotsGroup.cs:938-941`).
3. **Fechar um grupo.** `BotsGroup.Lock()` grava `Locked = true` ([`BotsGroup.cs:350-353`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L350)). O único leitor de `Locked` (BotsGroup) no jogo é a busca `BotZoneGroupsDictionary.TryGetValue` ([`BotZoneGroupsDictionary.cs:57-74`](../../../../references/eft-decompiled/Assembly-CSharp/BotZoneGroupsDictionary.cs#L57), `:66`), que ignora grupo travado. Fechar não tem outro efeito; o jogo só usa isso no recurso de seguir jogador (`BotPlayerFollowData.cs:133`).
4. **BEAR e USEC não são "compatíveis".** `IsSuitable(a, b)` é verdadeiro só para papel igual ou dentro das listas de compatibilidade ([`BotSettingsRepoClass.cs:454-465`](../../../../references/eft-decompiled/Assembly-CSharp/BotSettingsRepoClass.cs#L454)), e nenhuma lista contém `pmcBEAR`, `pmcUSEC`, `assault` ou `pmcBot` (`:286-380`). Em `IsPlayerEnemy` ([`BotsGroup.cs:355-404`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L355)), um USEC diante de um grupo com primeiro membro BEAR cai na regra por papel e lado, que é a hostilidade do SPT (100%).
5. **O membro de outra facção vira inimigo do próprio grupo na entrada.** Ao juntar um bot, `GetGroupAndSetEnemies` chama `method_4(bot)` ([`BotSpawner.cs:861-877`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L861)), que percorre **todos** os grupos e faz `AddEnemy` onde `IsPlayerEnemy(bot)` é verdadeiro. Isso inclui o próprio grupo, porque o bot ainda não é membro. Depois que vira membro, `AddEnemy` recusa membros (`BotsGroup.cs:643-649`). A entrada antiga sai com `RemoveEnemy` ([`:733-748`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L733)), que também apaga o registro na memória de cada membro.
6. **`AddMember` só aceita bot ativo** ([`BotsGroup.cs:953-966`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L953)): a filiação efetiva acontece na ativação, depois do `OnBotCreated`.
7. **No mod:** os PMC são enfileirados em grupos de uma facção por `GenerateAndEnqueueGroups(pmcUSEC, ..., eliteConfig.Usec)` e `GenerateAndEnqueueGroups(pmcBEAR, ..., eliteConfig.Bear)` (`DynamicSpawnManager.cs:1191-1192`). Cada facção tem os próprios ajustes de chance de grupo, tamanho máximo e zonas (`EliteLocationInfo`, `GetHotzone`, `:925`, `:2320`). `SpawnGroupBotsCoroutine` cria os perfis de um papel só (`CreateBotDataCoroutine(role, ..., groupSize, spawnParams)`).

## 1. Estratégia

**A. Registro de grupos do mod (`ModGroupTicket`).** Campo de instância no `DynamicSpawnManager`: `Dictionary<string, ModGroupTicket>` por `Profile.Id`. O ticket guarda `BotsGroup Group` (nulo até o primeiro membro nascer) e um rótulo. Os perfis entram no registro assim que são criados:
- o grupo comum (todos os perfis no mesmo ticket);
- o bot sozinho (ticket próprio);
- o chefe com guardas (o ticket do chefe recebe os perfis dos guardas quando eles são criados).

O registro é limpo em `StopSpawnLoops`.

**B. Patch em `BotSpawner.GetGroupAndSetEnemies`** (Prefix + Postfix + Finalizer; método público e não virtual, [`BotSpawner.cs:318`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L318)). Só no host, e só para bots com ticket.
- **Ticket já tem grupo, com membro vivo:** o Prefix chama `__instance.method_4(bot)` (o mesmo que o jogo faz ao juntar, `:329`/`:347`), devolve `__result = ticket.Group` e pula o original. O bot entra no grupo dele, mesmo travado e mesmo sendo de outra facção.
- **Ticket sem grupo (primeiro membro ou bot sozinho), ou grupo sem membro vivo** (membro atrasado, caso da spec funcional): o Prefix liga `[ThreadStatic] _forceNewGroup` e deixa o original rodar. O original cria um grupo novo, porque a busca é vetada (item C). O Postfix grava `ticket.Group = __result` e chama `__result.Lock()`. O Finalizer desliga a flag sempre.

**C. Patch em `BotZoneGroupsDictionary.TryGetValue(BotZone, EPlayerSide, WildSpawnType, out BotsGroup, bool)`** (Prefix, [`BotZoneGroupsDictionary.cs:57`](../../../../references/eft-decompiled/Assembly-CSharp/BotZoneGroupsDictionary.cs#L57)): com `_forceNewGroup` ligado, devolve `false` com `group = null`. O travamento (`Lock`) impede que bots de fora entrem nos grupos do mod pela busca normal do jogo.

**D. Grupo misto sem fogo amigo.** Logo depois do nascimento de cada membro (handler de formação do 029, `OnBotCreated`) e de novo no fim da formação, se `ticket.Group.Enemies` contém o jogador do membro, o mod chama `ticket.Group.RemoveEnemy(member.GetPlayer)` ([`BotsGroup.cs:733`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L733)). Depois de membro, o jogo não o adiciona de novo (§0.5). Na conferência do fim da formação, um membro ainda presente na lista de inimigos gera aviso e é corrigido.

**E. Composição mista no `ProcessWave`.** Com `PmcGroupsSingleFaction == false` (padrão), o par de `GenerateAndEnqueueGroups` de USEC/BEAR é trocado por `GenerateAndEnqueueMixedPmcGroups(bearSlots, usecSlots, pmcDiff, eliteConfig)`:
- **Saco:** `bearSlots` BEAR + `usecSlots` USEC (totais inalterados, decisão 1a).
- **Líder (decisão B1):** sorteado do saco, com peso pelos restantes. Os ajustes **da facção do líder** decidem tamanho do grupo (chance e tamanho máximo, como `GenerateAndEnqueueGroups` faz hoje) e zona (`GetHotzone(info do líder, mapa, papel do líder)`).
- **Demais membros (decisão A1):** sorteio livre, membro a membro, dos que restam no saco.
- **Resultado:** cada grupo vira um `SpawnGroupData` com `Roles` (papel por membro, líder primeiro) e `Role` = papel do líder.

Com a chave ligada, o fluxo antigo não muda.

**F. Criação de perfis de duas facções.** Em `SpawnGroupBotsCoroutine`, quando `Roles` tem dois papéis:
- `CreateBotDataCoroutine` é chamada uma vez por papel, com a contagem de cada um e **o mesmo `BotSpawnParams`**. Assim os dois `BotProfileDataClass` compartilham o `ShallBeGroupParams`, e a regra do primeiro criado vale para o grupo inteiro.
- Os perfis são combinados na ordem do sorteio (líder primeiro) e cada um guarda o `BotCreationDataClass` de origem. `MakeMemberCreationData` passa a usar o dado da facção do membro.
- O resto (formação, ponto, ligação) é o do 029/030.

**G. Chave global** `pmcGroupsSingleFaction` (raiz do `TRLConfig`, servidor e cliente, padrão `false`), junto de `factionDistribution`. No painel: uma caixa de seleção no bloco global de distribuição de facções, lida em `renderUI` e gravada em `collectUI`. Também entra na conferência pós-gravação do 025, numa lista de campos globais.

**H. Logs.**
- Com debug: composição por grupo (`Group composition: N BEAR, M USEC`) e confirmação `Group closed: <rótulo>`.
- Sempre, no fim da formação: se `ticket.Group.Members` tiver alguém sem ticket daquele grupo, `LogWarning` "bot de fora no grupo do mod". No máximo um aviso por grupo; o mod não remove o bot.

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`BotSpawner.cs:318`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L318) `GetGroupAndSetEnemies(BotOwner, BotZone)` | Prefix + Postfix + Finalizer | Devolver o grupo do ticket; forçar grupo novo e travá-lo |
| [`BotZoneGroupsDictionary.cs:57`](../../../../references/eft-decompiled/Assembly-CSharp/BotZoneGroupsDictionary.cs#L57) `TryGetValue(BotZone, EPlayerSide, WildSpawnType, out BotsGroup, bool)` | Prefix | Vetar a busca quando o mod quer grupo novo |
| [`BotsGroup.cs:350`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L350) `Lock()` | chamada | Fechar o grupo |
| [`BotsGroup.cs:733`](../../../../references/eft-decompiled/Assembly-CSharp/BotsGroup.cs#L733) `RemoveEnemy` | chamada | Grupo misto sem fogo amigo |
| [`BotSpawner.cs:861`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L861) `method_4(BotOwner)` | chamada (pública) | Mesma preparação de inimigos que o jogo faz ao juntar |

Auditoria de alvo virtual (AP-03): os dois alvos não são `virtual`/`abstract`; o `groupAction` é passado como delegate do método concreto (`BotSpawner.cs:973`), então o patch cobre a criação de todo bot.

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. A chave é do painel web (`pmcGroupsSingleFaction`, global). Texto pt/en: "Grupos de PMC sempre da mesma facção" / "PMC groups always single-faction"; dica: "desligado: cada grupo de PMC mistura BEAR e USEC (sorteio livre; ajustes da facção do líder)".

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Patches/ClosedGroupPatches.cs` | CRIAR | Patches de `GetGroupAndSetEnemies` e `TryGetValue`, com `Target` para a checagem no `Plugin.cs` |
| `modded/Client/Plugin.cs` | MODIFICAR | Habilitar os dois patches com checagem de alvo (padrão do 024) |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | `ModGroupTicket` e registro; registro dos perfis em `CreateBotDataCoroutine`/`SpawnGroupBotsCoroutine`/chefe; `RemoveEnemy` no handler e no fim da formação; conferência de bot de fora; `GenerateAndEnqueueMixedPmcGroups`; `SpawnGroupData.Roles`; perfis de duas facções; limpeza |
| `modded/Server/Models/TRLConfig.cs` e `modded/Client/Models/TRLConfig.cs` | MODIFICAR | `PmcGroupsSingleFaction` (padrão `false`) |
| `modded/Server/Web/Pages/Index.razor` | MODIFICAR | Caixa global, textos pt/en, `renderUI`/`collectUI`, conferência pós-gravação |

## 5. Stubs de código

```csharp
// modded/Client/Patches/ClosedGroupPatches.cs
using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLDynamicSpawn.Components;
using TRLDynamicSpawn.Helpers;

namespace TRLDynamicSpawn.Patches
{
    // ref: 031 — grupo do mod: o bot entra no grupo do próprio ticket; o primeiro membro cria um grupo novo e o trava.
    public class ModGroupAssignPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.GetGroupAndSetEnemies));   // ref: BotSpawner.cs:318
        [ThreadStatic] internal static bool ForceNewGroup;
        [ThreadStatic] private static string _pendingProfileId;

        protected override MethodBase GetTargetMethod() => Target;

        [PatchPrefix]
        private static bool Prefix(BotSpawner __instance, BotOwner bot, ref BotsGroup __result)
        {
            try
            {
                if (FikaHelper.IsClient() || bot?.Profile == null) return true;
                var dsm = DynamicSpawnManager.Instance;
                if (dsm == null || !dsm.TryGetGroupTicket(bot.Profile.Id, out var ticket)) return true;   // bot do jogo: fluxo normal
                if (ticket.Group != null && DynamicSpawnManager.HasAliveMember(ticket.Group))
                {
                    __instance.method_4(bot);            // ref: BotSpawner.cs:861 — mesma preparação de inimigos do jogo
                    __result = ticket.Group;             // entra no próprio grupo (mesmo travado / outra facção)
                    return false;
                }
                ForceNewGroup = true;                    // primeiro membro, sozinho ou grupo sem vivos: grupo novo
                _pendingProfileId = bot.Profile.Id;
                return true;
            }
            catch (Exception ex) { Plugin.LogSource.LogError($"[TRL-DynamicSpawn] ModGroupAssignPatch: {ex}"); return true; }
        }

        [PatchPostfix]
        private static void Postfix(BotsGroup __result)
        {
            if (!ForceNewGroup) return;
            try { if (__result != null) DynamicSpawnManager.Instance?.OnModGroupCreated(_pendingProfileId, __result); }   // grava ticket.Group e Lock()
            catch (Exception ex) { Plugin.LogSource.LogError($"[TRL-DynamicSpawn] ModGroupAssignPatch postfix: {ex}"); }
        }

        [PatchFinalizer]
        private static void Finalizer() { ForceNewGroup = false; _pendingProfileId = null; }
    }

    // ref: 031 — com ForceNewGroup a busca "grupo existente na zona" falha e o jogo cria um grupo novo (BotSpawner.cs:332-343/350-362)
    public class ForceNewGroupLookupPatch : ModulePatch
    {
        public static readonly MethodBase Target = AccessTools.Method(typeof(BotZoneGroupsDictionary), "TryGetValue",
            new[] { typeof(BotZone), typeof(EPlayerSide), typeof(WildSpawnType), typeof(BotsGroup).MakeByRefType(), typeof(bool) });   // ref: BotZoneGroupsDictionary.cs:57
        protected override MethodBase GetTargetMethod() => Target;

        [PatchPrefix]
        private static bool Prefix(ref BotsGroup group, ref bool __result)
        {
            if (!ModGroupAssignPatch.ForceNewGroup) return true;
            group = null; __result = false; return false;
        }
    }
}
```

```csharp
// DynamicSpawnManager.cs
private sealed class ModGroupTicket { public BotsGroup Group; public string Label; }
private readonly Dictionary<string, ModGroupTicket> _groupTickets = new Dictionary<string, ModGroupTicket>();

public bool TryGetGroupTicket(string profileId, out ModGroupTicket t) => _groupTickets.TryGetValue(profileId ?? "", out t);   // tipo interno -> expor como internal
public static bool HasAliveMember(BotsGroup g) { for (int i = 0; i < g.MembersCount; i++) { var m = g.Member(i); if (m != null && !m.IsDead) return true; } return false; }
public void OnModGroupCreated(string profileId, BotsGroup group)
{
    if (profileId == null || !_groupTickets.TryGetValue(profileId, out var t)) return;
    t.Group = group; group.Lock();                                   // ref: BotsGroup.cs:350 — só a busca da zona lê Locked
    if (Settings.enableDebugLogs.Value) Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Group closed: {t.Label}");
}
private void RegisterTicket(IList<Profile> profiles, string label) { var t = new ModGroupTicket { Label = label }; foreach (var p in profiles) if (p?.Id != null) _groupTickets[p.Id] = t; }

// handler de formação (029) e fim da formação: grupo misto sem fogo amigo
private static void EnsureNotOwnEnemy(BotOwner member)
{
    var g = member?.BotsGroup; var pl = member?.GetPlayer;
    if (g != null && pl != null && g.Enemies.ContainsKey(pl)) g.RemoveEnemy(pl);   // ref: BotsGroup.cs:733
}
```

```csharp
// ProcessWave: no lugar de GenerateAndEnqueueGroups(pmcUSEC...) + (pmcBEAR...) quando !PmcGroupsSingleFaction
void GenerateAndEnqueueMixedPmcGroups(int bearLeft, int usecLeft, BotDifficulty diff, EliteConfig ec)
{
    while (bearLeft + usecLeft > 0)
    {
        WildSpawnType leader = UnityEngine.Random.Range(0, bearLeft + usecLeft) < bearLeft ? WildSpawnType.pmcBEAR : WildSpawnType.pmcUSEC;
        if (leader == WildSpawnType.pmcBEAR) bearLeft--; else usecLeft--;
        var info = leader == WildSpawnType.pmcBEAR ? ec?.Bear : ec?.Usec;                        // decisão B1
        int size = RollGroupSize(info, 1 + bearLeft + usecLeft);                                  // mesma regra de GenerateAndEnqueueGroups
        var roles = new List<WildSpawnType>(size) { leader };
        for (int i = 1; i < size; i++)                                                            // decisão A1: sorteio livre do saco
        {
            bool bear = UnityEngine.Random.Range(0, bearLeft + usecLeft) < bearLeft;
            roles.Add(bear ? WildSpawnType.pmcBEAR : WildSpawnType.pmcUSEC);
            if (bear) bearLeft--; else usecLeft--;
        }
        spawnList.Add(Tuple.Create(new SpawnGroupData { Role = leader, Roles = roles, Difficulty = diff, GroupSize = size, Info = info }, GetHotzone(info, mapName, leader)));
    }
}
```

## 6. Fluxo de dados

```
ProcessWave → (misto) saco BEAR/USEC → líder sorteado → ajustes da facção do líder → membros sorteados → SpawnGroupData.Roles
SpawnGroupBotsCoroutine → perfis por facção (mesmo ShallBeGroup) → RegisterTicket(perfis) → BeginForming (029) → pedidos (030)
jogo cria o bot → GetGroupAndSetEnemies:
   ticket com grupo vivo → method_4 + devolve ticket.Group                 (entra no próprio grupo)
   ticket sem grupo       → ForceNewGroup → TryGetValue vetado → grupo novo → Postfix: ticket.Group = grupo; Lock()
   sem ticket (jogo)      → fluxo normal; grupos travados do mod não aparecem na busca
OnBotCreated → handler de formação: EnsureNotOwnEnemy → fim da formação: EnsureNotOwnEnemy de todos + checagem de bot de fora
```

## 7. Riscos e dependências

- **`method_4` é membro ofuscado chamado direto** (é público no dump). Compila contra o assembly; numa atualização do jogo o nome pode mudar e o build quebra (falha visível, não silenciosa).
- **Fogo amigo no intervalo:** entre `method_4` e a primeira `RemoveEnemy` (mesmo `OnBotCreated`), o grupo tem o membro como inimigo por alguns instantes antes de ele estar ativo. O bot ainda não age, então o efeito prático é nulo. A conferência do fim da formação cobre o resto.
- **SAIN:** os esquadrões do SAIN seguem os grupos do jogo. O SAIN pode ter regras próprias de inimigo por facção, a confirmar em raid com grupo misto. Se um membro de outra facção for atacado pelos colegas, a correção vira item novo; o log "bot de fora" e a ausência de `Enemies` provam o lado do jogo.
- **029:** `LinkToChief` faz `AddMember` só quando o grupo do membro é diferente do do chefe; com os tickets, eles serão sempre iguais.
- **030:** sem mudança; ponto e adiamento iguais. O adiamento de um grupo deixa os tickets sem grupo, que ficam inertes até o fim da raid.
- **026:** a contagem e o "a caminho" não mudam (BEAR e USEC já são papéis comuns).
- **024/027:** `GetGroupMembers` usa `BotsGroup.Members`; com o grupo fechado, a lista fica exata (antes podia juntar grupos diferentes).
- **Chave ligada:** só a mistura muda; o grupo fechado vale sempre.
- **Bot sozinho de Scav:** forma grupo próprio e travado. Scavs de grupos diferentes continuam amigos, porque o papel é igual (`IsSuitable`, §0.4) e o lado é Savage.

## 8. Checklist de implementação

- [x] `ClosedGroupPatches.cs` (dois patches) e habilitação no `Plugin.cs` com checagem de `Target`.
- [x] `ModGroupTicket`, registro dos perfis (grupo comum, sozinho, chefe e guardas), `OnModGroupCreated` (`Lock`), limpeza em `StopSpawnLoops`.
- [x] `EnsureNotOwnEnemy` no handler de formação e no fim da formação; conferência "bot de fora" (aviso único por grupo).
- [x] `PmcGroupsSingleFaction` nos dois modelos; caixa no painel (pt/en, `renderUI`, `collectUI`, conferência pós-gravação).
- [x] `GenerateAndEnqueueMixedPmcGroups` + `SpawnGroupData.Roles` + perfis de duas facções no `SpawnGroupBotsCoroutine`.
- [x] Logs de composição e de grupo fechado (debug).
- [ ] Compilar local (bump) sem instalar.
- [ ] Validar em raid (usuário): dois PMC sozinhos da mesma facção na mesma zona em grupos diferentes; grupo misto sem fogo amigo e com a composição no log; nenhum aviso "bot de fora"; chave ligada → só grupos de uma facção.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | Tickets em campo de instância limpo em `StopSpawnLoops`; `[ThreadStatic]` desligado no Finalizer; nenhum evento novo |
| 2 | Filtro MainPlayer/Fika | ✅ | Prefix sai em `FikaHelper.IsClient()`; só bots com ticket do mod são afetados |
| 3 | Alvos ofuscados/virtuais | ✅ | §2: alvos não virtuais; `TryGetValue` resolvido por assinatura completa (inclui `out`); `method_4` é ofuscado (§7) |
| 4 | API canônica | ✅ | Usa a própria criação de grupo do jogo (`GetGroupAndSetEnemies` com a busca vetada), `Lock()` e `RemoveEnemy` do jogo |
| 5 | Estado entre raids | ✅ | `_groupTickets` limpo no fim da raid; grupos morrem com a cena |
| 6 | ConfigEntry/defaults | ✅ | Chave do painel com padrão `false` (mistura ligada), documentada no §3 |
| 7 | Reentry-guard | ✅ | `ForceNewGroup` é `[ThreadStatic]` e zerado no Finalizer; o Prefix não reentra no método |
| 8 | Flags/caches stale | ✅ | O ticket confere membro vivo a cada uso; a busca vetada só vale durante a chamada |
| 9 | Patch-points reconfirmados | ✅ | Linhas da §0/§2 lidas em 2026-11-10 |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | Sem `INetSerializable` |

## 10. Resolução da review 01 (aceita pelo usuário em 2026-11-10)

- **PA-01-01 — membro vivo pelo ticket:** `ModGroupTicket` ganha `List<BotOwner> Bots`. O patch acrescenta o bot à lista ao entregar o grupo (caminho "entra") e ao criar o grupo (Postfix). "Tem membro vivo" = algum bot da lista com `!IsDead` e (`HealthController == null` ou `IsAlive`); bot ainda não ativado conta como vivo. `BotsGroup.Members` não entra nessa decisão (só é preenchido na ativação, `BotsGroup.cs:953-956`, `BotOwner.cs:980`).
- **PA-01-02 — Scav sem órfãos:** para papel não boss/follower (Scav, `cursedAssault`, `marksman`), o Prefix guarda o grupo registrado do mesmo papel na zona antes da chamada. No Postfix, se havia um diferente do novo, o anterior volta ao registro e o novo é registrado pela lista sem chave (`BotZoneGroupsDictionary.AddNoKey`, `:91-`), que `GetGroups` também percorre. O novo continua `Locked`. Para boss/follower (PMC, Raider, Rogue, Bloodhound, bosses) nada muda: o registro é um `HashSet` e não substitui ninguém (`GClass575.cs:113-116`). O acesso ao registro da zona é pelo `Groups` do `BotSpawner` (`BotsController.Groups()`/`BotSpawner.Groups`) e pela leitura do grupo do papel antes da chamada (`Group(false, papel)`, `GClass575.cs:36-61`).
- **PA-01-03 (b) — troca de líder nos grupos do mod:** o `DynamicSpawnManager` assina `BotBoss.OnBossDead` do chefe de cada grupo do mod quando ele é conhecido (fim da formação, ou quando o mod nomeia um chefe). Quando dispara, uma corrotina espera 2 s. Se, nesse tempo, nenhum bot vivo do ticket tiver `IamBoss` (o jogo pode ter promovido alguém, `BossGroup.cs:18-29`), o mod nomeia o seguidor vivo mais próximo do chefe morto, de qualquer facção, com `SetBoss(vivos − 1)`. Antes disso solta as referências ao chefe morto (mesmo tratamento do CR-01-01 do 029) e assina o `OnBossDead` do novo chefe. É uma exceção explícita à regra do 029 ("fora do nascimento o mod não mexe na liderança"), restrita aos grupos do mod e sempre verificando antes de nomear. O detector de dois chefes roda depois da nomeação. As assinaturas são desfeitas no fim da raid (`StopSpawnLoops`) e quando o grupo não tem mais vivos.
- **PA-01-04 — API interna:** o patch usa `internal bool TryGetModGroup(string profileId, out BotsGroup group, out bool hasAliveBot)` e `internal void OnModGroupAssigned(string profileId, BotOwner bot, BotsGroup group, bool created)`; `ModGroupTicket` continua privado.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-10 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-10 | Review técnica 01: 4 pontos aceitos (PA-01-03 opção b) e incorporados (§10) |
| 2026-11-10 | Implementado via `/code-mod` (cliente 0 erros/0 avisos; servidor 0 erros, 5 avisos antigos; JS ok) |
