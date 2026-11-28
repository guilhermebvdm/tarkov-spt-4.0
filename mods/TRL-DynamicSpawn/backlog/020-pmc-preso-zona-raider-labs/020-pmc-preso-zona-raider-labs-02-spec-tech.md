# 020 — pmc-preso-zona-raider-labs · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [020-pmc-preso-zona-raider-labs-01-spec.md](020-pmc-preso-zona-raider-labs-01-spec.md)
**Criado:** 2026-10-21

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Memória consultada:** topo de `mods/TRL-DynamicSpawn/memory/sessions.md` — snapshot de 2026-09-04, desatualizado (não reflete itens 016-019 desta sessão); nenhuma pendência 🔴 bloqueante. Pendência 🟡 `P-6.2` (rodada 3 de performance) não afeta este item.
**Docs técnicos lidos:** `docs/technical/spt-antipatterns.md` (obrigatório).

## 1. Estratégia

**Não é um patch Harmony.** O bug não está em como o EFT se comporta — está na própria lógica do mod que escolhe zonas de spawn para bots comuns quando nenhuma zona preferencial foi configurada. A correção é uma edição direta em 3 métodos já existentes de `DynamicSpawnManager.cs` (`GenerateAndEnqueueGroups` dentro de `ProcessWave`, `GetHotzone`, `IsValidSpawnZone`) + 1 helper compartilhado (`Methods.GetRandomZone`), mais 2 funções novas de apoio em `SpawnPointHelper.cs`. Nenhum novo `ConfigEntry`, nenhum novo Harmony patch, nenhuma nova classe.

A causa raiz (confirmada por leitura direta do código do mod, não do Assembly — o Assembly só confirma que `BotZone.NameZone`/`SnipeZone` são os campos corretos para identificar zonas):

1. `EliteLocationInfo` para `sptUsec`/`sptBear` nasce com `SpawnChance` e `BossZone` totalmente vazios por padrão (`mods/TRL-DynamicSpawn/modded/Client/Models/TRLConfig.cs:175-176` e `:188-202` — `new()` sem overrides, diferente de `Raiders`/`pmcBot` na linha `:154`, que já vem com `BossZone.Laboratory = "BotZoneBasement,BotZoneFloor1,BotZoneFloor2"`).
2. Com `SpawnChance.Laboratory == 0`, `GetHotzone` (`DynamicSpawnManager.cs:1575-1594`) nunca sorteia zona pra PMC comum na Labs — sempre retorna `null` (o `if (chance > 0 && ...)` na linha `:1579` nunca entra).
3. `zoneToUse` fica `null` (`DynamicSpawnManager.cs:695`), e o fallback genérico de seleção de zona dentro do laço de `SpawnGroup` (`DynamicSpawnManager.cs:1012-1163`) entra em ação. Como `gData.Info.BossZone.Laboratory` também está vazio, o guard de "zona configurada mas indisponível" (`:1016-1024`) não dispara, e o código cai no pool `ZoneCache.GetRegularZones()` (`DynamicSpawnManager.cs:1049`, implementado em `ZoneCache.cs:66-70`) — que inclui **todas** as `BotZone` não-sniper da cena, sem nenhuma distinção de "zona exclusiva de outro role".
4. `BotZoneGate1`/`BotZoneGate2` existem fisicamente na cena da Labs e, na configuração nativa do mapa, só aparecem associadas a `pmcBot` (Raiders) — confirmado em `references/spt-source/Libraries/SPTarkov.Server.Assets/SPT_Data/database/locations/laboratory/base.json:389,412` (campo `"BossZone"` de 2 `BossLocationSpawn` com `"BossName": "pmcBot"`) e `:1010,2194,2500,2714,3197,3318,5703,5825` (campo `"BotZoneName"` dos `SpawnPoint` físicos dessas duas zonas). Nenhuma entrada nativa de `pmcUSEC`/`pmcBEAR` usa essas zonas.
5. Resultado: o pool genérico (passo 3) e o fallback de último recurso `Methods.GetRandomZone` (`Helpers/Methods.cs:44-57`, chamado em `DynamicSpawnManager.cs:1160` quando nenhuma zona está dentro da bolha de distância/LoS de um jogador) tratam Gate1/Gate2 como qualquer outra zona regular para PMC comum.

