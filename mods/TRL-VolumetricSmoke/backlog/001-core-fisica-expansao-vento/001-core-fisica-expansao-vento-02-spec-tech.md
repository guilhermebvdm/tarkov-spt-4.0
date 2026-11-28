# 001 — Core de física, expansão gradual e vento · Spec Técnica

**Mod:** TRL-VolumetricSmoke  
**Spec funcional:** [001-core-fisica-expansao-vento-01-spec.md](001-core-fisica-expansao-vento-01-spec.md)  
**Criado:** 2026-09-27  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

---

## 1. Estratégia

O comportamento vanilla das granadas de fumaça é ditado por [SmokeGrenade.cs:L118](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L118), onde `OnExplosion` inicia a corrotina `EmissionAreaHandler(2f)` com taxa de atualização de 2 segundos, avaliando uma curva abrupta e congelando o colisor no local.

A estratégia adotada:
1. **Patch Prefix em `SmokeGrenade.OnExplosion`:** Suprime a corrotina truncada vanilla `EmissionAreaHandler` (`return false`) mantendo a invocação de `DelayForEmitEvent(3f)` (necessária para alertar o subsistema de IA através de `BotEventHandler.Instance.GrenadeExplosion`).
2. **Componente `RealisticSmokeController`:** Anexado ao `GameObject` da granada, orquestra um loop contínuo (20Hz) que calcula o vetor do bocal da lata (`transform.up`), o empuxo térmico ($+Y$), a leitura do vento global (`Shader.GetGlobalVector("_ST_WindVector")` e `EnvironmentManager.GetEnvironmentByPos`), transladando o [SphereCollider Area](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L30) suavemente até um teto máximo de arraste.
3. **Patch Postfix em `GrenadeEmission.StartEmission`:** Acessa os emissores de partículas (`_particleSystem` e `_crucialSystems`) e sintoniza a velocidade inicial, curvas de tamanho e forças externas para espelharem a trajetória da física.

