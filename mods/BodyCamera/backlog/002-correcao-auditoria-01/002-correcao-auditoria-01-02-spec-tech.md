# 002 — correcao-auditoria-01 · Spec Técnica

**Mod:** BodyCamera
**Spec funcional:** [002-correcao-auditoria-01-01-spec.md](002-correcao-auditoria-01-01-spec.md)
**Criado:** 2026-12-11
**Alvo do código:** `mods/BodyCamera/modded-V2/` (port do 1.1.0, upstream `246ba4e`). `original/` e `modded/` não mudam.
**Achados cobertos:** `AUD-01-01` a `AUD-01-27` do [relatório de auditoria 01](../../docs/relatorio-auditoria-codigo-01.md). Os achados `AUD-01-07`, `AUD-01-09` e `AUD-01-25` ficam condicionados ao teste em jogo (§8, bloco F).

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). FIKA: [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/). O grafo de código (`graphify-eft`) estava indisponível nesta sessão; os overrides foram auditados com busca de texto em todo o decompile e no FIKA, e cada um foi lido.

### Termos criados nesta spec

**Lente em um passe** — o efeito novo da lente: um único desenho de tela cheia com um shader próprio, no lugar dos ~17 desenhos atuais.
**Rampa da vinheta** — textura de 256×1 pixels com a cor da vinheta por distância do centro, calculada na CPU só quando um ajuste muda.
**`RaidTeardown`** — a rotina nova que solta tudo o que o mod guarda da raid. Roda uma vez por raid, chamada por mais de um gancho.
**Limitador de log** — ajudante que deixa passar no máximo uma linha por chave a cada intervalo.

## 1. Estratégia

São seis blocos independentes, cada um ligado a um grupo de achados.

