# 017 — config-adicional-sobrescreve-raider-nativo · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [017-config-adicional-sobrescreve-raider-nativo-01-spec.md](017-config-adicional-sobrescreve-raider-nativo-01-spec.md)
**Criado:** 2026-10-21

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

Como no item 016, esta correção **não introduz nenhum Harmony patch novo sobre o Assembly do EFT**. Ela edita um método já existente do próprio mod — `AdjustVanillaBossWaves` ([DynamicSpawnManager.cs:1652-1732](../../modded/Client/Components/DynamicSpawnManager.cs#L1652-L1732)) — removendo uma única linha de reconhecimento de nome e adicionando logging de diagnóstico gated por `Settings.enableDebugLogs`.

A causa raiz: o `foreach` dessa função varre todas as ondas nativas (`game.BossSpawnScenario.BossSpawnWaves`) do mapa atual e, pra cada uma cujo `wave.BossName.ToLower()` bate com um nome conhecido, sobrescreve incondicionalmente `wave.BossChance` (e a zona) com o valor do painel ([:1688](../../modded/Client/Components/DynamicSpawnManager.cs#L1688), `else if (bossNameLower == "pmcbot") bossInfo = _serverConfig?.EliteConfig?.Raiders;`). Essa linha trata Raiders como se fossem um chefe único (igual Sanitar, Tagilla, etc.), mas Raiders são facção — a Labs tem 16 ondas nativas distintas de `pmcBot`, cada uma com sua própria chance (35%-60%, confirmado em `references/spt-source/.../locations/laboratory/base.json`) e zona (incluindo `BotZoneGate1`/`BotZoneGate2`, que nem estão na config do painel). Como a config ativa tem `pmcBot.spawnChance.laboratory = 0`, as 16 ondas são todas zeradas.

A correção é a remoção dessa única linha — `bossNameLower == "pmcbot"` deixa de ter um `bossInfo` associado, cai no `else` implícito (nenhum `else if` bate), e a onda fica 100% intocada, exatamente como já acontece hoje com `pmcBEAR`/`pmcUSEC` (que nunca estiveram nesse mapa de nomes). O único controle sobre Raiders nativos continua sendo a flag dedicada `DisableVanillaRaiders`, já implementada e intocada por este fix ([Patches.cs:547-554](../../modded/Client/Patches/Patches.cs#L547-L554)).

**Verificação de não-regressão (corner case da spec funcional):** `HasNativeVanillaWave` ([DynamicSpawnManager.cs:1734-1752](../../modded/Client/Components/DynamicSpawnManager.cs#L1734-L1752)) — a função que decide se Raiders entram na fila de bots adicionais quando NÃO há onda nativa — faz seu próprio reconhecimento de nome **direto contra `w.BossName`**, sem nenhuma dependência do dicionário `bossInfo` de `AdjustVanillaBossWaves`. Remover `"pmcbot"` desse segundo dicionário não afeta `HasNativeVanillaWave` — ela continua reconhecendo as 16 ondas nativas de `pmcBot` em Labs como existentes, então Raiders continuam **não** entrando na fila de bots adicionais lá (sem duplicação, mesma classe de bug do item 016, mas evitada aqui).

**Alternativas descartadas:**
- *Em vez de remover a linha, corrigir o valor da config (`pmcBot.spawnChance.laboratory` de `0` para `40`)* — descartada porque não ataca a causa raiz: a config de Raiders não deveria influenciar a onda nativa de forma alguma (ver `Patches.cs:557`, "permite... raiders (pmcbot)... nativos"); mesmo com 40%, o mod continuaria substituindo as zonas nativas variadas (incluindo os Gates) por uma lista fixa, perdendo a diversidade original do jogo.
- *Remover também `"exusec"` (Rogues) do mesmo dicionário* — descartada nesta rodada por decisão explícita do usuário: Rogues nascem normalmente em Lighthouse hoje apesar do mesmo acoplamento no código, e a causa dessa assimetria não está confirmada. Ver §7 e a spec funcional, seção "Fora de escopo".

## 2. Pontos de patch

Não há novo ponto de patch no Assembly do EFT. A tabela lista o ponto de edição no mod e as referências usadas pra confirmar que nada mais depende da linha removida:

| Alvo | Tipo | Motivo |
|---|---|---|
| [`DynamicSpawnManager.cs:1688`](../../modded/Client/Components/DynamicSpawnManager.cs#L1688) (código do mod) | Remover 1 linha | Linha exata que acopla a config de Raiders à onda nativa — origem do bug |
| [`DynamicSpawnManager.cs:1667`](../../modded/Client/Components/DynamicSpawnManager.cs#L1667) (código do mod) | Adicionar 1 linha (`bool debugLogs = ...`) | Captura o gate de log uma vez, reaproveitando o padrão já usado em outras partes do arquivo (ex: linha ~897, `// ref: AUD-01-07`) |
| [`DynamicSpawnManager.cs:1669-1726`](../../modded/Client/Components/DynamicSpawnManager.cs#L1669-L1726) (código do mod) | Adicionar logging de diagnóstico | Critério de aceite da spec funcional — log antes/depois de cada onda, gated por `enableDebugLogs` |
| [`DynamicSpawnManager.cs:1734-1752`](../../modded/Client/Components/DynamicSpawnManager.cs#L1734-L1752) (`HasNativeVanillaWave`, código do mod) | Sem alteração — só referência | Confirma que o reconhecimento de onda nativa pra fila de bots adicionais é independente do dicionário que estamos editando (ver §1) |
| [`Patches.cs:547-554`](../../modded/Client/Patches/Patches.cs#L547-L554) (código do mod) | Sem alteração — só referência | Confirma que `DisableVanillaRaiders` continua sendo o único controle sobre a onda nativa, em ponto de código totalmente separado |

## 3. Novas propriedades F12 (BepInEx)

N/A — nenhuma `ConfigEntry` nova. O logging de diagnóstico reaproveita `Settings.enableDebugLogs` (já existente, já documentado em `PROPRIEDADES.md`).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Remove a linha que acopla `"pmcbot"`/Raiders ao ajuste de onda nativa; adiciona logging de diagnóstico (antes/depois de cada onda) gated por `enableDebugLogs` dentro de `AdjustVanillaBossWaves` |

## 5. Stubs de código

```csharp
// Trecho de modded/Client/Components/DynamicSpawnManager.cs — substitui integralmente
// o corpo de AdjustVanillaBossWaves() entre as linhas 1666 e 1726 (do `var waves = ...`
// até o fechamento do `foreach`).
// ref: CR-017-01 — item 017 (config-adicional-sobrescreve-raider-nativo)

var waves = game.BossSpawnScenario.BossSpawnWaves;
bool debugLogs = Settings.enableDebugLogs.Value;
Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Adjusting {waves.Length} vanilla boss waves using server configurations...");

foreach (var wave in waves)
{
    if (wave == null || wave.BossName == null) continue;

    string bossNameLower = wave.BossName.ToLower();

    if (debugLogs)
    {
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Native wave found: Name={wave.BossName}, VanillaChance={wave.BossChance}%, VanillaZone='{wave.BossZone}'");
    }

    EliteLocationInfo bossInfo = null;

    if (bossNameLower == "bossknight") bossInfo = _serverConfig?.EliteConfig?.BossKnight;
    else if (bossNameLower == "bosstagilla") bossInfo = _serverConfig?.EliteConfig?.BossTagilla;
    else if (bossNameLower == "bosskilla") bossInfo = _serverConfig?.EliteConfig?.BossKilla;
    else if (bossNameLower == "bosszryachiy") bossInfo = _serverConfig?.EliteConfig?.BossZryachiy;
    else if (bossNameLower == "bossgluhar") bossInfo = _serverConfig?.EliteConfig?.BossGluhar;
    else if (bossNameLower == "bosssanitar") bossInfo = _serverConfig?.EliteConfig?.BossSanitar;
    else if (bossNameLower == "bosskolontay") bossInfo = _serverConfig?.EliteConfig?.BossKolontay;
    else if (bossNameLower == "bossreshala" || bossNameLower == "bossbully") bossInfo = _serverConfig?.EliteConfig?.BossReshala;
    else if (bossNameLower == "bosskaban" || bossNameLower == "bossboar") bossInfo = _serverConfig?.EliteConfig?.BossKaban;
    else if (bossNameLower == "bossshturman" || bossNameLower == "bosskojaniy") bossInfo = _serverConfig?.EliteConfig?.BossShturman;
    else if (bossNameLower == "bosspartisan") bossInfo = _serverConfig?.EliteConfig?.BossPartisan;
    // "pmcbot" (Raiders) removido deliberadamente — ref: CR-017-01. Raiders são facção/esquadrão com
    // várias ondas nativas por mapa (16 em Labs), não chefe único; a config do painel pra Raiders é só
    // pra fila de bots adicionais/RandomRaiderGroup (ver DynamicSpawnManager.cs ~linha 700 em diante),
    // nunca pra onda nativa. Único controle sobre a onda nativa é DisableVanillaRaiders (Patches.cs:547).
    else if (bossNameLower == "arenafighterevent") bossInfo = _serverConfig?.EliteConfig?.Bloodhounds;
    else if (bossNameLower == "sectantpriest") bossInfo = _serverConfig?.EliteConfig?.Cultists;
    else if (bossNameLower == "gifter") bossInfo = _serverConfig?.EliteConfig?.BossGifter;
    else if (bossNameLower == "exusec") bossInfo = _serverConfig?.EliteConfig?.Rogues;
    // "exusec" (Rogues) mantido por ora — fora de escopo do item 017 (ver spec funcional). Rogues
    // nascem normalmente em Lighthouse hoje apesar do mesmo acoplamento; o log acima existe justamente
    // pra reunir dado real antes de decidir se um item futuro remove esta linha também.

    if (bossInfo != null)
    {
        // Regra Vanilla: Se for wave de Cultistas nativos e a raid for diurna, desativa o spawn nativo
        if (bossNameLower == "sectantpriest" && !IsNightTimeForCultists())
        {
            Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Disabling native Cultists (sectantpriest) wave on {mapName} due to day time.");
            wave.BossChance = 0;
            continue;
        }

        int spawnChance = GetBossChanceForMap(bossInfo.SpawnChance, mapName);
        string spawnZones = GetBossZoneForMap(bossInfo.BossZone, mapName);

        wave.BossChance = (float)spawnChance;
        if (!string.IsNullOrEmpty(spawnZones))
        {
            wave.BossZone = spawnZones;
            var configuredZoneNames = spawnZones.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToArray();
            var allZones = ZoneCache.GetAllZones();
            if (allZones != null && configuredZoneNames.Length > 0)
            {
                var matchingBotZones = allZones.Where(z => z != null && configuredZoneNames.Any(cz => string.Equals(cz, z.NameZone, StringComparison.OrdinalIgnoreCase))).ToList();
                if (matchingBotZones.Count > 0)
                {
                    wave.PossibleShuffledZones = matchingBotZones;
                    wave.BornZone = matchingBotZones[UnityEngine.Random.Range(0, matchingBotZones.Count)].NameZone;
                }
            }
        }

        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Configured vanilla boss wave {wave.BossName}: Chance={wave.BossChance}%, Zones='{wave.BossZone}'");
    }
    else if (debugLogs)
    {
        Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn][SPY] Native wave '{wave.BossName}' not recognized by any panel config — left 100% untouched (VanillaChance={wave.BossChance}%, VanillaZone='{wave.BossZone}').");
    }
}
```

## 6. Fluxo de dados

```
[A] FetchServerConfigAndStart (1x por raid, host only) → AdjustVanillaBossWaves()
      (DynamicSpawnManager.cs:236, :1652)
  → [B] foreach wave in game.BossSpawnScenario.BossSpawnWaves (:1669)
      log opcional do estado vanilla original (nome/chance/zona) antes de qualquer mutação
  → [C] bossNameLower == "pmcbot"? NUNCA bate mais (linha removida) → bossInfo fica null
        → [D] wave.BossChance/BossZone permanecem exatamente como o jogo definiu
              (35%-60%, 5 zonas incluindo Gate1/Gate2) → log "not recognized... untouched"
  → [E] (inalterado) demais chefes únicos continuam sendo ajustados normalmente pela mesma função
  → [F] HasNativeVanillaWave("pmcbot") (:1734, não tocado) continua retornando true pra Labs
        → fila de bots adicionais continua pulando Raiders lá (sem duplicação)
  → [G] DisableVanillaRaiders (Patches.cs:547, não tocado) continua sendo o único jeito de
        desativar a onda nativa, em ponto de código separado
```

## 7. Riscos e dependências

- **Patches existentes em `modded/Patches/`:** nenhum outro patch toca `AdjustVanillaBossWaves`. `Patches.cs:547-554` (`DisableVanillaRaiders`) e `SpawnGatePatches.cs` operam em pontos de entrada diferentes do spawner (continuous spawn / normal wave), sem sobreposição com esta função.
- **Rogues (`exusec`) em Lighthouse — decisão explícita de não tocar:** mesmo acoplamento, mesma config zerada, mas comportamento observado diferente (Rogues spawnam normalmente). Não remover essa linha nesta rodada — é "Fora de escopo" na spec funcional. O log de diagnóstico adicionado aqui cobre `"exusec"` também (branch `else if (debugLogs)` dispara pra qualquer nome não reconhecido, e se "exusec" ainda estiver no mapa, o branch de sucesso loga o resultado normalmente) — então depois de uma raid em Lighthouse com debug ligado, já teremos dado real sobre se as 8 ondas nativas de Rogue aparecem na lista que este código lê.
- **Ordem de inicialização:** nenhuma mudança — a função continua chamada no mesmo ponto do ciclo de vida da raid (`FetchServerConfigAndStart`), sem novo hook.
- **Compatibilidade com outros mods:** nenhuma API pública alterada; a mudança é inteiramente interna ao mod.

## 8. Checklist de implementação

- [x] Remover a linha `else if (bossNameLower == "pmcbot") bossInfo = _serverConfig?.EliteConfig?.Raiders;` de `DynamicSpawnManager.cs:1688`, substituindo pelo comentário explicativo da §5.
- [x] Adicionar `bool debugLogs = Settings.enableDebugLogs.Value;` logo após `var waves = ...` (linha ~1666).
- [x] Adicionar o log `[SPY]` do estado vanilla original no início do `foreach`, antes do bloco de reconhecimento de nome.
- [x] Adicionar o log `[SPY]` de "não reconhecido, intocado" no `else` do `if (bossInfo != null)`.
- [ ] Compilar (`/compile-mod TRL-DynamicSpawn`) e confirmar 0 erros/0 avisos novos. **(pendente)**
- [ ] Teste manual — raid em Labs com `DisableVanillaRaiders=false` e `enableDebugLogs=true`: no log `[SPY]`, confirmar que as ~16 entradas nativas de `pmcBot` aparecem com `VanillaChance` entre 35% e 60% (não 0%) e `VanillaZone` incluindo `BotZoneGate1`/`BotZoneGate2`, com a mensagem "não reconhecido — intocado" em cada uma.
- [ ] Teste manual — mesmo cenário com `DisableVanillaRaiders=true`: confirmar Raiders continuam bloqueados (comportamento inalterado).
- [ ] Teste manual — mapa sem onda nativa de Raiders (ex: Customs) com a config de Raiders do painel habilitada: confirmar que a fila de bots adicionais continua funcionando normalmente (sem regressão).
- [ ] Teste manual — raid em Lighthouse com `enableDebugLogs=true`: coletar o log `[SPY]` pra decidir, num item futuro, se `"exusec"` também precisa sair do mapa de nomes.
- [ ] Atualizar `017-config-adicional-sobrescreve-raider-nativo-05-asbuild.md` documentando o resultado dos testes manuais acima.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Não adiciona start/stop hook novo; `AdjustVanillaBossWaves` já é chamada no mesmo ponto do ciclo de vida, sem alteração. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Função não reage a ação de player; já roda só no host (chamada 1x em `FetchServerConfigAndStart`, guard já existente). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum método virtual/ofuscado do EFT é patcheado; edição é remoção de 1 linha + logging em método próprio do mod. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Os campos `wave.BossChance`/`BossZone`/`PossibleShuffledZones`/`BornZone` já são escritos por esta mesma função hoje (sem alteração de uso); a correção só impede que isso aconteça pra `"pmcbot"`. §1, §5. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Nenhuma coleção/flag estática nova; logging é stateless, dentro do loop já existente. §7. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova; reaproveita `Settings.enableDebugLogs` já documentado. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Sem recursão, sem re-invocação de método patcheado. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | N/A | Sem cache de operação/arma/tela envolvido. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | N/A | Esta correção não introduz nenhuma referência nova ao Assembly do EFT — os campos/tipos usados (`wave.BossChance` etc.) já são os mesmos lidos/escritos pela função existente, sem mudança de assinatura. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como alavanca. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Mod não declara `INetSerializable` pra este fluxo; função é host-only, sem rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-21 | PA-01-01 (review técnica 01) resolvido: critério de teste no checklist §8 reescrito pra ler o log `[SPY]` em vez de depender de observar Raider nascendo numa raid só |
