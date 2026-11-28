# 025 — tempo-primeira-onda-painel · Spec Técnica

**Mod:** TRL-DynamicSpawn
**Spec funcional:** [025-tempo-primeira-onda-painel-01-spec.md](025-tempo-primeira-onda-painel-01-spec.md)
**Criado:** 2026-11-09

> Item sem alvo no Assembly do EFT: é configuração (servidor + painel) e leitura no cliente. Toda referência é ao código do mod, com `arquivo:linha`. Linhas do `DynamicSpawnManager.cs` conferidas em 2026-11-09 (já com os itens 021 a 022 aplicados).

## 0. Diagnóstico confirmado no código

1. **Gravação perdida.** O slider global grava em `presets[perfil].mapConfigs[MAP_LIST[0].id].delayBeforeFirstWave` ([`Index.razor:2251-2254`](../../modded/Server/Web/Pages/Index.razor#L2251); `MAP_LIST[0]` é `bigmap`, `:1033-1034`). O `MapSettings` do servidor ([`Server/Models/TRLConfig.cs:270-283`](../../modded/Server/Models/TRLConfig.cs#L270)) e o do cliente ([`Client/Models/TRLConfig.cs:236-249`](../../modded/Client/Models/TRLConfig.cs#L236)) não têm o campo, então o `System.Text.Json` o descarta ao ler e ao gravar de novo.
2. **Leitura do painel vazia.** O painel lê `mapTimers.bigmap.delayBeforeFirstWave ?? 60` ([`Index.razor:1399-1400`](../../modded/Server/Web/Pages/Index.razor#L1399)); `config.json` e a cópia instalada no servidor de teste têm `"mapTimers": {}` ([`config/config.json:513`](../../modded/Server/config/config.json)), então mostra sempre 60.
3. **Valor real no jogo.** `GetDelayBeforeFirstWaveForMap` ([`DynamicSpawnManager.cs:447-451`](../../modded/Client/Components/DynamicSpawnManager.cs#L447)) usa `MapNameHelper.GetWaveTimerConfig` ([`MapNameHelper.cs:91-110`](../../modded/Client/Helpers/MapNameHelper.cs#L91)) e, sem entrada, devolve **30** fixo; ou seja, hoje é 30 s (não confirmado por log: o log disponível não tem raid).
4. **Acoplamento.** O mesmo número alimenta `warmupInterval` ([`DynamicSpawnManager.cs:663-664` e `:700-701`](../../modded/Client/Components/DynamicSpawnManager.cs#L663)), com 0 virando 30.
5. **Armadilha dos 60 s.** `WaveTimerConfig.DelayBeforeFirstWave` tem padrão 60 ([`Server/Models/TRLConfig.cs:113`](../../modded/Server/Models/TRLConfig.cs#L113), `Client/Models/TRLConfig.cs:82`) e o `MapTimers` do servidor, quando o arquivo não traz a seção, nasce com uma entrada `new WaveTimerConfig()` por mapa (`:45-60`): qualquer volta a ler `mapTimers` reintroduz 60 s. Decisão do usuário: **ignorar** a seção antiga para a espera inicial.
6. `collectUI()` ([`Index.razor:2198-2222`](../../modded/Server/Web/Pages/Index.razor#L2198)) não relê sliders de mapa do DOM, então um valor fora do passo (45 s) só muda se o usuário mexer no slider — o critério "abrir e salvar não altera o valor" já é satisfeito pelo desenho.
7. A cópia de mapa (`btn_copy_map_config`, [`Index.razor:1644-1671`](../../modded/Server/Web/Pages/Index.razor#L1644)) usa `Object.assign` sobre o objeto inteiro: o campo novo vai junto sem código extra.

## 1. Estratégia

Mover o valor para onde os outros ajustes por mapa já vivem: `MapSettings`, dentro do perfil, lido pelo `MapNameHelper.GetMapSettings` (que já aplica a precedência do perfil escolhido no F12 e os apelidos de mapa `customs/bigmap/factory4_night`).

- **Modelo (servidor e cliente):** novo `DelayBeforeFirstWave` (int, padrão **30**) em `MapSettings`. Entrada antiga sem o campo carrega com 30; entrada com o campo carrega o valor salvo.
- **Leitura no cliente:** `GetDelayBeforeFirstWaveForMap` passa a ler `GetMapSettings(...).DelayBeforeFirstWave`; mapa sem `MapSettings` → constante `DefaultDelayBeforeFirstWave = 30`. Valor fora de 0 a 120 é ajustado ao limite mais próximo com `LogWarning`. `MapTimers` deixa de ser lido para esta finalidade.
- **Desacoplar o reenchimento:** constante `WarmupRepeatIntervalSeconds = 30` substitui `GetDelayBeforeFirstWaveForMap` nas duas atribuições de `warmupInterval` (decisão do usuário em 2026-11-09).
- **Painel:** remover o slider global; criar o slider "espera inicial" na configuração de cada mapa, ao lado do intervalo entre ondas, com faixa 0 a 120 e passo 10, gravando em `mapConfigs[mapa].delayBeforeFirstWave` do perfil ativo (`ensureMapConfig` ganha o padrão 30). Remover a leitura de `mapTimers.bigmap` e a gravação em `firstMap`.
- **Verificação pós-gravação (PA-01-01):** depois de `saveConfig` com sucesso, o painel relê `getConfig` em silêncio e compara os campos por mapa que acabou de gravar (`delayBeforeFirstWave` e, no item 026, `minAliveBots`); se o servidor devolver outro valor, troca o aviso de "salvo" por erro ("o servidor não guardou X") e mantém o painel como alterado. Evita que um campo novo seja descartado em silêncio como foi este.
- **Log:** a linha de início da espera passa a trazer mapa, perfil e origem do valor.
- **Compatibilidade:** `WaveTimerConfig.DelayBeforeFirstWave` fica no modelo (não quebra arquivos já salvos), marcado como obsoleto, com padrão ajustado para 30, e não é lido.

Alternativas descartadas: manter o slider global e gravar em `mapTimers.global` (o usuário quer valor por mapa e dentro do perfil); criar nova seção no JSON (duplicaria a lógica de perfil que `MapSettings` já resolve).

## 2. Pontos de patch

Sem patch de Harmony. Pontos de edição:

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Server/Models/TRLConfig.cs:270`](../../modded/Server/Models/TRLConfig.cs#L270) `MapSettings` | acrescentar propriedade | Campo persistido no servidor |
| [`Client/Models/TRLConfig.cs:236`](../../modded/Client/Models/TRLConfig.cs#L236) `MapSettings` | acrescentar propriedade | Campo lido no cliente |
| [`DynamicSpawnManager.cs:136`](../../modded/Client/Components/DynamicSpawnManager.cs#L136) `_delayBeforeFirstWave = 60` | padrão 30 | Remove o 60 divergente |
| [`DynamicSpawnManager.cs:312`](../../modded/Client/Components/DynamicSpawnManager.cs#L312), [`:447-451`](../../modded/Client/Components/DynamicSpawnManager.cs#L447), [`:639-651`](../../modded/Client/Components/DynamicSpawnManager.cs#L639) | leitura e log | Fonte única e log com origem |
| [`DynamicSpawnManager.cs:663-664`, `:700-701`](../../modded/Client/Components/DynamicSpawnManager.cs#L663) | trocar origem do `warmupInterval` | Desacoplar o reenchimento |
| [`Index.razor:657-663`, `:1399-1400`, `:2251-2254`, `:1528-1531`, `:1605`, `:1686-1700`](../../modded/Server/Web/Pages/Index.razor#L657) | remover/mover/criar | Slider por mapa |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. O ajuste é do painel web (`config.json`); não há `ConfigEntry` nova e o `PROPRIEDADES.md` não muda.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/Models/TRLConfig.cs` | MODIFICAR | `MapSettings.DelayBeforeFirstWave = 30`; `WaveTimerConfig.DelayBeforeFirstWave` obsoleto, padrão 30 |
| `modded/Client/Models/TRLConfig.cs` | MODIFICAR | Idem no cliente |
| `modded/Client/Components/DynamicSpawnManager.cs` | MODIFICAR | Leitura por mapa/perfil, clamp, constante de reenchimento, log |
| `modded/Server/Web/Pages/Index.razor` | MODIFICAR | Remover slider global; slider por mapa; padrão em `ensureMapConfig` |
| `modded/Server/config/config.default.json` | VERIFICAR | Não precisa trazer o campo (padrão 30 no modelo); conferir que `mapTimers` continua `{}` |

Sandbox: tudo em `modded/`; `original/` e as cópias antigas do painel (`Web_v1_original`, `Web_v2_design_backup`, `wwwroot/index.html`) não são tocadas.

## 5. Stubs de código

```csharp
// modded/Server/Models/TRLConfig.cs  (record MapSettings, ~linha 272)
// ref: 025 — espera inicial da primeira onda, por mapa e por perfil (0 a 120 s; padrão 30).
[JsonPropertyName("delayBeforeFirstWave")] public int DelayBeforeFirstWave { get; set; } = 30;

// record WaveTimerConfig (~linha 111): campo antigo não é mais lido (item 025); padrão alinhado para não trazer 60 de volta
[Obsolete("Item 025: a espera inicial vem de MapSettings.DelayBeforeFirstWave.")]
[JsonPropertyName("delayBeforeFirstWave")] public int DelayBeforeFirstWave { get; set; } = 30;
```

```csharp
// modded/Client/Models/TRLConfig.cs  (class MapSettings, ~linha 238)
[JsonProperty("delayBeforeFirstWave")] public int DelayBeforeFirstWave { get; set; } = 30;   // ref: 025

// class WaveTimerConfig (~linha 82): [Obsolete] e padrão 30, mesmo motivo do servidor
```

```csharp
// modded/Client/Components/DynamicSpawnManager.cs
private const int DefaultDelayBeforeFirstWave = 30;          // ref: 025 — padrão único (decisão do usuário)
private const int MaxDelayBeforeFirstWave = 120;             // faixa do painel
private const int WarmupRepeatIntervalSeconds = 30;          // ref: 025 — ritmo de reenchimento, desacoplado da espera inicial
private int _delayBeforeFirstWave = DefaultDelayBeforeFirstWave;

private int GetDelayBeforeFirstWaveForMap(string mapName, out string source)
{
    var ms = MapNameHelper.GetMapSettings(_serverConfig, mapName);   // já aplica perfil do F12 > perfil do servidor e apelidos de mapa
    if (ms == null) { source = "padrão (mapa sem configuração)"; return DefaultDelayBeforeFirstWave; }

    int v = ms.DelayBeforeFirstWave;
    int clamped = Mathf.Clamp(v, 0, MaxDelayBeforeFirstWave);
    if (clamped != v)
        Plugin.LogSource.LogWarning($"[TRL-DynamicSpawn] Espera inicial de '{mapName}' fora da faixa ({v}); usando {clamped}.");
    source = "configuração do mapa (painel)";
    return clamped;
}

// uso (:312 e :639), com a origem no log
_delayBeforeFirstWave = GetDelayBeforeFirstWaveForMap(mapName, out string delaySource);
Plugin.LogSource.LogInfo($"[TRL-DynamicSpawn] Initial Vanilla Window active. Waiting {_delayBeforeFirstWave}s for native bosses/snipers before taking control... (mapa={mapName}, perfil={_activePerformancePreset}, origem={delaySource})");

// SpawnHordeLoop (:663-664 e :700-701): o reenchimento deixa de depender da espera inicial
int warmupInterval = WarmupRepeatIntervalSeconds;
```

```javascript
// modded/Server/Web/Pages/Index.razor  (renderActiveMapConfig, ao lado de mc_waves, ~linha 1525)
<div class="trl-field">
    <label class="trl-field__label">
        <span>${t('delay_first_wave')}</span>
        <span id="val_mc_delay_first" class="trl-slider-val">${cfg.delayBeforeFirstWave ?? 30}</span>
    </label>
    <input type="range" id="mc_delay_first" class="trl-slider" min="0" max="120" step="10" value="${cfg.delayBeforeFirstWave ?? 30}">
</div>
// bind (~linha 1605)
bindSlider("mc_delay_first", val => { ensureMapConfig(mapInfo.id).delayBeforeFirstWave = parseInt(val); });
// ensureMapConfig (~linha 1689): acrescentar  delayBeforeFirstWave: 30,
// remover: HTML global (:657-663), leitura (:1399-1400), bindSlider global (:2251-2254)
```

```javascript
// modded/Server/Web/Pages/Index.razor  (saveConfig, ~linha 1278, ramo de sucesso)  — ref: PA-01-01
async function verifySavedFields(mapId, fields) {
    const res = await fetch("/trldynamicspawn/getConfig");
    const cfg = await parseResponseBody(res);
    const profileKey = (activePresetTab && cfg.presets && cfg.presets[activePresetTab]) ? activePresetTab : "balanced";
    const saved = cfg?.presets?.[profileKey]?.mapConfigs?.[mapId] || {};
    const wrong = fields.filter(f => saved[f] !== stateCurrent.presets[profileKey].mapConfigs[mapId][f]);
    return wrong;                                   // vazio = tudo gravado
}
// no ramo de sucesso: const wrong = await verifySavedFields(activeMapId, ["delayBeforeFirstWave", "minAliveBots"]);
// se wrong.length > 0 -> markDirty(true); showToast("error", "ERRO", "O servidor não guardou: " + wrong.join(", "));
```

## 6. Fluxo de dados

```
[painel] slider do mapa → mapConfigs[mapa].delayBeforeFirstWave (perfil ativo)       Index.razor ~1605
   → POST /trldynamicspawn/saveConfig → STJ lê MapSettings.DelayBeforeFirstWave         Server/Models/TRLConfig.cs:270
   → config.json (por perfil) → GET getConfig → painel recarrega o mesmo valor          Index.razor:1236
[raid] cliente GET config (1×/raid)  → GetMapSettings(config, mapa) (F12 > servidor)    MapNameHelper.cs:36
   → GetDelayBeforeFirstWaveForMap (clamp 0..120, log)                                   DynamicSpawnManager.cs:447
   → SpawnHordeLoop: espera N s (se N > 0) → loop de reenchimento a cada 30 s fixos      DynamicSpawnManager.cs:639-701
```

## 7. Riscos e dependências

- **Mudança de valor para quem usa o painel:** hoje o valor efetivo é 30 (fallback), então o padrão 30 mantém a espera de quem nunca mexeu. Quem tinha mexido no slider global não perdeu nada (o valor nunca foi gravado).
- **Dois objetos de config em `Index.razor`:** `ensureMapConfig` espelha `mapConfigs` raiz para retrocompatibilidade (`:1703-1705`); o campo novo viaja pelos dois.
- **Cache de config por raid:** o painel só vale na raid seguinte (config buscada 1×/raid, item 009). Já documentado na spec funcional.
- **Itens 026 e 028:** também acrescentam campos por mapa em `MapSettings` e sliders no mesmo bloco do painel (`renderActiveMapConfig`); implementar os três juntos evita três edições do mesmo trecho e garante um só padrão de `ensureMapConfig`.
- **Iniciar com 0 s:** o `SpawnHordeLoop` pula a espera (`DynamicSpawnManager.cs:644-647`) e a primeira onda sai no primeiro passo do laço interno (≈1 s depois), desde que `GetAliveHumanCount() > 0` (`:677`); com 0 humano vivo ele espera 5 s (`:682`).
- **F12:** a escolha do perfil no F12 (`Settings.activePerformancePreset`) já é respeitada por `GetMapSettings`; o valor mostrado no log é o do perfil realmente em uso.

## 8. Checklist de implementação

- [x] Servidor: `MapSettings.DelayBeforeFirstWave = 30`; `WaveTimerConfig.DelayBeforeFirstWave` obsoleto com padrão 30.
- [x] Cliente: mesmo campo em `MapSettings`; `WaveTimerConfig` obsoleto.
- [x] `DynamicSpawnManager`: constantes, `GetDelayBeforeFirstWaveForMap(out source)`, clamp com aviso, log com mapa/perfil/origem (`:312`, `:639-651`).
- [x] `SpawnHordeLoop`: `warmupInterval = WarmupRepeatIntervalSeconds` nas duas atribuições (`:663-664`, `:700-701`).
- [x] Painel: remover slider/bind/leitura globais; slider por mapa; padrão em `ensureMapConfig`; conferir `formatSliderVal` para o novo id.
- [x] Verificação pós-gravação no painel (`verifySavedFields`) implementada (todos os perfis e mapas, não só o ativo).
- [ ] Provar no painel (usuário) com um campo propositalmente desconhecido que o aviso de erro aparece.
- [ ] Teste de round-trip no painel: salvar 0, 30, 45 (via arquivo) e 120 → recarregar → mesmo valor; reiniciar o servidor → mesmo valor; trocar de perfil → valores independentes; copiar mapa → leva o valor; restaurar padrão → 30.
- [ ] Compilar local (bump nos 4 lugares) sem instalar.
- [ ] Validar em raid (usuário): `Waiting Ns` coincide com o painel; primeira onda ≈ N s depois; reenchimento a cada 30 s com N = 0 e N = 120.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid | N/A | Sem estado novo estático, sem evento, sem corrotina nova; o valor é lido a cada raid junto da config (`DynamicSpawnManager.cs:312`) |
| 2 | Filtro MainPlayer/Fika | ✅ | Só roda no host: `SpawnHordeLoop` já está sob o gate de host/solo do `DynamicSpawnManager`; nenhuma reação a ação de player |
| 3 | Alvos ofuscados/virtuais | N/A | Sem patch e sem tipo do EFT |
| 4 | API canônica do EFT | N/A | Sem mutação de estado do jogo |
| 5 | Estado entre raids | ✅ | §7: valor relido por raid; raid1→raid2 com valores diferentes cobertos no checklist |
| 6 | Semântica/defaults/faixas | ✅ | §1/§5: faixa 0 a 120, passo 10, padrão único 30; 0 = sem espera; clamp com aviso; fora do passo aceito |
| 7 | Reentry-guard | N/A | Sem patch |
| 8 | Flags/caches de intercept | N/A | Sem patch |
| 9 | Patch-points reconfirmados no dump | ✅ | Todas as linhas do mod foram lidas em 2026-11-09 (§0); não há referência ao Assembly do EFT |
| 10 | Skill EFT inerte | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio | N/A | Sem `INetSerializable` |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-09 | Atualizada após a review 01: verificação pós-gravação no painel (PA-01-01), linhas `:677`/`:682` (PA-01-02), apelidos de mapa (PA-01-03) |
| 2026-11-09 | Implementado via `/code-mod` (verificação de build: cliente 0 erros/0 avisos; servidor 0 erros, 5 avisos antigos; JS do painel validado com `node --check`) |
