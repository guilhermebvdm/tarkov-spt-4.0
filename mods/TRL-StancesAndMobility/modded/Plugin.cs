using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using CameraRotationMod.Patches;
using EFT;
using HarmonyLib;
using UnityEngine;
using BepInEx.Bootstrap;
using System.Runtime.CompilerServices;

namespace CameraRotationMod;

// F2 (backlog 002) — modo de scroll do mouse: ciclo circular OU eixo linear fixo.
public enum ScrollMode
{
    Cycle,
    Linear,
}

[BepInPlugin("com.trl.stancesandmobility", "TRL-StancesAndMobility", "2.30.0")]
public class Plugin : BaseUnityPlugin
{
    public static Plugin Instance { get; private set; }

    // CR-01 — false enquanto a config não estiver 100% bindada. Os MonoBehaviours do mod (Plugin.Update,
    // PassiveMountUI.Update) continuam sendo chamados pelo Unity mesmo se o Awake abortar, então TODOS
    // eles têm que checar isto antes de tocar em qualquer ConfigEntry.
    public static bool ConfigReady { get; private set; }

    // ⚠️ MANTER o `public static new` — shadow estático do BaseUnityPlugin.Logger.
    // Sem o `new`, vira shadowing implícito (CS0108) e os helpers static deste mod quebram.
    public static new ManualLogSource Logger;

    // Cause reservada pelo mod para AddStateSpeedLimit — int fora dos valores oficiais
    // de Player.ESpeedLimit (0..8). Documentado no README.
    public const int StanceSpeedLimitCauseId = 9001;
    public static Player.ESpeedLimit StanceSpeedLimitCause => (Player.ESpeedLimit)StanceSpeedLimitCauseId;

    // Indexado pelo enum Stance (Default/Stance1/Stance2/Stance3) — não usar int paralelo.
    public static readonly Dictionary<Stance, StanceConfig> _stanceConfigs = new(4);

    public static readonly Dictionary<string, Sprite> LoadedSprites = new();

    // StaminaMultiplier: <1.0 = drain, 1.0 = vanilla, >1.0 = recovery. ref: fix-01.
    // SnapOnFire (backlog 002 F4): defaults divergem por stance. Stance 0 = false (sentinel).
    // AdsWaypoint (item 017 F1): default por stance (Stance 0 irrelevante — o bind é null).
    // v2.9.0: defaults promovidos da config calibrada do servidor (2026-07-19). Stance 0 é irrelevante (sem pose).
    private static readonly (Stance Stance, string Section, float StaminaMultiplier, bool ModSpeed, int Multiplier, bool ApplyProne, bool SnapOnFire, bool AdsWaypoint)[]
        _stanceDefaults =
    {
        (Stance.Default, Stance0Section, 0.5f,  true,  80,  false, false, true),  // Stance 0: irrelevante
        (Stance.Stance1, Stance1Section, 3.0f,  true,  90,  false, true,  true),  // High Ready
        (Stance.Stance2, Stance2Section, 4.0f,  true,  100, false, true,  false), // Low Ready (waypoint off — pré-mira)
        (Stance.Stance3, Stance3Section, 2.0f,  true,  100, false, false, true),  // Custom (lateral)
    };

    // Section constants (in display order - top to bottom)
    private const string Positions = "Camera Position";
    private const string Settings = "Stance Cycle & Hotkeys";
    private const string ADSDefaults = "ADS Default Values (Advanced)";
    private const string Stance0Section = "Stance 0 - Vanilla";
    // backlog 002 — section renames: nomes refletem os eixos reais de Pitch/Yaw configurados.
    // ⚠️ BREAKING: usuários com .cfg antigo (Ready Up/Ready Down/Custom) terão entries recriadas
    // com defaults — migração manual documentada no changelog do mod.
    private const string Stance1Section = "Stance 1 - High Ready";
    // 06-fix-01: Stance 2 e Stance 3 trocaram de papel. Stance 2 agora é Low Ready (cano desce,
    // alvo do F5 e do fim do eixo Linear); Stance 3 é Custom (lateral, off-axis).
    private const string Stance2Section = "Stance 2 - Low Ready";
    private const string Stance3Section = "Stance 3 - Custom";
    private const string TacSprintSettings = "Tac Sprint Settings (Advanced)";
    private const string DebugSettings = "Debug (Advanced)";
    private const string PassiveMountSettings = "Weapon Mount (Passive)";
    private const string ActiveMountSettings = "Weapon Mount (Active)";
    private const string AnimationSettings = "Animation Speed";

    // Positions
    public static ConfigEntry<bool> _PositionEnabled;
    public static ConfigEntry<float> _ForwardBackwardOffset;
    public static ConfigEntry<float> _UpDownOffset;
    public static ConfigEntry<float> _SidewaysOffset;

    // Settings
    public static ConfigEntry<bool> _EnableStance1;
    public static ConfigEntry<bool> _EnableStance2;
    public static ConfigEntry<bool> _EnableStance3;
    public static ConfigEntry<KeyCode> _StanceToggleKey;
    public static ConfigEntry<bool> _EnableMouseWheelCycle;
    public static ConfigEntry<KeyCode> _MouseWheelModifierKey;
    public static ConfigEntry<float> _StanceTransitionSpeed;
    public static ConfigEntry<float> _ADSTransitionSpeed;
    public static ConfigEntry<float> _StanceKickIntensity;
    public static ConfigEntry<float> _ADSKickDelay;
    // Item 017 (F1): o waypoint virou POR STANCE (StanceConfig.AdsWaypoint/AdsWaypointTime) — sem globais.
    public static ConfigEntry<int> _AdsSpeedCompression;  // item 017 (F3) — % de compressão
    public static ConfigEntry<float> _AdsSpeedPivot;      // item 017 (F3) — centro da compressão
    public static ConfigEntry<float> _StanceOvershootDamping;
    // Item 021 — preserva (default) ou descarta (legado) o tombamento nativo de miras em trilho lateral.
    public static ConfigEntry<bool> _FlattenCantedSightTilt;

    // Item 018 — correr agachado / rastejar rápido (crouch-run + prone-run).
    // Sem tempo de rampa em nenhuma das duas posturas (removido — sem ganho perceptível pro mod).
    public static ConfigEntry<bool> _EnableCrouchRun;
    public static ConfigEntry<float> _CrouchRunSpeedMultiplier;
    // Opcional (default 0 = desligada): o dreno nativo de sprint já se aplica sozinho (o Prefix do
    // crouch-run chama movementContext.EnableSprint(), que aciona o dreno vanilla) — essa sobretaxa é
    // só pra quem quer um custo extra por cima. Removida em 2026-09-09, re-adicionada a pedido do
    // usuário no mesmo dia.
    public static ConfigEntry<float> _CrouchRunStaminaSurcharge;
    // Pedido do usuário (2026-09-10): com a postura já perto de em pé (ex.: 0.8~0.9), o jogador espera
    // o sprint vanilla normal (levanta e corre em pé), não o boost agachado — mesmo sem estar
    // exatamente em PoseLevel==1. Abaixo do limiar → crouch-run; no limiar ou acima → sprint vanilla.
    public static ConfigEntry<float> _CrouchRunPoseThreshold;
    public static ConfigEntry<bool> _EnableProneRun;
    public static ConfigEntry<bool> _EnableProneHandsBusyBlock;
    public static ConfigEntry<float> _ProneRunSpeedMultiplier;
    // Mantida: o prone-run NÃO aciona o dreno nativo de sprint (ProneMoveStateClass.EnableSprint
    // nunca chama Physical.Sprint()) — sem esta sobretaxa, o prone-run seria de graça.
    public static ConfigEntry<float> _ProneRunStaminaSurcharge;
    // Bug 2026-09-09: piso do multiplicador de Animator.speed quando o scroll wheel nativo reduz a
    // velocidade em prone. Sem piso, o Animator INTEIRO (não só a locomoção) toca em câmera lenta.
    public static ConfigEntry<float> _ProneRunMinSpeedFloor;

    // Hold Breath
    public static ConfigEntry<float> _HoldBreathOxygenDrain;
    public static ConfigEntry<bool> _EnableCustomBreathAudio;
    public static ConfigEntry<float> _BreathInVolume;
    public static ConfigEntry<float> _BreathOutVolume;
    public static ConfigEntry<float> _HeartbeatVolume;

    // Oxygen UI
    public static ConfigEntry<bool> _EnableOxygenUI;
    public static ConfigEntry<float> _OxygenUIPosX;
    public static ConfigEntry<float> _OxygenUIPosY;
    public static ConfigEntry<float> _OxygenUIWidth;
    public static ConfigEntry<float> _OxygenUIHeight;

    // backlog 002 F1 — substitui `Use Only Stances` (lógica invertida). True = Stance 0 entra no ciclo.
    public static ConfigEntry<bool> _IncludeStance0InCycle;
    // backlog 002 F2 — modo de scroll do mouse (Cycle circular OU Linear eixo fixo).
    public static ConfigEntry<ScrollMode> _MouseWheelScrollMode;
    // backlog 002 F3 — teclas dedicadas por stance (KeyCode.None = sem hotkey).
    public static ConfigEntry<KeyCode> _Stance0Hotkey;
    public static ConfigEntry<KeyCode> _Stance1Hotkey;
    public static ConfigEntry<KeyCode> _Stance2Hotkey;
    public static ConfigEntry<KeyCode> _Stance3Hotkey;
    // backlog 002 F4 — limiar (ms) entre press e release para classificar clique único.
    public static ConfigEntry<int> _SnapFireThreshold;
    // ref: CR-01-06 — timeout (s) do stale guard do snap intercept (cobre weapon swap durante hold).
    public static ConfigEntry<float> _SnapStaleTimeoutSec;
    // backlog 002 F5 — iniciar raid em Stance 2 - Low Ready (set imediato sem animação).
    public static ConfigEntry<bool> _StartInLowReadyOnRaidBegin;

    // Item 020 (F5) / CR-05 — aqui viviam 4 refs a `ConfigurationManagerAttributes` e o cache de reflexão
    // do ConfigurationManager, usados para esconder/mostrar os toggles de ciclo conforme o modo de scroll.
    // O MP-02-04 já tinha decidido que os 4 ficam SEMPRE visíveis (governam também o ciclo da tecla V), o
    // que deixou o mecanismo inerte: `Browsable` era fixado em `true` e o único efeito restante era mandar
    // o ConfigurationManager reconstruir a lista inteira de opções a cada mudança do modo de scroll.
    // Removido — os `Order` agora vão inline no `Config.Bind`.

    // backlog 002 F4 (06-fix-01) — patch target: Player.FirearmController.SetTriggerPressed
    // (NÃO nested operation). Resolvido por reflection no Awake.
    // ref: Player.cs:13668 — `public virtual void SetTriggerPressed(bool pressed)` na própria
    // FirearmController; roteia para CurrentOperation. Patchar aqui captura todos os fire inputs
    // ANTES da virtual dispatch para overrides (que tipicamente não chamam base).
    // null = F4 desabilitado.
    public static MethodBase FirearmControllerSetTrigger { get; private set; }

    // ADS Default Values
    public static ConfigEntry<bool> _ResetOnADS;
    public static ConfigEntry<float> _ADSHandsPitchRotation;
    public static ConfigEntry<float> _ADSHandsYawRotation;
    public static ConfigEntry<float> _ADSHandsRollRotation;
    public static ConfigEntry<float> _ADSHandsForwardBackwardOffset;
    public static ConfigEntry<float> _ADSHandsUpDownOffset;
    public static ConfigEntry<float> _ADSHandsSidewaysOffset;

    // Stance 1
    public static ConfigEntry<bool> _Stance1SprintAnimationEnabled;
    public static ConfigEntry<float> _Stance1HandsPitchRotation;
    public static ConfigEntry<float> _Stance1HandsYawRotation;
    public static ConfigEntry<float> _Stance1HandsRollRotation;
    public static ConfigEntry<float> _Stance1HandsForwardBackwardOffset;
    public static ConfigEntry<float> _Stance1HandsUpDownOffset;
    public static ConfigEntry<float> _Stance1HandsSidewaysOffset;

    // Stance 2
    public static ConfigEntry<bool> _Stance2SprintAnimationEnabled;
    public static ConfigEntry<float> _Stance2HandsPitchRotation;
    public static ConfigEntry<float> _Stance2HandsYawRotation;
    public static ConfigEntry<float> _Stance2HandsRollRotation;
    public static ConfigEntry<float> _Stance2HandsForwardBackwardOffset;
    public static ConfigEntry<float> _Stance2HandsUpDownOffset;
    public static ConfigEntry<float> _Stance2HandsSidewaysOffset;

    // Stance 3
    public static ConfigEntry<bool> _Stance3SprintAnimationEnabled;
    public static ConfigEntry<float> _Stance3HandsPitchRotation;
    public static ConfigEntry<float> _Stance3HandsYawRotation;
    public static ConfigEntry<float> _Stance3HandsRollRotation;
    public static ConfigEntry<float> _Stance3HandsForwardBackwardOffset;
    public static ConfigEntry<float> _Stance3HandsUpDownOffset;
    public static ConfigEntry<float> _Stance3HandsSidewaysOffset;

    // Tac Sprint Settings
    public static ConfigEntry<float> _TacSprintWeightLimit;
    public static ConfigEntry<float> _TacSprintWeightLimitBullpup;
    public static ConfigEntry<int> _TacSprintLengthLimit;
    public static ConfigEntry<float> _TacSprintErgoLimit;
    public static ConfigEntry<float> _TacSprintResetDelay;

    // Debug
    public static ConfigEntry<bool> _DebugApplyInHideout;
    public static ConfigEntry<bool> _DebugTransitionMetrics; // item 017 (F0)

    // FOV Settings

    // Weapon Mount (Active) — Item 015
    public static ConfigEntry<bool> _BlockActiveMountInStance;

    // Weapon Mount (Passive) — Item 011
    public static ConfigEntry<bool> _EnablePassiveMount;
    public static ConfigEntry<float> _PassiveRecoilMultiplier;
    public static ConfigEntry<float> _PassiveSwayMultiplier;
    public static ConfigEntry<bool> _PassiveStaminaSave;
    public static ConfigEntry<bool> _DebugStaminaState;   // item 012 — toggle do overlay/log de estado de stamina
    public static ConfigEntry<bool> _DebugAdsSpeed;       // item 017 F3 — overlay nativo→comprimido do ADS speed
    public static ConfigEntry<bool> _DebugSpeedLimits;    // P-11.1 — overlay das causas de teto de velocidade
    public static ConfigEntry<bool> _DebugProneRun;       // item 018 (spy) — overlay do estado real do prone-run
    public static ConfigEntry<bool> _ShowMountIcon;

    // Animation Settings (Item 005)
    public static ConfigEntry<float> _CrouchSpeedMultiplier;
    public static ConfigEntry<float> _LeanSpeedMultiplier;

    // Movement & Inertia Settings (Item 007)
    public static ConfigEntry<float> _InertiaMultiplier;
    public static ConfigEntry<float> _WalkSpeedMultiplier;
    public static ConfigEntry<float> _SprintSpeedMultiplier;

    // Action Stance Settings (Item 008)
    public static ConfigEntry<bool> _EnableActionStanceSwap;

    // Manual Chambering & Bolt Action (Item 010)
    public static ConfigEntry<bool> _EnableManualChambering;

