# 028 — pontos-proprios-spawn · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [028-pontos-proprios-spawn-01-spec.md](028-pontos-proprios-spawn-01-spec.md)
**Criado:** 2026-11-09

> Fonte primária: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/) para o contrato de `ISpawnPoint` e como o motor consome os pontos; o restante é código do mod, com `arquivo:linha` conferidas em 2026-11-09. Depende do item 030 (a escolha entre os candidatos usa a ordem nova) e é consumido pelo item 029 (seguidores perto do líder).

## 0. Diagnóstico confirmado no código

1. **As listas existem e chegam ao cliente, mas ninguém as lê no spawn.** `DynamicSpawnManager` baixa `getPmcSpawns/getScavSpawns/getSniperSpawns` quando a chave correspondente está ligada ([`DynamicSpawnManager.cs:355-372`](../../modded/Client/Components/DynamicSpawnManager.cs#L355)) e guarda em `PmcSpawns/ScavSpawns/SniperSpawns` ([`:235-237`](../../modded/Client/Components/DynamicSpawnManager.cs#L235)). Só o revisor de pontos as consome (`SpawnPointReviewerManager.cs:326-440`). Não existe `new CustomSpawnPoint` no cliente.
2. **Dados reais.** `config.json` tem as quatro chaves **ligadas** hoje (`enableCustomPmcSpawns/Scav/Sniper/Player = true`, [`config.json:1507-1510`](../../modded/Server/config/config.json#L1507)). Listas por mapa (contagem de pontos): PMC — bigmap 40, factory4_day/night 6, interchange 28, lighthouse 16, rezervbase 12, shoreline 20, woods 42, sandbox/sandbox_high 16, laboratory/tarkovstreets/labyrinth 0; Scav — bigmap 74, factory 30, interchange 56, lighthouse 21, rezervbase 11, shoreline 64, woods 79, sandbox 20, resto 0; **Sniper — todas vazias**. As chaves dos dicionários são os ids de mapa do EFT, iguais ao que `MapNameHelper.Normalize` devolve ([`MapNameHelper.cs:11-30`](../../modded/Client/Helpers/MapNameHelper.cs#L11)).
3. **O tipo existe.** `CustomSpawnPoint : ISpawnPoint` ([`CustomSpawnPoint.cs:8-33`](../../modded/Client/Components/CustomSpawnPoint.cs#L8)) já tem `Position`, `CorePointId`, `BotZoneName`, `IsSnipeZone`; `SpawnPointHelper.IsSniperSpawnPoint` já o reconhece ([`SpawnPointHelper.cs:37`](../../modded/Client/Helpers/SpawnPointHelper.cs#L37)).
4. **O que o motor lê de um ponto.** Ao spawnar sobre uma lista de pontos, `BotSpawner.method_7` só usa `spawnPoint.Position` e `spawnPoint.CorePointId` (`data.AddPosition(...)`, [`BotSpawner.cs:908-911`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L908)). O `CorePointId` define o `AICorePoint` de partida do bot (`BotCreatorClass.cs:160`, depois `StartCorePoint`). `CustomSpawnPoint.CorePointId` nasce `0`, o que daria ao bot o grupo de caminho errado. Os spawns do mod passam `forcedSpawn = true`, então `SpawnSystem.IsValidSpawn` (que exigiria os outros membros do ponto) é pulado (`BotSpawner.cs:527-537`).
5. **Onde o mod escolhe o ponto.** `TryToSpawnInZoneAndDelayPatch` lê `botZone.SpawnPoints` ([`Patches.cs:672`](../../modded/Client/Patches/Patches.cs#L672)) e filtra por bolha, zona segura e visão; os seguidores usam o ponto mais próximo do líder entre `zone.SpawnPoints` ([`DynamicSpawnManager.cs:1570-1593`](../../modded/Client/Components/DynamicSpawnManager.cs#L1570)); o teleporte varre `z.SpawnPoints` de cada zona ([`BotDespawnManager.cs:482-486`](../../modded/Client/Components/BotDespawnManager.cs#L482)).

## 1. Estratégia

Criar um **registro por raid** de pontos próprios, atribuídos a uma `BotZone`, e **somá-los** aos pontos do jogo em três lugares (decisão do usuário em 2026-11-09: somar; teleporte também):

1. **`CustomSpawnRegistry`** (nova classe estática no mod, limpa em `ClearStaticState`): construída uma vez após as listas serem baixadas. Para cada ponto de `PmcSpawns/ScavSpawns/SniperSpawns[mapaNormalizado]`:
   - valida com `NavMesh.SamplePosition(pos, 1 m)`; falhou → descarta, contagem em um aviso único por tipo;
   - atribui a zona pela **cercania de pontos de spawn** (PA-01-01): percorre `spawner.AllBotZones[i].SpawnPoints` e escolhe o ponto do jogo mais próximo **de tipo compatível** (comum para PMC/Scav, de sniper para Sniper, com `SpawnPointHelper.IsSniperSpawnPoint`); a zona e o `CorePointId` do ponto vencedor viram os do ponto próprio. `BotSpawner.GetClosestZone` não serve porque mede a distância até pontos de **patrulha** (`ZonesPatrols`, [`BotSpawner.cs:445-447`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L445)). Se o vizinho estiver a mais de 60 m, o ponto é descartado com aviso único;
   - cria o `CustomSpawnPoint` (`IsSnipeZone` conforme o tipo, `BotZoneName` da zona) e guarda em `Dictionary<BotZone, List<CustomSpawnPoint>>` por tipo (PMC, Scav, Sniper).
2. **Candidatos de nascimento:** `SpawnPointHelper.AppendCandidates(zone, role, buffer)` junta `zone.SpawnPoints` + pontos próprios do tipo do `role` atribuídos àquela zona (PMC → `pmcUSEC/pmcBEAR`; Scav → `assault/cursedAssault`; Sniper → `IsSniperRole`). Usado em `TryToSpawnInZoneAndDelayPatch` (no lugar de `botZone.SpawnPoints`, `Patches.cs:672`) e na escolha do ponto dos seguidores (`:1570-1593`). Papéis especiais (Raider, Rogue, boss, guarda) **não** recebem pontos próprios (spec funcional).
3. **Candidatos do teleporte:** `GetValidTeleportPoint` usa o mesmo `AppendCandidates` ao varrer cada zona (`BotDespawnManager.cs:482-486`), para o papel do representante do grupo.
4. **Sem mudar a escolha de zona.** O sorteio de zona (`ProcessWave`, `:1210-1340`) fica como está; o "peso por ponto" da spec funcional vale **dentro da zona sorteada** (os pontos próprios atribuídos à zona entram no sorteio ao lado dos do jogo). Mapas com muitos pontos próprios ganham mais pontos nas zonas onde caem, mas a frequência de cada zona não muda.
6. **Aviso de rollout (PA-01-02):** no começo de cada raid com ao menos uma chave ligada, um `LogInfo` único com a frase fixa "pontos próprios ativos: X de PMC, Y de Scav, Z de Sniper" (contagens depois da validação), e o asbuild do item registra que as chaves já estavam ligadas.
5. **Chave desligada ou lista vazia do tipo:** o registro devolve vazio e o comportamento é o de hoje; aviso único "lista vazia" por tipo e raid.

Alternativas descartadas: substituir os pontos do jogo pelos próprios (o usuário escolheu somar); criar uma zona sintética para os pontos próprios (o motor depende de `BotZone` real para grupos e `ZonesLeaveController`); passar a posição direto com `data.AddPosition` sem `ISpawnPoint` (perderia o filtro por bolha/visão do mod, que opera sobre `ISpawnPoint`).

## 2. Pontos de patch

Sem patch de Harmony novo.

| Alvo | Tipo | Motivo |
|---|---|---|
| `BotSpawner.AllBotZones` (cada `BotZone.SpawnPoints`) | leitura | Atribui cada ponto próprio à zona do ponto de spawn do jogo mais próximo e herda o `CorePointId` (PA-01-01); `GetClosestZone` foi descartado por medir pontos de patrulha |
| [`BotSpawner.cs:908-911`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L908) `method_7` | leitura | Contrato: só `Position` e `CorePointId` do ponto importam |
| [`Patches.cs:672`](../../modded/Client/Patches/Patches.cs#L672) | edição | Candidatos = pontos da zona + próprios |
| [`DynamicSpawnManager.cs:1570-1593`](../../modded/Client/Components/DynamicSpawnManager.cs#L1570) | edição | Seguidores perto do líder, também entre os próprios |
| [`BotDespawnManager.cs:482-486`](../../modded/Client/Components/BotDespawnManager.cs#L482) | edição | Candidatos do teleporte |
| [`DynamicSpawnManager.cs:355-372`, `:257-262`](../../modded/Client/Components/DynamicSpawnManager.cs#L355) | edição | Construir/limpar o registro |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. As chaves `enableCustom*` já existem no painel (`customSpawnsConfig`). Rótulo/tooltip do painel em pt/en: "usar os pontos de spawn definidos por você, somados aos do jogo".

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Helpers/CustomSpawnRegistry.cs` | CRIAR | Construção, validação, atribuição de zona e `CorePointId`, consulta por zona/tipo, limpeza |
| `modded/Client/Helpers/SpawnPointHelper.cs` | MODIFICAR | `AppendCandidates(zone, role, buffer)` e `CustomKindForRole(role)` |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Construir o registro após baixar as listas; seguidores com `AppendCandidates`; limpar em `ClearStaticState` |
| `modded/Client/Patches/Patches.cs` | MODIFICAR | `TryToSpawnInZoneAndDelayPatch` usa `AppendCandidates` |
| `modded/Client/Components/BotDespawnManager.cs` | MODIFICAR | `GetValidTeleportPoint` usa `AppendCandidates` |
| `modded/Server/Web/Pages/Index.razor` | MODIFICAR | Texto do rótulo das chaves (pt/en) |

## 5. Stubs de código

```csharp
// modded/Client/Helpers/CustomSpawnRegistry.cs
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using TRLDynamicSpawn.Models;
using UnityEngine;
using UnityEngine.AI;

namespace TRLDynamicSpawn.Helpers
{
    public enum CustomKind { Pmc, Scav, Sniper }

    public static class CustomSpawnRegistry
    {
        private static readonly Dictionary<CustomKind, Dictionary<BotZone, List<CustomSpawnPoint>>> _byKind =
            new Dictionary<CustomKind, Dictionary<BotZone, List<CustomSpawnPoint>>>();
        private static readonly HashSet<string> _warned = new HashSet<string>();

        public static void Clear() { _byKind.Clear(); _warned.Clear(); }          // ref: 028 — chamado em ClearStaticState

        // chamado depois de baixar as listas (DynamicSpawnManager.cs:355-372); mapKey = MapNameHelper.Normalize(mapa)
        public static void Build(BotSpawner spawner, string mapKey,
            Dictionary<string, List<Vector3Model>> pmc, Dictionary<string, List<Vector3Model>> scav, Dictionary<string, List<Vector3Model>> sniper)
        {
            Clear();
            Add(CustomKind.Pmc, spawner, mapKey, pmc);
            Add(CustomKind.Scav, spawner, mapKey, scav);
            Add(CustomKind.Sniper, spawner, mapKey, sniper);
        }

        private static void Add(CustomKind kind, BotSpawner spawner, string mapKey, Dictionary<string, List<Vector3Model>> src)
        {
            if (src == null || !src.TryGetValue(mapKey, out var list) || list == null || list.Count == 0)
            {
                WarnOnce($"empty:{kind}", $"[TRL-DynamicSpawn] Lista de pontos próprios vazia para {kind} em '{mapKey}'; usando só os pontos do jogo.");
                return;
            }
            var perZone = new Dictionary<BotZone, List<CustomSpawnPoint>>();
            int dropped = 0;
            foreach (var v in list)
            {
                if (v == null) { dropped++; continue; }
                var pos = new Vector3(v.X, v.Y, v.Z);
                if (!NavMesh.SamplePosition(pos, out NavMeshHit hit, 1.0f, NavMesh.AllAreas)) { dropped++; continue; }
                BotZone zone;
                var nearest = NearestCompatibleGamePoint(spawner.AllBotZones, hit.position, kind, out zone, out float dist);   // ref: PA-01-01 — pontos de SPAWN, não de patrulha
                if (nearest == null || dist > MaxDistToGamePointMeters) { dropped++; continue; }                           // 60 m
                var cp = new CustomSpawnPoint { Position = hit.position, BotZoneName = zone.NameZone, IsSnipeZone = kind == CustomKind.Sniper, CorePointId = nearest.CorePointId };
                if (!perZone.TryGetValue(zone, out var l)) perZone[zone] = l = new List<CustomSpawnPoint>();
                l.Add(cp);
            }
            _byKind[kind] = perZone;
            if (dropped > 0) WarnOnce($"drop:{kind}", $"[TRL-DynamicSpawn] {dropped} ponto(s) próprio(s) de {kind} descartado(s) (fora do NavMesh ou sem zona compatível).");
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Pontos próprios carregados: {kind}={list.Count - dropped} em '{mapKey}'.");
        }

        public static void Append(CustomKind kind, BotZone zone, List<ISpawnPoint> into)
        {
            if (zone != null && _byKind.TryGetValue(kind, out var perZone) && perZone.TryGetValue(zone, out var l))
                for (int i = 0; i < l.Count; i++) into.Add(l[i]);
        }
        private const float MaxDistToGamePointMeters = 60f;
        private static ISpawnPoint NearestCompatibleGamePoint(BotZone[] zones, Vector3 pos, CustomKind kind, out BotZone zone, out float dist)
        { /* percorre zones[i].SpawnPoints, ignora nulos e pontos de tipo incompatível (IsSniperSpawnPoint), devolve o de menor distância e sua zona */ zone = null; dist = float.MaxValue; return null; }
        private static void WarnOnce(string key, string msg) { if (_warned.Add(key)) Plugin.LogSource.LogWarning(msg); }
    }
}

// modded/Client/Helpers/SpawnPointHelper.cs
public static bool TryGetCustomKind(WildSpawnType role, out CustomKind kind)
{
    kind = CustomKind.Pmc;
    if (role == WildSpawnType.pmcUSEC || role == WildSpawnType.pmcBEAR) return true;
    if (role == WildSpawnType.assault || role == WildSpawnType.cursedAssault) { kind = CustomKind.Scav; return true; }
    if (IsSniperRole(role)) { kind = CustomKind.Sniper; return true; }
    return false;                                                   // Raider, Rogue, boss, guarda: não usam pontos próprios
}

public static void AppendCandidates(BotZone zone, WildSpawnType role, List<ISpawnPoint> into)
{
    into.Clear();
    if (zone?.SpawnPoints != null) foreach (var sp in zone.SpawnPoints) if (sp != null) into.Add(sp);
    if (TryGetCustomKind(role, out var kind)) CustomSpawnRegistry.Append(kind, zone, into);
}
```

```csharp
// modded/Client/Patches/Patches.cs  (TryToSpawnInZoneAndDelayPatch, ~linha 672)
// antes:  var allPoints = botZone.SpawnPoints;
var allPoints = _candidateBuffer;                                   // static List<ISpawnPoint>, reaproveitado (patch é main thread)
SpawnPointHelper.AppendCandidates(botZone, botRole, allPoints);     // ref: 028
if (allPoints.Count == 0) return true;                              // mesma saída do "allPoints == null || Length == 0"
// o laço foreach (var checkPoint in allPoints) fica igual (agora sobre List<ISpawnPoint>)
```

```csharp
// DynamicSpawnManager.cs  — após :372 (listas baixadas), dentro do mesmo try:
if (_serverConfig.CustomSpawnsConfig != null && _botsController?.BotSpawner != null)
    CustomSpawnRegistry.Build(_botsController.BotSpawner, MapNameHelper.Normalize(GetCurrentMapName()),
        _serverConfig.CustomSpawnsConfig.EnableCustomPmcSpawns ? PmcSpawns : null,
        _serverConfig.CustomSpawnsConfig.EnableCustomScavSpawns ? ScavSpawns : null,
        _serverConfig.CustomSpawnsConfig.EnableCustomSniperSpawns ? SniperSpawns : null);
// ClearStaticState (:257-262): CustomSpawnRegistry.Clear();
// seguidores (:1570-1593): trocar o laço sobre zone.SpawnPoints por AppendCandidates(zone, role, _followerBuffer) e manter o "mais próximo do líder"
```

## 6. Fluxo de dados

```
config.json  enableCustom* + spawns/*.json → servidor → GET getPmcSpawns/... (DynamicSpawnManager.cs:355-372)
   → CustomSpawnRegistry.Build: NavMesh 1 m → zona mais próxima (BotSpawner.GetClosestZone) → CorePointId do ponto vizinho
nascimento: ProcessWave escolhe a ZONA (inalterado) → TryToSpawnInZoneAndDelayPatch: candidatos = zone.SpawnPoints + próprios do tipo
   → filtros (zona segura, bolha, visão) na ordem do item 030 → pointsToSpawn → TryToSpawnInZoneInner forced → method_7: Position + CorePointId
seguidores: ponto mais próximo do líder entre os mesmos candidatos
teleporte: GetValidTeleportPoint varre as zonas com os mesmos candidatos (papel do representante)
```

## 7. Riscos e dependências

- **Rollout:** as quatro chaves já estão `true` no `config.json` atual, então os pontos próprios passam a valer na primeira raid depois da atualização, sem ação do usuário. Isso é a intenção do item (ativar), mas muda o local de nascimento em Customs, Interchange, Woods e outros mapas com lista. O log `Pontos próprios carregados` e o `Special wave Spawn`/`Min-alive` ajudam a ver.
- **`CorePointId` herdado do vizinho:** assume que o ponto próprio cai na mesma área de caminhos do ponto do jogo mais próximo. Se a lista for muito esparsa em relação aos pontos do jogo, o bot parte de um grupo de caminho vizinho (caminha, mas pode errar rota nos primeiros metros). `// TODO confirmar` em raid com um ponto próprio distante: logar `StartCorePoint.ConnectionGroupId` do bot e comparar com o do vizinho.
- **Interação com o item 013 (snap de chão):** o `NavMesh.SamplePosition` de 1 m no carregamento já corrige altura; o `OnBotCreatedSafetySnap` continua valendo.
- **Pontos de Labs/Streets/Labyrinth:** listas vazias; nada muda ali.
- **Sniper:** listas vazias hoje; a trilha de sniper fica pronta, sem efeito até o usuário preencher (item 015).
- **Dependência do item 030:** a ordem (dentro da bolha e fora de vista, depois fora da bolha e fora de vista) opera sobre os candidatos já somados.
- **Memória:** o registro guarda referências a `BotZone` (objetos Unity); precisa de `Clear()` no fim da raid (feito em `ClearStaticState`) para não segurá-los entre raids.
- **Item 023, defeito 4:** resolvido por este item (a opção deixa de ser um botão sem efeito).

## 8. Checklist de implementação

- [x] `CustomSpawnRegistry` (Build/Clear/Append) com validação de NavMesh, zona, `CorePointId` do vizinho e avisos únicos.
- [x] `SpawnPointHelper.TryGetCustomKind` e `AppendCandidates`.
- [x] Construir o registro após as listas baixadas; `Clear()` em `ClearStaticState`.
- [x] `TryToSpawnInZoneAndDelayPatch`: candidatos somados.
- [x] Seguidores (`:1570-1593`): candidatos somados.
- [x] `GetValidTeleportPoint`: candidatos somados.
- [x] Painel: texto pt/en das três chaves.
- [x] `LogInfo` único de rollout "pontos próprios ativos" por raid (PA-01-02).
- [ ] Compilar local (bump) sem instalar.
- [ ] Validar em raid (usuário): Customs com chave de PMC ligada → pelo menos um nascimento num ponto próprio em 20; Labs sem Scav; sniper com lista vazia sem erro; raid1→raid2 em mapas diferentes; nenhum bot parado no ponto (checar `CorePointId`).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | §7/§5: `CustomSpawnRegistry.Clear()` em `ClearStaticState` (`DynamicSpawnManager.cs:257-262`); sem assinatura de evento; referências a `BotZone` limpas |
| 2 | Filtro MainPlayer/Fika | ✅ | O patch `TryToSpawnInZoneAndDelayPatch` já sai cedo em convidado (`FikaHelper.IsClient()`, `Patches.cs:575`); o registro só é construído no host |
| 3 | Alvos ofuscados/virtuais | N/A | Sem patch novo; `GetClosestZone`/`ISpawnPoint` são tipos públicos nomeados |
| 4 | API canônica | ✅ | Pontos entram pelo contrato público `ISpawnPoint` e `pointsToSpawn` (`BotSpawner.cs:524-557`), com `CorePointId` válido |
| 5 | Estado entre raids | ✅ | §5/§7: registro reconstruído a cada raid, zonas liberadas |
| 6 | ConfigEntry/defaults | N/A | Sem `ConfigEntry`; chaves do painel já existem (padrão desligado no modelo) |
| 7 | Reentry-guard | N/A | Sem patch novo |
| 8 | Flags/caches stale | ✅ | O registro é reconstruído por raid e por mapa; `AppendCandidates` relê a cada chamada |
| 9 | Patch-points reconfirmados | ✅ | §0/§2: `BotSpawner.cs:445,524-537,908-911` e linhas do mod lidas em 2026-11-09; `TODO confirmar` do `CorePointId` é explícito (§7) |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | — |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: atribuição de zona e `CorePointId` pelo ponto de spawn do jogo mais próximo (PA-01-01), aviso de rollout (PA-01-02) |
| 2026-11-09 | Implementado via `/code-mod` (cliente 0 erros/0 avisos; servidor 0 erros, 5 avisos antigos; JS do painel ok) |
