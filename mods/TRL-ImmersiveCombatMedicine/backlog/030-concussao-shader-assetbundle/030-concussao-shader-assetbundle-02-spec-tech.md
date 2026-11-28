# 030 — Concussão com shader próprio (AssetBundle) · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [030-concussao-shader-assetbundle-01-spec.md](030-concussao-shader-assetbundle-01-spec.md)
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/), o log real do jogo do usuário e o código do próprio mod (`modded-V5`, v1.17.1). **Protótipo:** todas as decisões são provisórias até o teste em jogo (decisão do usuário). Itens `[fonte externa]` vêm do comportamento documentado do Unity (Built-in pipeline) e **não** do dump do EFT.

## 0. Evidência que sustenta as decisões

| Fato | Evidência |
|---|---|
| O jogo roda **Unity 2022.3.43f1**; o projeto Unity do usuário (criado pelo Hub) é o mesmo | `E:\Tarkov Red Line\EscapeFromTarkov_Data\globalgamemanagers` (`2022.3.43f1`); `LogOutput.log` (sessão 2026-11-11): `Running under Unity v2022.3.43.8735101`; `Player.log`: `Initialize engine version: 2022.3.43f1`; `unity-shader-project/My project/ProjectSettings/ProjectVersion.txt` (`2022.3.43f1`); [SDK ProjectVersion.txt](../../../../references/EscapeFromTushonka-SDK/ProjectSettings/ProjectVersion.txt) |
| O projeto Unity já inclui o módulo de AssetBundle (necessário para `BuildPipeline`) | `unity-shader-project/My project/Packages/manifest.json` (`com.unity.modules.assetbundle`) |
| O repo já carrega AssetBundle em outro mod (padrão de carga) | [LaddersLoader.cs:61](../../../Climbable%20Ladders/modded/ladders.bep/LaddersLoader.cs#L61) (`AssetBundle.LoadFromFile`) |
| **A leitura da imagem viva funciona** com `CommandBuffer` em `CameraEvent.BeforeImageEffects` e fonte `CurrentActive`; **`AfterImageEffects` não mostrou nada** | teste do usuário no 029: `LogOutput.log` (sessão 2026-11-11): linhas `[Concussao] resumo (fim): fotos=106 … imagens-alocadas=0`, sem erro + relato "mudei pra before image effects e ele apareceu" |
| O HUD do EFT é Canvas `ScreenSpaceOverlay` (ordem 0–1) e portanto é desenhado **depois** de qualquer efeito de câmera — o efeito não o atinge | `LogOutput.log` (sessão 2026-11-11): `[Concussao] canvas ativos: ICM_ConcussionGhost(ScreenSpaceOverlay,-100) … Canvas(ScreenSpaceOverlay,1) Preloader UI(ScreenSpaceOverlay,100) Common UI(ScreenSpaceOverlay,0) Game Scene(ScreenSpaceOverlay,1)` |
| O custo do protótipo 029 foi desprezível; sem erros | `LogOutput.log` (sessão 2026-11-11): `[Concussao] resumo (fim): fotos=106 … fps-durante=58.4 fps-antes=60 imagens-alocadas=0` |
| Efeitos de imagem do próprio jogo (`DeathFade`, `FastBlur`) são `OnRenderImage` na câmera principal (rodam **depois** de `BeforeImageEffects`) | [DeathFade.cs:115-143](../../../../references/eft-decompiled/Assembly-CSharp/DeathFade.cs#L115); [FastBlur.cs:117-128](../../../../references/eft-decompiled/Assembly-CSharp/FastBlur.cs#L117); `CameraEvent.BeforeImageEffects` precede os `OnRenderImage` `[fonte externa]` |
| O jogo roda **Direct3D 11.0 [level 11.1]** (GPU do usuário: RX 6800 XT) | `Player.log` (2026-11-11): `Direct3D: Version: Direct3D 11.0 [level 11.1]` |
| O jogo do usuário usa **DLSS/FSR** (render ~67 % + upscaler) | `Player.log` (2026-11-11): `[Debug  :ZoneDebugComponent] DLSS or FSR is enabled, scale screen offsets by 1.499707` |
| O mod **SPT-Dynamic-External-Resolution** troca supersampling/DLSS/FSR da câmera ao **entrar/sair da mira com luneta** (reinicia o upscaler — relato do usuário: **piscada preta**) | [DynamicExternalResolutionPatches.cs:200-241,243-326](../../../SPT-Dynamic-External-Resolution/modded/DynamicExternalResolutionPatches.cs) (`SSAAImpl.Switch`, `SetAntiAliasing`, `SetFSR2/3` em `OpticSight.OnEnable/OnDisable` e `ChangeAimingMode`) |
| As flags de upscaler existem no dump | [GraphicsSettingsClass.cs:206-210](../../../../references/eft-decompiled/Assembly-CSharp/GraphicsSettingsClass.cs#L206) (`DLSSEnabled`, `FSR2Enabled`, `FSR3Enabled`); acesso via `SharedGameSettingsClass.Graphics` ([SharedGameSettingsClass.cs:163](../../../../references/eft-decompiled/Assembly-CSharp/SharedGameSettingsClass.cs#L163)) → campo `Settings` (como no mod acima, `:62-101`) |
| A câmera do jogador é `CameraClass.Instance.Camera` | [CameraClass.cs:197,322](../../../../references/eft-decompiled/Assembly-CSharp/CameraClass.cs#L197) |
| Hook de início de raid do ICM e pasta do plugin já existem | `Plugin.cs:634-644` (`OnRaidStartCleanup` → `TraumaState.ResetAll()`); `Plugin.cs:383-384` (`pluginPath = GetDirectoryName(Info.Location)`) |
| O `.csproj` do ICM **não** referencia `UnityEngine.AssetBundleModule`, mas a DLL está em `References/` | `modded-V5/TRL-ImmersiveCombatMedicine.csproj` (sem a referência); `modded-V5/References/UnityEngine.AssetBundleModule.dll` |

## 1. Estratégia

Três peças:

1. **Shader (no projeto Unity) → bundle.** Um shader de tela cheia (`Hidden/ICM/Concussion`, Built-in, uma passada, **sem variantes**, `#pragma target 3.0`) lê a imagem viva e aplica, nesta ordem: zoom centrado → ondulação por seno → **visão dupla simétrica** (duas leituras em `+o/2` e `−o/2`, misturadas) → separação cromática radial → dessaturação → vinheta. Todos os parâmetros chegam **já multiplicados** por intensidade e envelope, calculados na CPU; o shader não conhece tempo nem intensidade. Um script de editor (`ICM → Build Shader Bundle`) gera `icm_concussion.bundle` (LZ4, Windows 64, **só Direct3D 11**) em `mods/TRL-ImmersiveCombatMedicine/builds/shaders/`. O mesmo método aceita execução por linha de comando (`-batchmode`) para validar a compilação do shader sem abrir a interface.
2. **Carregador (`ConcussionShaderBundle`).** Carrega o bundle **uma vez por sessão**, no início da primeira raid (`OnRaidStartCleanup`) ou, se ainda não carregado, na primeira ativação; extrai o `Shader`, confere `isSupported` e chama `bundle.Unload(false)` (libera o arquivo — ele pode ser trocado com o jogo aberto — e mantém o shader carregado). Estados `NotTried/Loaded/Failed`; falha gera **um** aviso por sessão e o efeito segue só com o balanço de câmera.
3. **Visão (`ConcussionShaderView`) no lugar do `ConcussionGhostView`.** Enquanto o efeito está ativo, um `CommandBuffer` **persistente** anexado à câmera principal em `CameraEvent.BeforeImageEffects` faz `Blit(CurrentActive → temporária)` e `Blit(temporária → CurrentActive, material)`; os parâmetros mudam por `Material.SetFloat/SetVector` a cada quadro (sem reconstruir o buffer). Ao encerrar (ou desligar todas as camadas), o buffer é removido, liberado e o material destruído: **custo zero fora do efeito**. O `ConcussionPrototype` mantém tecla, envelope, balanço, guardas, medição e `ResetAll`; só troca o "Ghost" pela nova visão e ganha o multiplicador em mira para o visual.

**Zoom automático (sem borda).** O deslocamento máximo de amostragem em UV é `D = 0,5·|o|max + A_onda + 0,71·k_chroma`. A imagem é ampliada por `zoom = 1 / (1 − 2D)` (com `D` limitado a 0,2), de modo que toda amostra cai dentro de `[0,1]`: nunca há borda, faixa preta nem pixel esticado. O `zoom` é recalculado todo quadro a partir dos valores **atuais** (cresce suavemente com o envelope) e registrado no log ao ligar.

**Visão dupla "sem atraso".** As duas imagens vêm **do mesmo quadro**, deslocadas por `±o/2`; o deslocamento depende só da oscilação (função do tempo), nunca da velocidade do giro — a propriedade que as fotos do 029 não tinham.

*Descartado:* `OnRenderImage` próprio (exigiria replicar o padrão `SSAAPropagator` cujo tipo não está no dump — fica como plano B); manter as fotos e só aplicar zoom (continuaria atrasado e sem cor casada); shader compilado em tempo de execução (o player não compila shader de fonte).

## 2. Pontos de patch

Nenhum patch **novo** em método do EFT. O balanço continua no Postfix de `Player.Look` do item 029 (sem alteração).

| Alvo | Tipo | Motivo |
|---|---|---|
| [`CameraClass.cs:322`](../../../../references/eft-decompiled/Assembly-CSharp/CameraClass.cs#L322) `Camera` | **Leitura** | Câmera onde o `CommandBuffer` é anexado |
| [`Plugin.cs OnRaidStartCleanup`](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs) (`:634`) | **Edição direta** | Pré-carrega o bundle no início da raid |
| [`Plugin.cs Awake`](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs) (`:383`) | **Edição direta** | Guarda `PluginDir`; config da seção 14 trocada; `ConcussionPrototype.Init()` |

**AP-03:** sem alvo virtual novo; o único Harmony patch do item (`Player.Look`, 029) já teve overrides auditados (só `GClass279.Look()` sem argumentos).

## 3. Novas propriedades F12 (BepInEx)

Seção existente **`14. Concussão (Protótipo)`**. **Removidas** (10): `Ghost Vision Enabled`, `Ghost Photos Per Second`, `Ghost Resolution Divisor`, `Ghost Copies`, `Ghost Max Alpha`, `Ghost World Anchored`, `Ghost Fade On Fast Turn`, `Ghost Extra Rate On Fast Turn`, `Capture Point`, `Ghost Flip Vertical` (valores antigos no `.cfg` ficam órfãos e são ignorados pelo BepInEx, sem erro). **Mantidas** (11): `Test Key Enabled`, `Test Key`, `Test Duration Seconds`, `Intensity`, `Camera Sway Enabled`, `Sway Pitch/Yaw/Roll Degrees`, `Ramp In/Out Seconds`, `ADS Multiplier` (agora vale para o efeito inteiro).

**Novas** (12):

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `14. Concussão (Protótipo)` | `Double Vision Enabled` | bool | `true` | — | — | Liga a visão dupla (a imagem aparece duplicada e oscilando). |
| `14. Concussão (Protótipo)` | `Double Vision Distance` | float | `0.5` | 0–1 | — | Distância entre as duas imagens. 0 = sem duplicação. |
| `14. Concussão (Protótipo)` | `Oscillation Speed` | float | `0.5` | 0–1 | — | Velocidade da oscilação da visão dupla e da ondulação (0 = 0,2 ciclo por segundo; 1 = 2 ciclos por segundo, o limite de conforto). |
| `14. Concussão (Protótipo)` | `Edge Zoom Enabled` | bool | `true` | — | — | Amplia a imagem o suficiente para nunca aparecer borda ou área vazia. Desligado = só para comparação. |
| `14. Concussão (Protótipo)` | `Wave Strength` | float | `0.4` | 0–1 | — | Intensidade da ondulação da imagem (efeito de tontura). 0 = sem ondulação. |
| `14. Concussão (Protótipo)` | `Vignette Strength` | float | `0.5` | 0–1 | — | Escurecimento das bordas da tela. 0 = sem vinheta. |
| `14. Concussão (Protótipo)` | `Desaturation Strength` | float | `0.4` | 0–1 | — | Perda de cor da imagem. 0 = cor normal. |
| `14. Concussão (Protótipo)` | `Chromatic Strength` | float | `0.3` | 0–1 | — | Leve separação das cores, mais forte nas bordas. 0 = sem separação. |
| `14. Concussão (Protótipo)` | `Quality` | enum | `High` | `High` \| `Low` | **sim** | Qualidade do efeito. Baixa usa menos leituras da imagem por pixel (mais leve, menos suave). |
| `14. Concussão (Protótipo)` | `Apply Point` | enum | `BeforeImageEffects` | `BeforeImageEffects` \| `AfterImageEffects` | **sim** | Ferramenta de teste: em que ponto da renderização o efeito é aplicado. Só mude se o efeito não aparecer. Vale na próxima vez que o efeito for ligado. |
| `14. Concussão (Protótipo)` | `Pause On Render Change` | bool | `true` | — | **sim** | Guarda de segurança: suspende por 0,6 s a camada visual quando a mira (ADS) muda ou quando a resolução/alvo de renderização muda (ex.: mods de resolução dinâmica com DLSS/FSR), para evitar piscadas pretas. O balanço de câmera continua. |
| `14. Concussão (Protótipo)` | `Disable With Upscaler` | bool | `false` | — | **sim** | Desliga só a camada visual (o balanço de câmera continua) quando DLSS ou FSR estão ligados. Use se notar piscadas ou rastros com upscaler. |

> `Pause On Render Change` e `Disable With Upscaler` também são **válvulas de segurança** acrescentadas pela spec técnica (guarda de transição — §1/§10, PA-01-04): a primeira vem ligada; a segunda desligada, só para quem notar problema com upscaler.
>
> `Apply Point` é uma **válvula de segurança de teste** acrescentada pela spec técnica (não está na tabela funcional): o `AfterImageEffects` não mostrou nada no 029, mas `BeforeImageEffects` **escrevendo de volta** ainda não foi testado.

**Semântica (AP-05):** estado neutro = sem efeito (`Intensity = 0`, todas as camadas em 0/desligadas). Os valores visuais e `Intensity`/`ADS Multiplier` são lidos **ao vivo**, mas por **cache atualizado pelo evento `SettingChanged`** (o `Tick` não lê `ConfigEntry` por quadro); `Duration`, `Ramp*` e `Apply Point` são lidos na entrada/saída; `Quality` vale ao vivo.

**Mapeamento (valor 1,0):** distância máxima de visão dupla `0,04` UV (4 % da largura/altura); amplitude de onda `0,006` UV; `k_chroma` `0,012`; vinheta escurece até `0,9`; dessaturação até `0,85`; frequência de oscilação `lerp(0,2; 2,0; speed)` ciclos/s.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `unity-shader-project/My project/Assets/ICM/Shaders/ICM_Concussion.shader` | CRIAR | Shader `Hidden/ICM/Concussion` |
| `unity-shader-project/My project/Assets/ICM/Editor/BuildIcmBundle.cs` | CRIAR | Menu `ICM → Build Shader Bundle` + método de linha de comando; trava D3D11/Windows 64 |
| `unity-shader-project/LEIA-ME.md` | CRIAR | **Guia passo a passo para iniciantes** (português) |
| `unity-shader-project/.gitignore` | CRIAR | Ignora `Library`, `Temp`, `Logs`, `UserSettings`, `obj`, `*.csproj`, `*.sln` |
| `modded-V5/Patches/Trauma/ConcussionShaderBundle.cs` | CRIAR | Carga única do bundle, estados, aviso único |
| `modded-V5/Patches/Trauma/ConcussionShaderView.cs` | CRIAR | `CommandBuffer` persistente + material + parâmetros por quadro + zoom |
| `modded-V5/Patches/Trauma/ConcussionVisualCfg.cs` | CRIAR | Cache dos valores visuais via `SettingChanged` (+ enums `ECapturePoint`, `EConcussionQuality`) |
| `modded-V5/Patches/Trauma/ConcussionGhostView.cs` | **REMOVER** | Sistema de fotos do 029 |
| `modded-V5/Patches/Trauma/ConcussionPrototype.cs` | MODIFICAR | Troca `Ghost` por `ConcussionShaderView`; ADS no visual; resumo de log sem métricas de foto |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | Remove 10 `ConfigEntry`, adiciona 10; `PluginDir`; pré-carga no `OnRaidStartCleanup`; bump de versão |
| `modded-V5/TRL-ImmersiveCombatMedicine.csproj` | MODIFICAR | `<Version>` (minor) e referência a `UnityEngine.AssetBundleModule` |
| `PROPRIEDADES.md` | MODIFICAR | Seção 14 atualizada (23 entradas) |

## 5. Stubs de código

```hlsl
// unity-shader-project/My project/Assets/ICM/Shaders/ICM_Concussion.shader
Shader "Hidden/ICM/Concussion"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _Offset;      // deslocamento total da visão dupla, em UV (as duas cópias ficam em ±_Offset/2)
            float  _DoubleMix;   // peso da 2ª cópia (0 = sem duplicação; 0,5 = mistura igual)
            float  _Wave;        // amplitude da ondulação em UV
            float  _WavePhase;   // fase da ondulação (radianos)
            float  _Chroma;      // k da separação cromática (UV por unidade de distância ao centro)
            float  _Desat;       // 0..1
            float  _Vignette;    // 0..1
            float  _Zoom;        // >= 1 (calculado na CPU para nunca sair da imagem)
            float  _Quality;     // 1 = alta (3 leituras por cópia), 0 = baixa (1 leitura por cópia)

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f     { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            float4 sampleCopy(float2 uv, float2 off, float2 ca)
            {
                float4 col = tex2D(_MainTex, uv + off);              // leitura central (qualidade baixa usa só esta)
                if (_Quality > 0.5)                                  // alta: canais R e B deslocados (separação cromática)
                {
                    col.r = tex2D(_MainTex, uv + off + ca).r;
                    col.b = tex2D(_MainTex, uv + off - ca).b;
                }
                return col;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 c  = i.uv - 0.5;
                float2 uv = c / _Zoom + 0.5;                                    // zoom centrado
                float2 wv = float2(sin(uv.y * 9.0 + _WavePhase),
                                   sin(uv.x * 7.0 + _WavePhase * 1.3)) * _Wave; // ondulação
                float2 b  = uv + wv;
                float2 ca = c * _Chroma;                                        // separação maior nas bordas
                float2 o  = _Offset * 0.5;

                float4 a1  = sampleCopy(b, +o, ca);
                float3 col = a1.rgb;
                float alpha = a1.a;                                             // preserva o alpha da imagem (passes seguintes do jogo)
                if (_DoubleMix > 0.0001)                                        // 2ª cópia só quando há visão dupla
                    col = lerp(col, sampleCopy(b, -o, ca).rgb, _DoubleMix);

                float l = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(col, l.xxx, _Desat);                                 // perda de cor

                float r = length(c) * 1.41421356;
                col *= 1.0 - _Vignette * smoothstep(0.35, 1.0, r);              // vinheta

                return float4(col, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
```

```csharp
// unity-shader-project/My project/Assets/ICM/Editor/BuildIcmBundle.cs   (pasta "Editor" => só compila no editor)
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ICM.EditorTools
{
    public static class BuildIcmBundle
    {
        private const string BundleName = "icm_concussion.bundle";
        private const string ShaderPath = "Assets/ICM/Shaders/ICM_Concussion.shader";

        [MenuItem("ICM/Build Shader Bundle")]
        public static void Build() => Run(interactive: true);

        // Linha de comando (editor FECHADO):
        //   Unity.exe -batchmode -nographics -quit -projectPath "<pasta do projeto>" -executeMethod ICM.EditorTools.BuildIcmBundle.BuildBatch -logFile -
        public static void BuildBatch()
        {
            try { Run(interactive: false); }
            catch (Exception ex) { Debug.LogError("[ICM] " + ex); EditorApplication.Exit(1); }
        }

        private static void Run(bool interactive)
        {
            // Application.dataPath = .../unity-shader-project/My project/Assets  →  ../../.. = pasta do mod ICM
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../builds/shaders"));
            Directory.CreateDirectory(outDir);

            // o EFT roda em Direct3D 11: compila o shader só para ele (menos variantes, bundle menor)
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });

            AssetDatabase.ImportAsset(ShaderPath, ImportAssetOptions.ForceUpdate);
            if (AssetImporter.GetAtPath(ShaderPath) == null)
                throw new FileNotFoundException("Shader não encontrado: " + ShaderPath);

            var build = new AssetBundleBuild { assetBundleName = BundleName, assetNames = new[] { ShaderPath } };
            var manifest = BuildPipeline.BuildAssetBundles(
                outDir, new[] { build },
                BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
                BuildTarget.StandaloneWindows64);
            if (manifest == null) throw new Exception("BuildAssetBundles devolveu null — veja os erros de shader no Console.");

            string file = Path.Combine(outDir, BundleName);
            if (!File.Exists(file) || new FileInfo(file).Length == 0) throw new Exception("Bundle não foi gerado: " + file);
            Debug.Log("[ICM] Bundle gerado: " + file + " (" + new FileInfo(file).Length / 1024 + " KB)");
            if (interactive)
            {
                EditorUtility.RevealInFinder(file);   // (no Windows abre o Explorer; 'RevealInFolder' NÃO existe — erro CS0117 visto no Console)
                EditorUtility.DisplayDialog("ICM", "Bundle gerado em:\n" + file + "\n\nCopie SÓ o arquivo icm_concussion.bundle para a pasta do plugin.", "OK");
            }
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionVisualCfg.cs
using BepInEx.Configuration;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    public enum ECapturePoint { BeforeImageEffects = 0, AfterImageEffects = 1 }  // reaproveitado como "Apply Point"
    public enum EConcussionQuality { High = 0, Low = 1 }

    /// <summary>Item 030 — cache dos valores visuais. Atualizado só pelo SettingChanged (o Tick não lê ConfigEntry por quadro).</summary>
    internal static class ConcussionVisualCfg
    {
        internal static bool DoubleVision, EdgeZoom, LowQuality;
        internal static float Distance, Speed, Wave, Vignette, Desat, Chroma, Intensity, AdsMul;
        internal static bool Wanted;   // há camada visual > 0 e intensidade > 0
        internal static bool PauseOnRenderChange, DisableWithUpscaler;
        internal static bool UpscalerOn;                                   // lido no início de cada efeito (RefreshUpscaler)
        internal static bool BlockedByUpscaler => DisableWithUpscaler && UpscalerOn;

        /// <summary>PA-01-04: DLSS/FSR ligados? Mesmo caminho do SPT-Dynamic-External-Resolution (SharedGameSettingsClass.Graphics → Settings),
        /// flags tipadas em GraphicsSettingsClass.cs:206-210. Qualquer falha = false (desconhecido não bloqueia).</summary>
        internal static void RefreshUpscaler()
        {
            UpscalerOn = false;
            try
            {
                var sgs = Comfort.Common.Singleton<SharedGameSettingsClass>.Instance;
                object gfx = sgs != null ? HarmonyLib.AccessTools.Field(typeof(SharedGameSettingsClass), "Graphics")?.GetValue(sgs) : null;
                object st = gfx != null ? HarmonyLib.AccessTools.Field(gfx.GetType(), "Settings")?.GetValue(gfx) : null;
                if (st is GraphicsSettingsClass g) UpscalerOn = g.DLSSEnabled || g.FSR2Enabled || g.FSR3Enabled;
            }
            catch { UpscalerOn = false; }
        }

        internal static void Init()
        {
            foreach (var e in new ConfigEntryBase[] {
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionEnabled, TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionDistance,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionOscillationSpeed, TRLImmersiveCombatMedicinePlugin.ConfigConcussionEdgeZoom,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionWave, TRLImmersiveCombatMedicinePlugin.ConfigConcussionVignette,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionDesaturation, TRLImmersiveCombatMedicinePlugin.ConfigConcussionChromatic,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionQuality, TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionPauseOnRenderChange, TRLImmersiveCombatMedicinePlugin.ConfigConcussionDisableWithUpscaler,
                TRLImmersiveCombatMedicinePlugin.ConfigConcussionAdsMultiplier })
                e.SettingChanged += (s, a) => Refresh();            // inscrição ÚNICA no Awake (plugin vive a sessão)
            Refresh();
        }

        private static void Refresh()
        {
            DoubleVision = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionEnabled.Value;
            Distance = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDoubleVisionDistance.Value;
            Speed = TRLImmersiveCombatMedicinePlugin.ConfigConcussionOscillationSpeed.Value;
            EdgeZoom = TRLImmersiveCombatMedicinePlugin.ConfigConcussionEdgeZoom.Value;
            Wave = TRLImmersiveCombatMedicinePlugin.ConfigConcussionWave.Value;
            Vignette = TRLImmersiveCombatMedicinePlugin.ConfigConcussionVignette.Value;
            Desat = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDesaturation.Value;
            Chroma = TRLImmersiveCombatMedicinePlugin.ConfigConcussionChromatic.Value;
            LowQuality = TRLImmersiveCombatMedicinePlugin.ConfigConcussionQuality.Value == EConcussionQuality.Low;
            Intensity = TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value;
            AdsMul = TRLImmersiveCombatMedicinePlugin.ConfigConcussionAdsMultiplier.Value;
            PauseOnRenderChange = TRLImmersiveCombatMedicinePlugin.ConfigConcussionPauseOnRenderChange.Value;
            DisableWithUpscaler = TRLImmersiveCombatMedicinePlugin.ConfigConcussionDisableWithUpscaler.Value;
            Wanted = Intensity > 0f && ((DoubleVision && Distance > 0f) || Wave > 0f || Vignette > 0f || Desat > 0f || Chroma > 0f);
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionShaderBundle.cs
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 030 — carga única do bundle do shader. Estado estático da SESSÃO (o shader fica carregado; nada por raid).</summary>
    internal static class ConcussionShaderBundle
    {
        internal const string FileName = "icm_concussion.bundle";
        internal enum State { NotTried, Loaded, Failed }

        internal static State Status { get; private set; } = State.NotTried;
        internal static Shader Shader { get; private set; }

        /// <summary>Idempotente. Chamada no início da raid (preload) e, se preciso, na 1ª ativação. Um único aviso por sessão em falha.</summary>
        internal static bool EnsureLoaded()   // true = shader disponível
        {
            if (Status != State.NotTried) return Status == State.Loaded;
            var sw = Stopwatch.StartNew();
            string path = Path.Combine(TRLImmersiveCombatMedicinePlugin.PluginDir ?? "", FileName);
            try
            {
                if (!File.Exists(path)) return Fail($"bundle não encontrado em '{path}' — copie {FileName} para a pasta do plugin (o balanço de câmera continua funcionando).");
                AssetBundle bundle = AssetBundle.LoadFromFile(path);    // ref: LaddersLoader.cs:61 (mesmo padrão)
                if (bundle == null) return Fail($"não foi possível abrir '{FileName}' (provável bundle de outra versão do Unity; o jogo é 2022.3.43f1).");
                Shader[] shaders = bundle.LoadAllAssets<Shader>();
                bundle.Unload(false);                                    // libera o arquivo; o Shader já carregado continua válido
                if (shaders == null || shaders.Length == 0 || shaders[0] == null) return Fail("o bundle não contém nenhum shader.");
                if (!shaders[0].isSupported) return Fail($"o shader '{shaders[0].name}' não é suportado por esta placa de vídeo/API gráfica.");
                Shader = shaders[0];
                double loadMs = sw.Elapsed.TotalMilliseconds;
                double warmMs = WarmUp(Shader);                          // PA-01-03: cria o programa de GPU AGORA (início da raid), não na 1ª tecla
                Status = State.Loaded;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Concussao] bundle carregado: {FileName} ({new FileInfo(path).Length / 1024} KB) em {loadMs:0.#} ms (aquecimento {warmMs:0.#} ms)");
                return true;
            }
            catch (System.Exception ex) { return Fail("exceção ao carregar o bundle: " + ex.Message); }
        }

        // PA-01-03: um Blit 4x4 com o material força a criação do programa de GPU (compilação preguiçosa do driver) fora do efeito.
        private static double WarmUp(Shader sh)
        {
            var sw = Stopwatch.StartNew();
            Material m = null; RenderTexture a = null, b = null;
            try
            {
                m = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                m.SetFloat("_Zoom", 1f);
                a = RenderTexture.GetTemporary(4, 4, 0, RenderTextureFormat.DefaultHDR);
                b = RenderTexture.GetTemporary(4, 4, 0, RenderTextureFormat.DefaultHDR);
                Graphics.Blit(a, b, m);
            }
            finally
            {
                if (a != null) RenderTexture.ReleaseTemporary(a);
                if (b != null) RenderTexture.ReleaseTemporary(b);
                if (m != null) Object.Destroy(m);
            }
            return sw.Elapsed.TotalMilliseconds;
        }

        private static bool Fail(string why)
        {
            Status = State.Failed;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Concussao] camada visual indisponível: " + why);
            return false;
        }
    }
}
```
```csharp
// modded-V5/Patches/Trauma/ConcussionShaderView.cs
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>Item 030 — aplica o shader sobre a imagem viva por CommandBuffer (só enquanto o efeito está ativo e a renderização está estável).</summary>
    internal sealed class ConcussionShaderView
    {
        private const float GraceSeconds = 0.6f;    // PA-01-04: suspensão após mudança de renderização/mira
        private const float FadeInSeconds = 0.3f;   // PA-01-04: reentrada suave ao religar o buffer

        private static readonly int TmpId = Shader.PropertyToID("_ICM_ConcTmp");
        private static readonly int POffset = Shader.PropertyToID("_Offset"), PMix = Shader.PropertyToID("_DoubleMix"),
            PWave = Shader.PropertyToID("_Wave"), PPhase = Shader.PropertyToID("_WavePhase"), PChroma = Shader.PropertyToID("_Chroma"),
            PDesat = Shader.PropertyToID("_Desat"), PVig = Shader.PropertyToID("_Vignette"), PZoom = Shader.PropertyToID("_Zoom"),
            PQuality = Shader.PropertyToID("_Quality");

        private Material _mat; private CommandBuffer _cb; private Camera _cam; private CameraEvent _event;
        private bool _attached, _zoomLogged, _sigInit, _lastAds;
        private float _graceUntil, _fadeInStart;
        private float _phX, _phY, _phW;                                   // PA-01-02: fases INTEGRADAS (mudar a velocidade não dá salto)
        private int _sigPw, _sigPh, _sigTexId, _sigTexW, _sigTexH, _sigScrW, _sigScrH;

        internal bool IsActive => _mat != null;
        internal int AllocatedCount => (_mat != null ? 1 : 0) + (_cb != null ? 1 : 0) + (_attached ? 1 : 0);

        internal bool Begin()
        {
            if (IsActive) return true;
            Shader sh = ConcussionShaderBundle.Shader;
            _cam = CameraClass.Instance != null ? CameraClass.Instance.Camera : null;           // ref: CameraClass.cs:197,322
            if (sh == null || _cam == null) return false;
            _event = TRLImmersiveCombatMedicinePlugin.ConfigConcussionApplyPoint.Value == ECapturePoint.BeforeImageEffects
                ? CameraEvent.BeforeImageEffects : CameraEvent.AfterImageEffects;
            _mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            _cb = new CommandBuffer { name = "ICM_Concussion" };
            _cb.GetTemporaryRT(TmpId, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.DefaultHDR);
            _cb.Blit(BuiltinRenderTextureType.CurrentActive, TmpId);                              // 1º comando: lê a imagem (provado no 029)
            _cb.Blit(TmpId, BuiltinRenderTextureType.CameraTarget, _mat);                         // PA-01-01: escreve no alvo da CÂMERA (CurrentActive aqui seria a própria TmpId)
            _cb.ReleaseTemporaryRT(TmpId);
            _attached = false; _sigInit = false; _zoomLogged = false; _graceUntil = 0f; _phX = _phY = _phW = 0f;
            LogRenderDiagnostic();                                                                // PA-01-04
            return true;
        }

        /// <summary>k = envelope × intensidade (× multiplicador em mira). Os parâmetros chegam ao shader já escalados.</summary>
        internal void Tick(float now, float k, bool ads)
        {
            if (_mat == null) return;
            if (_cam == null) { End(); return; }                                                  // câmera destruída

            // ---- GUARDA DE TRANSIÇÃO (PA-01-04): mods como SPT-Dynamic-External-Resolution trocam supersampling/DLSS/FSR ao entrar/sair da
            // mira com luneta; durante a troca o buffer sai da câmera (nada de GetTemporaryRT contra alvos em recriação) e volta depois.
            if (ConcussionVisualCfg.PauseOnRenderChange)
            {
                bool first = !_sigInit;
                bool sigChanged = ReadSignature();                                                // 1ª chamada só memoriza (devolve false)
                if (first) _lastAds = ads;
                bool adsEdge = ads != _lastAds; _lastAds = ads;
                if (sigChanged || adsEdge)
                {
                    _graceUntil = now + GraceSeconds; Detach();
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] visual suspenso {GraceSeconds:0.#} s ({(sigChanged ? "mudança de renderização" : "mira")})");
                }
                if (now < _graceUntil) return;                                                    // suspenso: envelope e balanço (029) seguem
            }
            if (!_attached) Attach(now);

            float dt = Time.deltaTime;
            float rate = 6.2831853f * Mathf.Lerp(0.2f, 2.0f, ConcussionVisualCfg.Speed);          // rad/s (máx. 2 ciclos/s = limite de conforto)
            _phX += dt * rate; _phY += dt * rate * 0.73f;
            _phW += dt * 6.2831853f * Mathf.Lerp(0.15f, 1f, ConcussionVisualCfg.Speed);
            k *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((now - _fadeInStart) / FadeInSeconds));   // reentrada suave

            // irregular: 2 senoides por eixo, |valor| <= 1, frequências <= f
            float ox = 0.6f * Mathf.Sin(_phX) + 0.4f * Mathf.Sin(_phX * 0.61f + 1.3f);
            float oy = 0.6f * Mathf.Sin(_phY + 2.1f) + 0.4f * Mathf.Sin(_phY * 0.644f);
            float dist = ConcussionVisualCfg.DoubleVision ? 0.04f * ConcussionVisualCfg.Distance * k : 0f;
            float wave = 0.006f * ConcussionVisualCfg.Wave * k;
            float chroma = 0.012f * ConcussionVisualCfg.Chroma * k;
            float D = Mathf.Min(0.2f, 0.5f * dist + wave + 0.71f * chroma);                       // cobre TODA amostra (spec §1)
            float zoom = ConcussionVisualCfg.EdgeZoom ? 1f / (1f - 2f * D) : 1f;

            _mat.SetVector(POffset, new Vector4(ox * dist, oy * dist, 0f, 0f));
            _mat.SetFloat(PMix, dist > 0f ? 0.5f : 0f);
            _mat.SetFloat(PWave, wave);
            _mat.SetFloat(PPhase, _phW);
            _mat.SetFloat(PChroma, chroma);
            _mat.SetFloat(PDesat, 0.85f * ConcussionVisualCfg.Desat * k);
            _mat.SetFloat(PVig, 0.9f * ConcussionVisualCfg.Vignette * k);
            _mat.SetFloat(PZoom, zoom);
            _mat.SetFloat(PQuality, ConcussionVisualCfg.LowQuality ? 0f : 1f);
            if (!_zoomLogged && k > 0.05f) { _zoomLogged = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] visual aplicado zoom={zoom:0.###} (D={D:0.####})"); }
        }

        private void Attach(float now) { _cam.AddCommandBuffer(_event, _cb); _attached = true; _fadeInStart = now; }

        private void Detach()
        {
            if (_attached && _cam != null && _cb != null) { try { _cam.RemoveCommandBuffer(_event, _cb); } catch { /* câmera pode já ter sido destruída */ } }
            _attached = false;
        }

        // assinatura de renderização: tamanho da câmera, alvo (referência e tamanho) e da tela
        private bool ReadSignature()
        {
            RenderTexture tt = _cam.targetTexture;
            int pw = _cam.pixelWidth, ph = _cam.pixelHeight, tid = tt != null ? tt.GetInstanceID() : 0, tw = tt != null ? tt.width : 0, th = tt != null ? tt.height : 0;
            bool changed = _sigInit && (pw != _sigPw || ph != _sigPh || tid != _sigTexId || tw != _sigTexW || th != _sigTexH
                                        || Screen.width != _sigScrW || Screen.height != _sigScrH);
            _sigPw = pw; _sigPh = ph; _sigTexId = tid; _sigTexW = tw; _sigTexH = th; _sigScrW = Screen.width; _sigScrH = Screen.height; _sigInit = true;
            return changed;
        }

        private void LogRenderDiagnostic()
        {
            RenderTexture tt = _cam.targetTexture;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] render: camera={_cam.pixelWidth}x{_cam.pixelHeight} targetTexture={(tt != null ? tt.width + "x" + tt.height : "nulo")} " +
                $"tela={Screen.width}x{Screen.height} upscaler={(ConcussionVisualCfg.UpscalerOn ? "ligado" : "desligado")} ponto={_event} " +
                $"guarda={(ConcussionVisualCfg.PauseOnRenderChange ? "ligada" : "desligada")}");
        }

        internal void End()
        {
            Detach();
            if (_cb != null) { _cb.Release(); _cb = null; }
            if (_mat != null) { Object.Destroy(_mat); _mat = null; }
            _cam = null;
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionPrototype.cs — trechos que mudam (o resto do 029 permanece)
private static readonly ConcussionShaderView View = new ConcussionShaderView();       // substitui o `Ghost`

// Init(): remover o SettingChanged do GhostEnabled; chamar ConcussionVisualCfg.Init() (depois dos Config.Bind)
// internal static int ResidualCount => (_state != State.Off ? 1 : 0) + View.AllocatedCount;

// Tick(): onde estava o bloco do Ghost
bool ads = me.HandsController != null && me.HandsController.IsAiming;                  // ref: Player.cs:25879
float k = env * ConcussionVisualCfg.Intensity * (ads ? ConcussionVisualCfg.AdsMul : 1f);
if (ConcussionVisualCfg.Wanted && k > 0f && !ConcussionVisualCfg.BlockedByUpscaler)          // BlockedByUpscaler: 'Disable With Upscaler' (PA-01-04)
{
    if (ConcussionShaderBundle.Status == ConcussionShaderBundle.State.NotTried) ConcussionShaderBundle.EnsureLoaded();   // fallback da pré-carga
    if (ConcussionShaderBundle.Status == ConcussionShaderBundle.State.Loaded)
    {
        if (!View.IsActive) View.Begin();
        View.Tick(now, k, ads);                       // a guarda de transição (mira/renderização) vive dentro do View
    }
}
else if (View.IsActive) View.End();                                                       // desanexa o buffer e libera o material

// Start(): chamar ConcussionVisualCfg.RefreshUpscaler() (lê as flags DLSS/FSR uma vez por efeito)
// SwayAt(): o multiplicador em mira já é aplicado (029) — agora vale também para o visual (acima)
// End()/ResetAll(): View.End() no lugar de Ghost.End(); sem Ghost.ResetRaid()
// LogSummary(): remover cpu-agendar/quadro-max-na-captura/quadro-max-outros; manter fps-durante, fps-antes (n/d se 0),
//               quadro-max (maior dt durante o efeito), visual=aplicado|indisponivel, imagens-alocadas={View.AllocatedCount}
```

```csharp
// modded-V5/TRLImmersiveCombatMedicinePlugin.cs — pontos de edição
public static string PluginDir;                                                           // Awake: PluginDir = Path.GetDirectoryName(Info.Location) (antes do ImageLoader.Init)
// Awake: remover os 10 Config.Bind do Ghost/Capture Point/Flip; adicionar os 12 novos (§3, padrão ConfigDescription + AcceptableValueRange; avançados com `advanced`,
//        incluindo ConfigConcussionPauseOnRenderChange [padrão true] e ConfigConcussionDisableWithUpscaler [padrão false])
//        ... ConcussionVisualCfg.Init(); ConcussionPrototype.Init();
// OnRaidStartCleanup() (Plugin.cs:634), depois de TraumaState.ResetAll():
ConcussionShaderBundle.EnsureLoaded();                                                    // pré-carga: o carregamento não cai no meio do efeito
```

## 6. Fluxo de dados

```
BUILD (uma vez, no Unity)
 ICM_Concussion.shader ─▶ menu ICM→Build Shader Bundle (BuildIcmBundle.cs)
   └─ D3D11 · Windows 64 · LZ4 ─▶ mods/TRL-ImmersiveCombatMedicine/builds/shaders/icm_concussion.bundle
        └─ usuário copia SÓ esse arquivo ─▶ BepInEx/plugins/TRL-ImmersiveCombatMedicine/   (ao lado da DLL)

SESSÃO / RAID
 OnRaidStartCleanup (Plugin.cs:634) ─▶ ConcussionShaderBundle.EnsureLoaded()
   └─ AssetBundle.LoadFromFile ─▶ LoadAllAssets<Shader> ─▶ Unload(false) ─▶ Shader guardado (1× por sessão; 1 linha de log)

TECLA (Keypad .) ─▶ Plugin.Update ─▶ ConcussionPrototype.Tick (topo, antes dos early-returns)
   ├─ guardas: MainPlayer vivo · !IsFainted · !FikaPlayer.Downed · master ligado
   ├─ envelope (rampas) ─ k = env × Intensity × (ADS ? ADS Multiplier : 1)
   ├─▶ BALANÇO (029, inalterado): Player.Look Postfix ─▶ _headRotationVec += sway
   └─▶ VISUAL: ConcussionVisualCfg.Wanted && Shader carregado
         View.Begin: Material(sh) + CommandBuffer{ tmp = CurrentActive ; CurrentActive = shader(tmp) } @ BeforeImageEffects
         View.Tick (todo quadro): _Offset/_DoubleMix/_Wave/_Chroma/_Desat/_Vignette/_Zoom via Material.Set*  (zoom = 1/(1−2D))
         câmera ─▶ [buffer ICM] ─▶ OnRenderImage do jogo (DeathFade, FastBlur…) ─▶ HUD overlay (nítido, depois de tudo)

FIM: duração → Ending (rampa) → End(): RemoveCommandBuffer · cb.Release · Destroy(material) · LOG resumo
     desmaio/queda/morte/mod desligado/ResetAll → End(immediate) (balanço do quadro desfeito como no 029)
```

## 7. Riscos e dependências

- **Write-back no alvo da câmera (principal incerteza).** A leitura (`CurrentActive`, 1º comando) foi provada no 029; a escrita agora vai para `BuiltinRenderTextureType.CameraTarget` (PA-01-01: depois do 1º `Blit` o alvo ativo é a própria `TmpId`). **Ordem de contingência se a imagem não mudar:** (1) trocar também a leitura para `CameraTarget`; (2) `Apply Point = AfterImageEffects`; (3) **plano B** = componente `OnRenderImage` na câmera aplicando o material (padrão do `DeathFade`, `SSAAPropagator` por reflection — tipo fora do dump, **TODO confirmar** o assembly); (4) **plano C** = desenho em overlay. O log `[Concussao] visual aplicado zoom=…` confirma que a rotina de parâmetros rodou, **não** que o efeito está visível.
- **Formato do buffer temporário.** `DefaultHDR` foi o formato que funcionou no 029 para `Before…`; se a câmera for LDR a conversão é automática. **TODO confirmar** cor correta (sem escurecer/estourar) em jogo.
- **Shader precisa compilar e ser suportado.** `isSupported` é checado; falha vira "camada visual indisponível" (um aviso), nunca tela rosa. O build por linha de comando (editor fechado) valida a compilação **antes** de o usuário copiar o bundle.
- **Versão do Unity.** Bundle de outra versão não abre (`LoadFromFile` devolve null → aviso). O projeto está fixado em 2022.3.43f1; se o EFT atualizar, o guia manda conferir a versão (mesmo método usado aqui: `globalgamemanagers`) e refazer o bundle.
- **DLSS/FSR e mods de resolução dinâmica (risco real do usuário).** O jogo do usuário roda com upscaler (`DLSS or FSR is enabled … 1.499707`) e o **SPT-Dynamic-External-Resolution** reconfigura supersampling/DLSS/FSR ao entrar/sair da mira com luneta (piscada preta nesse momento, relato do usuário). Um `CommandBuffer` com `GetTemporaryRT(-1,-1)` plugado na câmera durante essa troca pode agravar a piscada ou alocar contra alvos em recriação. **Guarda de transição (§1/§10):** o `View` suspende a camada visual (buffer fora da câmera) por **0,6 s** na borda do estado ADS e quando muda a assinatura de renderização (tamanho da câmera, `targetTexture` — referência e tamanho — e tamanho da tela), e a retoma com fade-in de 0,3 s; opções avançadas `Pause On Render Change` (padrão ligada) e `Disable With Upscaler` (padrão desligada, desliga só o visual quando DLSS/FSR estão ligados). Log: `[Concussao] render: …` ao ligar e `visual suspenso …` a cada suspensão. O teste compara o efeito do ICM **ligado × desligado** nessa transição e **registra como pré-existente** qualquer piscada que também ocorra com o efeito desligado (o upscaler temporal acumula quadros — um efeito pré-upscaler pode deixar rastro: se acontecer, usar `Apply Point = After…` ou reduzir `Double Vision Distance`).
- **Primeira ativação (aquecimento).** O programa de GPU do shader é criado na primeira vez em que o material é desenhado `[fonte externa]`; por isso o carregador faz um `Blit` 4×4 com o material no início da raid (PA-01-03). O Teste 4 mede o maior quadro **na primeira ativação** e nas seguintes.
- **Mods de câmera/efeito de tela.** O efeito entra **antes** dos `OnRenderImage` do jogo e de mods; mods que também usam `CommandBuffer` no mesmo evento somam-se pela ordem de adição. **TODO confirmar** com MegaMod FSR3 (`Fsr3UpscalerImageEffect`) ativo e com NVG/térmica.
- **Ordem em relação ao balanço (029).** Independentes: o balanço mexe na rotação da câmera (antes do render); o shader age na imagem já renderizada.
- **Desempenho.** Um passe de tela cheia com 2–6 leituras por pixel só enquanto o efeito está ativo; `Quality: Low` reduz para 2 leituras. A GPU não é medível pela CPU: o número que decide é o `fps-durante × fps-antes` do resumo. O `Tick` não lê `ConfigEntry` (cache por `SettingChanged`).
- **Memória/lifecycle (AP-01).** Por raid: material, `CommandBuffer` e anexo criados no `Begin` e liberados no `End`/`ResetAll` (`AllocatedCount` entra no `TraumaPurge`). Por sessão: o `Shader` do bundle (pequeno) permanece; o arquivo é liberado por `Unload(false)`.
- **Projeto Unity aberto.** O Unity trava a pasta do projeto: **enquanto o editor está aberto, não é possível rodar o build por linha de comando**. O `/code-mod` escreve os arquivos em `Assets/ICM/` (o Unity os importa ao ganhar foco); para validar por linha de comando é preciso fechar o editor antes.
- **Arquivos gerados pelo Unity.** `BuildAssetBundles` gera também um arquivo `shaders` e `.manifest`; o guia manda copiar **apenas** `icm_concussion.bundle`.
- **`.csproj`.** Falta `UnityEngine.AssetBundleModule` (a DLL está em `References/`); adicionar.
- **Sem pacote de rede.** Efeito 100 % local.

## 8. Checklist de implementação

- [x] Criar `unity-shader-project/.gitignore`, `Assets/ICM/Shaders/ICM_Concussion.shader` e `Assets/ICM/Editor/BuildIcmBundle.cs`.
- [x] Criar `unity-shader-project/LEIA-ME.md` (guia para iniciantes, passo a passo com os nomes exatos dos menus).
- [ ] (parcial: o bundle foi gerado às 16:53, mas o shader mudou às 17:02 — **refazer** ICM → Build Shader Bundle) Validar a compilação do shader e gerar o bundle (editor fechado, linha de comando) **ou** pelo menu `ICM → Build Shader Bundle`; conferir `builds/shaders/icm_concussion.bundle` com tamanho > 0.
- [x] Criar `ConcussionVisualCfg.cs`, `ConcussionShaderBundle.cs` e `ConcussionShaderView.cs`; remover `ConcussionGhostView.cs`.
- [x] Plugin: `PluginDir`, trocar os `ConfigEntry` (−10/+12), `ConcussionVisualCfg.Init()`, pré-carga no `OnRaidStartCleanup`, bump de versão; `.csproj` (`AssetBundleModule`).
- [x] `ConcussionPrototype`: trocar `Ghost` por `View`, ADS no visual, resumo de log.
- [x] `PROPRIEDADES.md` seção 14 atualizada; `dotnet build -c Release` (0 erros/0 avisos) em `builds/V5-x.y.z`.
- [x] Aplicar na spec/código as resoluções da Review 01 (§10): `CameraTarget` no write-back, fases integradas, aquecimento do material, guarda de transição + 2 opções avançadas, shader com alpha preservado e 2ª cópia condicional; **o usuário refaz o bundle** (ICM → Build Shader Bundle) após a mudança do shader.
- [ ] Teste 1b (guarda): com DLSS/FSR ligados, entrar e sair da mira com luneta com o efeito **ligado × desligado** (e com/sem o SPT-Dynamic-External-Resolution); anotar piscadas, rastro e as linhas `[Concussao] visual suspenso`; testar `Disable With Upscaler`.
- [ ] Teste 1 (guia): alguém sem Unity gera o bundle em ≤ 15 min seguindo o `LEIA-ME.md`.
- [ ] Teste 2 (visual): visão dupla, ondulação, vinheta, dessaturação, cromática; **sem borda** em todos os extremos e em 16:9 × outra proporção; HUD nítido; giro de 180° sem a distância entre imagens crescer.
- [ ] Teste 3 (falhas): sem o bundle / bundle de outra versão / `Quality: Low` / `Apply Point: After` — sem tela rosa, **um** aviso por sessão.
- [ ] Teste 4 (desempenho): 30 s com × sem efeito (3 medições); `fps-durante × fps-antes` e `quadro-max` no resumo; tempo de carregamento do bundle ≤ 200 ms.
- [ ] Teste 5 (estado): efeito ligado ao sair da raid ×3 (`imagens-alocadas = 0`, uma única linha de carregamento do bundle); desmaio/queda/morte durante o efeito; host e client.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | §1/§7: `View.End()` por `End`/`ResetAll` (`TraumaState.ResetAll`, início e fim de raid); material, `CommandBuffer` e anexo contados em `AllocatedCount` → `TraumaPurge`; o `Shader` do bundle é estado de **sessão** deliberado (1 carga, pequeno), não por raid. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Nenhum patch novo; `Tick` usa `GameWorld.MainPlayer`; o balanço (029) mantém `IsYourPlayer`; efeito 100 % local, sem pacote. |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: nenhum alvo EFT novo; `Player.Look` já auditado no 029 (só `GClass279.Look()` sem argumentos). Nenhum tipo ofuscado citado. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Só APIs do Unity (`CommandBuffer`, `Material`, `AssetBundle`); nenhum estado do EFT alterado; efeito removido por `RemoveCommandBuffer` + `Release` + `Destroy`. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` em início e fim; morte/desmaio/queda → `End(immediate)` no `Tick`; bundle carregado 1×/sessão (idempotente); alt-F4: N/A (processo termina). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3: neutro, momento de leitura (ao vivo via cache × entrada/saída), faixas, padrões e mapeamento do valor 1,0. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | Nenhum patch re-invoca método do jogo; `EnsureLoaded` é idempotente por `Status`; `View.Begin/End` idempotentes. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `Tick` revalida jogador/estado/câmera a cada quadro; `ConcussionVisualCfg` só muda por `SettingChanged`; câmera nula → `Begin` falha sem estado preso. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas conferidas: `CameraClass.cs:197/322`, `DeathFade.cs:115-143`, `FastBlur.cs:117-128`, `Plugin.cs:383/634`, `LaddersLoader.cs:61`, `LogOutput.log`/`Player.log` (citações literais na §0). Pendentes (TODO): escrita de volta em `CurrentActive`, formato HDR, `SSAAPropagator`, MegaMod FSR3/NVG. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote; efeito exclusivamente local. |

## 10. Resoluções da Review 01 (normativas — valem sobre os stubs da §5 onde diferirem)

Aceitas pelo usuário em 2026-11-11 (provisórias, para teste); os stubs da §5 já foram atualizados no lugar.

- **PA-01-01 (write-back).** Leitura com `CurrentActive` (1º comando), **escrita com `CameraTarget`** (§5, `View.Begin`). Contingência na §7.
- **PA-01-02 (fases integradas).** `_phX/_phY/_phW += dt·rate`; mudar `Oscillation Speed` muda só a taxa (sem salto).
- **PA-01-03 (aquecimento).** `ConcussionShaderBundle.WarmUp` (Blit 4×4 com o material, no início da raid); o log traz `(aquecimento Y ms)`.
- **PA-01-04 (DLSS/FSR e mods de resolução) — ampliada pelo usuário.** Diagnóstico `[Concussao] render: …`; **guarda de transição** no `View` (suspende 0,6 s na borda do ADS e em mudança da assinatura de renderização; fade-in de 0,3 s); opções avançadas `Pause On Render Change` e `Disable With Upscaler`; `RefreshUpscaler()` por efeito (flags `GraphicsSettingsClass.cs:206-210`); matriz de teste com o SPT-Dynamic-External-Resolution (Teste 1b). Piscadas que ocorram com o efeito **desligado** são pré-existentes e não contam contra este item.
- **PA-01-05 (shader).** Alpha preservado e 2ª cópia só se `_DoubleMix > 0.0001` — **o `.shader` do projeto já foi atualizado; é preciso refazer o bundle** (ICM → Build Shader Bundle).
- **PA-01-06 (evidência).** Números de linha de `LogOutput.log` trocados por citações literais (§0), com `Player.log` (D3D11, DLSS/FSR) e o mod de resolução como evidências novas.

## 11. As-built (desvios do stub)

- `ConcussionVisualCfg.Init(ConfigFile)`: o `ConfigEntryBase` **não** tem o evento `SettingChanged` (só `ConfigEntry<T>` e o `ConfigFile`); a inscrição passou a ser **uma só no `ConfigFile.SettingChanged`**, filtrando a seção `14. Concussão (Protótipo)`. Chamada no Awake: `ConcussionVisualCfg.Init(Config)`.
- `ConcussionShaderView` ganhou o contador `Suspensions` (entra no resumo do log: `suspensoes=`).
- O resumo do log passou a trazer `visual=aplicado|bloqueado-upscaler|indisponivel|desligado|nao-aplicado`, `suspensoes`, `quadro-max` (maior quadro durante o efeito), `fps-durante`, `fps-antes` e `imagens-alocadas`.
- A pré-carga fica no Prefix de `GameWorld.OnGameStarted` já existente (`OnRaidStartCleanup`, `Plugin.cs:434/634`), logo depois de `TraumaState.ResetAll()`.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Review 01 resolvida (6 pontos aceitos; PA-01-04 ampliado com a guarda de transição por pedido do usuário) — spec e shader atualizados |
| 2026-11-11 | Build concluído via `/code-mod` (v1.18.0, `builds/V5-1.18.0`) — testes de jogo pendentes; bundle precisa ser refeito no Unity |