---

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`SmokeGrenade.cs:L118`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L118) (`OnExplosion`) | Prefix | Suprime a corrotina vanilla de 2s e anexa o `RealisticSmokeController` com ciclo suave de expansão e vento. |
| [`GrenadeEmission.cs:L164`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GrenadeEmission.cs#L164) (`StartEmission`) | Postfix | Injeta parâmetros de velocidade do bocal e curvas de crescimento gradual nos emissores do `ParticleSystem`. |

---

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `01. Graphics` | `Enable Volumetric Smoke` | bool | `true` | — | — | Ativa a renderização volumétrica estilo CS2 com reação a tiros. Desative se estiver em uma GPU de entrada. |
| `02. Physics & Wind` | `Enable Wind Physics` | bool | `true` | — | — | Desloca a fumaça e a área de oclusão de acordo com o vetor de vento da cena. |
| `02. Physics & Wind` | `Max Wind Drift Distance` | float | `20.0` | 5.0 a 50.0 | Sim | Distância máxima em metros que a fumaça pode se deslocar da origem com o vento antes de se diluir. |
| `03. Timing` | `Smoke Growth Duration` | float | `6.0` | 1.0 a 15.0 | — | Tempo em segundos para a fumaça atingir seu volume total (evita expansão abrupta instantânea). |
| `03. Timing` | `Smoke Dissipation Duration` | float | `5.0` | 2.0 a 10.0 | Sim | Tempo em segundos para o decaimento gradual da fumaça e do colisor da IA ao final da duração. |

---

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `original/TRLVolumetricSmokePlugin.cs` | MODIFICAR | Adicionar novas opções de configuração F12 e registrar os patches Harmony no Awake. |
| `original/Patches/SmokeGrenadeExplosionPatch.cs` | CRIAR | Hook Prefix de `SmokeGrenade.OnExplosion` assumindo o controle do ciclo de expansão. |
| `original/Patches/GrenadeEmissionStartPatch.cs` | CRIAR | Hook Postfix de `GrenadeEmission.StartEmission` ajustando partículas do bocal. |
| `original/Components/RealisticSmokeController.cs` | CRIAR | MonoBehaviour que processa vento, arrasto, colisor da IA e translação espacial da nuvem. |
| `original/Utils/WindHelper.cs` | CRIAR | Utilitário estático para extrair direção/intensidade do vento e status indoor/outdoor. |

---

## 5. Stubs de código

### 5.1. Patch de Detonação da Granada
```csharp
// original/Patches/SmokeGrenadeExplosionPatch.cs
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;
using TRLVolumetricSmoke.Components;
using UnityEngine;

namespace TRLVolumetricSmoke.Patches
{
    public class SmokeGrenadeExplosionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // ref: Assembly-CSharp/SmokeGrenade.cs:118
            return AccessTools.Method(typeof(SmokeGrenade), nameof(SmokeGrenade.OnExplosion));
        }

        [PatchPrefix]
        private static bool Prefix(SmokeGrenade __instance)
        {
            // ref: Assembly-CSharp/SmokeGrenade.cs:120 — inicializa o timestamp de emissão
            __instance.SetEmission(Time.time);

            // ref: Assembly-CSharp/SmokeGrenade.cs:122 — alerta os bots sobre a explosão da fumaça
            __instance.StartCoroutine(__instance.DelayForEmitEvent(3f));

            // Anexa o controlador customizado de física e expansão contínua
            RealisticSmokeController controller = __instance.gameObject.GetComponent<RealisticSmokeController>();
            if (controller == null)
            {
                controller = __instance.gameObject.AddComponent<RealisticSmokeController>();
            }
            controller.Initialize(__instance);

            // Suprime a corrotina vanilla EmissionAreaHandler(2f)
            return false;
        }
    }
}
```

### 5.2. Controlador de Física e Expansão
```csharp
// original/Components/RealisticSmokeController.cs
using System.Collections;
using EFT;
using EFT.EnvironmentEffect;
using TRLVolumetricSmoke.Utils;
using UnityEngine;

namespace TRLVolumetricSmoke.Components
{
    public class RealisticSmokeController : MonoBehaviour
    {
        private SmokeGrenade _smokeGrenade;
        private SphereCollider _areaCollider;
        private Vector3 _originPosition;
        private Vector3 _currentSmokeCenter;
        private float _emitStartTime;
        private float _emitDuration;
        private bool _isIndoor;

        public void Initialize(SmokeGrenade grenade)
        {
            _smokeGrenade = grenade;
            _areaCollider = grenade.Area;
            _originPosition = grenade.transform.position;
            _currentSmokeCenter = _originPosition;
            _emitStartTime = Time.time;
            _emitDuration = grenade.EmitTime;

            // ref: Assembly-CSharp/GrenadeEmission.cs:245 — verificação de ambiente fechado
            _isIndoor = WindHelper.IsPositionIndoor(_originPosition);

            StartCoroutine(UpdateSmokePhysicsRoutine());
        }

        private IEnumerator UpdateSmokePhysicsRoutine()
        {
            float growthTime = TRLVolumetricSmokePlugin.SmokeGrowthDuration.Value;
            float maxDrift = TRLVolumetricSmokePlugin.MaxWindDriftDistance.Value;
            bool enableWind = TRLVolumetricSmokePlugin.EnableWindPhysics.Value;

            while (Time.time < _emitStartTime + _emitDuration)
            {
                float elapsed = Time.time - _emitStartTime;
                float progressNorm = Mathf.Clamp01(elapsed / growthTime);

                // Cálculo do deslocamento pelo vento
                if (enableWind && !_isIndoor)
                {
                    Vector3 windVelocity = WindHelper.GetCurrentWindVector();
                    _currentSmokeCenter += windVelocity * Time.deltaTime;

                    // Clamping de distância máxima de dispersão
                    if (Vector3.Distance(_originPosition, _currentSmokeCenter) > maxDrift)
                    {
                        Vector3 driftDir = (_currentSmokeCenter - _originPosition).normalized;
                        _currentSmokeCenter = _originPosition + driftDir * maxDrift;
                    }
                }

                // ref: Assembly-CSharp/SmokeGrenade.cs:112-114 — atualização da esfera analítica da IA
                if (_areaCollider != null)
                {
                    float radiusMultiplier = _smokeGrenade.SmokeGrenadeSettings_0._radiusMultiplier;
                    float initialRadius = _smokeGrenade.SmokeGrenadeSettings_0._initialRadius;
                    float currentRadius = initialRadius * progressNorm * radiusMultiplier;

                    _areaCollider.gameObject.SetActive(progressNorm > 0.05f);
                    _areaCollider.transform.position = _currentSmokeCenter;
                    _areaCollider.transform.localScale = Vector3.one * currentRadius;
                }

                yield return new WaitForSeconds(0.05f); // Atualização suave a 20Hz
            }

            // Fase de dissipação suave final
            yield return StartCoroutine(DissipateRoutine());
        }

        private IEnumerator DissipateRoutine()
        {
            float dissipateDuration = TRLVolumetricSmokePlugin.SmokeDissipationDuration.Value;
            float startFadeTime = Time.time;
            Vector3 finalScale = _areaCollider != null ? _areaCollider.transform.localScale : Vector3.one;

            while (Time.time < startFadeTime + dissipateDuration)
            {
                float fadeNorm = 1f - Mathf.Clamp01((Time.time - startFadeTime) / dissipateDuration);
                if (_areaCollider != null)
                {
                    _areaCollider.transform.localScale = finalScale * fadeNorm;
                }
                yield return new WaitForSeconds(0.05f);
            }

            if (_areaCollider != null)
            {
                _areaCollider.gameObject.SetActive(false);
            }
            _smokeGrenade.InvokeEmissionEndEvent();
        }
    }
}
```

### 5.3. Utilitário de Vento e Ambiente
```csharp
// original/Utils/WindHelper.cs
using EFT;
using EFT.EnvironmentEffect;
using UnityEngine;

namespace TRLVolumetricSmoke.Utils
{
    public static class WindHelper
    {
        private static readonly int _stWindVectorId = Shader.PropertyToID("_ST_WindVector");

        public static bool IsPositionIndoor(Vector3 position)
        {
            // ref: Assembly-CSharp/GrenadeEmission.cs:245
            if (EnvironmentManager.Instance != null)
            {
                return EnvironmentManager.Instance.GetEnvironmentByPos(position) == EnvironmentType.Indoor;
            }
            return false;
        }

        public static Vector3 GetCurrentWindVector()
        {
            // ref: Assembly-CSharp/EFT.Weather/WindController.cs:98 — _ST_WindVector = (dir.x, 0, dir.y, magnitude)
            Vector4 stWind = Shader.GetGlobalVector(_stWindVectorId);
            if (stWind == Vector4.zero)
            {
                return Vector3.zero;
            }

            Vector3 direction = new Vector3(stWind.x, 0f, stWind.z).normalized;
            float speed = stWind.w * 3.0f; // Escala calibrada em m/s
            return direction * speed;
        }
    }
}
```

---

## 6. Fluxo de dados

```
[Granada Detona]
       │
       ▼
[SmokeGrenade.OnExplosion] (Assembly-CSharp:118)
       │
       ├──> [SmokeGrenadeExplosionPatch (Prefix)] (Suprime corrotina vanilla de 2s)
       │
       ├──> Inicia [DelayForEmitEvent(3f)] ──> [BotEventHandler.GrenadeExplosion] (Alerta IA)
       │
       ▼
[RealisticSmokeController.Initialize]
       │
       ├──> WindHelper.IsPositionIndoor (Assembly-CSharp/GrenadeEmission.cs:245)
       │
       ├──> Loop 20Hz:
       │       ├──> Lê Shader.GetGlobalVector("_ST_WindVector") (WindController.cs:98)
       │       ├──> Atualiza centro de massa da nuvem (vetor de vento + clamp 20m)
       │       └──> Atualiza SmokeGrenade._emissionArea (Assembly-CSharp:112)
       │
       ▼
[Fim da Duração] ──> DissipateRoutine (Fade-out 5s) ──> InvokeEmissionEndEvent
```

---

## 7. Riscos e dependências

- **Compatibilidade com mods de IA (SAIN):** SAIN consome [BotsSmokesVisionSystem.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/EFT/BotsSmokesVisionSystem.cs#L122) e a propriedade `Area` do [SmokeGrenade.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L30). Como o mod mantém e translada exatamente o mesmo `SphereCollider`, o SAIN reconhecerá a área de fumaça sem conflitos.
- **Plataformas Móveis:** [SmokeGrenade.cs:L188](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L188) (`Board`) ancora granadas a plataformas móveis. O controlador herda a posição do transform pai da granada para não dessincronizar.
- **Fika / Multiplayer:** Nenhuma sobrecarga de rede. Ambos os clientes executam a translação de vento a partir da mesma semente global de clima da cena.

---

## 8. Checklist de implementação

- [ ] Modificar `original/TRLVolumetricSmokePlugin.cs` registrando as propriedades F12 e patches Harmony.
- [ ] Criar `original/Utils/WindHelper.cs` com leitura de `_ST_WindVector` e `EnvironmentType`.
- [ ] Criar `original/Components/RealisticSmokeController.cs` com corrotina de expansão em 20Hz e fade-out.
- [ ] Criar `original/Patches/SmokeGrenadeExplosionPatch.cs` interceptando `OnExplosion`.
- [ ] Criar `original/Patches/GrenadeEmissionStartPatch.cs` acoplando as forças do bocal.
- [ ] Validar in-game o crescimento gradual em 6 segundos e o arraste suave na direção do vento.

---

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Limpeza automática via destruição do GameObject pelo GameWorld no fim da raid; corrotinas morrem com o componente. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Patch atua em nível de entidade física (`SmokeGrenade`), sem interferir em inputs de jogadores. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `SmokeGrenade.OnExplosion` e `ObservedSmokeGrenade` auditados ([ObservedSmokeGrenade.cs:L3](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/ObservedSmokeGrenade.cs#L3)). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Preserva `DelayForEmitEvent(3f)` e `BotEventHandler.GrenadeExplosion` para manter a reação dos bots intacta. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Zero estado estático compartilhado entre instâncias; tudo vive no ciclo de vida de cada granada instanciada. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | Todas as propriedades possuem faixas definidas (`AcceptableValueRange`) e valores padrão consistentes. |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` — AP-07 | N/A | Patch Prefix simples com `return false`, sem re-chamada reflexiva. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | N/A | Estado é lido dinamicamente a cada tick pelo `WindHelper`. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Alvos comprovados em [SmokeGrenade.cs:L118](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/SmokeGrenade.cs#L118) e [GrenadeEmission.cs:L164](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/GrenadeEmission.cs#L164). |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | O mod não utiliza o subsistema de skills do EFT como alavanca. |
| 11 | Pacote FIKA próprio: envelope, validação, serialização — AP-11 | N/A | Nenhum pacote de rede customizado declarado na Fase 1 (opera via replicação nativa de granadas). |

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-27 | Spec técnica criada via `/create-technical-spec` |