**Por que a exclusão precisa acontecer na composição do pool, e não só como critério de validação:** `IsValidSpawnZone` (`DynamicSpawnManager.cs:1475`) já é chamada dentro do laço de seleção (`:1148`), mas se **nenhum** candidato do pool passar a validação, o código força a escolha de `poolToPick[startIndex]` mesmo assim (`:1155`) — um índice sorteado **antes** do laço de validação, que pode ser literalmente Gate1/Gate2. Por isso a correção tem 2 camadas: (A) nunca deixar Gate1/Gate2 entrar no pool pra PMC comum na Labs (resolve o "último recurso" de uma vez), e (B) manter a rejeição em `IsValidSpawnZone` como defesa adicional para os outros 2 chamadores desse método e para qualquer refator futuro. Uma 3ª camada fecha o corner case da spec funcional (configuração futura explícita de hotzone para `sptUsec`/`sptBear` apontando pra Gate1/Gate2): `GetHotzone` passa a rejeitar esse resultado mesmo quando configurado manualmente, porque a zona é fisicamente inadequada para PMC comum independente de configuração.

## 2. Pontos de modificação

| Alvo | Tipo | Motivo |
|---|---|---|
| [`SpawnPointHelper.cs`](../../../modded/Client/Helpers/SpawnPointHelper.cs) | CRIAR 2 métodos | Centraliza "é PMC comum?" e "essa zona é exclusiva de Raiders nesse mapa?" num único lugar, evitando duplicar a lista de nomes de zona em 5 pontos diferentes. |
| [`Methods.cs:44-57`](../../../modded/Client/Helpers/Methods.cs) | MODIFICAR assinatura | `GetRandomZone` ganha 2 parâmetros opcionais (`mapNameForExclusion`, `roleForExclusion`) — compatível com os 3 chamadores existentes que não os passam. |
| [`DynamicSpawnManager.cs:695`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR 1 linha | Passa `role` pro `GetHotzone`, que agora precisa saber qual bot está sendo sorteado. |
| [`DynamicSpawnManager.cs:1049`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR (inserir filtro) | Remove Gate1/Gate2 do pool `regularZones` **antes** de montar `roughZones`/`candidateZones`/`poolToPick`, pra PMC comum na Labs. Esta é a correção principal — fecha o "último recurso". |
| [`DynamicSpawnManager.cs:1160`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR 1 linha | Passa `mapName`/`gData.Role` pro `GetRandomZone` (chamado quando nem `roughZones` tem candidato). |
| [`DynamicSpawnManager.cs:1199`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR 1 linha | Mesmo motivo — defensivo; hoje inalcançável (`SpawnGroupBotsCoroutine` só é chamada com `zone` não-nulo, `:1166-1168`), mas barato de proteger. |
| [`DynamicSpawnManager.cs:1503-1507`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR (inserir guard) | `IsValidSpawnZone` rejeita explicitamente Gate1/Gate2 pra PMC comum — defesa adicional, cobre o chamador de `GetZoneFromConfig` (`:1893`) também. |
| [`DynamicSpawnManager.cs:1575-1594`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR assinatura + corpo | `GetHotzone` ganha parâmetro `role` e recusa Gate1/Gate2 mesmo se configurado manualmente como hotzone — fecha o corner case de config futura (spec funcional, critério `<!-- review -->`). |
| [`DynamicSpawnManager.cs:1928`](../../../modded/Client/Components/DynamicSpawnManager.cs) | MODIFICAR 1 linha | Mesmo motivo do `:1199` — defensivo; hoje `GetZoneFromConfig` nunca é chamada com role PMC comum (só para `eliteEntries`, `:711-730`), mas protege contra refator futuro. |

## 3. Novas propriedades F12 (BepInEx)

N/A — esta correção não introduz nenhum `ConfigEntry`. Nenhuma atualização em `PROPRIEDADES.md` é necessária.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Helpers/SpawnPointHelper.cs` | MODIFICAR | Adiciona `IsCommonPmcRole(WildSpawnType)` e `IsRaiderExclusiveZone(string mapName, string zoneName)`. |
| `modded/Client/Helpers/Methods.cs` | MODIFICAR | `GetRandomZone` ganha 2 parâmetros opcionais pra excluir zonas exclusivas de Raiders quando o role for PMC comum. |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | `GenerateAndEnqueueGroups` (chamada do `GetHotzone`), fallback genérico de zona (`regularZones`), `IsValidSpawnZone`, `GetHotzone`, e as 3 chamadas de `GetRandomZone`. |

## 5. Stubs de código

### 5.1 `SpawnPointHelper.cs` — novos métodos (adicionar dentro da classe existente)

```csharp
// modded/Client/Helpers/SpawnPointHelper.cs — adicionar ao final da classe SpawnPointHelper
public static bool IsCommonPmcRole(WildSpawnType role)
{
    return role == WildSpawnType.pmcUSEC || role == WildSpawnType.pmcBEAR;
}

// ref: 020 — BotZoneGate1/BotZoneGate2 na Labs só têm BossLocationSpawn nativo associado
// a "pmcBot" (Raiders); confirmado em references/spt-source/.../locations/laboratory/base.json:389,412.
// PMC comum (USEC/BEAR) nunca deve ser considerado pra essas duas zonas nessa mapa.
public static bool IsRaiderExclusiveZone(string mapName, string zoneName)
{
    if (string.IsNullOrEmpty(mapName) || string.IsNullOrEmpty(zoneName)) return false;
    if (!string.Equals(mapName, "laboratory", StringComparison.OrdinalIgnoreCase)) return false;
    return string.Equals(zoneName, "BotZoneGate1", StringComparison.OrdinalIgnoreCase)
        || string.Equals(zoneName, "BotZoneGate2", StringComparison.OrdinalIgnoreCase);
}
```

### 5.2 `Methods.cs` — `GetRandomZone` com exclusão opcional

```csharp
// modded/Client/Helpers/Methods.cs — substituir o método existente (linhas 44-57)
public static BotZone GetRandomZone(BotSpawner botSpawner, bool allowSnipeZone = false, string mapNameForExclusion = null, WildSpawnType? roleForExclusion = null)
{
    if (botSpawner == null) return null;
    var zones = LocationScene.GetAllObjects<BotZone>();
    if (zones != null)
    {
        bool excludeRaiderZones = roleForExclusion.HasValue && SpawnPointHelper.IsCommonPmcRole(roleForExclusion.Value);
        var filtered = zones.Where(z => z != null
            && (allowSnipeZone || !SpawnPointHelper.IsSniperZone(z))
            && !(excludeRaiderZones && SpawnPointHelper.IsRaiderExclusiveZone(mapNameForExclusion, z.NameZone))
        ).ToArray();
        if (filtered.Length > 0)
        {
            return filtered[UnityEngine.Random.Range(0, filtered.Length)];
        }
    }
    return null;
}
```

### 5.3 `DynamicSpawnManager.cs:695` — passar `role` pro `GetHotzone`

```csharp
// Antes (linha 695):
BotZone zoneToUse = overrideZone ?? GetHotzone(info, mapName);

// Depois:
BotZone zoneToUse = overrideZone ?? GetHotzone(info, mapName, role);
```

### 5.4 `DynamicSpawnManager.cs:1049` — filtrar o pool genérico (correção principal)

```csharp
// Antes (linha 1049):
var regularZones = ZoneCache.GetRegularZones();

// Depois:
var regularZones = ZoneCache.GetRegularZones();
// ref: 020 — PMC comum (USEC/BEAR) nunca deve cair em BotZoneGate1/BotZoneGate2 na Labs
// (zonas fechadas, exclusivas de Raiders). Remover do pool AQUI garante que nem o
// sorteio normal nem o "último recurso" (poolToPick[startIndex] em IsValidSpawnZone,
// DynamicSpawnManager.cs:1475-1541 passo 5.7) consigam escolher essas zonas pra esse role.
if (SpawnPointHelper.IsCommonPmcRole(gData.Role))
{
    var filteredRegularZones = new List<BotZone>(regularZones.Count);
    for (int rzIdx = 0; rzIdx < regularZones.Count; rzIdx++)
    {
        var rz = regularZones[rzIdx];
        if (rz != null && SpawnPointHelper.IsRaiderExclusiveZone(mapName, rz.NameZone)) continue;
        filteredRegularZones.Add(rz);
    }
    regularZones = filteredRegularZones;
}
```

> Nota: `regularZones` é uma variável local recém-declarada (`var regularZones = ...`), então reatribuí-la para a lista filtrada não afeta o cache compartilhado `ZoneCache` — cada onda pega a lista original do cache de novo e filtra de forma independente.

### 5.5 `DynamicSpawnManager.cs:1160` — propagar contexto pro `GetRandomZone` (fallback "sem roughZones")

```csharp
// Antes (linha 1160):
selectedZone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController.BotSpawner, SpawnPointHelper.IsSniperRole(gData.Role));

// Depois:
selectedZone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController.BotSpawner, SpawnPointHelper.IsSniperRole(gData.Role), mapName, gData.Role);
```

### 5.6 `DynamicSpawnManager.cs:1199` — idem, dentro de `SpawnGroupBotsCoroutine`

```csharp
// Antes (linha 1199, dentro de SpawnGroupBotsCoroutine(WildSpawnType role, ...)):
zone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner);

// Depois:
zone = TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner, false, GetCurrentMapName(), role);
```

### 5.7 `DynamicSpawnManager.cs:1503-1507` — guard em `IsValidSpawnZone`

```csharp
// Antes (linhas 1503-1507):
if (role != null)
{
    WildSpawnType rType = role.Value;
    bool isCommonBot = rType == WildSpawnType.pmcUSEC || rType == WildSpawnType.pmcBEAR || rType == WildSpawnType.assault;

// Depois:
if (role != null)
{
    WildSpawnType rType = role.Value;

    // ref: 020 — defesa adicional (o fallback principal já exclui essas zonas do pool em :1049,
    // mas isso cobre o chamador de GetZoneFromConfig em :1893 e qualquer refator futuro).
    if (SpawnPointHelper.IsCommonPmcRole(rType) && zone != null && SpawnPointHelper.IsRaiderExclusiveZone(mapName, zone.NameZone))
    {
        return false;
    }

    bool isCommonBot = rType == WildSpawnType.pmcUSEC || rType == WildSpawnType.pmcBEAR || rType == WildSpawnType.assault;
```

### 5.8 `DynamicSpawnManager.cs:1575-1594` — `GetHotzone` recusa Gate1/Gate2 mesmo configurado manualmente

```csharp
// Antes (linha 1575):
private BotZone GetHotzone(EliteLocationInfo info, string mapName)
{
    if (info == null) return null;
    int chance = GetChanceForMap(info, mapName);
    if (chance > 0 && UnityEngine.Random.Range(1, 101) <= chance)
    {
        string zonesString = GetZonesForMap(info, mapName);
        if (!string.IsNullOrEmpty(zonesString))
        {
            string[] possibleZones = zonesString.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
            if (possibleZones.Length > 0)
            {
                string selectedZoneName = possibleZones[UnityEngine.Random.Range(0, possibleZones.Length)];
                var allZones = LocationScene.GetAllObjects<BotZone>();
                return allZones != null ? allZones.FirstOrDefault(z => z.NameZone == selectedZoneName) : null;
            }
        }
    }
    return null;
}

// Depois:
private BotZone GetHotzone(EliteLocationInfo info, string mapName, WildSpawnType role = WildSpawnType.assault)
{
    if (info == null) return null;
    int chance = GetChanceForMap(info, mapName);
    if (chance > 0 && UnityEngine.Random.Range(1, 101) <= chance)
    {
        string zonesString = GetZonesForMap(info, mapName);
        if (!string.IsNullOrEmpty(zonesString))
        {
            string[] possibleZones = zonesString.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
            if (possibleZones.Length > 0)
            {
                string selectedZoneName = possibleZones[UnityEngine.Random.Range(0, possibleZones.Length)];

                // ref: 020 — mesmo que alguém configure BotZoneGate1/BotZoneGate2 manualmente como
                // hotzone pra sptUsec/sptBear no painel web, a zona é fisicamente inadequada (fechada,
                // sem rota de fuga, reservada a Raiders) — recusar aqui. Se BossZone.Laboratory estiver
                // configurado (não-vazio), isso faz o slot ser descartado neste ciclo (comportamento já
                // existente em DynamicSpawnManager.cs:1016-1024 pra "zona configurada indisponível"); se
                // BossZone.Laboratory estiver vazio (cenário padrão/relatado), cai no pool genérico já
                // filtrado (passo 5.4). Em ambos os casos, PMC comum nunca nasce em Gate1/Gate2.
                if (SpawnPointHelper.IsCommonPmcRole(role) && SpawnPointHelper.IsRaiderExclusiveZone(mapName, selectedZoneName))
                {
                    return null;
                }

                var allZones = LocationScene.GetAllObjects<BotZone>();
                return allZones != null ? allZones.FirstOrDefault(z => z.NameZone == selectedZoneName) : null;
            }
        }
    }
    return null;
}
```

### 5.9 `DynamicSpawnManager.cs:1928` — idem, dentro de `GetZoneFromConfig`

```csharp
// Antes (linha 1928, dentro de GetZoneFromConfig(EliteLocationInfo info, string mapName, WildSpawnType role = WildSpawnType.assault)):
return TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner);

// Depois:
return TRLDynamicSpawn.Helpers.Methods.GetRandomZone(_botsController?.BotSpawner, false, mapName, role);
```

## 6. Fluxo de dados

```
[A] ProcessWave sorteia slots de PMC comum (USEC/BEAR) pra Labs
      → DynamicSpawnManager.cs:946-947 (GenerateAndEnqueueGroups)
[B] GenerateAndEnqueueGroups tenta zona preferencial
      → GetHotzone(info, mapName, role) — DynamicSpawnManager.cs:695, :1575-1594
      → SpawnChance.Laboratory == 0 por padrão (TRLConfig.cs:175-176) → retorna null
      → (defesa nova: mesmo se configurado, rejeita Gate1/Gate2 — passo 5.8)
[C] zoneToUse == null → spawnList guarda (gData, null) — DynamicSpawnManager.cs:696
[D] Laço de SpawnGroup resolve zona null → fallback genérico
      → regularZones = ZoneCache.GetRegularZones() — DynamicSpawnManager.cs:1049 (FILTRADO — passo 5.4)
      → roughZones/candidateZones/poolToPick (bolha de distância do(s) jogador(es))
      → IsValidSpawnZone por candidato — DynamicSpawnManager.cs:1148, :1475 (defesa — passo 5.7)
      → se nenhum válido: poolToPick[startIndex] (:1155) — nunca é Gate1/Gate2 porque
        o pool já não os contém (passo 5.4)
[E] se roughZones vazio: Methods.GetRandomZone — DynamicSpawnManager.cs:1160, Methods.cs:44-57
      (agora recebe mapName+role e exclui Gate1/Gate2 — passo 5.5/5.2)
[F] selectedZone != null → SpawnGroupBotsCoroutine spawna o grupo nessa zona
      → DynamicSpawnManager.cs:1166-1168
```

Raiders (`pmcBot`) seguem um caminho totalmente separado — não passam por `GenerateAndEnqueueGroups`/`GetHotzone` (esse caminho é só pra PMC comum). O spawn nativo de Raiders em Gate1/Gate2 vem do `BossLocationSpawn` do `base.json` (processado pelo motor SPT/EFT nativamente), e o caminho de "Raiders adicionais" do mod (itens 016/017, `eliteEntries` em `DynamicSpawnManager.cs:711-730`) usa `GetZoneFromConfig`/`Raiders.BossZone.Laboratory` (`TRLConfig.cs:154`), que já não inclui Gate1/Gate2 por configuração própria — nenhum dos dois caminhos é tocado por esta correção.

## 7. Riscos e dependências

- **Corner case "pool vazio após excluir Gate1/Gate2" (PA-01-02, review 01) — fechado sem código novo.** Censo completo de `BotZoneName`/`BossZone` em `references/spt-source/.../locations/laboratory/base.json` mostra que a Labs tem exatamente **5** `BotZone` no total: `BotZoneBasement`, `BotZoneFloor1`, `BotZoneFloor2`, `BotZoneGate1`, `BotZoneGate2`. Excluir Gate1/Gate2 (passo 5.4) deixa exatamente as mesmas 3 zonas que `Raiders.BossZone.Laboratory` já usa como pool próprio por padrão (`TRLConfig.cs:154`). "Pool vazio" exigiria que nenhuma dessas 3 zonas — espalhadas pelo mapa mais compacto do jogo — estivesse dentro da bolha de distância de nenhum jogador humano simultaneamente, o que é fisicamente improvável. Por isso nenhum caminho de "pular o grupo" dedicado foi adicionado: o fallback forçado existente (`DynamicSpawnManager.cs:1155`) continua valendo, só que agora só pode escolher entre essas 3 zonas, nunca Gate1/Gate2.
- **`BotDespawnManager.cs:433`** também chama `ZoneCache.GetRegularZones()` (pra escolher destino de teleporte de bots ociosos) — **fora de escopo** por decisão explícita da spec funcional (seção "Fora de escopo"). Se um PMC comum for reposicionado pra dentro de Gate1/Gate2 por esse mecanismo separado, é um item futuro, não corrigido aqui.
- **`SpawnPointReviewerManager.cs:584`** (ferramenta de debug do item 015) também usa `ZoneCache.GetRegularZones()` — não é caminho de spawn real, não precisa de alteração.
- **`GetZoneFromConfig` (`:1876-1929`) e `SpawnGroupBotsCoroutine` (`:1194-1201`)** nunca são alcançadas com role PMC comum no fluxo atual — as mudanças nesses 2 pontos (passos 5.6 e 5.9) são puramente defensivas, sem efeito observável hoje; documentado para não gerar confusão numa futura revisão de código perguntando "isso é alcançável?".
- **Compatibilidade com itens 016/017:** a lista de `eliteEntries` (Raiders, Rogues, Bloodhounds, etc.) não é tocada; `Raiders.BossZone.Laboratory` continua sem Gate1/Gate2 por configuração própria, sem relação com esta correção.
- **Sem dependência de ordem de inicialização:** todas as mudanças são dentro de métodos já chamados durante `ProcessWave`, que só roda com `GameWorld`/raid ativos.

## 8. Checklist de implementação

- [x] Adicionar `IsCommonPmcRole` e `IsRaiderExclusiveZone` em `SpawnPointHelper.cs` (passo 5.1).
- [x] Atualizar assinatura de `Methods.GetRandomZone` com os 2 parâmetros opcionais (passo 5.2).
- [x] `DynamicSpawnManager.cs:695` — passar `role` pro `GetHotzone` (passo 5.3).
- [x] `DynamicSpawnManager.cs:1049` — inserir filtro do pool `regularZones` (passo 5.4, correção principal).
- [x] `DynamicSpawnManager.cs:1160` — propagar `mapName`/`gData.Role` (passo 5.5).
- [x] `DynamicSpawnManager.cs:1199` — propagar `GetCurrentMapName()`/`role` (passo 5.6).
- [x] `DynamicSpawnManager.cs:1503-1507` — guard em `IsValidSpawnZone` (passo 5.7).
- [x] `DynamicSpawnManager.cs:1575-1594` — assinatura + guard em `GetHotzone` (passo 5.8).
- [x] `DynamicSpawnManager.cs:1928` — propagar `mapName`/`role` (passo 5.9).
- [ ] Compilar local (`/compile-mod TRL-DynamicSpawn`, build sem instalar no jogo) e confirmar 0 erros/0 avisos novos.
- [ ] Validar em raid na Labs (várias ondas) que nenhum PMC comum nasce em Gate1/Gate2, e que Raiders continuam nascendo lá normalmente.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Nenhum hook novo; todas as edições estão dentro de métodos já chamados por `ProcessWave`, que só roda durante raid ativa (sem novo estado estático, sem novo start/stop). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Seleção de zona de spawn não reage a input de player; é lógica de spawn de bot já existente, roda igual pra todos os jogadores conectados (ver critério Fika/multiplayer da spec funcional). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum Harmony patch introduzido; nenhum método `virtual`/ofuscado do EFT é interceptado. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | Não há mutação de estado do EFT — a correção só filtra uma lista de candidatos (`List<BotZone>`) dentro da própria lógica do mod antes de chamar a API de spawn já existente (`TryToSpawnInZoneAndDelay`, inalterada). |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ZoneCache` já é populado 1×/raid (`ZoneCache.cs:25-58`, `Initialize`) e limpo em `Clear()` no fim da raid — não alterado por esta correção. A exclusão de Gate1/Gate2 é recalculada a cada chamada (não há cache próprio novo para invalidar entre raids). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhum `ConfigEntry` novo (seção 3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Nenhum Harmony patch; não aplicável. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | Nenhum cache de intercept; a filtragem é recalculada a cada chamada de `ProcessWave`/`GetHotzone`/`GetRandomZone`, sempre com `mapName` atual (`GetCurrentMapName()`, `DynamicSpawnManager.cs:632-639`). |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | `BotZone.NameZone` confirmado em `BotZone.cs:102` (`public string NameZone => base.name;`) e `SnipeZone` em `BotZone.cs:39`; zonas nativas de Gate1/Gate2 associadas a `pmcBot` confirmadas em `base.json:389,412` (campo `BossZone`) e `:1010,2194,2500,2714,3197,3318,5703,5825` (campo `BotZoneName`) — nenhuma entrada nativa de `pmcUSEC`/`pmcBEAR` usa essas zonas. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não há uso de skill do EFT nesta correção. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Esta correção não declara nem usa `INetSerializable`; a replicação de spawn de bot já é tratada pelo caminho host-autoritativo existente do mod/SPT, inalterado aqui. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-21 | Review 01 — PA-01-01 (🟢) e PA-01-02 (🟡) resolvidos inline (comentário do stub 5.8 corrigido; corner case de pool vazio fechado em §7) |
