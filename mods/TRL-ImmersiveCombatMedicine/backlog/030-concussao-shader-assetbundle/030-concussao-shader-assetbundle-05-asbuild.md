# 030 — Concussão com shader próprio (AssetBundle) · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [030-concussao-shader-assetbundle-01-spec.md](030-concussao-shader-assetbundle-01-spec.md)
**Spec técnica:** [030-concussao-shader-assetbundle-02-spec-tech.md](030-concussao-shader-assetbundle-02-spec-tech.md)
**Última review técnica:** [030-concussao-shader-assetbundle-03-spec-tech-review-01.md](030-concussao-shader-assetbundle-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

**Versão:** ICM **1.18.0** (`modded-V5`, `dotnet build -c Release`: 0 erros, 0 avisos). DLL em `mods/TRL-ImmersiveCombatMedicine/builds/V5-1.18.0/TRLImmersiveCombatMedicine.dll` (253952 bytes). **Compilado, NÃO testado em jogo.** O shader e o `icm_concussion.bundle` ficam no projeto Unity (`unity-shader-project/`); **o bundle atual em `builds/shaders/` é anterior à última mudança do shader (PA-01-05) e precisa ser refeito** (ICM → Build Shader Bundle) antes do teste. Nada foi instalado no jogo/BepInEx; o usuário copia a DLL e o bundle (para a pasta do plugin) manualmente.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/unity-shader-project/My project/Assets/ICM/Shaders/ICM_Concussion.shader` | Shader `Hidden/ICM/Concussion`: zoom, ondulação, visão dupla simétrica, cromática, dessaturação, vinheta; preserva alpha; 2ª cópia condicional |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/unity-shader-project/My project/Assets/ICM/Editor/BuildIcmBundle.cs` | Menu `ICM → Build Shader Bundle` (D3D11, Windows 64, LZ4) + `BuildBatch` para linha de comando |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/unity-shader-project/LEIA-ME.md` | Guia passo a passo para iniciantes |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/unity-shader-project/.gitignore` | Ignora `Library`, `Temp`, `Logs`, `UserSettings` etc. |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionShaderBundle.cs` | Carga única do bundle (`EnsureLoaded`), aquecimento do material, aviso único por sessão |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionShaderView.cs` | `CommandBuffer` + material, parâmetros por quadro (fases integradas, zoom automático), guarda de transição (mira/renderização), diagnóstico de render |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionVisualCfg.cs` | Cache dos valores visuais via `SettingChanged` do `ConfigFile`; `RefreshUpscaler` (DLSS/FSR); enums `ECapturePoint`, `EConcussionQuality` |
| REMOVIDO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionGhostView.cs` | Sistema de fotos do 029 |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionPrototype.cs` | `View` no lugar do `Ghost`; ADS no visual; bloqueio por upscaler; resumo de log novo |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | −10/+12 `ConfigEntry` da seção 14, `PluginDir`, `ConcussionVisualCfg.Init(Config)`, pré-carga no início da raid, versão 1.18.0 |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRL-ImmersiveCombatMedicine.csproj` | `<Version>` 1.18.0 e referência a `UnityEngine.AssetBundleModule` |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seção 14 reescrita (23 entradas) |

## PA-NN-MM resolvidos durante o build

> Todos os 6 pontos da review 01 (aceitos antes do build) foram aplicados na spec técnica e implementados assim.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro · 🔴 | Leitura em `CurrentActive` (1º comando) e **escrita em `CameraTarget`** |
| PA-01-02 | B — Edge · 🟡 | Fases integradas (`_phX/_phY/_phW += dt·rate`); sem salto ao mudar a velocidade |
| PA-01-03 | B — Edge · 🟡 | `WarmUp` (Blit 4×4 com o material) no carregamento, no início da raid |
| PA-01-04 | B — Edge · 🟡 | Diagnóstico `[Concussao] render`, guarda de transição (0,6 s na borda do ADS / mudança de renderização, fade-in 0,3 s), opções `Pause On Render Change` e `Disable With Upscaler`; ampliado por pedido do usuário (SPT-Dynamic-External-Resolution) |
| PA-01-05 | A — Gap · 🟢 | Shader preserva o alpha e só lê a 2ª cópia se `_DoubleMix > 0.0001` |
| PA-01-06 | A — Gap · 🟢 | Citações literais no lugar de números de linha (spec §0) |

## Desvios da spec técnica (as-built)

- `ConcussionVisualCfg.Init(ConfigFile)` — o `ConfigEntryBase` não tem `SettingChanged`; um único assinante no `ConfigFile` filtrando a seção 14.
- `Suspensions` no `View` e novos campos no resumo do log (`visual=`, `suspensoes=`, `quadro-max=`).

## Pendente de jogo

Escrita de volta no alvo da câmera (efeito realmente visível?); cor/HDR; **DLSS/FSR com mira de luneta, com e sem o SPT-Dynamic-External-Resolution** (matriz do Teste 1b); `Apply Point`/`Quality`; desempenho (`fps-durante × fps-antes`, `quadro-max`, primeira ativação); zoom sem borda em 16:9 e outra proporção; estado entre raids (`imagens-alocadas=0`, uma só linha de carga do bundle); host/client.

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

### 2026-11-11 — correção a partir do primeiro teste em jogo (v1.18.1, `builds/V5-1.18.1`)

Relato do usuário: com `Apply Point = AfterImageEffects` o efeito apareceu, mas **menor que a tela (~67 % com FSR ligado), no canto inferior esquerdo e de cabeça para baixo**; com o FSR desligado o tamanho ficou certo e só restou o "de cabeça para baixo"; o visual agradou ("incrível"). Com `BeforeImageEffects` nada aparecia.

Causa (lida em `Unity.Postprocessing.Runtime.dll`, `SSAAPropagator`): o EFT mantém **buffers próprios** (`_resampledColorTargetHDR/LDR`) por onde os efeitos de imagem do jogo passam (`GetSourceDestination`/`ReleaseSourceDestination`); a escrita em `CameraTarget` no "Antes" é descartada depois. No "Depois", o `Blit` para `CameraTarget` usa o **retângulo reduzido da câmera** (DLSS/FSR) e não corrige a orientação.

Correção: o desenho final deixou de ser `Blit` — o `CommandBuffer` lê a imagem para uma RT do tamanho da **tela**, define `SetViewport` **completo** no alvo da câmera e desenha um **triângulo de tela cheia** (`DrawProcedural`, `SV_VertexID`) com o shader (origem em `_ICM_Src`, global). `Apply Point` passa a `AfterImageEffects` por padrão; nova opção avançada `Flip Vertical` (shader `_FlipY`); aquecimento por `DrawProceduralNow`; log novo com `pixelRect`/`rect` da câmera e a **ordem dos componentes** da câmera. **Exige refazer o bundle** (o shader mudou) e copiar a DLL 1.18.1. Não testado em jogo.

Arquivos: `ICM_Concussion.shader`, `ConcussionShaderView.cs`, `ConcussionShaderBundle.cs`, `ConcussionVisualCfg.cs`, plugin (+1 `ConfigEntry`, 24 no total), `PROPRIEDADES.md`, `.csproj`.

Plano B se ainda falhar: integrar como mais um efeito da cadeia do jogo (`OnRenderImage` + `SSAAPropagator.GetSourceDestination`, o mesmo padrão do `DeathFade`).

### 2026-11-11 — segundo teste em jogo (v1.18.2, `builds/V5-1.18.2`)

Relato do usuário: `Flip Vertical` funcionou; **sem perda de FPS**; o efeito "parava e voltava" ao entrar/sair da mira. Causa (log: `visual suspenso 0.6 s (mira)`, `upscaler=desligado`): a guarda de transição reagia a **toda** borda de ADS. Correção: a guarda agora só reage à mira com **luneta** (`CurrentScope.IsOptic`, o mesmo critério do SPT-Dynamic-External-Resolution; `ProceduralWeaponAnimation.cs:791`, `Player.cs:25889`), e a suspensão cai de 0,6 para 0,4 s; mira de ponto vermelho/ferro não interrompe. Shader **inalterado** (não precisa refazer o bundle). Pendente: testar com FSR ligado + luneta (com o DynamicExternalResolution, que o usuário tem instalado) e em PC fraco.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` |
| 2026-11-11 | Correção v1.18.1 após o primeiro teste em jogo (efeito pequeno/invertido) |
| 2026-11-11 | Correção v1.18.2: guarda só na mira com luneta |