    // O "Enable Manual Chambering" e o unico interruptor de uso normal. As sub-opcoes (avancadas) so valem com o mestre ligado.
    public static bool ManualBoltOn => _EnableManualChambering != null && _EnableManualChambering.Value && _EnableManualBoltAction != null && _EnableManualBoltAction.Value;
    public static bool ManualPumpOn => _EnableManualChambering != null && _EnableManualChambering.Value && _EnableManualPumpAction != null && _EnableManualPumpAction.Value;
    public static bool ManualRevolverOn => _EnableManualChambering != null && _EnableManualChambering.Value && _EnableManualRevolverHammer != null && _EnableManualRevolverHammer.Value;
    public static bool KeepSlideOpenOn => _EnableManualChambering != null && _EnableManualChambering.Value && _KeepSlideOpenOnReload != null && _KeepSlideOpenOnReload.Value;
    public static ConfigEntry<bool> _ManualChamberingOnRaidStart;
    public static ConfigEntry<bool> _ManualChamberingOnReload;
    public static ConfigEntry<bool> _EnableManualBoltAction;
    public static ConfigEntry<bool> _EnableManualPumpAction;
    public static ConfigEntry<float> _ManualPumpHoldOffset;
    public static ConfigEntry<float> _DryRackHammerArmPoint;
    public static ConfigEntry<float> _DryRackSlideLockPoint;
    public static ConfigEntry<bool> _EnableManualRevolverHammer;
    public static ConfigEntry<float> _ManualRevolverHoldPoint;
    public static ConfigEntry<bool> _KeepSlideOpenOnReload;
    public static ConfigEntry<float> _KeepSlideOpenCutOffset;
    public static ConfigEntry<float> _KeepSlideOpenCutPoint;
    public static ConfigEntry<float> _KeepSlideOpenReleaseBlend;
    public static ConfigEntry<KeyCode> _DebugForceMalfKey;
    public static ConfigEntry<EFT.InventoryLogic.Weapon.EMalfunctionState> _DebugForceMalfType;

    // Weapon Inspection (Item 019 & Mag Check Delay)
    public static ConfigEntry<bool> _ShowChamberAmmoOnCheck;
    public static ConfigEntry<bool> _EnableMagCheckDelay;
    public static ConfigEntry<float> _MagCheckDelaySeconds;

    public void Awake()
    {
        Instance = this;
        Logger = base.Logger;
        Logger.LogInfo("Plugin TRL-StancesAndMobility is loaded!");
        Logger.LogInfo($"Camera Rotation Mod has loaded!");

        // backlog 002 F4 (06-fix-01) — resolver Player.FirearmController.SetTriggerPressed por reflection.
        // Patch target trocado de operation-base para o método de roteamento da FC (virtual dispatch
        // bypassa Harmony quando override não chama base — só 1 de 14 overrides chama).
        ResolveFirearmControllerSetTrigger();

        // CR-01 — ORDEM CRÍTICA: bindar a config ANTES de ativar qualquer patch.
        // Incidente de 2026-07-12: um Config.Bind com '=' no nome da key (proibido pelo BepInEx)
        // lançou no MEIO do Awake. Como os patches eram ativados ANTES dos binds, os ~35 patches
        // ficaram vivos com toda ConfigEntry posterior em null → NullReferenceException por frame,
        // em loop, dentro da raid. Com esta ordem, um bind que falhe deixa o mod INERTE (nenhum
        // patch aplicado) e o jogo roda vanilla — um erro no log em vez de um dilúvio.
        try
        {
            BindAllConfig();
            ConfigReady = true;
        }
        catch (System.Exception ex)
        {
            ConfigReady = false;
            enabled = false; // impede Plugin.Update de rodar com config pela metade
            Logger.LogError($"[BOOT] Config.Bind falhou — o mod está DESATIVADO neste boot e NENHUM " +
                            $"patch foi aplicado (o jogo roda vanilla). Corrija a config e reinicie. {ex}");
            return;
        }

        EnableEverything();
    }