**A — Lente em um passe (`AUD-01-01`, `AUD-01-21`).** O ponto de entrada continua o mesmo de hoje: a corrotina `BodyCamLens.Loop` no fim do quadro, que copia a tela já pronta com `ScreenCapture.CaptureScreenshotIntoRenderTexture` ([BodyCamLens.cs:212-251](../../modded-V2/BodyCamLens.cs#L212)). Muda o que vem depois. No lugar de ~17 desenhos GL vértice a vértice:
- fisheye na malha 32×18 + 12 cópias do borrão (`BodyCamLens.cs:580-623`, `:520-578`);
- 3 passes de sujeira (`:704-734`);
- vinheta de 41 anéis (`:857-961`);
- sobreposição e menu (`:300-338`);

entra **um único quadrilátero de tela cheia** com o material do shader `BodyCam/LensOnePass`. O shader faz, por pixel, as mesmas contas que hoje são feitas por vértice.

*Por que no fim do quadro e não na cadeia da câmera:* as notas do ICM sobre FSR ([001-piscada-preta-luneta-fsr-00-notas-icm-fsr.md](../../../SPT-Dynamic-External-Resolution/backlog/001-piscada-preta-luneta-fsr/001-piscada-preta-luneta-fsr-00-notas-icm-fsr.md); comentário em `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionImageEffect.cs:10-13`; builds ICM 1.20.4–1.20.11) mostram que, com FSR/DLSS, `CommandBuffer` e `OnRenderImage` no fim da cadeia da câmera falham: imagem cortada, efeito invisível ou tela congelada. O fim do quadro trabalha sobre a imagem final, depois do upscaler, que é onde a lente atua hoje. A spec funcional exige upscaler, e manter o mesmo ponto de entrada não acrescenta risco novo de FSR. Descartados:
- gancho no `DeathFade`, que o ICM usa: roda antes do upscaler, em resolução reduzida, mudaria o tamanho da sujeira e da sobreposição e disputaria o `DeathFade` com o ICM;
- `CommandBuffer`.

O shader não compila em tempo de execução no EFT. Ele vai num AssetBundle gerado no **Unity 2022.3.43f1**, a versão do jogo (`references/EscapeFromTushonka-SDK/ProjectSettings/ProjectVersion.txt:1`), com um projeto Unity próprio do BodyCamera no mesmo molde do ICM (`mods/TRL-ImmersiveCombatMedicine/unity-shader-project/LEIA-ME.md`). O carregamento segue `ConcussionShaderBundle.cs:27-49` do ICM: `LoadFromFile`, `Unload(false)` e checagem de `isSupported`. Bundle ausente ou shader sem suporte desliga a lente com um aviso no log, como pede a spec funcional.

**B — FIKA e lógica (`AUD-01-02`, `05`, `06`, `08`, `24`).** Cada correção troca o ponto de patch ou acrescenta uma condição:
- `AUD-01-02`: o patch da câmera sai quando o jogador morre ou quando a visão é do jogo ou do FIKA.
- `AUD-01-05`: o patch de bala passando vira Prefix com o mesmo raio do jogo.
- `AUD-01-06`: o tremor de impacto vai para `Player.ApplyDamageInfo`.
- `AUD-01-08`: o silêncio da respiração passa de `PhraseSpeakerClass.Play` para `Player.OnPhraseTold`.
- `AUD-01-24`: o painel de munição filtra pela origem da chamada.

**C — Fim de raid (`AUD-01-03`, `15`, `22`).** `RaidTeardown()` idempotente, chamado por Postfix em `GameWorld.OnDestroy` e por Prefix em `BaseLocalGame.Stop`, e também pela transição de `Plugin.InRaid` para falso que o 1.1.0 já tem ([Plugin.cs:646-654](../../modded-V2/Plugin.cs#L646)).

**D — Robustez (`AUD-01-04`, `10`, `23`).** Um `try/catch` por patch em `SetPatchActive`. Um limitador de log nos `catch` por quadro. Uma linha de log uma vez por motivo nos `catch` vazios, quando "Debug Logging" está ligado.

**E — Custo por quadro (`AUD-01-11` a `14`, `16` a `20`, `26`, `27`).** Cache, frequência reduzida, `Stop()` real e acesso direto no lugar de reflexão. Código morto removido.

**F — Suspeitas (`AUD-01-07`, `09`, `25`).** Só depois do teste do usuário. Cada uma tem o desenho de correção pronto, mas o código não entra sem o teste confirmar o defeito.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Achado | Motivo |
|---|---|---|---|
| [`EFT/GameWorld.cs:2111`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111) `OnDestroy()` | Postfix (novo) | 03, 15, 21, 22 | Fim de raid em solo e FIKA. Overrides auditados: [`ClientGameWorld.cs:219`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L219) e [`ClientNetworkGameWorld.cs:61`](../../../../references/eft-decompiled/Assembly-CSharp/ClientNetworkGameWorld.cs#L61) chamam `base.OnDestroy()`; `HideoutGameWorld` e `NarrateGameWorld` não sobrescrevem; o FIKA não deriva de `GameWorld`. |
| [`EFT/BaseLocalGame-1.cs:1018`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BaseLocalGame-1.cs#L1018) `Stop(string, ExitStatus, string, float)` | Prefix (novo) | 03 | Antecipa a limpeza em solo. O FIKA sobrescreve sem chamar `base` (`Fika.Core/Main/GameMode/CoopGame.cs:718`), então em coop quem garante a limpeza é o `OnDestroy`. Isso é aceito: a limpeza é idempotente. |
| [`EFT/Player.cs:30463`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30463) `ApplyDamageInfo(DamageInfoStruct, EBodyPart, EBodyPartColliderType, float)` | Postfix (já existe: `BodyCamHitNotePatch`, [Plugin.cs:3197](../../modded-V2/Plugin.cs#L3197)) | 06 | Passa a chamar `BodyCamHit.OnHit`. O original sai cedo com o jogador morto (`Player.cs:30465`), então o Postfix confere `IsAlive`. No FIKA, `FikaPlayer` chama `base.ApplyDamageInfo` nos três caminhos (`FikaPlayer.cs:781` e `:1895`; `SimulatedApplyShot` em `:803-831`). |
| [`EFT/Player.cs:30404`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30404) `ApplyShot(...)` | Prefix **removido** (`BodyCamHitShotPatch`, [BodyCamHit.cs:229](../../modded-V2/BodyCamHit.cs#L229)) | 06 | `FikaPlayer.ApplyShot` (`FikaPlayer.cs:784-801`) não chama `base`. Além disso, o Prefix roda antes das saídas do original (`Player.cs:30406-30418`). |
| [`EFT/Player.cs:28844`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28844) `OnPhraseTold(EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass)` | Prefix (novo) | 08 | O original só chama `method_33(clip)`, que toca a frase localmente. Retornar `false` para `OnBreath` do jogador local silencia só o som local. Overrides: `FikaPlayer.cs:1284` chama `base` **antes** de enviar o `PhrasePacket`, então o pacote continua saindo; `ObservedPlayer.cs:840` e `FikaBot.cs:157` são de outros jogadores (o filtro pelo jogador local os ignora); `ClientPlayer.cs:2498` é do jogo online. |
| [`PhraseSpeakerClass.cs:229-232`](../../../../references/eft-decompiled/Assembly-CSharp/PhraseSpeakerClass.cs#L229) `Play(...)` | Prefix **removido** (`BodyCamBreathSpeakerPatch`, [BodyCamBreath.cs:515](../../modded-V2/BodyCamBreath.cs#L515)) | 08 | Pular `Play` pulava `action_0` (o evento `OnPhraseTold`), e o FIKA envia o pacote a partir desse evento. |
| [`FlyingBulletSoundPlayer.cs:96-111`](../../../../references/eft-decompiled/Assembly-CSharp/FlyingBulletSoundPlayer.cs#L96) `method_1(EftBulletClass, Vector3, Vector3)` | Postfix → **Prefix** (`BodyCamFlyByPatch`, [BodyCamBreath.cs:550](../../modded-V2/BodyCamBreath.cs#L550)) | 05 | Ler `normal.magnitude` contra `_minMaxRadius.y` (`FlyingBulletSoundPlayer.cs:17` e `:99`) e o colisor atingido (`:103`), o mesmo critério do som. O chamador (`GClass897.cs:140`) chama para todo trecho. Alvo ofuscado: resolvido por assinatura (§5.4). |
| `EFT.UI/AmmoCountPanel.cs:19-35` `Show(string, string)` | Prefix (já existe: `BodyCamAmmoPanelPatch`, [BodyCamMagCheck.cs:620](../../modded-V2/BodyCamMagCheck.cs#L620)) | 24 | `ShowFireMode` (`AmmoCountPanel.cs:19-22`) chama `Show(message)` com `details == null`. O Prefix passa a esconder só quando `details != null` **e** está na janela da checagem de munição. |
| `EFT/Player.cs:24681` `PointOfView` (leitura) | — | 02 | Usado no gate da câmera. A câmera livre do FIKA põe `localPlayer.PointOfView = EPointOfView.ThirdPerson` (`Fika.Core/Main/FreeCamera/FreeCameraController.cs:478`). O BodyCam já lê essa propriedade (`BodyCamBodyView.cs:155`). |

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `99. Debug` (`Plugin.SecDebug`) | `Force Camera Error` | bool | `false` | — | — | Só para teste. Força um erro no patch da câmera do BodyCam a cada quadro, para conferir que o log é limitado e que o resto do mod continua. Desligue depois do teste; a câmera volta na raid seguinte. |

O texto no código fica em inglês, como todas as opções do mod (`BodyCamMenuText.cs` tem só EN/RU). O mod ainda não tem `PROPRIEDADES.md`; o checklist cria o arquivo com esta entrada (§8, G).

## 4. Arquivos do mod (`modded-V2/`)

| Arquivo | Ação | Resumo |
|---|---|---|
| `BodyCamLens.cs` | MODIFICAR | Troca os desenhos GL pela lente em um passe: carrega o bundle, monta a rampa da vinheta, passa os parâmetros e desenha um quadrilátero. Libera as RenderTextures no `RaidTeardown`. Remove `BuildGrid`/`DrawGrid`/`DrawRadialBlur`/`DrawDirt`/`DrawVignette` (GL). |
| `BodyCamLensBundle.cs` | CRIAR | Carga do `bodycam_lens.bundle` (molde do `ConcussionShaderBundle.cs` do ICM). |
| `unity-shader-project/` (em `mods/BodyCamera/`) | CRIAR | Projeto Unity 2022.3.43f1 com `Assets/BodyCam/Shaders/BodyCamLensOnePass.shader`, `Assets/BodyCam/Editor/BuildBodyCamBundle.cs` e `LEIA-ME.md`. |
| `BodyCamRaid.cs` | CRIAR | `RaidTeardown()`, os dois patches de fim de raid e a linha de diagnóstico. |
| `BodyCamLogThrottle.cs` | CRIAR | Limitador de log. |
| `Plugin.cs` | MODIFICAR | Gate de morte e de visão no Prefix e no Postfix da câmera (`:1370-1416`); `try` por patch (`:567-596`); `Force Camera Error`; versão 2.0.0 (`:22`, `:541`); `FindCamera` com cache (`:2971`); limitador nos `catch` (`:1390`, `:2089`); remoção de `SampleTime` e `StepSpring` (`:1080`, `:1293`); registro dos patches novos. |
| `BodyCamHit.cs` | MODIFICAR | Remove `BodyCamHitShotPatch`. `OnHit` passa a ser chamado pelo `BodyCamHitNotePatch`. Log nos `catch` vazios (`:264`, `:289`). |
| `BodyCamBreath.cs` | MODIFICAR | `BodyCamFlyByPatch` vira Prefix com raio. `BodyCamBreathSpeakerPatch` sai e entra `BodyCamBreathToldPatch`. `Stop()` real em `SetVolumes`. Clipes mantidos na sessão. Log nos 7 `catch` vazios. |
| `BodyCamSounds.cs` | MODIFICAR | `Stop()` real quando o volume chega a 0 ou o mod está inativo (`:609-622`). Clipes mantidos na sessão (`:289`, `:515-549`). |
| `BodyCamBeep.cs` | MODIFICAR | `Destroy` dos clipes em `ResetAudio` (`:46-74`). |
| `BodyCamOverlay.cs` / `BodyCamFont.cs` | MODIFICAR | Strings do relógio guardadas por segundo (`:473-474`). |
| `BodyCamRecoil.cs` | MODIFICAR | Raios de quina a 20 Hz (`:761-762`); limitador nos `catch` (`:1357`, `:1370`, `:1395`); acesso direto no lugar de reflexão (`:302-313`, `:371`); remove `CurrentProfile` (`:40`); `ReferenceEquals` com a animação local em cache (`:45`). |
| `BodyCamAimDot.cs` | MODIFICAR | Acesso direto a `CurrentFireport` e `WeaponDirection` (`:165-171`); `Reset()` chamado no início de raid. |
| `BodyCamGunCam.cs` | MODIFICAR | `_failed` volta a falso no início de raid; remove `_corners` (`:48`). |
| `BodyCamBodyView.cs` | MODIFICAR | Cache de `GetLODs` e da contagem de materiais (`:502`, `:680-681`); log nos 5 `catch` vazios. |
| `BodyCamMenu.cs` / `BodyCamMenuText.cs` | MODIFICAR | Grupos montados uma vez por aba (`:854-873`); remove `Close` (`BodyCamMenuText.cs:74`). |
| `BodyCamMagCheck.cs` | MODIFICAR | Filtro de origem no `AmmoPanel` (`:620-645`); remove `AddPoint` (`:558`). |
| `BodyCamMic.cs` | MODIFICAR | Destrói o filtro com `Camera Mic` = 0 ou fora da raid (`:76`); `Build` pré-alocado na thread principal (`:133`). |
| `BodyCamHandling.cs` | MODIFICAR | `Dictionary<Type, Kind>` no lugar de `GetType().Name` (`:241`). |
| `BodyCamLookShake.cs` | REMOVER | Sem chamador desde o 1.1.0. |
| `BodyCamera.csproj` | MODIFICAR | `<Version>2.0.0</Version>`; remove `BodyCamLookShake.cs` se listado. |

## 5. Stubs de código

### 5.1 Fim de raid (`BodyCamRaid.cs`)

```csharp
using System;
using System.Reflection;
using EFT;
using SPT.Reflection.Patching;
using UnityEngine;

namespace BodyCamera
{
    internal static class BodyCamRaid
    {
        private static GameWorld _endedWorld; // identidade da raid já limpa (idempotência por raid)

        // Chamado por: GameWorld.OnDestroy (Postfix), BaseLocalGame.Stop (Prefix), Plugin.Update quando InRaid vira falso.
        internal static void RaidTeardown(GameWorld world)
        {
            if (world != null && ReferenceEquals(world, _endedWorld))
                return;
            _endedWorld = world;

            try
            {
                BodyCamLateUpdatePatch.DeactivateAll();       // ref: modded-V2/Plugin.cs:1320
                BodyCamLateUpdatePatch.ClearStates();         // novo: States.Clear() (Plugin.cs:1017)
                Plugin.StartedWorld = null;                   // ref: modded-V2/Plugin.cs:849
                BodyCamLeftHand.Clear();                      // novo: _player/_palm/_elbow/_upper = null (BodyCamLeftHand.cs:25-28)
                BodyCamOverlay.ClearRaid();                   // novo: _batteryWorld = null
                BodyCamLens.ReleaseTextures();                // novo: libera _frame/_overlay/_menu/_blur[] (BodyCamLens.cs:77)
                BodyCamBeep.ResetAudio();                     // agora com Destroy (AUD-01-15)
                BodyCamSounds.StopAll();                      // AUD-01-11
            }
            catch (Exception ex)
            {
                BodyCamLogThrottle.Error("teardown", "[BodyCamera] Raid teardown error: " + ex);
            }

            if (Plugin.DebugLogging != null && Plugin.DebugLogging.Value)
                Plugin.Log.LogInfo(Diagnostic());
        }

        internal static void OnRaidStart() => _endedWorld = null; // chamado no BodyCamGameStartedPatch

        internal static string Diagnostic()
        {
            return "[BodyCamera] Raid end: sources playing=" + BodyCamSounds.PlayingCount() +
                   ", holds player=" + (BodyCamLeftHand.HoldsPlayer || Plugin.StartedWorld != null) +
                   ", camera states=" + BodyCamLateUpdatePatch.StateCount +
                   ", lens VRAM bytes=" + BodyCamLens.HeldBytes();
        }
    }

    internal sealed class BodyCamWorldDestroyPatch : ModulePatch
    {
        // ref: Assembly-CSharp/EFT/GameWorld.cs:2111 — overrides chamam base (ClientGameWorld.cs:219, ClientNetworkGameWorld.cs:61)
        protected override MethodBase GetTargetMethod() =>
            typeof(GameWorld).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.Public);

        [PatchPostfix]
        private static void Postfix(GameWorld __instance) => BodyCamRaid.RaidTeardown(__instance);
    }

    internal sealed class BodyCamGameStopPatch : ModulePatch
    {
        // ref: Assembly-CSharp/EFT/BaseLocalGame-1.cs:1018 — FIKA CoopGame.cs:718 não chama base (coberto pelo OnDestroy)
        protected override MethodBase GetTargetMethod()
        {
            Type t = typeof(GameWorld).Assembly.GetType("EFT.BaseLocalGame`1");
            return t?.GetMethod("Stop", BindingFlags.Instance | BindingFlags.Public);
        }

        [PatchPrefix]
        private static void Prefix() =>
            BodyCamRaid.RaidTeardown(Comfort.Common.Singleton<GameWorld>.Instance);
    }
}
```

> **TODO confirmar no `/code-mod`:** `BaseLocalGame` é genérico (`BaseLocalGame-1.cs`). Harmony não aplica patch em método de tipo genérico aberto; é preciso aplicar na instância fechada usada pelo jogo (procurar a subclasse concreta no dump) ou abrir mão deste Prefix e ficar só com o `OnDestroy` e a transição de `InRaid`. Os dois caminhos restantes já cobrem extração, morte, MIA e alt-F4 para o menu, porque todos destroem o `GameWorld`.

### 5.2 Gate da câmera (`AUD-01-02`) e erro forçado (`Plugin.cs`)

```csharp
// dentro de BodyCamLateUpdatePatch (Plugin.cs:1004)
private static bool CameraAllowed(PlayerCameraController controller)
{
    Player p = controller != null ? controller.Player : null;              // ref: PlayerCameraController (campo Player já usado em Plugin.cs)
    if (p == null || p.HealthController == null || !p.HealthController.IsAlive)
        return false;
    // ref: Assembly-CSharp/EFT/Player.cs:24681 — FIKA FreeCameraController.cs:478 põe ThirdPerson
    // A terceira pessoa do próprio BodyCam não muda PointOfView (BodyCamBodyView.cs:155 lê, não grava).
    return p.PointOfView == EPointOfView.FirstPerson;
}

[PatchPrefix]
private static void Prefix(PlayerCameraController __instance)
{
    try
    {
        var state = GetState(__instance);
        if (!state.Active || !Plugin.Running || !CameraAllowed(__instance))
            return;
        if (Plugin.ForceCameraError.Value)
            throw new InvalidOperationException("forced test error (Force Camera Error)");
        // ... restauração atual (Plugin.cs:1379-1386)
    }
    catch (Exception ex)
    {
        BodyCamLogThrottle.Error("camPrefix", "[BodyCamera] Prefix camera restore error: " + ex);
    }
}

// No Postfix (Plugin.cs:1402): bool enabled = Plugin.Running && CameraAllowed(__instance);
// Na transição enabled → false, o fluxo atual (Plugin.cs:1404-1416) já desativa o estado.
// Acrescentar: restaurar LastTarkovPosition/Rotation uma última vez se HasLastTarkovState (cobre AUD-01-25 sem custo).
```

> **TODO confirmar no `/code-mod`:** o nome do membro de `PlayerCameraController` que aponta para o `Player`. O mod já resolve o jogador a partir do controller em `Resolve` (`Plugin.cs:1411`); usar o mesmo caminho.

### 5.3 Limitador de log (`BodyCamLogThrottle.cs`)

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace BodyCamera
{
    internal static class BodyCamLogThrottle
    {
        private const float Interval = 1f; // spec funcional: no máximo 1 linha por segundo
        private static readonly Dictionary<string, float> Next = new Dictionary<string, float>();
        private static readonly HashSet<string> Once = new HashSet<string>();

        internal static void Error(string key, string message)
        {
            float now = Time.unscaledTime;
            if (Next.TryGetValue(key, out float t) && now < t)
                return;
            Next[key] = now + Interval;
            Plugin.Log.LogError(message);
        }

        // Para os catch hoje vazios (AUD-01-23): uma linha por motivo, só com Debug Logging.
        internal static void DebugOnce(string key, System.Exception ex)
        {
            if (Plugin.DebugLogging == null || !Plugin.DebugLogging.Value || !Once.Add(key))
                return;
            Plugin.Log.LogWarning("[BodyCamera] " + key + ": " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
```

### 5.4 Respiração: bala passando (`AUD-01-05`) e som local (`AUD-01-08`)

```csharp
internal sealed class BodyCamFlyByPatch : ModulePatch
{
    // ref: Assembly-CSharp/FlyingBulletSoundPlayer.cs:96 — method_1(EftBulletClass, Vector3, Vector3); alvo ofuscado
    //      resolvido por assinatura, não pelo nome (AP-09).
    private static readonly FieldInfo RadiusField =
        AccessTools.Field(typeof(FlyingBulletSoundPlayer), "_minMaxRadius"); // ref: FlyingBulletSoundPlayer.cs:17

    protected override MethodBase GetTargetMethod()
    {
        foreach (MethodInfo m in AccessTools.GetDeclaredMethods(typeof(FlyingBulletSoundPlayer)))
        {
            ParameterInfo[] p = m.GetParameters();
            if (m.ReturnType == typeof(void) && p.Length == 3 && p[0].ParameterType == typeof(EftBulletClass) &&
                p[1].ParameterType == typeof(Vector3) && p[2].ParameterType == typeof(Vector3))
                return m;
        }
        return null;
    }

    [PatchPrefix]
    private static void Prefix(FlyingBulletSoundPlayer __instance, EftBulletClass __0, Vector3 __2)
    {
        try
        {
            Vector2 r = (Vector2)RadiusField.GetValue(__instance);              // por chamada de trecho de bala; ver §7
            if (__2.magnitude > r.y) return;                                  // ref: FlyingBulletSoundPlayer.cs:99
            if (__0.HittedBallisticCollider is BodyPartCollider) return;      // ref: FlyingBulletSoundPlayer.cs:102-106
            BodyCamBreath.OnFlyBy();
        }
        catch (Exception ex) { BodyCamLogThrottle.DebugOnce("flyby", ex); }
    }
}

internal sealed class BodyCamBreathToldPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/Player.cs:28844 — OnPhraseTold só chama method_33(clip) (som local).
    // FikaPlayer.cs:1284 chama base antes de mandar o PhrasePacket: o pacote continua saindo.
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(Player), nameof(Player.OnPhraseTold));

    [PatchPrefix]
    private static bool Prefix(Player __instance, EPhraseTrigger @event)
    {
        if (@event != EPhraseTrigger.OnBreath || !BodyCamBreath.Active)
            return true;
        var main = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
        return main == null || !ReferenceEquals(main, __instance); // só o som local do jogador local é silenciado
    }
}
```

> **Nota de custo:** o Prefix da bala roda para cada trecho de trajetória de toda bala próxima do ouvinte. A leitura por reflexão de `_minMaxRadius` vira um delegate de acesso compilado uma vez (`AccessTools.FieldRefAccess<FlyingBulletSoundPlayer, Vector2>`) na implementação, para não pagar `GetValue` com boxing por chamada.

### 5.5 Tremor de impacto (`AUD-01-06`) no `BodyCamHitNotePatch` existente

```csharp
[PatchPostfix]
private static void Postfix(Player __instance, DamageInfoStruct damageInfo) // ref: Assembly-CSharp/EFT/Player.cs:30463
{
    try
    {
        var main = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
        if (main == null || !ReferenceEquals(main, __instance)) return;
        BodyCamAdjust.NoteCombat();                                  // comportamento atual (Plugin.cs:3218)
        if (__instance.HealthController == null || !__instance.HealthController.IsAlive) return; // original sai cedo: Player.cs:30465
        switch (damageInfo.DamageType)                               // mesma lista do patch removido (BodyCamHit.cs:253-260)
        {
            case EDamageType.Bullet: case EDamageType.Sniper: case EDamageType.Melee:
            case EDamageType.Blunt: case EDamageType.Btr:
                BodyCamHit.OnHit(damageInfo.Damage, damageInfo.Direction);
                break;
        }
    }
    catch (Exception ex) { BodyCamLogThrottle.DebugOnce("hitnote", ex); }
}
```

> Diferença conhecida: o dano visto em `ApplyDamageInfo` já passou pela armadura, e o do patch removido era o dano bruto. Por isso o tremor fica proporcional ao dano real. Validar a intensidade em jogo; se ficar fraca, ajustar o ganho dentro de `BodyCamHit.OnHit` (`BodyCamHit.cs:65`), sem mudar a opção do F8.

### 5.6 `try` por patch (`AUD-01-04`)

```csharp
private static readonly HashSet<ModulePatch> _brokenPatches = new HashSet<ModulePatch>();

private static void SetPatchActive(ModulePatch patch, bool active) // substitui Plugin.cs:590-596
{
    if (_brokenPatches.Contains(patch)) return;
    try
    {
        if (active && !patch.IsActive) patch.Enable();
        else if (!active && patch.IsActive) patch.Disable();
    }
    catch (Exception ex)
    {
        _brokenPatches.Add(patch);
        Plugin.Log.LogError("[BodyCamera] Patch " + patch.GetType().Name + " unavailable: " + ex.Message);
    }
}
// O try/catch externo de SyncPatches (Plugin.cs:567-578) sai; cada patch falha sozinho.
```

### 5.7 Lente em um passe: C# (`BodyCamLens.cs`, núcleo)

```csharp
private static Material _matLens;
private static Texture2D _vigRamp;    // rampa da vinheta 256x1
private static Texture2D _dirtRgb;    // sujeira em um RGBA (canais R,G,B = os 3 Alpha8 atuais)
private static readonly Vector4[] _blurTaps = new Vector4[12]; // x = ângulo-base com sinal, y = peso
private static readonly int IdFrame = Shader.PropertyToID("_MainTex"), IdTaps = Shader.PropertyToID("_BlurTaps");

private static void DrawOnePass(int w, int h, bool flip)
{
    float aspect = (float)w / h;
    _matLens.SetTexture(IdFrame, _frame);
    _matLens.SetVector("_Lens", new Vector4(FisheyeH(), FisheyeV(), aspect, flip ? 1f : 0f));
    _matLens.SetVector("_LensConst", new Vector4(LensDistH, LensCubicH, LensZoomH, BlurFalloff)); // constantes atuais (BodyCamLens.cs:484, 501)
    _matLens.SetVectorArray(IdTaps, _blurTaps);        // reconstruído só quando RadialBlurValue() muda (molde: BuildBlur, :520-569)
    _matLens.SetInt("_TapCount", BlurTapCount);
    _matLens.SetTexture("_Dirt", _dirtRgb);
    _matLens.SetVector("_DirtParams", new Vector4(DirtStrength(), DirtScale(), 0f, 0f));
    _matLens.SetTexture("_VigRamp", _vigRamp);         // reconstruída só quando Vignette/Tint/Edge/Proportion mudam (molde: BuildVignette, :896-961)
    _matLens.SetVector("_Vig", new Vector4(VigCenterX(aspect), VigCenterY(), VigScaleX(), VigScaleY()));
    _matLens.SetVector("_VigRange", new Vector4(VigRMin(), VigRMax(), VigOn(), 0f)); // VigOn = 0 com câmera no cano (:294)
    _matLens.SetTexture("_Overlay", _overlayFrame == Time.frameCount ? (Texture)_overlay : Texture2D.blackTexture);
    _matLens.SetVector("_OverlayParams", new Vector4(OverlayK(), OverlayFlip() ? 1f : 0f, 0f, 0f));
    _matLens.SetTexture("_Menu", _menuFrame == Time.frameCount ? (Texture)_menu : Texture2D.blackTexture);

    RenderTexture.active = null;                       // mesmo alvo de hoje (BodyCamLens.cs:269): a imagem final
    GL.PushMatrix();
    GL.LoadOrtho();
    _matLens.SetPass(0);
    GL.Begin(GL.QUADS);                                // 4 vértices no lugar de ~92 mil
    GL.TexCoord2(0f, 0f); GL.Vertex3(0f, 0f, 0f);
    GL.TexCoord2(0f, 1f); GL.Vertex3(0f, 1f, 0f);
    GL.TexCoord2(1f, 1f); GL.Vertex3(1f, 1f, 0f);
    GL.TexCoord2(1f, 0f); GL.Vertex3(1f, 0f, 0f);
    GL.End();
    GL.PopMatrix();
}
```

O caminho de entrada (`OnEndOfFrame`, `:232-251`) continua igual até a captura. A correção de alfa (`:253-264`) sai, porque o shader grava alfa 1. O desfoque do painel do menu (`UpdateMenuBlur`, `:344-370`) fica como está, com o array de divisores `static readonly` (`AUD-01-18`). `PictureToOverlay` (`:671-695`) não muda: usa as mesmas fórmulas.

### 5.8 Lente em um passe: shader (`unity-shader-project/.../BodyCamLensOnePass.shader`)

Equivalência por etapa, com as fórmulas copiadas do código atual:

| Etapa | Hoje (por vértice da malha 32×18) | No shader (por pixel `p` em 0..1) |
|---|---|---|
| Fisheye | `LensSource(p, kh, kv)` (`:479-498`) | Mesma função em HLSL; `uv = LensSource(p)`. |
| Borrão radial | 12 cópias, `BlurTurn(uv, ±ângulo·ff, aspect)` com `ff = dist^BlurFalloff` (`:512-569`), compostas por média ponderada | `Σ peso_i · tex(BlurTurn(uv, a_i·ff)) / Σ peso_i`, com `a_i` e `peso_i` em `_BlurTaps` (os mesmos valores de `BuildBlur`). |
| Inversão vertical | `if (flip) uv.y = 1 - uv.y` (`:615`) | Igual, aplicado depois do borrão. |
| Sujeira | 3 passes, canal por canal: `cor.c = lerp(cor.c, 1, sujeira_c · força)`, UV `lerp(u0, u1, p)` com espelhamento (`:704-734`, `:787`) | Um único acesso RGBA: `cor.rgb = lerp(cor.rgb, 1, sujeira.rgb · força)`. |
| Vinheta | 41 anéis multiplicando a cor (`DstColor`/`Zero`, `:1082-1083`), centro com o tremor `_offset`, escala `_vigSx`/`_vigSy` (`:857-892`, `:1013-1020`) | `d = length(((p - centro) · (aspect, 1)) / (sx, sy))`; `cor.rgb *= tex(_VigRamp, (d - rMin)/(rMax - rMin))`, branco abaixo de `rMin` e preto acima de `rMax` (3,0). |
| Sobreposição | `Barrel(p, ko, aspect)` (`:636-643`) com mistura alfa | `o = tex(_Overlay, Barrel(p))`; `cor.rgb = lerp(cor.rgb, o.rgb, o.a)`. |
| Menu | Quadrilátero com mistura alfa (`:325-338`) | `m = tex(_Menu, p)`; `cor.rgb = lerp(cor.rgb, m.rgb, m.a)`. |
| Alfa | Passe extra de correção (`:253-264`) | `cor.a = 1`. |

A malha 32×18 interpola linearmente a distorção entre vértices; o shader calcula a distorção exata em cada pixel. A diferença esperada é mínima e vai para a comparação visual da spec funcional. O texto HLSL completo fica para o `/code-mod`, porque não roda no projeto C# e é validado pelo build do bundle no Unity.

## 6. Fluxo de dados

O diagrama de sequência com as cores do repositório fica em [.diagramas.md](../../../../.diagramas.md) (seção "BodyCamera 002"), escrito no `/code-mod`. Resumo em texto:

```
Lente:   fim do quadro (BodyCamLens.Loop :212) → captura da imagem final (:251, após FSR/DLSS)
         → DrawOnePass: 1 quadrilátero com BodyCam/LensOnePass → imagem final com lente
Câmera:  PlayerCameraController.LateUpdate → Prefix/Postfix (Plugin.cs:1370/1396)
         → CameraAllowed: vivo? Player.PointOfView == FirstPerson (Player.cs:24681)?
         → não: desativa e devolve a câmera ao jogo (FIKA FreeCameraController.cs:478 passa a mandar)
Impacto: dano aplicado → Player.ApplyDamageInfo (Player.cs:30463; FikaPlayer.cs:781/1895 chamam base)
         → Postfix BodyCamHitNotePatch → BodyCamHit.OnHit (BodyCamHit.cs:65)
Respiração do jogo: PhraseSpeakerClass.Play (:229-232) → evento OnPhraseTold
         → Player.OnPhraseTold (Player.cs:28844) [Prefix silencia o som local do OnBreath]
         → FikaPlayer.OnPhraseTold (:1284) envia PhrasePacket normalmente
Bala:    GClass897 (:140) → FlyingBulletSoundPlayer.method_1 (:96) → Prefix: distância <= _minMaxRadius.y
         e não acertou o corpo → BodyCamBreath.OnFlyBy (BodyCamBreath.cs:96)
Fim de raid: GameWorld.OnDestroy (:2111) | BaseLocalGame.Stop (:1018, só solo) | InRaid→falso (Plugin.cs:646)
         → BodyCamRaid.RaidTeardown (uma vez por GameWorld) → linha de diagnóstico se Debug Logging
```

## 7. Riscos e dependências

- **Bundle do shader.**
  - **Gerar o arquivo:** depende do usuário abrir o projeto no Unity 2022.3.43f1 e gerar o bundle, que fica fora do git, como o do ICM.
  - **Instalação:** o `bodycam_lens.bundle` vai na pasta do plugin, ao lado da DLL.
  - **Atualização do EFT:** se o jogo trocar a versão do Unity, o bundle precisa ser gerado de novo; o log diz `não foi possível abrir`.
  - **Sem o bundle:** a lente fica desligada, e o resto do mod funciona.
- **FSR/DLSS.**
  - **O que não muda:** o ponto de entrada é o mesmo do 1.1.0 (fim do quadro, imagem final), então o comportamento com upscaler deve ser o atual.
  - **Ainda não verificado:** se o 1.1.0 em si funciona com upscaler. O teste com upscaler ligado e desligado é obrigatório (spec funcional).
  - **Possível falha e plano B:** se a captura do fim do quadro falhar com o upscaler, a alternativa documentada no repositório é o gancho no `DeathFade`, já usado pelo ICM. Essa troca exige uma nova rodada de spec.
- **ICM no mesmo jogo.** Hoje não há conflito: o ICM desenha no `DeathFade`, antes do upscaler, e a lente desenha no fim do quadro. A concussão do ICM aparece por baixo da lente, distorcida por ela. Isso já acontece hoje e não muda.
- **Câmera livre do FIKA.** O gate lê `PointOfView` e não depende de tipo do FIKA, então funciona com o FIKA ausente.
- **Respiração no FIKA.** A respiração ofegante volta a ser enviada aos outros jogadores. Do lado deles, toca a respiração do jogo, porque o BodyCam remoto não existe. É o comportamento pedido.
- **`BaseLocalGame` genérico.** Ver o TODO do §5.1.
- **Ordem de inicialização.** Patches novos entram na lista `_cameraPatches` (`Plugin.cs:455-465`), menos o de fim de raid: `BodyCamWorldDestroyPatch` liga uma vez no `Awake`, como o `BodyCamGameStartedPatch`, para rodar mesmo com o BodyCam desligado.
- **Versão 2.0.0 com GUID `BodyCamera`.** O build do `modded-V2` e o do `modded` não podem ficar instalados juntos.

## 8. Checklist de implementação

**A — Lente**
- [ ] A1. Criar `mods/BodyCamera/unity-shader-project/`: projeto Unity 2022.3.43f1, `BuildBodyCamBundle.cs` (menu "BodyCam → Build Lens Bundle", saída em `mods/BodyCamera/builds/shaders/`), `.gitignore` de `Library/Temp/Logs`, `LEIA-ME.md` no molde do ICM.
- [ ] A2. Escrever `BodyCamLensOnePass.shader` com as etapas do §5.8. Verificar: o bundle é gerado sem erro vermelho no Console.
- [ ] A3. `BodyCamLensBundle.cs`: carga, `Unload(false)`, `isSupported`, aviso no log. Verificar: sem o arquivo, o log mostra o aviso e a lente fica desligada.
- [ ] A4. `BodyCamLens.cs`: rampa da vinheta, sujeira RGBA, `_blurTaps`, `DrawOnePass`; remover os desenhos GL; `ReleaseTextures()`. Verificar: compila; capturas lado a lado antes e depois (spec funcional).

**B — FIKA e lógica**
- [ ] B1. `CameraAllowed` no Prefix e no Postfix da câmera, com a restauração final ao desativar.
- [ ] B2. `BodyCamFlyByPatch` como Prefix por assinatura, com acesso ao raio compilado uma vez.
- [ ] B3. Remover `BodyCamHitShotPatch`; `OnHit` no `BodyCamHitNotePatch`.
- [ ] B4. Trocar `BodyCamBreathSpeakerPatch` por `BodyCamBreathToldPatch` e registrar na lista `_cameraPatches`.
- [ ] B5. Filtro de origem no `BodyCamAmmoPanelPatch`.

**C — Fim de raid**
- [ ] C1. `BodyCamRaid.cs` com `RaidTeardown`, `OnRaidStart` e `Diagnostic`. Resolver o TODO do `BaseLocalGame`.
- [ ] C2. Métodos auxiliares: `ClearStates`, `StateCount`, `BodyCamLeftHand.Clear`/`HoldsPlayer`, `BodyCamOverlay.ClearRaid`, `BodyCamLens.HeldBytes`, `BodyCamSounds.PlayingCount`/`StopAll`.
- [ ] C3. `BodyCamBeep.ResetAudio` com `Destroy`; `_failed` da câmera no cano e `BodyCamAimDot.Reset()` no início de raid.

**D — Robustez**
- [ ] D1. `BodyCamLogThrottle.cs`; aplicar em `Plugin.cs:1390`, `:2089` e `BodyCamRecoil.cs:1357`, `:1370`, `:1395`.
- [ ] D2. `SetPatchActive` com `try` por patch.
- [ ] D3. `DebugOnce` nos 27 `catch` vazios (lista no relatório, `AUD-01-23`).
- [ ] D4. `Force Camera Error` em `Plugin.SecDebug`; `PROPRIEDADES.md` criado com a entrada.

**E — Custo por quadro**
- [ ] E1. Sons: `Stop()` real em `BodyCamSounds` e `BodyCamBreath.SetVolumes`; clipes mantidos na sessão.
- [ ] E2. Relógio da sobreposição por segundo; raios de quina a 20 Hz; `FindCamera` com cache e revalidação quando a câmera fica nula ou desabilitada.
- [ ] E3. Cache em `BodyCamBodyView` (LOD e materiais); grupos do menu por aba.
- [ ] E4. Acesso direto no lugar de reflexão (`BodyCamAimDot`, `BodyCamRecoil`); `Dictionary<Type, Kind>` em `BodyCamHandling`; animação local em cache em `BodyCamRecoil.IsLocalAndActive`.
- [ ] E5. Microfone: destruir o filtro com `Camera Mic` = 0 ou fora da raid; pré-alocar no `Build`.
- [ ] E6. Remover código morto: `BodyCamLookShake.cs`, `CurrentProfile`, `SampleTime`, `StepSpring`, `AddPoint`, `_corners`, `Close`.

**F — Suspeitas (só com teste confirmado)**
- [ ] F1. `AUD-01-07`: se o personagem continuar andando com o F8 aberto, trocar o Prefix que pula `InputManager.Update` (`EFT.InputSystem/InputManager.cs:198`) por um que deixa `UpdateInput` rodar e esvazia só a entrega de comandos. **TODO confirmar** antes de codar: preservar os comandos de soltar tecla (`End*`), que hoje também se perdem. Nova rodada de `/review-technical-spec` só para este ponto.
- [ ] F2. `AUD-01-09`: se os tiros desviarem fora do modo "Weapon" da zona morta, desfazer o deslocamento da raiz da arma em volta de `FirearmController.InitiateShot`, no molde do `BodyCamOverlapPatch` (`BodyCamRecoil.cs:1337`).
- [ ] F3. `AUD-01-25`: a restauração final do B1 já cobre o caso. O teste só confirma.

**G — Fechamento**
- [ ] G1. Versão 2.0.0 em `[BepInPlugin]` (`Plugin.cs:22`), na linha de log (`:541`) e no `.csproj`.
- [ ] G2. `/compile-mod BodyCamera --src modded-V2`: 0 erros, informar versão e tamanho da DLL.
- [ ] G3. Diagrama de sequência em `.diagramas.md`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | §5.1: `RaidTeardown` com identidade do `GameWorld`; `OnDestroy` (`GameWorld.cs:2111`) + `Stop` (`BaseLocalGame-1.cs:1018`) + transição `InRaid`; início já existe (`Plugin.cs:835`). TODO do genérico registrado. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | §5.4 (`ReferenceEquals(main, __instance)` no `OnPhraseTold`), §5.5 (`ApplyDamageInfo`), §5.2 (câmera só existe no jogador local, `CoopGame.cs:354` pela auditoria). O Prefix da bala reage ao som do ouvinte local, que já é local por construção. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: overrides de `OnDestroy`, `ApplyShot`, `ApplyDamageInfo` e `OnPhraseTold` listados com linha; `method_1` por assinatura (§5.4). Ficam por nome, com o risco registrado no relatório (`AUD-01-04`): `GClass2038`, `GClass774`, `GClass2085`, `method_5`, `hashSet_0`, NV/Thermal `method_1`. O try por patch (§5.6) contém a falha. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | `OnPhraseTold`: só `method_33` é pulado e o evento e o pacote seguem (§2). Câmera: devolvida ao jogo antes de a câmera livre assumir (§5.2). Deslocamento da arma: F2 condicionado ao teste. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Todos os fins destroem o `GameWorld` → §5.1. `OnRaidStart` zera a idempotência; `_failed` e `AimDot.Reset` no início (C3). |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3: `Force Camera Error`, bool, padrão `false`, sem efeito quando falso; comportamento com verdadeiro descrito. Nenhuma outra opção muda. |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | Nenhum patch novo chama de volta o alvo. A guarda `_forcing` existente (`BodyCamBodyView.cs:948`) não muda. |
| 8 | Flags/caches validados contra o contexto atual após troca — AP-08 | ✅ | Cache da câmera (E2) revalida quando nula ou desabilitada; cache da animação local (E4) compara identidade; `_failed` e o cache do relógio zeram no início de raid; `_brokenPatches` vale a sessão de propósito (alvo ausente não volta a existir). |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as linhas do §2 foram lidas nesta sessão (`GameWorld.cs:2111`, `BaseLocalGame-1.cs:1018`, `Player.cs:24681/28844/30404/30463`, `PhraseSpeakerClass.cs:229-232`, `FlyingBulletSoundPlayer.cs:17/96-111`, `AmmoCountPanel.cs:19-35`, `InputManager.cs:198-238`) e no FIKA (`FikaPlayer.cs:784/1284`, `CoopGame.cs:718`, `FreeCameraController.cs:478`). |
| 10 | Skill EFT como lever não-inerte — AP-10 | N/A | O item não usa skill do EFT. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | O mod não declara `INetSerializable`. A respiração volta a usar o `PhrasePacket` do próprio FIKA, sem pacote novo. |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-11 | Spec técnica criada via `/create-technical-spec` |
