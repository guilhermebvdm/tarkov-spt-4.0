# 030 — nascer-fora-bolha-nunca-a-vista · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [030-nascer-fora-bolha-nunca-a-vista-01-spec.md](030-nascer-fora-bolha-nunca-a-vista-01-spec.md)
**Criado:** 2026-11-09

> Fonte primária: código do mod (`arquivo:linha` conferidas em 2026-11-09) e, para o contrato de `TryToSpawnInZoneAndDelay`, [references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs). Depende do item 028 (candidatos somados) e é consumido pelos itens 026 (retomada após adiamento) e 029 (cancelamento da formação).

## 0. Diagnóstico confirmado no código

1. **Onde a escolha acontece.** `TryToSpawnInZoneAndDelayPatch` ([`Patches.cs:573-806`](../../modded/Client/Patches/Patches.cs#L573)) calcula, para cada ponto da zona, três critérios: `outsideSafe` (fora da distância segura, inviolável), `insideBubble` e `hasLoS` ([`:714-778`](../../modded/Client/Patches/Patches.cs#L714)), e monta três listas: `strictPoints` = dentro da bolha e sem visão; `noLosPoints` = dentro da bolha, **sem conferir visão**; `noBubblePoints` = sem visão, fora da bolha.
2. **Ordem atual** ([`:780-798`](../../modded/Client/Patches/Patches.cs#L780)): `strictPoints` → `noLosPoints` (aceita ponto **à vista**) → `noBubblePoints` (com "MASTER FALLBACK") → nada: `LogWarning` e `return true` com `pointsToSpawn` vazio, o que devolve a escolha ao jogo, sem bolha, sem visão e sem a distância segura do mod (o motor então chama `SelectAISpawnPoints`, `BotSpawner.cs:546`).
3. **Quem passa por esse prefixo.** Qualquer chamada a `TryToSpawnInZoneAndDelay` sem `pointsToSpawn`: os spawns do mod (que chegam com `IsGeneratingDynamicWave = true`, `forcedSpawn = true`, `DynamicSpawnManager.cs:1507, 1545`) e chamadas do jogo. Bosses e seguidores **nativos** saem do prefixo cedo (`isNativeBossOrFollower`, `:662-668`), por isso hoje também escapam da checagem os bosses não nativos criados pelo mod. Quando `pointsToSpawn` já vem preenchido o prefixo não escolhe nada (`:660`): é o caso dos seguidores (`followerPoints`, `DynamicSpawnManager.cs:1608`).
4. **Consequência de devolver a escolha ao jogo:** o jogo pode escolher um ponto perto ou à vista do jogador (o risco que o usuário descreveu).
5. **Retomada natural.** O disparo de uma onda é recomputado a cada passo do reenchimento (30 s fixos com o item 025) e, após o item 026, a verificação do mínimo reagenda em ~10 s; um grupo adiado é retomado sem código novo, desde que a corrotina do grupo termine.

## 1. Estratégia

1. **Extrair a escolha do ponto** do prefixo para uma classe própria, `SpawnPointSelector.Choose(...)`, com um parâmetro `modOwned`:
   - `modOwned = true` (spawn do mod): ordem **1)** dentro da bolha e fora de vista (`strict`), **2)** fora da bolha e fora de vista (`noBubble`), **3)** nenhum → devolve `null`. `noLosPoints` deixa de existir para o mod. A distância segura continua inviolável.
   - `modOwned = false` (chamadas do jogo sem pontos): comportamento atual preservado (inclusive a etapa `noLos` e o retorno ao jogo), para não mudar o que o jogo faz sozinho.
2. **O mod escolhe o ponto antes de despachar o spawn**, não dentro do prefixo: em `SpawnGroupBotsCoroutine`, imediatamente antes de cada `TryToSpawnInZoneAndDelay` do **bot único** (`:1507`) e do **líder** (`:1545`), chama `Choose(..., modOwned:true)` e passa o resultado em `pointsToSpawn`. **Duas chamadas (PA-01-01):** uma **antes** de criar os perfis (se `null`, adia o grupo sem consumir nada do pool) e outra imediatamente antes de despachar (para o ponto não ficar desatualizado depois da criação, que leva alguns quadros); só a segunda vai em `pointsToSpawn`. O prefixo vê `pointsToSpawn` preenchido e não escolhe (`:660`). Isso evita criar o bot e só depois descobrir que não há ponto, e deixa a decisão no mesmo ponto onde o item 029 espera o líder.
3. **Sem ponto (etapa 3):** o grupo é adiado: `CancelPending(perfis)` (item 026), `CancelForming(grupo)` (item 029), `LogWarning` com limite de 1 por 30 s por mapa e `yield break`. O disparo seguinte do reenchimento (≤ 30 s) ou da reposição do mínimo (≤ 10 s) refaz o cálculo. **Zona alternativa (PA-01-02):** antes de adiar, `SpawnGroupBotsCoroutine` marca `_lastGroupDeferred` e `ProcessWave` tenta **uma** zona alternativa do `poolToPick` (`DynamicSpawnManager.cs:1317-1333`); só se ela também não tiver ponto vale o aviso e o adiamento.
4. **Prefixo como rede de segurança:** se um spawn do mod chegar ao prefixo sem pontos (não deveria), ele chama `Choose(..., modOwned:true)`; sem ponto → `return false` (cancela a chamada) e `NotifySpawnDeferred`. Nunca devolve ao jogo um spawn do mod.
5. **Bosses e guardas não nativos criados pelo mod** passam a seguir a regra "nunca à vista": o atalho `isNativeBossOrFollower` (`:662-668`) vale só quando `!modOwned`.
6. **Candidatos:** `SpawnPointHelper.AppendCandidates(zone, role, buffer)` (item 028) fornece os pontos do jogo + próprios.
7. **Log por nascimento (debug):** `Choose` devolve `stage` (1 ou 2) e a menor distância a um jogador; o mod loga `Spawn point: stage=…, zone=…, role=…, nearestHuman=…m, inView=false`. Etapa 2 também loga o mapa e o tipo; etapa 3 usa o aviso com limite.
8. **Sniper e especiais:** snipers seguem a regra bilateral de ponto de sniper atual (`:712-724`) e a bolha atual; a novidade é só a visão. Raiders/Rogues/elites do mod passam pela mesma ordem, e como a etapa 2 já aceita fora da bolha, na prática ficam "isentos da bolha" como a memória do mod descreve.

**Preferência na etapa 2 (PA-01-03, opcional aceito):** em vez de sorteio entre todos os pontos fora da bolha e fora de vista, sortear entre os do **primeiro quartil por distância** ao jogador mais próximo (`PickNearestQuartile`), para o bot nascer perto do limite da bolha e o teleporte andar menos.

Alternativas descartadas: manter a lista `noLos` e só reordenar (continua permitindo ponto à vista como segunda opção); devolver ao jogo quando nada serve (é o risco que o usuário quer eliminar); relaxar a visão depois de N adiamentos (decisão do usuário: nunca relaxar).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Patches.cs:573-806`](../../modded/Client/Patches/Patches.cs#L573) `TryToSpawnInZoneAndDelayPatch.PatchPrefix` | edição (Prefix existente) | Delegar a escolha ao seletor e nunca devolver spawn do mod ao jogo |
| [`Patches.cs:660-668`](../../modded/Client/Patches/Patches.cs#L660) | edição | `isNativeBossOrFollower` só para `!modOwned` |
| [`DynamicSpawnManager.cs:1498-1510, 1541-1550`](../../modded/Client/Components/DynamicSpawnManager.cs#L1498) | edição | Escolher o ponto antes de despachar bot único e líder |
| [`BotSpawner.cs:562-566, 524-557`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotSpawner.cs#L562) | leitura | Contrato: `pointsToSpawn` preenchido + `forcedSpawn` pula `IsValidSpawn` |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Helpers/SpawnPointSelector.cs` | CRIAR | `Choose(...)` com a lógica movida do prefixo e o parâmetro `modOwned` |
| `modded/Client/Patches/Patches.cs` | MODIFICAR | Prefixo delega ao seletor; `return false` para spawn do mod sem ponto |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Pré-escolha do ponto no bot único e no líder; adiamento com cancelamento de pendências/formação; aviso com limite |

## 5. Stubs de código

```csharp
// modded/Client/Helpers/SpawnPointSelector.cs
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

namespace TRLDynamicSpawn.Helpers
{
    public enum SpawnStage { None = 0, InsideBubbleHidden = 1, OutsideBubbleHidden = 2, LegacyInsideBubbleVisible = 3 }

    public static class SpawnPointSelector
    {
        private static readonly List<ISpawnPoint> _candidates = new List<ISpawnPoint>(128);
        private static readonly List<ISpawnPoint> _strict = new List<ISpawnPoint>(64), _noLos = new List<ISpawnPoint>(64), _noBubble = new List<ISpawnPoint>(64);

        // ref: 030 — lógica movida de Patches.cs:670-799, com a ordem nova para spawn do mod.
        public static ISpawnPoint Choose(BotZone zone, WildSpawnType role, string mapName, MapSettings ms, bool modOwned,
                                         List<Player> humans, out SpawnStage stage, out float nearestHumanDist)
        {
            stage = SpawnStage.None; nearestHumanDist = float.MaxValue;
            SpawnPointHelper.AppendCandidates(zone, role, _candidates);                 // item 028: pontos do jogo + próprios
            if (_candidates.Count == 0) return null;
            _strict.Clear(); _noLos.Clear(); _noBubble.Clear();

            bool isSniperBot = SpawnPointHelper.IsSniperRole(role);
            double safeDist = ms != null ? ms.SafeZoneDistance : DefaultSafeDist(mapName);   // Patches.cs:681
            bool isBubbleEnabled = Settings.enableSpawnBubble.Value && (ms == null || ms.EnableSpawnBubble);   // Patches.cs:704-710
            float maxDist = ms != null ? ms.SpawnBubbleDistance : 300f;
            for (int i = 0; i < _candidates.Count; i++)
            {
                var sp = _candidates[i];
                bool isSniperPoint = SpawnPointHelper.IsSniperSpawnPoint(sp, zone);
                if (isSniperBot != isSniperPoint) continue;                              // regra bilateral de sniper (Patches.cs:720-724)
                EvaluatePoint(sp, humans, safeDist, isBubbleEnabled, maxDist, mapName, out bool outsideSafe, out bool insideBubble, out bool hasLoS, ref nearestHumanDist);
                if (!outsideSafe) continue;                                              // distância segura inviolável
                if (insideBubble && !hasLoS) _strict.Add(sp);
                if (insideBubble) _noLos.Add(sp);                                        // só usada no modo legado
                if (!hasLoS) _noBubble.Add(sp);
            }
            if (_strict.Count > 0) { stage = SpawnStage.InsideBubbleHidden; return Pick(_strict); }
            if (_noBubble.Count > 0) { stage = SpawnStage.OutsideBubbleHidden; return PickNearestQuartile(_noBubble, humans); }   // ref: 030 etapa 2
            if (!modOwned && _noLos.Count > 0) { stage = SpawnStage.LegacyInsideBubbleVisible; return Pick(_noLos); }   // legado do jogo
            return null;                                                                 // etapa 3: o chamador do mod adia
        }
        private static ISpawnPoint Pick(List<ISpawnPoint> l) => l[UnityEngine.Random.Range(0, l.Count)];
        // EvaluatePoint: o mesmo cálculo de bolha / distância segura (soma horizontal + vertical) / LoSCache de Patches.cs:726-777
    }
}
```

```csharp
// modded/Client/Patches/Patches.cs  (TryToSpawnInZoneAndDelayPatch.PatchPrefix, depois do bloco de Rogue do Lighthouse, ~linha 658)
bool modOwned = DynamicSpawnManager.IsGeneratingDynamicWave;
if (pointsToSpawn != null && pointsToSpawn.Count > 0) return true;                // seguidores e spawns pré-escolhidos
if (!modOwned && (roleStr.StartsWith("boss", ...) || roleStr.StartsWith("follower", ...))) return true;   // só nativos escapam (antes :662-668)

var humans = CollectHumans();                                                    // mesma coleta de :686-697
var point = SpawnPointSelector.Choose(botZone, botRole, mapName, mapSettings, modOwned, humans, out var stage, out var nearest);
if (point != null) { (pointsToSpawn ??= new List<ISpawnPoint>()).Add(point); LogSpawnPoint(stage, botZone, botRole, nearest); return true; }
if (modOwned) { DynamicSpawnManager.NotifySpawnDeferred(botZone, botRole); return false; }     // ref: 030 — nunca devolve spawn do mod ao jogo
return true;                                                                      // legado: devolve ao jogo (chamadas do jogo)
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs  — bot único (~linha 1498) e líder (~linha 1541)
var humans = _humansBuffer; CollectAliveHumans(humans);                          // helper da spawn side (mesma coleta de :686-697)
var point = SpawnPointSelector.Choose(zone, role, mapName, MapNameHelper.GetMapSettings(_serverConfig, mapName), true, humans, out var stage, out var nearest);
if (point == null)
{
    CancelPending(botResult.Profiles);                                           // item 026
    CancelForming(group);                                                        // item 029 (quando houver)
    WarnSpawnDeferredThrottled(zone, role);                                      // 1 por 30 s por mapa
    yield break;
}
LogSpawnPoint(stage, zone, role, nearest);
IsGeneratingDynamicWave = true;
try { _botsController.BotSpawner.TryToSpawnInZoneAndDelay(zone, botResult, false, true, new List<ISpawnPoint> { point }, true); }
finally { IsGeneratingDynamicWave = false; }

// campos de instância: private float _lastDeferredWarnAt; (limpo no fim da raid)
public static void NotifySpawnDeferred(BotZone zone, WildSpawnType role) { /* contador para o log; sem estado persistente */ }
```

```csharp
// PA-01-01 e PA-01-02 — DynamicSpawnManager
private bool _lastGroupDeferred;                                                  // escrito por SpawnGroupBotsCoroutine, lido por ProcessWave

// SpawnGroupBotsCoroutine, ANTES de BotCreationDataClass.Create (~:1402): pré-checagem barata
_lastGroupDeferred = false;
if (SpawnPointSelector.Choose(zone, role, mapName, ms, true, _humansBuffer, out _, out _) == null)
{ _lastGroupDeferred = true; WarnSpawnDeferredThrottled(zone, role); yield break; }  // nada foi criado
// ... criação dos perfis; segunda Choose imediatamente antes de TryToSpawnInZoneAndDelay (stubs acima)

// ProcessWave, no ponto de :1346
yield return StartCoroutine(SpawnGroupBotsCoroutine(gData.Role, gData.Difficulty, gData.GroupSize, selectedZone));
if (_lastGroupDeferred && poolToPick != null && poolToPick.Count > 1)           // uma zona alternativa
{
    var alt = poolToPick.Find(z => z != selectedZone && IsValidSpawnZone(z, mapName, gData.Role));
    if (alt != null) yield return StartCoroutine(SpawnGroupBotsCoroutine(gData.Role, gData.Difficulty, gData.GroupSize, alt));
}
```

## 6. Fluxo de dados

```
ProcessWave → seleção de zona (inalterada) → SpawnGroupBotsCoroutine → perfis criados
   → Choose(modOwned) : strict → noBubble → null            (candidatos = zona + pontos próprios, item 028)
        ├ ponto: TryToSpawnInZoneAndDelay(forced, pointsToSpawn=[ponto]) → prefixo não escolhe → nasce
        │       seguidores: ponto mais próximo do líder (inalterado)
        └ null : CancelPending (026) + CancelForming (029) + aviso (1/30 s) → grupo adiado
   → próxima oportunidade: reenchimento (≤ 30 s, item 025) ou reposição do mínimo (≤ 10 s, item 026)
bot nasceu fora da bolha → varredura do teleporte (024/027): grupo completo + sem combate + fora de vista → vai inteiro para a bolha
```

## 7. Riscos e dependências

- **Perfis e pool (PA-01-01):** a pré-checagem antes da criação evita consumir perfis num grupo que seria adiado; a segunda chamada, antes do despacho, ainda pode devolver `null` (jogador se moveu) e então os perfis recém-criados ficam sem uso. É raro e o `AddToTargetBackup` os repõe; o log de adiamento mostra a frequência.
- **Mapas pequenos / primeira onda:** aceito pelo usuário (a regra de visão nunca relaxa); a primeira onda pode atrasar em ciclos de 30 s. Medir pelo aviso de adiamento.
- **Teleporte desligado no mapa:** o bot que nasceu fora da bolha fica onde está; é a consequência declarada na spec funcional.
- **Bosses não nativos do mod** (Sanitar na Labs etc.) passam a depender de ponto fora de vista; com zona configurada no painel, o adiamento descarta o grupo só nesse ciclo (a configuração de zona não muda).
- **Item 028:** os pontos próprios entram na mesma ordem; item 029: a pré-escolha do líder define o ponto de que os seguidores se aproximam; item 026: pendências canceladas ao adiar, senão a contagem "a caminho" bloquearia a reposição.
- **Chamadas do jogo:** a etapa `noLos` e o retorno ao jogo continuam só para `!modOwned`, então vanilla (snipers, waves nativas sem ponto) não muda de comportamento.
- **Custo:** a escolha roda uma vez por grupo (não por bot); mesmas operações de hoje (`LoSCache`), agora com buffers reaproveitados em vez de listas novas a cada chamada.
- **Item 023, defeito 7:** resolvido. A nota menor "distância entre bots no nascimento" segue aberta.

## 8. Checklist de implementação

- [x] `SpawnPointSelector` (lógica movida do prefixo, `modOwned`, etapas 1/2/3, legado).
- [x] Prefixo delega ao seletor; `return false` para spawn do mod sem ponto; atalho de boss/seguidor só para `!modOwned`.
- [x] Pré-escolha do ponto no bot único e no líder; adiamento com `CancelPending`/`CancelForming`; aviso 1 por 30 s por mapa.
- [x] Log por nascimento (etapa, distância, à vista) e log de etapa 2.
- [x] Pré-checagem antes de criar perfis (`_lastGroupDeferred`) e uma zona alternativa em `ProcessWave` (PA-01-01/02); `PickNearestQuartile` na etapa 2 (PA-01-03).
- [ ] Compilar local (bump) sem instalar.
- [ ] Validar em raid (usuário): Factory/Labs → nenhum bot nasce à vista (log `inView=false`); aviso de adiamento aparece quando não há ponto; bot que nasceu fora da bolha é teleportado depois (despawn ligado); Raiders/elites do mod seguem a regra; nada muda para snipers e bosses nativos.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | ✅ | Buffers estáticos do seletor são listas reaproveitadas, esvaziadas a cada chamada; `_lastDeferredWarnAt` é campo de instância; nada a soltar |
| 2 | Filtro MainPlayer/Fika | ✅ | O prefixo já sai em convidado (`Patches.cs:575`); a coleta de humanos exclui o headless e considera todos os jogadores |
| 3 | Alvos ofuscados/virtuais | ✅ | O alvo é `BotSpawner.TryToSpawnInZoneAndDelay` (já patchado pelo mod, método público não virtual, `BotSpawner.cs:562`); sem tipo ofuscado novo |
| 4 | API canônica | ✅ | Usa o contrato `pointsToSpawn` + `forcedSpawn` do próprio jogo (`BotSpawner.cs:524-557`) |
| 5 | Estado entre raids | ✅ | §5/§7: sem estado persistente; avisos com limite em campo de instância |
| 6 | ConfigEntry/defaults | N/A | Sem `ConfigEntry` |
| 7 | Reentry-guard | ✅ | O prefixo não reinvoca `TryToSpawnInZoneAndDelay`; `return false` apenas cancela a chamada |
| 8 | Flags/caches stale | ✅ | A escolha do ponto acontece imediatamente antes do despacho; visão e bolha são recalculadas a cada escolha |
| 9 | Patch-points reconfirmados | ✅ | `Patches.cs:573-806` e `BotSpawner.cs:524-566` lidos em 2026-11-09 |
| 10 | Skill EFT inerte | N/A | — |
| 11 | Pacote FIKA próprio | N/A | — |

## 10. Ajustes antes do código (2026-11-10), vindos dos itens 028 e 029

O `SpawnGroupBotsCoroutine` foi reescrito no item 029; as linhas citadas em §2/§5 (`:1498-1510`, `:1541-1550`, `:1402`, `:1346`) não valem mais. O que muda na implementação deste item:

- **Pedido de spawn:** todo pedido do mod passa por `RequestModSpawn(zone, data, points)` (029). O ponto escolhido por `Choose` vai em `points` (lista com 1 ponto). **Nunca lista vazia** (o jogo trata lista não-nula como pontos escolhidos, `BotSpawner.cs:524-526`).
- **Seguidores (PA-02-06 do 029):** o ponto do seguidor também passa por `Choose(..., modOwned:true)`, com **preferência pelo candidato mais perto da referência do grupo** (primeiro membro nascido ou ponto do líder) entre os aprovados da etapa 1 e, se não houver, da etapa 2. Sem ponto aprovado, o seguidor não é pedido: sai de "a caminho" (026) e da lista de esperados da formação (029), com aviso limitado.
- **Chefe com guardas (029):** o chefe usa a mesma pré-escolha. Sem ponto, a tentativa conta como falha (com o aviso/erro do 029), e a segunda tentativa já re-escolhe a zona. Cada guarda usa `Choose` com preferência pela posição do chefe; sem ponto, o guarda não nasce.
- **Formação (029):** adiar o líder chama `CancelForming(g)` e `CancelPending(perfis)`.
- **Candidatos:** `SpawnPointHelper.AppendCandidates` (028) já fornece pontos do jogo + próprios.
- **Ponto do grupo:** com a pré-escolha, o ponto do líder vem direto de `Choose`; `LastChosenPoint` continua só como rede de segurança do prefix.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: duas chamadas a `Choose` (PA-01-01), zona alternativa antes de adiar (PA-01-02), preferência por pontos próximos ao limite da bolha na etapa 2 (PA-01-03) |
| 2026-11-10 | Ajustes antes do código (§10): `RequestModSpawn`, seguidores pelo seletor (PA-02-06 do 029), chefe e guardas, formação |
| 2026-11-10 | Implementado via `/code-mod` (verificação de build do cliente: 0 erros, 0 avisos) |