    /// <summary>
    /// Todas as Config.Bind. A ORDEM INTERNA é significativa: o ConfigurationManager ordena as seções
    /// do F12 por ordem de descoberta (primeira Config.Bind de cada seção) — não reordenar os binds.
    /// </summary>
    private void BindAllConfig()
    {
        // ========================================
        // MANUAL CHAMBERING & BOLT ACTION
        // ========================================
        _EnableManualChambering = Config.Bind(
            "Manual Chambering",
            "Enable Manual Chambering",
            false,
            new ConfigDescription("Master toggle for Manual Chambering. Off = vanilla behavior in ALL scenarios (safe kill-switch). Rack the bolt with the native 'Chamber/Unload' key (Shift + T) when the chamber is empty and there is ammo in the magazine.\n\nInterruptor mestre do Manual Chambering. Desligado = comportamento vanilla em TODOS os cenários (kill-switch seguro). Puxe o ferrolho com a tecla nativa 'Chamber/Unload' (Shift + T) quando a câmara estiver vazia e houver munição no carregador.",
            null,
            new ConfigurationManagerAttributes { Order = 70 }));

        _ManualChamberingOnRaidStart = Config.Bind(
            "Manual Chambering",
            "Manual Chambering On Raid Start",
            true,
            new ConfigDescription(
                "When enabled, a weapon that starts the raid with an empty chamber does NOT auto-load the first round on spawn — rack the bolt manually. Off = vanilla at raid start. Takes effect NEXT RAID.\n\nQuando ativado, a arma que inicia a raid com a câmara vazia NÃO carrega a primeira bala automaticamente no spawn — puxe o ferrolho manualmente. Desligado = vanilla no início da raid. Efetivo na PRÓXIMA RAID.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 69 }));

        _ManualChamberingOnReload = Config.Bind(
            "Manual Chambering",
            "Manual Chambering On Reload",
            true,
            new ConfigDescription(
                "When enabled, reloading with an empty chamber does NOT auto-load the first round after inserting the magazine — rack the bolt manually. Off = vanilla on reload. Real time.\n\nQuando ativado, recarregar com a câmara vazia NÃO carrega automaticamente a primeira bala após inserir o carregador — puxe o ferrolho manualmente. Desligado = vanilla no reload. Tempo real.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 68 }));

        _EnableManualBoltAction = Config.Bind(
            "Manual Chambering",
            "Enable Manual Bolt Action",
            true,
            new ConfigDescription(
                "When enabled, firing bolt-action rifles (Mosin, SV-98, DVL-10, M700, T-5000, etc.) will NOT cycle the bolt automatically upon releasing the trigger. Cycle the bolt manually using the Chamber key (Shift + T).\n\nQuando ativado, disparar rifles de ferrolho (Mosin, SV-98, DVL-10, M700, T-5000, etc.) NÃO ciclará o ferrolho automaticamente ao soltar o gatilho. Cicle o ferrolho manualmente usando o comando de Chamber (Shift + T).",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 67 }));

        _EnableManualPumpAction = Config.Bind(
            "Manual Chambering",
            "Enable Manual Pump Action",
            true,
            new ConfigDescription(
                "When enabled, firing pump-action shotguns (Remington 870, MP-133, KS-23M, Mossberg 590A1 and the Benelli M3 in pump mode) will NOT pump the action automatically after firing. Pump the action manually using the Chamber key (Shift + T).\n\nQuando ativado, disparar escopetas de bomba (Remington 870, MP-133, KS-23M) NÃO ciclará a bomba automaticamente após o disparo. Bombeie manualmente usando o comando de Chamber (Shift + T).",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 66 }));

        _EnableManualRevolverHammer = Config.Bind(
            "Manual Chambering",
            "Enable Manual Revolver Hammer",
            true,
            new ConfigDescription(
                "When enabled, revolvers fired in single action (hammer mode) will NOT re-cock the hammer automatically after the shot: the hammer stays down until you cock it with the Chamber key (Shift + T). Pulling the trigger with the hammer down does nothing. Switching to double action fires normally. Only revolvers that have the cocking animation (Chiappa Rhino family).\n\nQuando ativado, revólveres disparados em ação simples NÃO engatilham o cão automaticamente depois do tiro: o cão fica baixo até você engatilhar com o comando de Chamber (Shift + T). Puxar o gatilho com o cão baixo não faz nada. Trocar para ação dupla dispara normalmente. Só vale para revólveres que têm a animação de engatilhar (família Chiappa Rhino).",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 65 }));

        _ManualRevolverHoldPoint = Config.Bind(
            "Manual Chambering",
            "Manual Revolver Cut Point",
            0.80f,
            new ConfigDescription(
                "Where (normalized time of the fire animation) the revolver shot animation is cut back to idle, before the automatic cocking starts. The revolver fire animation advances about 0.1 per frame, so a point too close to 1.0 can be skipped and the cocking starts by itself; the hammer-fall event is at 0.7. Lower cuts the recoil short, higher risks missing the cut.\n\nOnde (tempo normalizado da animação de tiro) a animação do revólver é cortada para o idle, antes de o engatilhar automático começar. A animação de tiro do revólver avança uns 0,1 por quadro, então um ponto perto de 1,0 pode ser pulado e o engatilhar começa sozinho; a queda do cão acontece em 0,7. Menor corta o recuo, maior corre o risco de perder o corte.",
                new AcceptableValueRange<float>(0.5f, 0.99f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 59 }));

        _DryRackSlideLockPoint = Config.Bind(
            "Manual Chambering",
            "Dry Rack: Slide Lock Point",
            0.45f,
            new ConfigDescription(
                "When you rack a pistol/rifle whose magazine is in but empty (chamber empty), the slide locks back like in real life. This is the point of the rack animation (0 to 1) at which the slide stop engages. Lower = locks earlier in the pull; higher = the slide starts to go forward before it locks.\n\nAo ciclar uma arma com o carregador encaixado mas vazio (câmara vazia), o ferrolho trava para trás como na vida real. Este é o ponto da animação (0 a 1) em que a trava engata. Menor = trava mais cedo no puxão; maior = o ferrolho começa a voltar antes de travar.",
                new AcceptableValueRange<float>(0.05f, 0.95f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 57 }));

        _DryRackHammerArmPoint = Config.Bind(
            "Manual Chambering",
            "Manual Cycle: Hammer Arm Point",
            0.42f,
            new ConfigDescription(
                "When you cycle a weapon by hand (Shift + T, with an empty chamber or after a shot), the point of the rack animation (0 to 1) at which the hammer visibly cocks. Too low and the hammer moves before the operator pulls the bolt; too high and it cocks only at the very end of the animation.\n\nAo ciclar uma arma à mão (Shift + T, com a câmara vazia ou depois de um tiro), o ponto da animação (0 a 1) em que o cão arma visivelmente. Muito baixo e o cão se move antes de o operador puxar o ferrolho; muito alto e ele só arma no final da animação.",
                new AcceptableValueRange<float>(0.05f, 0.95f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 58 }));

        _ManualPumpHoldOffset = Config.Bind(
            "Manual Chambering",
            "Manual Pump Hold Point Offset",
            -0.1f,
            new ConfigDescription(
                "Fine-tunes WHERE the shot animation stops before the pump stroke when Manual Pump Action is on (normalized time of the fire animation, added to a per-shotgun default). Negative = stops earlier, positive = later. If the pump visibly starts moving before the hands freeze, lower it; if the recoil looks cut short, raise it.\n\nAjusta ONDE a animação de tiro para antes do bombeamento quando o Manual Pump Action está ligado (tempo normalizado da animação, somado a um padrão por escopeta). Negativo = para antes, positivo = para depois. Se a bomba começar a se mover antes de a mão parar, diminua; se o recuo parecer cortado, aumente.",
                new AcceptableValueRange<float>(-0.15f, 0.15f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 64 }));

        _KeepSlideOpenOnReload = Config.Bind(
            "Manual Chambering",
            "Keep Slide Open On Reload",
            true,
            new ConfigDescription(
                "When a weapon with a bolt catch is locked open after the last shot, reloading does NOT close the slide: it stays back until you release it with the Chamber key (Shift + T). Experimental - needs Manual Chambering On Reload. Turn off to restore the old behaviour (the slide closes on reload).\n\nQuando uma arma com trava de ferrolho está travada aberta após o último tiro, recarregar NÃO fecha a capa: ela fica para trás até você soltá-la com o comando de Chamber (Shift + T). Experimental - precisa do Manual Chambering On Reload. Desligue para voltar ao comportamento antigo (a capa fecha na recarga).",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 63 }));

        _KeepSlideOpenReleaseBlend = Config.Bind(
            "Manual Chambering",
            "Keep Slide Open: Release Blend (s)",
            0.12f,
            new ConfigDescription(
                "When the slide is released with the Chamber key (Shift + T) after a reload, how long (seconds) the hands blend from the idle pose into the 'press the slide stop' animation. 0 = hard cut (the hands snap); higher = smoother but the gesture starts later.\n\nQuando a trava é solta com o comando de Chamber (Shift + T) após uma recarga, quanto tempo (segundos) as mãos levam para se misturar da pose de idle para a animação de 'apertar a trava'. 0 = corte seco (as mãos pulam); maior = mais suave, mas o gesto demora a começar.",
                new AcceptableValueRange<float>(0f, 0.4f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 60 }));

        _KeepSlideOpenCutPoint = Config.Bind(
            "Manual Chambering",
            "Keep Slide Open: Reload Cut Point",
            0.72f,
            new ConfigDescription(
                "When the slide is kept open on reload: the point of the 'RELOAD IN' animation (0 to 1) at which the reload is cut back to idle, AFTER the magazine has seated (about 0.71) and BEFORE the 'press the slide stop' gesture starts (about 0.81 to 0.93, which also cocks the hammer). Lower = cuts earlier; higher = the gesture may start to show. If the cut happens too late, the 'Cut Offset' fallback below cuts as soon as the gesture state begins.\n\nQuando o ferrolho é mantido aberto na recarga: o ponto da animação 'RELOAD IN' (0 a 1) em que a recarga é cortada para o idle, DEPOIS de o carregador assentar (cerca de 0,71) e ANTES de o gesto de 'apertar a trava' começar (cerca de 0,81 a 0,93, que também arma o cão). Menor = corta mais cedo; maior = o gesto pode começar a aparecer. Se o corte vier tarde demais, o 'Cut Offset' abaixo corta assim que o estado do gesto começa.",
                new AcceptableValueRange<float>(0.3f, 0.99f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 61 }));

        _KeepSlideOpenCutOffset = Config.Bind(
            "Manual Chambering",
            "Keep Slide Open: Cut Offset (s)",
            0f,
            new ConfigDescription(
                "Fine-tune: seconds AFTER the reload animation enters the 'press the slide stop' state (RELOAD CATCH END) before it is cut back to idle. 0 = cut exactly before the gesture starts. Raise it only if the cut looks too early.\n\nAjuste fino: segundos DEPOIS de a animação de recarga entrar no estado de 'apertar a trava' (RELOAD CATCH END) até ser cortada para o idle. 0 = corta exatamente antes de o gesto começar. Aumente só se o corte parecer cedo demais.",
                new AcceptableValueRange<float>(0f, 0.8f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 62 }));

        _DebugForceMalfKey = Config.Bind(
            "Manual Chambering",
            "Debug: Force Malfunction Key",
            KeyCode.Insert,
            new ConfigDescription(
                "TEST ONLY. Press in raid to toggle 'force a malfunction on every shot' (type set below), so you can test the deferred malfunction without waiting for RNG. Turns itself off at raid end.\n\nSOMENTE TESTE. Aperte em raid para ligar/desligar 'forçar pane em todo tiro' (tipo definido abaixo), para testar a pane adiada sem esperar o RNG. Desliga sozinho no fim da raid.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 3 }));

        _DebugForceMalfType = Config.Bind(
            "Manual Chambering",
            "Debug: Forced Malfunction Type",
            EFT.InventoryLogic.Weapon.EMalfunctionState.Jam,
            new ConfigDescription(
                "TEST ONLY. Which malfunction the debug key forces: Jam (stuck casing), SoftSlide, HardSlide, Feed (failure to feed) or Misfire. Not every type makes sense for every weapon.\n\nSOMENTE TESTE. Qual pane a tecla de debug força: Jam (estojo preso), SoftSlide, HardSlide, Feed (falha de alimentação) ou Misfire. Nem todo tipo faz sentido para toda arma.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 2 }));

        // ========================================
        // WEAPON INSPECTION (Item 019)
        // ========================================
        _ShowChamberAmmoOnCheck = Config.Bind(
            "Weapon Inspection",
            "Show Chamber Ammo On Check",
            true,
            new ConfigDescription(
                "When enabled, checking the chamber in-raid shows the same on-screen panel as the magazine check, telling you whether a round is chambered and which one. Vanilla shows nothing on the HUD when you check the chamber. Local only (not synced over Fika).\n\nQuando ativado, checar a câmara na raid mostra o mesmo painel do check de carregador, indicando se há bala na câmara e qual é. O vanilla não mostra nada no HUD ao checar a câmara. Só local (não sincroniza no Fika).",
                null,
                new ConfigurationManagerAttributes { Order = 67 }));

        // ref: CR-01-02 (item 023) — tooltips corrigidos: este delay também atrasa a checagem de câmara
        // (item 019), já que as duas convergem no mesmo EftBattleUIScreen.ShowAmmoDetails
        // (ver backlog/023-atraso-checagem-carregador-02-spec-tech.md §1/§6). Nomes das props mantidos
        // (renomear resetaria o valor salvo do usuário — repo-workflow-best-practices §7).
        _EnableMagCheckDelay = Config.Bind(
            "Weapon Inspection",
            "Enable Magazine Check Delay",
            true,
            new ConfigDescription(
                "When enabled, checking the magazine OR the chamber in-raid delays the on-screen ammo HUD by a realistic duration instead of showing instantly at frame 0. Both checks share the same panel and the same delay.\n\nQuando ativado, checar o carregador OU a câmara na raid atrasa a exibição do HUD de munição por um tempo realista em vez de mostrar instantaneamente no frame 0. As duas checagens compartilham o mesmo painel e o mesmo atraso.",
                null,
                new ConfigurationManagerAttributes { Order = 66 }));

        _MagCheckDelaySeconds = Config.Bind(
            "Weapon Inspection",
            "Magazine Check Delay Seconds",
            1.0f, // validado in-game pelo usuário (2026-09-22, item 023) — 2.0 era o valor original ad-hoc, nunca calibrado
            new ConfigDescription(
                "Seconds to wait before displaying the ammo status HUD during a magazine OR chamber check animation.\n\nSegundos de espera antes de exibir o HUD de situação de munição durante a animação de checagem do carregador OU da câmara.",
                new AcceptableValueRange<float>(0.5f, 4.0f),
                new ConfigurationManagerAttributes { Order = 65 }));


        // ========================================
        // POSITIONS (Order 68-65)
        // ========================================
        _PositionEnabled = Config.Bind(
            Positions,
            "Enable Camera Position",
            true,
            new ConfigDescription("Enable or disable camera position offsets.\n\nLiga ou desliga os ajustes de posição da câmera.",
            null,
            new ConfigurationManagerAttributes { Order = 68 }));

        _ForwardBackwardOffset = Config.Bind(
            Positions,
            "Forward/Backward Offset",
            0f,
            new ConfigDescription("Camera position forward/backward (positive = forward).\n\nPosição da câmera para frente/trás (positivo = frente).",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 67 }));

        _UpDownOffset = Config.Bind(
            Positions,
            "Up/Down Offset",
            0.02f,
            new ConfigDescription("Camera position up/down (positive = up).\n\nPosição da câmera para cima/baixo (positivo = cima).",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 66 }));

        _SidewaysOffset = Config.Bind(
            Positions,
            "Sideways Offset",
            0f,
            new ConfigDescription("Camera position left/right (positive = right).\n\nPosição da câmera para os lados (positivo = direita).",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 65 }));

        // ========================================
        // SETTINGS (Order 65 → 48)
        // ========================================
        const string GeneralSection = "Stance Transition & Kick";

        // backlog 002 F1 — substitui `Use Only Stances` (lógica invertida).
        _IncludeStance0InCycle = Config.Bind(
            Settings,
            "Include Stance 0 - Vanilla in Cycle",
            false,
            new ConfigDescription(
                "When enabled, Stance 0 (Vanilla) is included in the stance cycle. " +
                "Replaces the old `Use Only Stances` toggle (inverted logic, clearer naming). " +
                "Always affects the V key cycle; affects mouse scroll only when Mouse Wheel Scroll Mode = Cycle.\n\nQuando ativado, a Stance 0 (Vanilla) entra no ciclo de posturas. Substitui o antigo `Use Only Stances` (lógica invertida, nome mais claro). Sempre afeta o ciclo da tecla V; afeta o scroll do mouse apenas quando Mouse Wheel Scroll Mode = Cycle.",
                null,
                new ConfigurationManagerAttributes { Order = 65 }));

        _EnableStance1 = Config.Bind(
            Settings,
            "Enable Stance 1 - High Ready in Cycle",
            true,
            new ConfigDescription("When enabled, Stance 1 is included in the stance cycle. When disabled, Stance 1 is skipped.\n\nQuando ativado, a Stance 1 entra no ciclo de posturas. Quando desativado, a Stance 1 é pulada.",
            null,
            new ConfigurationManagerAttributes { Order = 64 }));

        _EnableStance2 = Config.Bind(
            Settings,
            "Enable Stance 2 - Low Ready in Cycle",
            true,
            new ConfigDescription("When enabled, Stance 2 is included in the stance cycle. When disabled, Stance 2 is skipped.\n\nQuando ativado, a Stance 2 entra no ciclo de posturas. Quando desativado, a Stance 2 é pulada.",
            null,
            new ConfigurationManagerAttributes { Order = 63 }));

        _EnableStance3 = Config.Bind(
            Settings,
            "Enable Stance 3 - Custom in Cycle",
            true,
            new ConfigDescription("When enabled, Stance 3 is included in the stance cycle. When disabled, Stance 3 is skipped.\n\nQuando ativado, a Stance 3 entra no ciclo de posturas. Quando desativado, a Stance 3 é pulada.",
            null,
            new ConfigurationManagerAttributes { Order = 62 }));

        _StanceToggleKey = Config.Bind(
            Settings,
            "Stance Toggle Hotkey",
            KeyCode.None,
            new ConfigDescription("Press this key to cycle through enabled stances: Default → Stance 1 → Stance 2 → Stance 3 → Default\n\nPressione esta tecla para percorrer as posturas ativas: Default → Stance 1 → Stance 2 → Stance 3 → Default",
            null,
            new ConfigurationManagerAttributes { Order = 61 }));

        _EnableMouseWheelCycle = Config.Bind(
            Settings,
            "Enable Mouse Wheel Stance Cycle",
            true,
            new ConfigDescription("When enabled, hold the modifier key and scroll mouse wheel to cycle stances\n\nQuando ativado, segure a tecla modificadora e gire a roda do mouse para percorrer as posturas",
            null,
            new ConfigurationManagerAttributes { Order = 60 }));

        _MouseWheelModifierKey = Config.Bind(
            Settings,
            "Mouse Wheel Modifier Key",
            KeyCode.LeftAlt,
            new ConfigDescription("Hold this key while scrolling mouse wheel to cycle stances (when mouse wheel cycling is enabled)\n\nSegure esta tecla enquanto gira a roda do mouse para percorrer as posturas (quando o ciclo pela roda do mouse está ativado)",
            null,
            new ConfigurationManagerAttributes { Order = 59 }));

        // backlog 002 F2 — modo de scroll: Cycle (circular) ou Linear (eixo fixo).
        // Order 58 (slot livre por `Use Only Stances` removido) — evita colisão com ModifierKey (PA-04-01).
        _MouseWheelScrollMode = Config.Bind(
            Settings,
            "Mouse Wheel Scroll Mode",
            ScrollMode.Linear,
            new ConfigDescription(
                "Cycle = circular, respects per-stance cycle toggles. " +
                "Linear = fixed axis: Stance 1 (top) ↔ Stance 0 (center) ↔ Stance 2 (bottom); Stance 3 is off-axis (only via dedicated hotkey).\n\nCycle = circular, respeita os toggles de ciclo de cada postura. Linear = eixo fixo: Stance 1 (topo) ↔ Stance 0 (centro) ↔ Stance 2 (base); a Stance 3 fica fora do eixo (só pela hotkey dedicada).",
                null,
                new ConfigurationManagerAttributes { Order = 58 }));

        // PA-03-04: SettingChanged via método nomeado (não lambda) — permite unsubscribe no OnDestroy.

        _StanceTransitionSpeed = Config.Bind(
            GeneralSection,
            "Stance Transition Speed",
            0.6f,
            new ConfigDescription("Speed multiplier for switching BETWEEN STANCES (including back to the default view). Does not affect aiming — see ADS Transition Speed.\n\nMultiplicador de velocidade da troca ENTRE POSTURAS (incluindo a volta para a visão padrão). Não afeta a mira — veja ADS Transition Speed.",
            new AcceptableValueRange<float>(0.1f, 5.0f),
            new ConfigurationManagerAttributes { Order = 98 }));

        _ADSTransitionSpeed = Config.Bind(
            GeneralSection,
            "ADS Transition Speed",
            0.9f,
            new ConfigDescription("Speed multiplier for RAISING AND LOWERING THE SIGHTS (aiming in and out). Split from Stance Transition Speed, which used to drive both.\n\nMultiplicador de velocidade de LEVANTAR E BAIXAR A MIRA (entrar e sair do ADS). Separado do Stance Transition Speed, que antes controlava os dois.",
            new AcceptableValueRange<float>(0.1f, 5.0f),
            new ConfigurationManagerAttributes { Order = 97 }));

        _StanceKickIntensity = Config.Bind(
            GeneralSection,
            "Stance Kick Intensity (Toward the Chest)",
            -0.025f,
            new ConfigDescription("How much the weapon kicks towards your chest when changing stances or ADS. Negative values pull it towards you.\n\nQuanto a arma recua em direção ao seu peito ao trocar de postura ou mirar (ADS). Valores negativos puxam a arma em sua direção.",
            new AcceptableValueRange<float>(-0.3f, 0.3f),
            new ConfigurationManagerAttributes { Order = 97 }));

        _ADSKickDelay = Config.Bind(
            GeneralSection,
            "ADS Kick Delay (In)",
            0.15f,
            new ConfigDescription("Delay in seconds before the kick is applied when entering ADS. Use this to sync the kick with the end of the ADS animation.\n\nAtraso em segundos antes de aplicar o kick ao entrar em ADS. Use para sincronizar o kick com o fim da animação de mira.",
            // MP-02-06: faixa 0–2 (não 0–1). O ConfigurationManager renderiza todo float de faixa
            // exatamente 0–1 como PORCENTAGEM sem caixa de valor — o slider mostrava "15%" para 0,15 s.
            new AcceptableValueRange<float>(0f, 2f),
            new ConfigurationManagerAttributes { Order = 96 }));

        _StanceOvershootDamping = Config.Bind(
            GeneralSection,
            "Stance Overshoot Damping (Lower Means More Bounce)",
            15.0f,
            new ConfigDescription("Damping for the spring physics. Lower values mean more overshoot/bounce. Default is 15.\n\nAmortecimento da física de mola. Valores menores geram mais overshoot/quicada. Padrão é 15.",
            new AcceptableValueRange<float>(1f, 30.0f),
            new ConfigurationManagerAttributes { Order = 95 }));

        // Item 021 — antes o mod descartava incondicionalmente o tombamento nativo de miras em trilho
        // lateral (canted/off-axis); default false preserva o comportamento vanilla.
        _FlattenCantedSightTilt = Config.Bind(
            GeneralSection,
            "Straighten Weapon On Canted Sights",
            false,
            new ConfigDescription(
                "When enabled, keeps the weapon perfectly straight even when aiming with a sight mounted on a side rail (canted/off-axis sight), ignoring the game's native tilt for that sight. When disabled (default), the weapon tilts naturally like in vanilla.\n\nQuando ativado, mantém a arma sempre reta mesmo ao mirar com uma mira montada em trilho lateral (mira inclinada/canted), ignorando o tombamento nativo do jogo para essa mira. Quando desativado (padrão), a arma tomba normalmente como no vanilla.",
                null,
                new ConfigurationManagerAttributes { Order = 94 }));

        // Item 018 — correr agachado / rastejar rápido. Seção própria (feature independente das stances).
        const string CrouchProneRunSection = "Crouch & Prone Sprint";

        _EnableCrouchRun = Config.Bind(
            CrouchProneRunSection,
            "Enable Crouch Run",
            false,
            new ConfigDescription(
                "When enabled, holding the sprint key while crouched keeps the character crouched and increases speed, instead of standing up. Disabled by default until validated in-game.\n\nQuando ativado, segurar a tecla de correr agachado mantém o personagem agachado e aumenta a velocidade, em vez de levantá-lo. Desativado por padrão até validação in-game.",
                null,
                new ConfigurationManagerAttributes { Order = 89 }));

        _CrouchRunSpeedMultiplier = Config.Bind(
            CrouchProneRunSection,
            "Crouch Run Speed Multiplier",
            1.25f,
            new ConfigDescription(
                "Speed multiplier while crouch-running (with Enable Crouch Run active).\n\nMultiplicador de velocidade ao correr agachado (com Enable Crouch Run ativo).",
                new AcceptableValueRange<float>(1.0f, 2.0f),
                new ConfigurationManagerAttributes { Order = 88 }));

        _CrouchRunStaminaSurcharge = Config.Bind(
            CrouchProneRunSection,
            "Crouch Run Stamina Surcharge",
            0.0f,
            new ConfigDescription(
                "Extra stamina drain per second while crouch-running, on top of the native sprint drain (which already applies on its own). 0 = no surcharge, native drain only.\n\nDreno extra de stamina (por segundo) ao correr agachado, somado ao dreno nativo de sprint (que já se aplica sozinho). 0 = sem sobretaxa, só o dreno nativo.",
                new AcceptableValueRange<float>(0f, 30f),
                new ConfigurationManagerAttributes { Order = 87 }));

        _CrouchRunPoseThreshold = Config.Bind(
            CrouchProneRunSection,
            "Crouch Run Pose Threshold",
            0.5f,
            new ConfigDescription(
                "Pose level below which crouch-run applies (keeps posture, boosts speed). At or above this value, the sprint key triggers native vanilla sprint (stands up) instead — near-standing poses already look like standing to the player.\n\nNível de postura abaixo do qual o crouch-run atua (mantém a postura, acelera a velocidade). No valor ou acima, a tecla de correr aciona o sprint vanilla nativo (levanta) em vez disso — posturas quase em pé já parecem em pé pro jogador.",
                new AcceptableValueRange<float>(0.1f, 1.0f),
                new ConfigurationManagerAttributes { Order = 86 }));

        _EnableProneRun = Config.Bind(
            CrouchProneRunSection,
            "Enable Prone Run",
            false,
            new ConfigDescription(
                "When enabled, holding the sprint key while prone accelerates crawling beyond the current cap, without changing posture. Disabled by default until validated in-game.\n\nQuando ativado, segurar a tecla de correr rastejando (prone) acelera o rastejo além do teto atual, sem alterar a postura. Desativado por padrão até validação in-game.",
                null,
                new ConfigurationManagerAttributes { Order = 83 }));

        _ProneRunSpeedMultiplier = Config.Bind(
            CrouchProneRunSection,
            "Prone Run Speed Multiplier",
            1.25f,
            new ConfigDescription(
                "Speed multiplier while crawling with the sprint key held (with Enable Prone Run active).\n\nMultiplicador de velocidade ao rastejar com a tecla de correr segurada (com Enable Prone Run ativo).",
                new AcceptableValueRange<float>(1.0f, 2.0f),
                new ConfigurationManagerAttributes { Order = 82 }));

        _ProneRunStaminaSurcharge = Config.Bind(
            CrouchProneRunSection,
            "Prone Run Stamina Surcharge",
            8.0f,
            new ConfigDescription(
                "Extra stamina drain per second while prone-running, on top of normal drain. Still reduced by the same skills that reduce normal sprint drain.\n\nDreno extra de stamina (por segundo) ao rastejar acelerado, somado ao dreno normal. Ainda é reduzido pelas mesmas habilidades que reduzem o dreno de sprint normal.",
                new AcceptableValueRange<float>(0f, 30f),
                new ConfigurationManagerAttributes { Order = 81 }));

        // Bug 2026-09-09: sem piso, reduzir a velocidade em prone (scroll wheel nativo) derrubava o
        // Animator.speed perto de 0 — e esse multiplicador é GLOBAL (toda animação do personagem,
        // não só a locomoção), causando câmera lenta absurda até em levantar/mirar. Ver
        // ProneRunSpeedDriverPatch.
        _ProneRunMinSpeedFloor = Config.Bind(
            CrouchProneRunSection,
            "Prone Run Min Speed Floor",
            0.4f,
            new ConfigDescription(
                "Minimum Animator playback multiplier while prone, no matter how far the native scroll-wheel speed adjustment is reduced. Prevents the whole character (not just crawling) from going into extreme slow motion. 1.0 = no reduction allowed.\n\nMultiplicador mínimo de playback do Animator em prone, não importa o quanto o ajuste nativo de velocidade (scroll wheel) seja reduzido. Evita que o personagem inteiro (não só o rastejo) entre em câmera lenta extrema. 1.0 = não permite nenhuma redução.",
                new AcceptableValueRange<float>(0.1f, 1.0f),
                new ConfigurationManagerAttributes { Order = 80 }));

        // Item 017 (F1): o waypoint por Stance 0 ao mirar é POR STANCE — ver BindStance (seção de cada Stance).

        // Item 017 (F3) — compressão da velocidade de ADS: puxa os extremos (armas muito leves/rápidas e
        // pesadas/lentas) em direção a um pivô. Aplicada em UpdateWeaponVariables (AdsSpeedCompressionPatch).
        // C8 switch (authorized by the user 2026-12-14 22:33, relayed by the BodyCamera session): lets the player
        // turn off this block, e.g. to use TRL-Mobility's own version (item 008). Default ON = behavior unchanged.
        _EnableProneHandsBusyBlock = Config.Bind(
            CrouchProneRunSection,
            "Block Prone Movement While Hands Busy",
            true,
            new ConfigDescription(
                "While prone, the character does not move during a hand action (check magazine, check chamber, examine weapon). Standing and crouched are unchanged. Turn off when TRL-Mobility does the same (its key Block Movement While Hands Busy).\n\nDeitado (prone), o personagem não se move durante uma ação de mão (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Desligue quando o TRL-Mobility fizer o mesmo (chave Block Movement While Hands Busy dele).",
                null,
                new ConfigurationManagerAttributes { Order = 79 }));

        _AdsSpeedCompression = Config.Bind(
            GeneralSection,
            "ADS Speed Compression (%)",
            0,
            new ConfigDescription("Pulls ADS raise speed toward a central pivot: light/fast guns get slower, heavy/slow guns get faster. 0 = native EFT speed, 100 = every gun at the pivot speed. Log-space, so it compresses the ratio evenly.\n\nPuxa a velocidade de subida da mira para um pivô central: armas leves/rápidas ficam mais lentas, pesadas/lentas ficam mais rápidas. 0 = velocidade nativa do EFT, 100 = toda arma na velocidade do pivô. Em escala logarítmica (comprime a razão de forma uniforme).",
            new AcceptableValueRange<int>(0, 100),
            new ConfigurationManagerAttributes { Order = 92 }));

        _AdsSpeedPivot = Config.Bind(
            GeneralSection,
            "ADS Speed Pivot",
            1.5f,
            new ConfigDescription("The aim-speed value that stays unchanged by the compression (the center). Higher = faster. This is the EFT internal aim-speed (~0.4 slow .. ~2.9 fast); calibrate by feel. Only matters when Compression > 0.\n\nO valor de aim-speed que a compressão deixa inalterado (o centro). Maior = mais rápido. É o aim-speed interno do EFT (~0.4 lento .. ~2.9 rápido); calibre pela sensação. Só importa com Compressão > 0.",
            new AcceptableValueRange<float>(0.3f, 4.0f),
            new ConfigurationManagerAttributes { Order = 91 }));

        // Reaplica a compressão ao vivo quando o usuário mexe nos sliders (sem re-sacar a arma).
        _AdsSpeedCompression.SettingChanged += (_, __) => Patches.AdsSpeedCompressionPatch.Reapply();
        _AdsSpeedPivot.SettingChanged += (_, __) => Patches.AdsSpeedCompressionPatch.Reapply();

        // ========================================
        // backlog 002 F3 — STANCE HOTKEYS DEDICADAS (Order 53 → 50)
        // ========================================
        _Stance0Hotkey = Config.Bind(
            Settings,
            "Stance 0 - Vanilla Hotkey",
            KeyCode.None,
            new ConfigDescription(
                "Dedicated key to return to Stance 0 - Vanilla. " +
                "Pressing again while already in Stance 0 has no effect (no toggle target). " +
                "Blocked during sprint and silently ignored while ADS.\n\nTecla dedicada para voltar à Stance 0 - Vanilla. Pressionar de novo já estando na Stance 0 não tem efeito (sem alvo de toggle). Bloqueada durante o sprint e ignorada silenciosamente enquanto mira (ADS).",
                null,
                new ConfigurationManagerAttributes { Order = 53 }));

        _Stance1Hotkey = Config.Bind(
            Settings,
            "Stance 1 - High Ready Hotkey",
            KeyCode.None,
            new ConfigDescription(
                "Dedicated key to activate Stance 1 - High Ready. " +
                "Toggle: pressing while already in Stance 1 returns to Stance 0. " +
                "Blocked during sprint and silently ignored while ADS.\n\nTecla dedicada para ativar a Stance 1 - High Ready. Toggle: pressionar já estando na Stance 1 volta para a Stance 0. Bloqueada durante o sprint e ignorada silenciosamente enquanto mira (ADS).",
                null,
                new ConfigurationManagerAttributes { Order = 52 }));

        // 06-fix-02: label e tooltip atualizados após swap Stance 2 ↔ 3 (06-fix-01).
        // Stance 2 agora é Low Ready, então a hotkey label reflete isso.
        _Stance2Hotkey = Config.Bind(
            Settings,
            "Stance 2 - Low Ready Hotkey",
            KeyCode.None,
            new ConfigDescription(
                "Dedicated key to activate Stance 2 - Low Ready. " +
                "Toggle: pressing while already in Stance 2 returns to Stance 0. " +
                "Blocked during sprint and silently ignored while ADS.\n\nTecla dedicada para ativar a Stance 2 - Low Ready. Toggle: pressionar já estando na Stance 2 volta para a Stance 0. Bloqueada durante o sprint e ignorada silenciosamente enquanto mira (ADS).",
                null,
                new ConfigurationManagerAttributes { Order = 51 }));

        // 06-fix-02: label e tooltip atualizados após swap. Stance 3 agora é Custom.
        _Stance3Hotkey = Config.Bind(
            Settings,
            "Stance 3 - Custom Hotkey",
            KeyCode.None,
            new ConfigDescription(
                "Dedicated key to activate Stance 3 - Custom. " +
                "Toggle: pressing while already in Stance 3 returns to Stance 0. " +
                "Blocked during sprint and silently ignored while ADS.\n\nTecla dedicada para ativar a Stance 3 - Custom. Toggle: pressionar já estando na Stance 3 volta para a Stance 0. Bloqueada durante o sprint e ignorada silenciosamente enquanto mira (ADS).",
                null,
                new ConfigurationManagerAttributes { Order = 50 }));

        // backlog 002 F4 — limiar (ms) para classificar single-click vs hold.
        _SnapFireThreshold = Config.Bind(
            Settings,
            "Snap Fire Threshold (ms)",
            600,
            new ConfigDescription(
                "Maximum press-to-release time (in milliseconds) classified as a single click. " +
                "Single click = snap to Stance 0 without firing. " +
                "Held longer = snap + 1 natural shot (semi-auto/burst) or short fullauto burst (~1 shot at 600 RPM).\n\nTempo máximo entre pressionar e soltar (em milissegundos) classificado como clique único. Clique único = snap para a Stance 0 sem disparar. Segurar mais = snap + 1 tiro natural (semi-auto/burst) ou rajada curta em fullauto (~1 tiro a 600 RPM).",
                new AcceptableValueRange<int>(50, 1000),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 49 }));

        // ref: CR-01-06 — timeout do stale guard do snap (s). Advanced — só para troubleshooting.
        _SnapStaleTimeoutSec = Config.Bind(
            Settings,
            "Snap Stale Timeout (s)",
            2f,
            new ConfigDescription(
                "Maximum time (seconds) the snap intercept can stay active without a button-up before being auto-cleared. " +
                "Lower values reduce risk of stale state in rare weapon-swap-during-hold edge cases. Default 2s is safe.\n\nTempo máximo (segundos) que o intercept do snap pode ficar ativo sem o soltar do botão antes de ser limpo automaticamente. Valores menores reduzem o risco de estado preso em casos raros de troca de arma durante o hold. O padrão de 2s é seguro.",
                new AcceptableValueRange<float>(0.5f, 10f),
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = 47 }));

        // backlog 002 F5 — iniciar raid em Stance 2 - Low Ready.
        _StartInLowReadyOnRaidBegin = Config.Bind(
            Settings,
            "Start In Low Ready On Raid Begin",
            true,
            new ConfigDescription(
                "When enabled, the player starts every raid already in Stance 2 - Low Ready, " +
                "with no transition animation (immediate set). Applies even if Stance 2 is excluded from the cycle.\n\nQuando ativado, o jogador começa toda raid já na Stance 2 - Low Ready, sem animação de transição (set imediato). Vale mesmo que a Stance 2 esteja fora do ciclo.",
                null,
                new ConfigurationManagerAttributes { Order = 48 }));

        // ========================================
        // ADS DEFAULT VALUES (Order 39-33)
        // ========================================
        _ResetOnADS = Config.Bind(
            ADSDefaults,
            "Reset Positions When Aiming",
            true,
            new ConfigDescription("When enabled, smoothly transitions all positions to defaults when ADS\n\nQuando ativado, faz a transição suave de todas as posições para os padrões ao mirar (ADS)",
            null,
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 39 }));

        _ADSHandsPitchRotation = Config.Bind(
            ADSDefaults,
            "ADS Pitch (Muzzle Up/Down)",
            0f,
            new ConfigDescription("Hands pitch rotation (X-axis) when ADS with 'Reset On ADS' enabled. 0 = default game position\n\nRotação de pitch das mãos (eixo X) ao mirar com 'Reset On ADS' ativado — inclina o cano p/ cima/baixo. 0 = posição padrão do jogo",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 38 }));

        _ADSHandsYawRotation = Config.Bind(
            ADSDefaults,
            "ADS Yaw (Point Left/Right)",
            0f,
            new ConfigDescription("Hands yaw rotation (Y-axis) when ADS with 'Reset On ADS' enabled. 0 = default game position\n\nRotação de yaw das mãos (eixo Y) ao mirar com 'Reset On ADS' ativado — aponta p/ esquerda/direita. 0 = posição padrão do jogo",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 37 }));

        _ADSHandsRollRotation = Config.Bind(
            ADSDefaults,
            "ADS Roll (Cant Weapon)",
            0f,
            new ConfigDescription("Hands roll rotation (Z-axis) when ADS with 'Reset On ADS' enabled. 0 = default game position\n\nRotação de roll das mãos (eixo Z) ao mirar com 'Reset On ADS' ativado — tomba a arma. 0 = posição padrão do jogo",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 36 }));

        _ADSHandsForwardBackwardOffset = Config.Bind(
            ADSDefaults,
            "ADS Forward/Backward",
            0f,
            new ConfigDescription("Hands position forward/backward (Z-axis) when ADS. Default is 0.04\n\nPosição das mãos para frente/trás (eixo Z) ao mirar. Padrão é 0.04",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 35 }));

        _ADSHandsUpDownOffset = Config.Bind(
            ADSDefaults,
            "ADS Up/Down (Stock Up/Down)",
            0f,
            new ConfigDescription("Hands position up/down (Y-axis) when ADS. Default is 0.04\n\nPosição das mãos para cima/baixo (eixo Y) ao mirar — coronha sobe/desce. Padrão é 0.04",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 34 }));

        _ADSHandsSidewaysOffset = Config.Bind(
            ADSDefaults,
            "ADS Sideways (Stock Left/Right)",
            0f,
            new ConfigDescription("Hands position left/right (X-axis) when ADS. Default is 0.04\n\nPosição das mãos para esquerda/direita (eixo X) ao mirar — coronha esq/dir. Padrão é 0.04",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 33 }));

        // MP-02-01 — a seção "Default Hands/Arms Positions" foi REMOVIDA (review 02).
        // As 4 props alimentavam _cachedDefaultPosition, lido só no branch `_ =>` de
        // GetTargetPosition — que exige stance == Default. Mas os 3 call-sites de
        // GetTargetPosition são gated em `isInStance` (⇔ CurrentStance != Default), então
        // o branch nunca era alcançado: as opções não faziam nada. Ajuste fora de stance
        // continua disponível na seção "Camera Position".

        // ========================================
        // STANCE 0 - VANILLA (06-fix-03: descoberta cedo)
        // ========================================
        // ConfigurationManager ordena seções por ordem de descoberta (originalCategoryOrder.IndexOf,
        // ver ConfigurationManager.Shared/ConfigurationManager.cs:229 do BepInEx). Por isso a seção
        // Stance 0 - Vanilla precisa ser criada ANTES das hand rotations da Stance 1 — caso contrário
        // o foreach BindStance no fim do Awake faz Stance 0 ser a última seção descoberta, e ela
        // cai no fim do F12. Stance.Default não tem hand rotations (vanilla), então criamos só as
        // entries do BindStance aqui. As outras stances continuam no foreach abaixo.
        // O tentativa do 06-fix-02 (Order = 35 alto) não funciona porque Order só ordena entries
        // DENTRO de uma seção, não as seções entre si.
        _stanceConfigs[Stance.Default] = BindStance(_stanceDefaults[0]);

        // ========================================
        // STANCE 1 (Order 28-22)
        // ========================================
        _Stance1SprintAnimationEnabled = Config.Bind(
            Stance1Section,
            "Enable Stance 1 Sprint Animation",
            true,
            new ConfigDescription("When enabled, uses a compact sprint animation when sprinting in Stance 1 (tac sprint style)\n\nQuando ativado, usa uma animação de corrida compacta ao correr na Stance 1 (estilo tac sprint)",
            null,
            new ConfigurationManagerAttributes { Order = 28 }));

        _Stance1HandsPitchRotation = Config.Bind(
            Stance1Section,
            "Stance 1 Pitch (Muzzle Up/Down)",
            -34.0f,
            new ConfigDescription("Stance 1 hands/arms pitch rotation in degrees (up/down tilt)\n\nRotação de pitch das mãos/braços da Stance 1 em graus (inclina o cano p/ cima/baixo)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 27 }));

        _Stance1HandsYawRotation = Config.Bind(
            Stance1Section,
            "Stance 1 Yaw (Point Left/Right)",
            10.0f,
            new ConfigDescription("Stance 1 hands/arms yaw rotation in degrees (left/right turn)\n\nRotação de yaw das mãos/braços da Stance 1 em graus (aponta p/ esquerda/direita)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 26 }));

        _Stance1HandsRollRotation = Config.Bind(
            Stance1Section,
            "Stance 1 Roll (Cant Weapon)",
            -5.0f,
            new ConfigDescription("Stance 1 hands/arms roll rotation in degrees (weapon cant)\n\nRotação de roll das mãos/braços da Stance 1 em graus (tomba a arma)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 25 }));

        _Stance1HandsForwardBackwardOffset = Config.Bind(
            Stance1Section,
            "Stance 1 Forward/Backward",
            0.02f,
            new ConfigDescription("Stance 1 hands/weapon position forward/backward (positive = forward)\n\nPosição das mãos/arma da Stance 1 para frente/trás (positivo = frente)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 24 }));

        _Stance1HandsUpDownOffset = Config.Bind(
            Stance1Section,
            "Stance 1 Up/Down (Stock Up/Down)",
            -0.22f,
            new ConfigDescription("Stance 1 hands/weapon position up/down (positive = up)\n\nPosição das mãos/arma da Stance 1 para cima/baixo (positivo = cima)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 23 }));

        _Stance1HandsSidewaysOffset = Config.Bind(
            Stance1Section,
            "Stance 1 Sideways (Stock Left/Right)",
            0.02f,
            new ConfigDescription("Stance 1 hands/weapon position left/right (positive = right)\n\nPosição das mãos/arma da Stance 1 para esquerda/direita (positivo = direita)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 22 }));

        // ========================================
        // STANCE 2 (Order 21-15)
        // ========================================
        _Stance2SprintAnimationEnabled = Config.Bind(
            Stance2Section,
            "Enable Stance 2 Sprint Animation",
            false,
            new ConfigDescription("When enabled, uses a compact sprint animation when sprinting in Stance 2 (tac sprint style)\n\nQuando ativado, usa uma animação de corrida compacta ao correr na Stance 2 (estilo tac sprint)",
            null,
            new ConfigurationManagerAttributes { Order = 21 }));

        // 06-fix-01: Stance 2 é agora Low Ready — Pitch +30° (cano desce), Yaw 0.
        _Stance2HandsPitchRotation = Config.Bind(
            Stance2Section,
            "Stance 2 Pitch (Muzzle Up/Down)",
            25.0f,
            new ConfigDescription("Stance 2 hands/arms pitch rotation in degrees (up/down tilt)\n\nRotação de pitch das mãos/braços da Stance 2 em graus (inclina o cano p/ cima/baixo)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 20 }));

        _Stance2HandsYawRotation = Config.Bind(
            Stance2Section,
            "Stance 2 Yaw (Point Left/Right)",
            -8.0f,
            new ConfigDescription("Stance 2 hands/arms yaw rotation in degrees (left/right turn)\n\nRotação de yaw das mãos/braços da Stance 2 em graus (aponta p/ esquerda/direita)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 19 }));

        _Stance2HandsRollRotation = Config.Bind(
            Stance2Section,
            "Stance 2 Roll (Cant Weapon)",
            0.0f,
            new ConfigDescription("Stance 2 hands/arms roll rotation in degrees (weapon cant)\n\nRotação de roll das mãos/braços da Stance 2 em graus (tomba a arma)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 18 }));

        _Stance2HandsForwardBackwardOffset = Config.Bind(
            Stance2Section,
            "Stance 2 Forward/Backward",
            0.015f,
            new ConfigDescription("Stance 2 hands/weapon position forward/backward (positive = forward)\n\nPosição das mãos/arma da Stance 2 para frente/trás (positivo = frente)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 17 }));

        _Stance2HandsUpDownOffset = Config.Bind(
            Stance2Section,
            "Stance 2 Up/Down (Stock Up/Down)",
            0.07f,
            new ConfigDescription("Stance 2 hands/weapon position up/down (positive = up)\n\nPosição das mãos/arma da Stance 2 para cima/baixo (positivo = cima)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 16 }));

        // 013 fix-02: descoberta antecipada da Stance 3 (1ª Bind da seção) para "Stance 3 - Custom" aparecer
        // logo após "Stance 2 - Low Ready" no F12 (ordem das seções = ordem de descoberta). O resto do bloco
        // da Stance 3 (hand rotations) continua mais abaixo, já anexando à seção descoberta aqui.
        _Stance3SprintAnimationEnabled = Config.Bind(
            Stance3Section,
            "Enable Stance 3 Sprint Animation",
            false,
            new ConfigDescription("When enabled, uses a compact sprint animation when sprinting in Stance 3 (tac sprint style)\n\nQuando ativado, usa uma animação de corrida compacta ao correr na Stance 3 (estilo tac sprint)",
            null,
            new ConfigurationManagerAttributes { Order = 14 }));

        // ========================================
        // WEAPON MOUNT (ACTIVE) — Item 015
        // ========================================
        _BlockActiveMountInStance = Config.Bind(
            ActiveMountSettings,
            "Block Active Mount In Stance",
            true,
            new ConfigDescription("Prevents mounting the weapon on surfaces while in Stance 1/2/3 without aiming. In Stance 0, while aiming, or while prone, mounting works normally.\n\nImpede apoiar a arma em superfícies (mount) enquanto estiver em Stance 1/2/3 sem mirar. Em Stance 0, mirando ou deitado (prone), o mount funciona normalmente.",
            null,
            new ConfigurationManagerAttributes { Order = 10 }));

        // ========================================
        // WEAPON MOUNT (PASSIVE) — Item 011
        // ========================================
        _EnablePassiveMount = Config.Bind(
            PassiveMountSettings,
            "Enable Passive Mount",
            true,
            new ConfigDescription("Enables passive mounting: resting the weapon against a surface (without the mount key) grants a light stability benefit. Off = only the game's native mount.\n\nLiga o apoio passivo: ao encostar a arma numa superfície (sem a tecla de mount) você ganha um benefício leve de estabilidade. Desligado = só o mount nativo do jogo.",
            null,
            new ConfigurationManagerAttributes { Order = 10 }));

        _PassiveRecoilMultiplier = Config.Bind(
            PassiveMountSettings,
            "Passive Recoil Multiplier",
            0.7f,
            new ConfigDescription("Recoil multiplier while passively mounted. 0.7 = 30% less recoil. Must be HIGHER than the active (vanilla) mount — passive is weaker.\n\nMultiplicador de recuo enquanto apoiado (passivo). 0.7 = 30% menos recuo. Deve ser MAIOR que o do mount ativo (vanilla) — o passivo é mais fraco.",
            new AcceptableValueRange<float>(0.1f, 1f),
            new ConfigurationManagerAttributes { Order = 9 }));

        _PassiveSwayMultiplier = Config.Bind(
            PassiveMountSettings,
            "Passive Sway Multiplier",
            0.65f,
            new ConfigDescription("Sway (breathing) multiplier while passively mounted. 0.65 = 35% less sway.\n\nMultiplicador de sway (respiração) enquanto apoiado. 0.65 = 35% menos sway.",
            new AcceptableValueRange<float>(0f, 1f),
            new ConfigurationManagerAttributes { Order = 8 }));

        _PassiveStaminaSave = Config.Bind(
            PassiveMountSettings,
            "Passive Stamina Save",
            true,
            new ConfigDescription("While passively mounted, pauses/reduces arm stamina drain (weaker than the native mount).\n\nEnquanto apoiado, pausa/reduz o drain de stamina de braço (mais fraco que o mount nativo).",
            null,
            new ConfigurationManagerAttributes { Order = 7 }));

        // Active/Passive Mount Stamina Regen removidos no item 012 (substituídos pelos multiplicadores do grupo "Stamina Management").

        _ShowMountIcon = Config.Bind(
            PassiveMountSettings,
            "Show Mount Icon",
            true,
            new ConfigDescription("Shows the directional icon (left/right/down) in the bottom-right corner when passive mount is active.\n\nMostra o ícone direcional (esquerda/direita/baixo) no canto inferior direito quando o apoio passivo está ativo.",
            null,
            new ConfigurationManagerAttributes { Order = 6 }));

        // Item 012: grupo "Stamina Management" — primeira Bind ANTES da seção Hold Breath (aposta na ordem
        // de descoberta; se no F12 não ficar acima de "9. Respiração", prefixar o nome — ver 02-spec-tech §7).
        BindStaminaManagement();

        const string HoldBreathSection = "Hold Breath";

        // ========================================
        // HOLD BREATH SETTINGS (Order -10)
        // ========================================
        // _HoldBreathArmStaminaDrain removido no item 012 (o drain do braço virou o multiplicador "Hold Breath").

        _HoldBreathOxygenDrain = Config.Bind(
            HoldBreathSection,
            "Oxygen Drain / sec",
            5.0f,
            new ConfigDescription("How much extra Oxygen is drained per second while holding breath.\n\nQuanto de oxigênio extra é drenado por segundo enquanto segura a respiração.",
            new AcceptableValueRange<float>(0f, 50f),
            new ConfigurationManagerAttributes { Order = -11 }));

        _EnableCustomBreathAudio = Config.Bind(
            HoldBreathSection,
            "Enable Custom Breath Audio",
            true,
            new ConfigDescription("Plays custom breath_in.wav and breath_out.wav from the mod folder when holding breath.\n\nToca os arquivos breath_in.wav e breath_out.wav personalizados da pasta do mod ao segurar a respiração.",
            null,
            new ConfigurationManagerAttributes { Order = -11 }));

        _BreathInVolume = Config.Bind(
            HoldBreathSection,
            "Breath In Volume",
            0.05f,
            new ConfigDescription("Volume of the breath_in audio.\n\nVolume do áudio de inspiração (breath_in).",
            new AcceptableValueRange<float>(0f, 2f),
            new ConfigurationManagerAttributes { Order = -12 }));

        _BreathOutVolume = Config.Bind(
            HoldBreathSection,
            "Breath Out Volume",
            0.05f,
            new ConfigDescription("Volume of the breath_out audio.\n\nVolume do áudio de expiração (breath_out).",
            new AcceptableValueRange<float>(0f, 2f),
            new ConfigurationManagerAttributes { Order = -13 }));

        _HeartbeatVolume = Config.Bind(
            HoldBreathSection,
            "Heartbeat Volume",
            0.05f,
            new ConfigDescription("Volume of the heartbeat loop audio.\n\nVolume do áudio em loop dos batimentos cardíacos.",
            new AcceptableValueRange<float>(0f, 2f),
            new ConfigurationManagerAttributes { Order = -14 }));

        // ========================================
        // OXYGEN UI SETTINGS (Order -13)
        // ========================================
        const string OxygenUISection = "Oxygen Bar (UI)";
        
        _EnableOxygenUI = Config.Bind(
            OxygenUISection,
            "Enable Oxygen UI Bar",
            false,
            new ConfigDescription("Displays a white bar above the hands stamina that drains while holding breath.\n\nExibe uma barra branca acima da stamina de braço que esvazia enquanto segura a respiração.",
            null,
            new ConfigurationManagerAttributes { Order = -1 }));

        _OxygenUIPosX = Config.Bind(
            OxygenUISection,
            "UI X Position",
            20f,
            new ConfigDescription("Horizontal position of the oxygen bar (pixels from left).\n\nPosição horizontal da barra de oxigênio (pixels a partir da esquerda).",
            new AcceptableValueRange<float>(0f, 3000f),
            new ConfigurationManagerAttributes { Order = -2 }));

        _OxygenUIPosY = Config.Bind(
            OxygenUISection,
            "UI Y Position",
            120f,
            new ConfigDescription("Vertical position of the oxygen bar (pixels from BOTTOM).\n\nPosição vertical da barra de oxigênio (pixels a partir da BASE).",
            new AcceptableValueRange<float>(0f, 2000f),
            new ConfigurationManagerAttributes { Order = -3 }));

        _OxygenUIWidth = Config.Bind(
            OxygenUISection,
            "UI Width",
            260f,
            new ConfigDescription("Width of the oxygen bar.\n\nLargura da barra de oxigênio.",
            new AcceptableValueRange<float>(10f, 1000f),
            new ConfigurationManagerAttributes { Order = -4 }));

        _OxygenUIHeight = Config.Bind(
            OxygenUISection,
            "UI Height",
            4f,
            new ConfigDescription("Height (thickness) of the oxygen bar.\n\nAltura (espessura) da barra de oxigênio.",
            new AcceptableValueRange<float>(1f, 20f),
            new ConfigurationManagerAttributes { Order = -5 }));

        // ========================================
        // ANIMATION SETTINGS (Item 005)
        // ========================================
        _CrouchSpeedMultiplier = Config.Bind(
            AnimationSettings,
            "Crouch Speed Multiplier",
            1.5f,
            new ConfigDescription("Multiplier for crouch and prone animation speeds.\n\nMultiplicador da velocidade das animações de agachar e deitar (prone).",
            new AcceptableValueRange<float>(1f, 5f),
            new ConfigurationManagerAttributes { Order = 2 }));

        const string MovementSection = "Movement & Inertia";
        _InertiaMultiplier = Config.Bind(
            MovementSection,
            "Inertia Multiplier",
            3.0f,
            new ConfigDescription("Global multiplier for character inertia (weight feeling). 1.0 is default.\n\nMultiplicador global da inércia do personagem (sensação de peso). 1.0 é o padrão.",
            new AcceptableValueRange<float>(0.1f, 3.0f),
            new ConfigurationManagerAttributes { Order = 3 }));

        _WalkSpeedMultiplier = Config.Bind(
            MovementSection,
            "Walk Speed Multiplier",
            0.9f,
            new ConfigDescription("Multiplier for maximum walking speed. 1.0 is default.\n\nMultiplicador da velocidade máxima de caminhada. 1.0 é o padrão.",
            new AcceptableValueRange<float>(0.1f, 2.0f),
            new ConfigurationManagerAttributes { Order = 2 }));

        _SprintSpeedMultiplier = Config.Bind(
            MovementSection,
            "Sprint Speed Multiplier",
            0.8f,
            new ConfigDescription("Multiplier for maximum sprinting speed. 1.0 is default.\n\nMultiplicador da velocidade máxima de corrida (sprint). 1.0 é o padrão.",
            new AcceptableValueRange<float>(0.1f, 2.0f),
            new ConfigurationManagerAttributes { Order = 1 }));

        // v2.13.0 — a seção própria "Action Stances" (1 única entry) foi absorvida por
        // "Stance Cycle & Hotkeys": é uma troca AUTOMÁTICA de postura, mora junto das outras formas de trocar
        // de postura. Order 46 = abaixo de Snap Stale Timeout (47), rodapé da seção.
        // ⚠️ Mudar de seção = a entry antiga vira órfã no .cfg e o valor volta ao default (o BepInEx casa por
        // (seção, chave) literal). Coberto pela redistribuição do .cfg via config-server do launcher.
        _EnableActionStanceSwap = Config.Bind(
            Settings,
            "Enable Action Stance Swap",
            true,
            new ConfigDescription("Automatically raises the weapon to Stance 0 (Ready) when reloading, checking ammo/chamber, examining the weapon, checking fire mode and UNLOADING THE CHAMBER — and returns to the previous stance when done. Real time.\n\nLevanta a arma para a Stance 0 (Pronto) automaticamente ao recarregar, checar munição/câmara, examinar a arma, checar modo de fogo e ESVAZIAR A CÂMARA — e retorna à postura anterior ao fim. Tempo real.",
            null,
            new ConfigurationManagerAttributes { Order = 46 }));


        _LeanSpeedMultiplier = Config.Bind(
            AnimationSettings,
            "Lean Speed Multiplier",
            1.5f,
            new ConfigDescription("Multiplier for leaning (Q/E) speeds.\n\nMultiplicador da velocidade de inclinar o corpo (Q/E).",
            new AcceptableValueRange<float>(1f, 5f),
            new ConfigurationManagerAttributes { Order = 1 }));

        _Stance2HandsSidewaysOffset = Config.Bind(
            Stance2Section,
            "Stance 2 Sideways (Stock Left/Right)",
            0.05f,
            new ConfigDescription("Stance 2 hands/weapon position left/right (positive = right)\n\nPosição das mãos/arma da Stance 2 para esquerda/direita (positivo = direita)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 15 }));

        // ========================================
        // STANCE 3 (Order 14-8)
        // ========================================
        // 013 fix-02: _Stance3SprintAnimationEnabled (1ª Bind da seção) foi movido para logo após o bloco
        // da Stance 2, para a seção ser DESCOBERTA cedo e aparecer na ordem 0→1→2→3 no F12.
        // 06-fix-01: Stance 3 é agora Custom — Pitch 0, Yaw -30° (lateral).
        _Stance3HandsPitchRotation = Config.Bind(
            Stance3Section,
            "Stance 3 Pitch (Muzzle Up/Down)",
            0f,
            new ConfigDescription("Stance 3 hands/arms pitch rotation in degrees (up/down tilt)\n\nRotação de pitch das mãos/braços da Stance 3 em graus (inclina o cano p/ cima/baixo)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 13 }));

        _Stance3HandsYawRotation = Config.Bind(
            Stance3Section,
            "Stance 3 Yaw (Point Left/Right)",
            -30f,
            new ConfigDescription("Stance 3 hands/arms yaw rotation in degrees (left/right turn)\n\nRotação de yaw das mãos/braços da Stance 3 em graus (aponta p/ esquerda/direita)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 12 }));

        _Stance3HandsRollRotation = Config.Bind(
            Stance3Section,
            "Stance 3 Roll (Cant Weapon)",
            0f,
            new ConfigDescription("Stance 3 hands/arms roll rotation in degrees (weapon cant)\n\nRotação de roll das mãos/braços da Stance 3 em graus (tomba a arma)",
            new AcceptableValueRange<float>(-45f, 45f),
            new ConfigurationManagerAttributes { Order = 11 }));

        // 06-fix-01: Custom não tem push forward (lateral pura).
        _Stance3HandsForwardBackwardOffset = Config.Bind(
            Stance3Section,
            "Stance 3 Forward/Backward",
            0f,
            new ConfigDescription("Stance 3 hands/weapon position forward/backward (positive = forward)\n\nPosição das mãos/arma da Stance 3 para frente/trás (positivo = frente)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 10 }));

        _Stance3HandsUpDownOffset = Config.Bind(
            Stance3Section,
            "Stance 3 Up/Down (Stock Up/Down)",
            0f,
            new ConfigDescription("Stance 3 hands/weapon position up/down (positive = up)\n\nPosição das mãos/arma da Stance 3 para cima/baixo (positivo = cima)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 9 }));

        _Stance3HandsSidewaysOffset = Config.Bind(
            Stance3Section,
            "Stance 3 Sideways (Stock Left/Right)",
            0f,
            new ConfigDescription("Stance 3 hands/weapon position left/right (positive = right)\n\nPosição das mãos/arma da Stance 3 para esquerda/direita (positivo = direita)",
            new AcceptableValueRange<float>(-0.5f, 0.5f),
            new ConfigurationManagerAttributes { Order = 8 }));

        // ========================================
        // TAC SPRINT SETTINGS (Order 7-4)
        // ========================================
        _TacSprintWeightLimit = Config.Bind(
            TacSprintSettings,
            "Tac Sprint Weight Limit",
            5.1f,
            new ConfigDescription("Maximum weapon weight (kg) to allow tac sprint animation. Default: 5.1kg\n\nPeso máximo da arma (kg) para permitir a animação de tac sprint. Padrão: 5.1kg",
            new AcceptableValueRange<float>(1f, 15f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 7 }));

        _TacSprintWeightLimitBullpup = Config.Bind(
            TacSprintSettings,
            "Tac Sprint Weight Limit (Bullpup)",
            5.75f,
            new ConfigDescription("Maximum weapon weight (kg) for bullpup weapons to allow tac sprint. Bullpups get a higher limit. Default: 5.75kg\n\nPeso máximo da arma (kg) para armas bullpup permitirem tac sprint. Bullpups têm um limite maior. Padrão: 5.75kg",
            new AcceptableValueRange<float>(1f, 15f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 6 }));

        _TacSprintLengthLimit = Config.Bind(
            TacSprintSettings,
            "Tac Sprint Length Limit",
            6,
            new ConfigDescription("Maximum weapon length (inventory cells) to allow tac sprint animation. Default: 6 cells\n\nComprimento máximo da arma (células de inventário) para permitir a animação de tac sprint. Padrão: 6 células",
            new AcceptableValueRange<int>(1, 10),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 5 }));

        _TacSprintErgoLimit = Config.Bind(
            TacSprintSettings,
            "Tac Sprint Ergo Limit",
            35f,
            new ConfigDescription("Minimum weapon ergonomics to allow tac sprint animation. Default: 35\n\nErgonomia mínima da arma para permitir a animação de tac sprint. Padrão: 35",
            new AcceptableValueRange<float>(0f, 100f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 4 }));

        _TacSprintResetDelay = Config.Bind(
            TacSprintSettings,
            "Tac Sprint Reset Delay",
            0.35f,
            new ConfigDescription("Delay (seconds) after sprint ends before weapon returns to normal size. 0 = instant. Prevents jarring snap-back.\n\nAtraso (segundos) após o fim do sprint antes da arma voltar ao tamanho normal. 0 = instantâneo. Evita o snap-back brusco.",
            // MP-02-06: faixa 0–2 (não 0–1) — ver nota em ADS Kick Delay (In).
            new AcceptableValueRange<float>(0f, 2f),
            new ConfigurationManagerAttributes { IsAdvanced = true, Order = 3 }));

        // FIELD OF VIEW — REMOVIDO na v2.5.0 (decisão do usuário).
        // Era um FOV de VIEWMODEL (campo de visão só do braço/arma, não do mundo). Ao mexer nele, os
        // braços saem de escala; um crash do jogo no meio do ajuste deixou o valor gravado nesse estado,
        // e desligar a opção não desfazia. Sem valor de jogo e com armadilha real → feature removida
        // inteira (3 props + FOVClampPatch + FOVSliderPatch). O jogo volta a limitar o FOV em 50-75.

        // ========================================
        // DEBUG (Order -1)
        // ========================================
        _DebugApplyInHideout = Config.Bind(
            DebugSettings,
            "Debug Apply In Hideout",
            false,
            new ConfigDescription(
                "Allows stamina/speed effects to run in the hideout (firing range). " +
                "Useful for offline testing. DISABLE for normal gameplay — this feature is designed for raids only.\n\nPermite que os efeitos de stamina/velocidade rodem no hideout (estande de tiro). Útil para testes offline. DESATIVE para o jogo normal — este recurso é feito só para raids.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = -1 }));

        // Item 017 (F0) — régua das transições (baseline e critérios de aceite do ataque cirúrgico ao overshoot).
        _DebugTransitionMetrics = Config.Bind(
            DebugSettings,
            "Debug Transition Metrics",
            false,
            new ConfigDescription(
                "Logs ONE line per finished pose transition: [METRICS] origin | route | posPeak (cm, beyond the " +
                "target, per LOCAL axis: lateral/longitudinal/vertical) | rotPeak (deg: pitch/roll/yaw) | cross " +
                "(sum of error sign flips across the 6 channels since departure) | settle time | avg frame dt. " +
                "Near-zero cost when off.\n\nRegistra UMA linha por transição de pose concluída: [METRICS] origem " +
                "| rota | pico de posição (cm, ALÉM do alvo, por eixo LOCAL: lateral/longitudinal/vertical) | pico " +
                "de rotação (graus: pitch/roll/yaw) | cross (soma das inversões de sinal do erro nos 6 canais desde " +
                "a partida) | tempo de assentamento | dt médio. Custo ~zero desligado.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = -2 }));

        // Item 017 (F3) — overlay do par nativo→comprimido do ADS speed. Sem ele a compressão é invisível:
        // o efeito é uma mudança de velocidade que só aparece na sensação, e o pivô default (1.5) fica ACIMA
        // da faixa real das armas longas (~0.57 LMG .. ~1.9 pistola, derivada de globals.Aiming), o que faz
        // uma compressão moderada parecer "não estar aplicando". Ver AdsSpeedDebugUI.
        _DebugAdsSpeed = Config.Bind(
            DebugSettings,
            "Debug ADS Speed",
            false,
            new ConfigDescription(
                "Shows on screen the aim speed of the weapon in hands, native -> compressed, plus the aim time " +
                "in seconds. Use it to calibrate 'ADS Speed Pivot': set the pivot near the CENTER of the values " +
                "you see across your weapons, otherwise the compression pushes every gun the same way instead " +
                "of pulling the extremes together.\n\nMostra na tela a velocidade de mira da arma em mãos, " +
                "nativa -> comprimida, e o tempo de mira em segundos. Use para calibrar o 'ADS Speed Pivot': " +
                "ponha o pivô perto do CENTRO dos valores que você vê nas suas armas, senão a compressão empurra " +
                "todas para o mesmo lado em vez de aproximar os extremos.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = -3 }));

        // [P-11.1] — instrumento para o bug "a velocidade fica presa devagar". O EFT decide o teto pelo MENOR
        // valor do dicionário MovementContext.SpeedLimits (causa → fator); o sintoma não diz qual causa está
        // segurando. Ver SpeedLimitDebugUI.
        _DebugSpeedLimits = Config.Bind(
            DebugSettings,
            "Debug Speed Limits",
            false,
            new ConfigDescription(
                "Shows on screen every active speed-limit cause and which one is winning (the lowest wins), " +
                "plus the resulting limit. Also logs one line whenever the winning cause changes, so a stuck " +
                "walk speed can be diagnosed after the fact. Values are normalized factors (1 = no limit), " +
                "not m/s.\n\nMostra na tela todas as causas de limite de velocidade ativas e qual está " +
                "vencendo (vence a menor), mais o limite resultante. Também registra uma linha no log sempre " +
                "que a causa vencedora muda, para diagnosticar depois um andar que travou devagar. Os valores " +
                "são fatores normalizados (1 = sem limite), não m/s.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = -4 }));

        // Item 018 (spy) — bug "prone-run: teto muda, velocidade real não" sobreviveu ao fix da
        // 2.20.2 (PlayerAnimatorEnableSprint). Este overlay mostra ao vivo todos os valores que a
        // teoria (baseada em Assembly) diz que deveriam mudar — se algum não mudar, é ali que a
        // teoria está errada. Ver ProneRunDebugUI.
        _DebugProneRun = Config.Bind(
            DebugSettings,
            "Debug Prone Run",
            false,
            new ConfigDescription(
                "Shows on screen the live state of the prone-run feature: which native movement " +
                "state is active, MaxSpeed/CharacterMovementSpeed/ClampedSpeed/SmoothedCharacterMovementSpeed " +
                "(all normalized factors, not m/s), and the actual Animator \"Speed\" parameter value. " +
                "Use this to diagnose why the speed boost isn't visible in-game.\n\nMostra na tela o " +
                "estado ao vivo do prone-run: qual estado nativo de movimento está ativo, " +
                "MaxSpeed/CharacterMovementSpeed/ClampedSpeed/SmoothedCharacterMovementSpeed (todos " +
                "fatores normalizados, não m/s), e o valor real do parâmetro \"Speed\" do Animator. " +
                "Use isso pra diagnosticar por que o boost de velocidade não aparece no jogo.",
                null,
                new ConfigurationManagerAttributes { IsAdvanced = true, Order = -5 }));

        // ========================================
        // STANCE STAMINA + VELOCIDADE (backlog 001) — 5 props × 4 stances
        // ========================================
        // 06-fix-03: Stance.Default já foi criada cedo (antes do bloco STANCE 1) para garantir
        // ordem correta no F12. Aqui processamos apenas Stance 1/2/3.
        foreach (var d in _stanceDefaults)
        {
            if (d.Stance == Stance.Default) continue;
            _stanceConfigs[d.Stance] = BindStance(d);
        }

        foreach (var cfg in _stanceConfigs.Values)
        {
            cfg.ModifiesMovementSpeed.SettingChanged   += OnStanceConfigChanged;
            cfg.MovementSpeedMultiplier.SettingChanged += OnStanceConfigChanged;
            // MP-02-02: ApplyWhenProne é null nas Stances 1/2/3 (sentinel) — `?.` obrigatório.
            if (cfg.ApplyWhenProne != null)
                cfg.ApplyWhenProne.SettingChanged      += OnStanceConfigChanged;
        }

        // Validar reflection — se BSG renomear backing fields de events em update do EFT,
        // a HUD para de receber sinal de drain. Drain continua funcional, só visualmente silencioso.
        if (StanceManager.HasMissingReflection(out var missing))
        {
            Logger.LogWarning(
                "[StanceStamina] Reflection incompleta — HUD pode não atualizar durante drain. " +
                $"Campos não resolvidos: {string.Join(", ", missing)}. " +
                "Provavelmente uma nova versão do EFT renomeou backing fields de eventos de GClass774. " +
                "Drain continua funcional, mas eventos para a HUD podem não disparar.");
        }

        // Initialize StanceManager
        StanceManager.Initialize(_StanceToggleKey);

        // Subscribe to config changes for camera offset settings
        _PositionEnabled.SettingChanged += (_, __) => MarkCameraOffsetDirty();
        _SidewaysOffset.SettingChanged += (_, __) => MarkCameraOffsetDirty();
        _UpDownOffset.SettingChanged += (_, __) => MarkCameraOffsetDirty();
        _ForwardBackwardOffset.SettingChanged += (_, __) => MarkCameraOffsetDirty();
        
        // Subscribe to config changes for stance cached values
        _ResetOnADS.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsPitchRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsYawRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsRollRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsForwardBackwardOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsUpDownOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _ADSHandsSidewaysOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsPitchRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsYawRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsRollRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsForwardBackwardOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsUpDownOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance1HandsSidewaysOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsPitchRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsYawRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsRollRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsForwardBackwardOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsUpDownOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance2HandsSidewaysOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsPitchRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsYawRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsRollRotation.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsForwardBackwardOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsUpDownOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        _Stance3HandsSidewaysOffset.SettingChanged += (_, __) => StanceManager.MarkStanceValuesDirty();
        
        // Subscribe to config changes for sprint animation cached values
        _Stance1SprintAnimationEnabled.SettingChanged += (_, __) => StanceManager.MarkSprintEnabledDirty();
        _Stance2SprintAnimationEnabled.SettingChanged += (_, __) => StanceManager.MarkSprintEnabledDirty();
        _Stance3SprintAnimationEnabled.SettingChanged += (_, __) => StanceManager.MarkSprintEnabledDirty();

        _CrouchSpeedMultiplier.SettingChanged += (_, __) => ApplyMovementSpeeds();
        _LeanSpeedMultiplier.SettingChanged += (_, __) => ApplyMovementSpeeds();

        // Initialize FOV bounds


        // Note: RotationEvents and SetItemInHandsPatch are deprecated now
        // All logic is handled by StanceManager + SpringGetPatch
    }

    /// <summary>
    /// Ativa os patches Harmony e cria os MonoBehaviours/sprites. Chamado SÓ depois de BindAllConfig()
    /// ter tido sucesso (CR-01) — nenhum patch deve rodar com ConfigEntry nula.
    /// </summary>
    private void EnableEverything()
    {
        // Enable patches — CADA UM isolado em try/catch (SafeEnable). Se um target Harmony não resolver
        // em algum build 0.16 (GClass volátil, method_NN renomeado), ele falha SOZINHO com log
        // `[enable] FAIL <nome>` em vez de derrubar todos os patches seguintes do Awake.
        SafeEnable("PlayerSpringPatch", () => new PlayerSpringPatch());        // camera position
        SafeEnable("ApplySimpleRotationPatch", () => new ApplySimpleRotationPatch());  // stance interpolation
        // CR-03 — estes dois eram `.Enable()` cru, fora do SafeEnable, contrariando o comentário acima.
        // O ApplyComplexRotationPatch é o patch CENTRAL do mod (aplica a rotação da stance): se o alvo
        // sumir num update do EFT, queremos `[enable] FAIL` no log — não uma exceção que derruba o resto.
        SafeEnable("ApplyComplexRotationPatch", () => new Patches.ApplyComplexRotationPatch());
        SafeEnable("HoldBreathPatch", () => new Patches.HoldBreathPatch());
        // Item 018 — correr agachado / rastejar rápido.
        SafeEnable("CrouchRunEnableSprintPatch", () => new Patches.CrouchRunEnableSprintPatch());
        SafeEnable("SprintStateEnableSprintSyncPatch", () => new Patches.SprintStateEnableSprintSyncPatch());
        SafeEnable("CrouchRunMaxSpeedPatch", () => new Patches.CrouchRunMaxSpeedPatch());
        // fix 2026-09-09: ProneRunObservePatch (escutava só ProneMoveStateClass.EnableSprint) trocado
        // pelos dois patches abaixo, que escutam o input de sprint no nível de Player — funciona
        // independente de o prone estar parado ou andando no momento do aperto de tecla.
        SafeEnable("PlayerToggleSprintPatch", () => new Patches.PlayerToggleSprintPatch());
        SafeEnable("PlayerEnableSprintPatch", () => new Patches.PlayerEnableSprintPatch());
        SafeEnable("ProneRunMaxSpeedPatch", () => new Patches.ProneRunMaxSpeedPatch());
        SafeEnable("ProneRunSpeedDriverPatch", () => new Patches.ProneRunSpeedDriverPatch());
        SafeEnable("ProneMoveExitResetPatch", () => new Patches.ProneMoveExitResetPatch());
        SafeEnable("ProneHandsBusyMovementBlockPatch", () => new Patches.ProneHandsBusyMovementBlockPatch());
        // Áudio NÃO é carregado aqui (cena de menu): a transição p/ o jogo descarrega os clips
        // (length vira 0). Carregamento é disparado em GameWorld.OnGameStarted via HoldBreathPatch.OnRaidStart().

        // Fika Multiplayer Sync Integration (Soft Dependency)
        if (Chainloader.PluginInfos.ContainsKey("com.fika.core"))
        {
            try
            {
                InitFikaSync();
            }
            catch (System.Exception ex)
            {
                Logger.LogError($"[TRL-StancesAndMobility] Erro ao tentar inicializar integração com Fika: {ex.Message}");
            }
        }
        else
        {
            Logger.LogInfo("[TRL-StancesAndMobility] Fika multiplayer not found. Running in offline/standard mode.");
        }

        // UI
        gameObject.AddComponent<UI.OxygenUI>();

        // Stamina de braço — item 012: StaminaController (Plugin.Update) + neutralização do vanilla
        SafeEnable("AdsSpeedCompressionPatch", () => new Patches.AdsSpeedCompressionPatch()); // item 017 F3
        SafeEnable("HandsStaminaNeutralizePatch", () => new Patches.HandsStaminaNeutralizePatch());
        SafeEnable("HandsConsumeNeutralizePatch", () => new Patches.HandsConsumeNeutralizePatch());
        SafeEnable("GameWorldOnGameStartedPatch", () => new GameWorldOnGameStartedPatch());
        SafeEnable("GameWorldOnDestroyPatch", () => new GameWorldOnDestroyPatch());

        // backlog 002 F4 — registro condicional do snap fire patch.
        if (FirearmControllerSetTrigger != null)
            SafeEnable("SnapFireTriggerPatch", () => new SnapFireTriggerPatch());
        else
            Logger.LogWarning("[F4] SnapFireTriggerPatch NOT enabled — Player.FirearmController.SetTriggerPressed " +
                              "não foi resolvida. F1/F2/F3/F5 funcionam normalmente; snap-on-fire desabilitado este boot.");

        // Item 011: Mount passivo sobre o vanilla (detecção + buffs + UI). Ativo = 100% vanilla.
        SafeEnable("PassiveMountDetectPatch", () => new Patches.PassiveMountDetectPatch());
        SafeEnable("PassiveRecoilPatch", () => new Patches.PassiveRecoilPatch());
        SafeEnable("PassiveSwayPatch", () => new Patches.PassiveSwayPatch());
        SafeEnable("BlockActiveMountPatch", () => new Patches.BlockActiveMountPatch());   // item 015: mount ativo só em Stance 0/ADS/prone
        SafeEnable("ObservedStanceShiftPatch", () => new Patches.ObservedStanceShiftPatch());   // item 014 fix-03 (pré-IK)
        SafeEnable("BattleUIScreenPatch", () => new BattleUIScreenPatch());

        // Item 007: Movement & Inertia
        SafeEnable("MovementContextSpeedPatch", () => new Patches.MovementContextSpeedPatch());
        SafeEnable("MovementContextSprintSpeedPatch", () => new Patches.MovementContextSprintSpeedPatch());
        SafeEnable("PlayerChangeSpeedPatch", () => new Patches.PlayerChangeSpeedPatch());
        SafeEnable("PhysicalInertiaPatch", () => new Patches.PhysicalInertiaPatch());

        // Item 008: Action Stance Swap (Reload, Check Ammo, etc)
        SafeEnable("LocaleClassReloadPatch", () => new Patches.LocaleClassReloadPatch());
        SafeEnable("ActionStancePatch", () => new Patches.ActionStancePatch());
        SafeEnable("ActionStanceCheckChamberPatch", () => new Patches.ActionStanceCheckChamberPatch());
        SafeEnable("ActionStanceExamineWeaponPatch", () => new Patches.ActionStanceExamineWeaponPatch());
        SafeEnable("ActionStanceReloadPatch", () => new Patches.ActionStanceReloadPatch());
        SafeEnable("ActionStanceUnloadMagPatch", () => new Patches.ActionStanceUnloadMagPatch());
        SafeEnable("ActionStanceUnloadChamberPatch", () => new Patches.ActionStanceUnloadChamberPatch()); // GClass2046 (esvaziar câmara)
        SafeEnable("ActionStanceOnIdlePatch", () => new Patches.ActionStanceOnIdlePatch());
        SafeEnable("ActionStanceCheckFireModePatch", () => new Patches.ActionStanceCheckFireModePatch());

        // Item 010: Manual Chambering & Bolt Action
        SafeEnable("StartEquipWeapPatch", () => new Patches.StartEquipWeapPatch());
        SafeEnable("StartEquipResetPatch", () => new Patches.StartEquipResetPatch());
        SafeEnable("ReloadExternalMagChamberPatch", () => new Patches.ReloadExternalMagChamberPatch());
        SafeEnable("StartReloadResetPatch", () => new Patches.StartReloadResetPatch());
        SafeEnable("IdleStartEventPatch", () => new Patches.IdleStartEventPatch());
        SafeEnable("ReloadIdleStartEventPatch", () => new Patches.ReloadIdleStartEventPatch());
        SafeEnable("ReloadResetPatch", () => new Patches.ReloadResetPatch());
        SafeEnable("ManualBoltActionPatch", () => new Patches.ManualBoltActionPatch());
        SafeEnable("ManualBoltActionStartPatch", () => new Patches.ManualBoltActionStartPatch());
        SafeEnable("ManualBoltHoldReleasePatch", () => new Patches.ManualBoltHoldReleasePatch());
        SafeEnable("ManualRevolverHammerHoldPatch", () => new Patches.ManualRevolverHammerHoldPatch());
        SafeEnable("SlideLockPersistPatch", () => new Patches.SlideLockPersistPatch());
        SafeEnable("ManualBoltHideAllowCyclePatch", () => new Patches.ManualBoltHideAllowCyclePatch());
        SafeEnable("ManualMalfunctionDeferPatch", () => new Patches.ManualMalfunctionDeferPatch());
        SafeEnable("ManualMalfunctionExamineDeferPatch", () => new Patches.ManualMalfunctionExamineDeferPatch());
        SafeEnable("PendingCycleShellEjectPatch", () => new Patches.PendingCycleShellEjectPatch());
        SafeEnable("DeferChamberFeedScopePatch", () => new Patches.DeferChamberFeedScopePatch());
        SafeEnable("DeferChamberFeedPopPatch", () => new Patches.DeferChamberFeedPopPatch());
        SafeEnable("PayFeedOnNaturalFireEndPatch", () => new Patches.PayFeedOnNaturalFireEndPatch());
        SafeEnable("PayFeedOnNaturalFireEnd2Patch", () => new Patches.PayFeedOnNaturalFireEnd2Patch());
        SafeEnable("PendingCycleFeedPatch", () => new Patches.PendingCycleFeedPatch());
        SafeEnable("HoldOpenReloadMagInsertedPatch", () => new Patches.HoldOpenReloadMagInsertedPatch());
        SafeEnable("HoldOpenInstallMagInsertedPatch", () => new Patches.HoldOpenInstallMagInsertedPatch());
        SafeEnable("ManualRevolverCamoraHoldPatch", () => new Patches.ManualRevolverCamoraHoldPatch());
        SafeEnable("ManualRevolverCamoraHoldDryPatch", () => new Patches.ManualRevolverCamoraHoldDryPatch());
        SafeEnable("ForceMalfunctionPatch", () => new Patches.ForceMalfunctionPatch()); // debug
        SafeEnable("ManualBoltActionNetPatch", () => new Patches.ManualBoltActionNetPatch());
        SafeEnable("ManualChamberingInputPatch", () => new Patches.ManualChamberingInputPatch());
        SafeEnable("ChamberCheckModelCleanupPatch", () => new Patches.ChamberCheckModelCleanupPatch());
        SafeEnable("ChamberUnloadModelCleanupPatch", () => new Patches.ChamberUnloadModelCleanupPatch());
        SafeEnable("WeaponBoltActionGetterPatch", () => new Patches.WeaponBoltActionGetterPatch());
        SafeEnable("DryFireFeedbackPatch", () => new Patches.DryFireFeedbackPatch());
        SafeEnable("CheckChamberArmPatch", () => new Patches.CheckChamberArmPatch());
        SafeEnable("RechamberOperationEmptyMagFixPatch", () => new Patches.RechamberOperationEmptyMagFixPatch());
        SafeEnable("InstallMagChamberPatch", () => new Patches.InstallMagChamberPatch());
        SafeEnable("InstallMagStartPatch", () => new Patches.InstallMagStartPatch());
        SafeEnable("InstallMagInsertedPatch", () => new Patches.InstallMagInsertedPatch());
        SafeEnable("InstallMagResetPatch", () => new Patches.InstallMagResetPatch());

        // Item 019: Chamber Check Ammo UI
        SafeEnable("ChamberCheckAmmoPatch", () => new Patches.ChamberCheckAmmoPatch());
        SafeEnable("MagCheckDelayPatch", () => new Patches.MagCheckDelayPatch());
        // PickupAimingSafetyPatch devolvido ao TRL-Fixes na v2.13.0 — é remendo sobre bug do jogo base
        // (trava de controles ao pegar item do chão), sem relação com posturas/mobilidade. Ver
        // mods/TRL-Fixes/docs/handoff-pickup-aiming-safety.md.

        // Carrega sprites do ícone de mount (reusados pelo novo item de mount; carregamento mantido).
        LoadedSprites["mounting.png"] = LoadEmbeddedSprite("mounting.png");
        LoadedSprites["mountingleft.png"] = LoadEmbeddedSprite("mountingleft.png");
        LoadedSprites["mountingright.png"] = LoadEmbeddedSprite("mountingright.png");

        // Item 011: UI do mount passivo no GameObject PERSISTENTE do plugin (mesmo padrão do OxygenUI).
        gameObject.AddComponent<PassiveMountUI>();

        // Item 012: overlay de debug do cenário de stamina (toggle no F12).
        gameObject.AddComponent<StaminaDebugUI>();

        // Item 017 (F3): overlay de debug do ADS speed nativo→comprimido (toggle no F12).
        gameObject.AddComponent<AdsSpeedDebugUI>();

        // [P-11.1]: overlay de debug das causas de teto de velocidade (toggle no F12).
        gameObject.AddComponent<SpeedLimitDebugUI>();

        // Item 018 (spy): overlay de debug do estado real do prone-run (toggle no F12).
        gameObject.AddComponent<ProneRunDebugUI>();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void InitFikaSync()
    {
        CameraRotationMod.Networking.FikaSyncManager.Initialize(Logger);
    }

    // ==========================================================================
    // backlog 002 F2/F4 — helpers de Plugin
    // ==========================================================================

    /// <summary>
    /// 06-fix-01: resolver Player.FirearmController.SetTriggerPressed (NÃO operation-base).
    /// ref: Player.cs:13668 — virtual público em Player.FirearmController que roteia para
    /// CurrentOperation.SetTriggerPressed.
    ///
    /// Por que NÃO a operation-base (estratégia anterior PA-01-01): C# virtual dispatch executa
    /// o IL do override diretamente; o Prefix patcheado na base só dispara se o override chamar
    /// `base.SetTriggerPressed()`. No Assembly, apenas 1 de 14 overrides chama base
    /// (Player.cs:3184). Os outros 13 (incluindo o default weapon op em Player.cs:2712 — caminho
    /// mais comum) NÃO chamam base, então o Prefix nunca disparava. Patchar a FC routing method
    /// (linha 13668) captura todos os caminhos ANTES da virtual dispatch.
    ///
    /// DeclaredMethod garante que pegamos o método declarado na FC (não inherited).
    /// Fallback Method (busca inherited) para o caso raro do decompilador estar errado.
    /// </summary>
    private static void ResolveFirearmControllerSetTrigger()
    {
        FirearmControllerSetTrigger = AccessTools.DeclaredMethod(
            typeof(Player.FirearmController),
            "SetTriggerPressed",
            new[] { typeof(bool) });

        if (FirearmControllerSetTrigger == null)
        {
            Logger.LogWarning("[F4] DeclaredMethod falhou — tentando Method (busca inherited).");
            FirearmControllerSetTrigger = AccessTools.Method(
                typeof(Player.FirearmController),
                "SetTriggerPressed",
                new[] { typeof(bool) });
        }

        if (FirearmControllerSetTrigger == null)
            Logger.LogWarning("[F4] Player.FirearmController.SetTriggerPressed não resolvida — F4 desabilitado.");
        else
            Logger.LogInfo($"[F4] Resolved {FirearmControllerSetTrigger.DeclaringType?.FullName}.SetTriggerPressed");
    }

    /// <summary>
    /// Habilita um ModulePatch de forma isolada: se o target Harmony não resolver (GClass volátil,
    /// method_NN renomeado em 0.16), loga `[enable] FAIL <label>` e segue — em vez de lançar e abortar
    /// o Awake, o que derrubaria todos os patches registrados depois.
    /// </summary>
    private static void SafeEnable(string label, Func<SPT.Reflection.Patching.ModulePatch> factory)
    {
        try { factory().Enable(); Logger.LogInfo($"[enable] OK   {label}"); }
        catch (Exception ex) { Logger.LogWarning($"[enable] FAIL {label} -> {ex.GetType().Name}: {ex.Message}"); }
    }

    /// <summary>
    /// PA-03-04: unsubscribe explícito dos handlers de SettingChanged em hot-reload.
    /// </summary>
    public static void ApplyMovementSpeeds()
    {
        if (EFTHardSettings.Instance != null)
        {
            // O padrão do Tarkov é 3f para POSE e 10f para TILT
            EFTHardSettings.Instance.POSE_CHANGING_SPEED = 3f * _CrouchSpeedMultiplier.Value;
            EFTHardSettings.Instance.TILT_CHANGING_SPEED = 10f * _LeanSpeedMultiplier.Value;
        }
    }

    // Item 020 (F5): o `OnDestroy` existia só para desinscrever os handlers de visibilidade do F12
    // (removidos com o aparato). Sem assinatura para desfazer, o método deixou de ter função.

    // Item 020 (F3): havia aqui um `FixedUpdate` VAZIO. O Unity o chamava a cada passo de física
    // (~50×/s) para não executar nada — MonoBehaviour com o método declarado entra na lista de
    // callbacks mesmo com corpo vazio. Removido; nada no mod usa o passo de física.

    // Cached camera offset state to avoid setting every frame
    private static Vector3 _lastCameraOffset = new Vector3(0.04f, 0.04f, 0.04f);
    private static bool _cameraOffsetDirty = true;
    private static readonly Vector3 DefaultCameraOffset = new Vector3(0.04f, 0.04f, 0.04f);
    
    /// <summary>
    /// Mark camera offset as needing update (called when config changes)
    /// </summary>
    public static void MarkCameraOffsetDirty() => _cameraOffsetDirty = true;

    private static bool? _isFikaInstalled;
    private static bool IsFikaInstalled => _isFikaInstalled ??= Chainloader.PluginInfos.ContainsKey("com.fika.core");

    // Update is called every frame by Unity
    public void Update()
    {
        if (IsFikaInstalled)
        {
            CameraRotationMod.Networking.FikaSyncManager.EnsurePacketsRegistered();
        }

        // CR-01 — o Unity chama Update() mesmo se o Awake abortar. Sem este guard, StanceManager.Update
        // lê _stanceToggleKeyConfig.Value (null) e cospe NullReferenceException a cada frame, para sempre.
        if (!ConfigReady) return;

        // Item 020 (F4) / CR-07 — cada subsistema é isolado. Antes, os sete rodavam sem proteção numa
        // sequência: uma exceção no primeiro cancelava os SEIS seguintes, a cada frame, para sempre —
        // o modo de falha que produz "o mod parou de funcionar no meio da raid" (posturas travam, stamina
        // congela, câmera não responde) sem nada além de um erro repetido no console.
        //
        // Isolado significa isolado de verdade: um try por subsistema, não um try envolvendo os sete.
        // Um bloco único deixaria o mesmo efeito dominó dentro do try.
        //
        // O custo de um try/catch sem exceção é zero em runtime (só metadados de tabela de exceção), então
        // isto não pesa no frame. O log é limitado por ThrottledLog — sem isso, uma falha por frame afogaria
        // o console e esconderia o erro real.
        //
        // ⚠️ Escrito na mão, sem um helper `Tick(Action, string)`: passar method group vira alocação de
        // delegate POR FRAME (7 por frame, um deles capturando `this`) — trocaria um bug por lixo de GC no
        // caminho mais quente do mod. Verbosidade aqui é o preço de zero alocação.
        try { StanceManager.Update(); }                    catch (Exception ex) { ThrottledLog.Error("Update/Stance", ex); }
        try { Patches.ForcedMalfunctionDebug.Tick(); }     catch (Exception ex) { ThrottledLog.Error("Update/ForceMalf", ex); }          // debug
        try { Patches.HoldOpenReload.Tick(); }             catch (Exception ex) { ThrottledLog.Error("Update/HoldOpenReload", ex); }
        try { Patches.HoldOpenReload.TrackNaturalLock(); } catch (Exception ex) { ThrottledLog.Error("Update/TrackNaturalLock", ex); }
        try { StanceManager.UpdateTacSprint(); }           catch (Exception ex) { ThrottledLog.Error("Update/TacSprint", ex); }
        try { StanceManager.TickAdsNetworkSync(); }        catch (Exception ex) { ThrottledLog.Error("Update/AdsNetworkSync", ex); }   // CR-02-02 (Fika)
        try { StaminaController.Tick(); }                  catch (Exception ex) { ThrottledLog.Error("Update/Stamina", ex); }          // item 012
        try { StanceManager.TickStanceStamina(); }         catch (Exception ex) { ThrottledLog.Error("Update/StanceStamina", ex); }    // item 012
        try { StanceManager.EvaluateProneSuspensionTick(); } catch (Exception ex) { ThrottledLog.Error("Update/ProneSuspension", ex); } // backlog 001
        try { UpdateCameraOffset(); }                      catch (Exception ex) { ThrottledLog.Error("Update/CameraOffset", ex); }
    }
    
    private StanceConfig BindStance(
        (Stance Stance, string Section, float StaminaMultiplier, bool ModSpeed, int Multiplier, bool ApplyProne, bool SnapOnFire, bool AdsWaypoint) d)
    {
        // Map Stance → label numérico para os nomes das ConfigEntry (Default=0, Stance1=1, ...)
        int n = (int)d.Stance;

        // Order só ordena entries DENTRO de uma seção (ConfigurationManager.Shared/
        // ConfigurationManager.cs:233 do BepInEx). Para ordenação de SEÇÕES, ver 06-fix-03 —
        // a seção Stance 0 - Vanilla é criada cedo (antes do bloco STANCE 1) porque
        // ConfigurationManager usa ordem de descoberta (originalCategoryOrder.IndexOf).
        // 06-fix-02 tinha bumpado para 35 numa tentativa errada — Order não muda ordem de seções.
        int orderBase = 5;

        return new StanceConfig
        {
            // StaminaMultiplier migrou para o grupo "Stamina Management" (item 012, BindStaminaManagement).
            ModifiesMovementSpeed = Config.Bind(d.Section, $"Stance {n} Modifies Movement Speed", d.ModSpeed,
                new ConfigDescription(
                    "When enabled, this stance applies a movement speed cap.\n\nQuando ativado, esta postura aplica um limite de velocidade de movimento.",
                    null,
                    new ConfigurationManagerAttributes { Order = orderBase - 2 })),
            MovementSpeedMultiplier = Config.Bind(d.Section, $"Stance {n} Movement Speed Multiplier", d.Multiplier,
                new ConfigDescription(
                    "Speed cap in %. 50 = half speed, 75 = slightly slower, 100 = no reduction. Only reduction is supported (EFT speed limit system limitation).\n\nLimite de velocidade em %. 50 = metade da velocidade, 75 = um pouco mais lento, 100 = sem redução. Só reduções são suportadas (limitação do sistema de speed limit do EFT).",
                    new AcceptableValueRange<int>(50, 100),
                    new ConfigurationManagerAttributes { Order = orderBase - 3 })), // fora de Advanced (pedido do usuário)
            // Item 017 (F1) — waypoint por Stance 0 ao mirar, por stance (Default = null: sem loop a suavizar).
            // ⚠️ Order -1/-2 = FIXO abaixo do RODAPÉ de qualquer seção de stance (a entry mais baixa é
            // Snap to Stance 0 on Fire = 0). As entries de rotação/posição usam Orders ABSOLUTOS distintos por
            // stance (S1 ~22-28, S2 ~15-21, S3 ~8-14), então um Order relativo baixo cairia em posição diferente
            // em cada seção e COLIDIRIA na Stance 2 (code-review v2.7.1 #1). -1/-2 põe o waypoint no FIM de TODAS
            // as seções (pedido do usuário — pares experimentais/calibráveis no rodapé), consistente e sem empate.
            AdsWaypoint = (d.Stance == Stance.Default)
                ? null
                : Config.Bind(d.Section, $"Stance {n} ADS Waypoint", d.AdsWaypoint,
                    new ConfigDescription(
                        "When aiming from this stance, briefly settle the weapon to neutral (Stance 0) and hold the sights before raising them — kills the vertical loop into ADS. Requires 'Reset Positions When Aiming'.\n\nAo mirar a partir desta postura, assenta a arma no neutro (Stance 0) e segura a mira por um instante antes de levantá-la — mata o loop vertical ao entrar em ADS. Requer 'Reset Positions When Aiming'.",
                        null,
                        new ConfigurationManagerAttributes { Order = -1 })),
            AdsWaypointTime = (d.Stance == Stance.Default)
                ? null
                : Config.Bind(d.Section, $"Stance {n} ADS Waypoint Time (ms)", 120,
                    new ConfigDescription(
                        "How long (ms) the sights are held while the weapon settles to neutral, before raising to ADS. Calibrate per stance: too short still loops, too long feels sluggish.\n\nPor quanto tempo (ms) a mira fica segurada enquanto a arma assenta no neutro, antes de subir para o ADS. Calibre por postura: curto demais ainda dá loop, longo demais fica lento.",
                        new AcceptableValueRange<int>(0, 400),
                        new ConfigurationManagerAttributes { Order = -2 })),
            // MP-02-02 — só a Stance 0 recebe ConfigEntry (sentinel null nas demais, como o
            // SnapToStance0OnFire faz ao contrário). Motivo: ao deitar, StanceManager.Update força
            // SetStance(Default) ANTES das leituras (StanceManager.cs:165-176), então a cfg
            // consultada em prone é SEMPRE a da Stance 0 — as entries das Stances 1/2/3 eram lidas
            // num caminho inalcançável e não faziam nada. Leitores usam `?.Value ?? false`.
            ApplyWhenProne = (d.Stance != Stance.Default)
                ? null
                : Config.Bind(d.Section, $"Stance {n} Apply When Prone", d.ApplyProne,
                    new ConfigDescription(
                        "Keep the movement speed cap active while prone. Disabled by default, as it may conflict with EFT prone animations. Applies to every state without a stance — which is most of the match.\n\nMantém o limite de velocidade ativo enquanto deitado (prone). Desativado por padrão pois pode conflitar com as animações de prone do EFT. Vale para todo estado sem postura — ou seja, a maior parte da partida.",
                        null,
                        new ConfigurationManagerAttributes { IsAdvanced = true, Order = orderBase - 4 })),
            // backlog 002 F4 — Stance 0 NÃO recebe ConfigEntry (sentinel null). O guard
            // `if (CurrentStance == Stance.Default) return false;` em StanceManager.TryInterceptTriggerDown
            // já cobre. Isto evita exibir uma entry inútil na seção `Stance 0 - Vanilla` do F12.
            SnapToStance0OnFire = (d.Stance == Stance.Default)
                ? null
                : Config.Bind(d.Section, $"Stance {n} Snap to Stance 0 on Fire", d.SnapOnFire,
                    new ConfigDescription(
                        "When enabled, firing while in this stance snaps to Stance 0 - Vanilla. " +
                        "Single click (< Snap Fire Threshold) = no shot. Hold (>= threshold) = snap + 1 natural shot. " +
                        "Does not trigger in ADS or with non-firearm items.\n\nQuando ativado, disparar nesta postura faz o snap para a Stance 0 - Vanilla. Clique único (< Snap Fire Threshold) = sem tiro. Segurar (>= limiar) = snap + 1 tiro natural. Não dispara em ADS nem com itens que não sejam armas de fogo.",
                        null,
                        new ConfigurationManagerAttributes { Order = 0 })),
        };
    }

    // Item 012: cria os 15 multiplicadores do grupo "Stamina Management" + o toggle de debug, e popula
    // StaminaController.Multipliers (indexado por StaminaScenario). Chamado ANTES de HoldBreathSection.
    private void BindStaminaManagement()
    {
        const string SEC = "Stamina Management";
        var M = StaminaController.Multipliers;
        int o = 80;
        M[(int)StaminaScenario.StandStance0]      = BindMult(SEC, "Stance 0 Stamina Multiplier", _stanceDefaults[0].StaminaMultiplier, "Standing, no mount, Stance 0 (hipfire). <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, Stance 0 (hipfire).", ref o);
        M[(int)StaminaScenario.StandStance1]      = BindMult(SEC, "Stance 1 Stamina Multiplier", _stanceDefaults[1].StaminaMultiplier, "Standing, no mount, Stance 1. <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, Stance 1.", ref o);
        M[(int)StaminaScenario.StandStance2]      = BindMult(SEC, "Stance 2 Stamina Multiplier", _stanceDefaults[2].StaminaMultiplier, "Standing, no mount, Stance 2. <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, Stance 2.", ref o);
        M[(int)StaminaScenario.StandStance3]      = BindMult(SEC, "Stance 3 Stamina Multiplier", _stanceDefaults[3].StaminaMultiplier, "Standing, no mount, Stance 3. <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, Stance 3.", ref o);
        M[(int)StaminaScenario.StandAds]          = BindMult(SEC, "ADS - Stand up Multiplier", 0.1f, "Standing, no mount, aiming (ADS). <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, mirando (ADS).", ref o);
        M[(int)StaminaScenario.StandHoldBreath]   = BindMult(SEC, "Hold Breath - Stand up Multiplier", 0.6f, "Standing, no mount, holding breath. <1 drains, 1 holds, >1 recovers.\n\nEm pé sem mount, segurando a respiração.", ref o);
        M[(int)StaminaScenario.ProneHip]          = BindMult(SEC, "Prone Stamina Multiplier", 2.0f, "Prone, no mount, hipfire. <1 drains, 1 holds, >1 recovers.\n\nDeitado (prone) sem mount, hipfire.", ref o);
        M[(int)StaminaScenario.ProneAds]          = BindMult(SEC, "ADS - Prone Multiplier", 0.9f, "Prone, aiming. <1 drains, 1 holds, >1 recovers.\n\nDeitado, mirando.", ref o);
        M[(int)StaminaScenario.ProneHoldBreath]   = BindMult(SEC, "Hold Breath - Prone Multiplier", 0.8f, "Prone, holding breath. <1 drains, 1 holds, >1 recovers.\n\nDeitado, segurando a respiração.", ref o);
        M[(int)StaminaScenario.PassiveStance0]    = BindMult(SEC, "Passive Mount Multiplier", 1.5f, "Passive mount (resting), Stance 0. <1 drains, 1 holds, >1 recovers.\n\nApoio passivo (encostado), Stance 0.", ref o);
        M[(int)StaminaScenario.PassiveAds]        = BindMult(SEC, "ADS - Passive Mount Multiplier", 1.0f, "Passive mount, aiming (holds, does not recover). <1 drains, 1 holds, >1 recovers.\n\nApoio passivo, mirando (segura, não recupera).", ref o);
        M[(int)StaminaScenario.PassiveHoldBreath] = BindMult(SEC, "Hold Breath - Passive Mount Multiplier", 0.9f, "Passive mount, holding breath. <1 drains, 1 holds, >1 recovers.\n\nApoio passivo, segurando a respiração.", ref o);
        M[(int)StaminaScenario.ActiveStance0]     = BindMult(SEC, "Active Mount Multiplier", 3.0f, "Native mount (mounted), Stance 0. <1 drains, 1 holds, >1 recovers.\n\nMount nativo (montado), Stance 0.", ref o);
        M[(int)StaminaScenario.ActiveAds]         = BindMult(SEC, "ADS - Active Mount Multiplier", 1.5f, "Native mount, aiming. <1 drains, 1 holds, >1 recovers.\n\nMount nativo, mirando.", ref o);
        M[(int)StaminaScenario.ActiveHoldBreath]  = BindMult(SEC, "Hold Breath - Active Mount Multiplier", 1.0f, "Native mount, holding breath. <1 drains, 1 holds, >1 recovers.\n\nMount nativo, segurando a respiração.", ref o);

        _DebugStaminaState = Config.Bind(SEC, "Debug Stamina State", false,
            new ConfigDescription("Shows on screen + logs the active stamina scenario (STAMINA STATE: ...).\n\nMostra na tela + loga o cenário de stamina ativo (STAMINA STATE: ...).",
                null, new ConfigurationManagerAttributes { Order = 1 }));
    }

    private ConfigEntry<float> BindMult(string sec, string key, float def, string tip, ref int order)
    {
        var e = Config.Bind(sec, key, def, new ConfigDescription(
            tip + " <1 drena, 1 mantém, >1 recupera.",
            new AcceptableValueRange<float>(0f, 10f),
            new ConfigurationManagerAttributes { Order = order }));
        order--;
        return e;
    }

    private void Start()
    {
        // Áudio do hold-breath é carregado em GameWorld.OnGameStarted (HoldBreathPatch.OnRaidStart),
        // não aqui — carregar na cena de menu faz os clips serem descarregados na transição p/ o jogo.
    }

    /// <summary>SettingChanged handler — marca config suja; tick re-aplica numa janela ≤ 1 frame.</summary>
    private static void OnStanceConfigChanged(object sender, EventArgs e)
    {
        StanceManager.MarkStaminaConfigDirty();
    }

    private void UpdateCameraOffset()
    {
        // Early exit if nothing changed
        if (!_cameraOffsetDirty)
            return;
            
        var gameWorld = StanceManager.GetCachedGameWorld();
        if (gameWorld?.MainPlayer?.ProceduralWeaponAnimation?.HandsContainer == null)
            return;
            
        var handsContainer = gameWorld.MainPlayer.ProceduralWeaponAnimation.HandsContainer;
        
        bool isEnabled = _PositionEnabled?.Value ?? false;
        
        Vector3 targetOffset = isEnabled ? new Vector3(
            _SidewaysOffset.Value,
            _UpDownOffset.Value,
            _ForwardBackwardOffset.Value
        ) : DefaultCameraOffset;
        
        // Only update if actually changed
        if (targetOffset != _lastCameraOffset)
        {
            handsContainer.CameraOffset = targetOffset;
            _lastCameraOffset = targetOffset;
        }
        
        _cameraOffsetDirty = false;
    }

    public static Sprite LoadEmbeddedSprite(string resourceName)
    {
        try
        {
            var assemblyDir = System.IO.Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            string fullPath = System.IO.Path.Combine(assemblyDir, resourceName);
            if (!System.IO.File.Exists(fullPath))
            {
                Logger.LogError($"[ResourceLoader] File '{fullPath}' not found!");
                return null;
            }
            byte[] data = System.IO.File.ReadAllBytes(fullPath);
            
            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(data))
            {
                return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"[ResourceLoader] Error loading file '{resourceName}': {ex}");
        }
        return null;
    }
}
