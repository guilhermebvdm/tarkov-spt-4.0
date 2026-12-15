using BepInEx.Logging;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace TRL_SpeakFromTarkov
{
    internal static class GameSessionPatcher
    {
        private static ManualLogSource Log => VoIPPlugin.Log;

        public static void Init(bool isHeadless = false)
        {
            if (!isHeadless)
            {
                TryEnablePatch(new PlayerOnDeadPatch(), nameof(PlayerOnDeadPatch));
                TryEnablePatch(new Radio.WalkieTalkiePreviewPivotPatch(), nameof(Radio.WalkieTalkiePreviewPivotPatch));
                TryEnablePatch(new WalkieTalkieHandPosePatch(), nameof(WalkieTalkieHandPosePatch));
                TryEnablePatch(new ObservedRadioHandPosePatch(), nameof(ObservedRadioHandPosePatch));
                TryEnablePatch(new LeftHandControllerNullItemPatch(), nameof(LeftHandControllerNullItemPatch));
                TryEnablePatch(new RadioBlockFirePatch(), nameof(RadioBlockFirePatch));
                TryEnablePatch(new RadioBlockAimPatch(), nameof(RadioBlockAimPatch));
                TryEnablePatch(new RadioBlockLeftHandCommandsPatch(), nameof(RadioBlockLeftHandCommandsPatch));
                TryEnablePatch(new HideoutCameraModePatch(), nameof(HideoutCameraModePatch));
            }
            TryEnablePatch(new GameWorldDisposePatch(), nameof(GameWorldDisposePatch));
        }

        private static void TryEnablePatch(ModulePatch patch, string name)
        {
            try
            {
                patch.Enable();
            }
            catch (System.Exception ex)
            {
                Log.LogError($"[SFT] Falha ao habilitar patch {name}: {ex}");
            }
        }

        // AUD-03-11: PlayerInitPatch removido. EFT.Player.Init é `async Task`
        // (Assembly-CSharp/EFT/Player.cs:28592) e faz `await JobScheduler.Yield()` ANTES de
        // `Profile = profile;` — um Postfix Harmony num método async dispara nesse primeiro yield,
        // não ao final da inicialização lógica. Sem bug ativo até aqui (o guard só lia
        // IsYourPlayer), mas frágil pra qualquer lógica futura. Substituído por um poll seguro em
        // VoipController.Update() (guardado por _voipCaptureStarted), usando
        // GameWorld.MainPlayer — só preenchido em RegisterPlayer (GameWorld.cs:2277) quando
        // IsYourPlayer, ou seja, depois do Init estar de fato completo.

        internal class PlayerOnDeadPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(EFT.Player), nameof(EFT.Player.OnDead));
            }

            [PatchPostfix]
            static void Postfix(EFT.Player __instance)
            {
                if (__instance.IsYourPlayer && Core.VoipController.Instance != null)
                {
                    Core.VoipController.Instance.SetPlayerStatus(true);
                }
            }
        }

        /// <summary>
        /// Aplica offset aditivo da mão esquerda (2-Bone IK) e flexão dos dedos após Player.VisualPass()
        /// (Player.cs:26369) apenas para o jogador local em 1ª pessoa enquanto o R-12 está ativo.
        /// ref: 006-walkie-talkie-radio-hideout-02-spec-tech.md §6 (PA-03-01, AP-02)
        /// </summary>
        internal class WalkieTalkieHandPosePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(EFT.Player), nameof(EFT.Player.VisualPass));
            }

            [PatchPostfix]
            static void Postfix(EFT.Player __instance)
            {
                if (!__instance.IsYourPlayer || !Radio.WalkieTalkieHandController.HasActivePoseBlend)
                    return;

                Core.VoipController.Instance?.radioHandController?.ApplyLeftHandPoseOverride(__instance);
            }
        }

        /// <summary>
        /// Aplica o movimento 3ª pessoa do braço esquerdo levando o R-12 ao rosto em ObservedPlayer
        /// (FIKA) logo após ObservedPlayer.ObservedVisualPass (ObservedPlayer.cs:1936).
        /// Fast-path estático zero-overhead quando nenhum jogador remoto está usando o rádio.
        /// </summary>
        internal class ObservedRadioHandPosePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Fika.Core.Main.Players.ObservedPlayer), "ObservedVisualPass");
            }

            [PatchPostfix]
            static void Postfix(Fika.Core.Main.Players.ObservedPlayer __instance)
            {
                if (!Radio.ObservedRadioHandController.HasAnyActiveObservedRadio)
                    return;

                if (__instance == null) return;
                var ctrl = __instance.gameObject.GetComponent<Radio.ObservedRadioHandController>();
                if (ctrl != null)
                {
                    ctrl.ApplyThirdPersonPose();
                }
            }
        }

        /// <summary>
        /// Bloqueia disparo (Fire) enquanto o R-12 está equipado na mão esquerda (se opção F12 estiver ativa).
        /// Target: Player.FirearmController.SetTriggerPressed(bool) (Player.cs:13668 — mesmo target de SnapFireTriggerPatch).
        /// Permite pressed == false passar sempre para nunca travar gatilho em full-auto.
        /// </summary>
        internal class RadioBlockFirePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetTriggerPressed), new[] { typeof(bool) });
            }

            [PatchPrefix]
            static bool Prefix(Player.FirearmController __instance, bool pressed)
            {
                if (!pressed) return true;
                if (!Radio.WalkieTalkieHandController.IsLocalRadioInHand) return true;
                if (VoIPPlugin.RadioBlockAdsAndFire == null || !VoIPPlugin.RadioBlockAdsAndFire.Value) return true;

                var mainPlayer = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
                if (mainPlayer == null || !ReferenceEquals(__instance, mainPlayer.HandsController)) return true;

                return false;
            }
        }

        /// <summary>
        /// Bloqueia ADS (mirar) enquanto o R-12 está equipado na mão esquerda (se opção F12 estiver ativa).
        /// Target: Player.FirearmController.SetAim(bool) (Player.cs:13711 — assinatura explícita para evitar sobrecarga SetAim(int)).
        /// Permite value == false passar sempre para nunca prender em ADS.
        /// </summary>
        internal class RadioBlockAimPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.SetAim), new[] { typeof(bool) });
            }

            [PatchPrefix]
            static bool Prefix(Player.FirearmController __instance, bool value)
            {
                if (!value) return true;
                if (!Radio.WalkieTalkieHandController.IsLocalRadioInHand) return true;
                if (VoIPPlugin.RadioBlockAdsAndFire == null || !VoIPPlugin.RadioBlockAdsAndFire.Value) return true;

                var mainPlayer = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
                if (mainPlayer == null || !ReferenceEquals(__instance, mainPlayer.HandsController)) return true;

                return false;
            }
        }

        /// <summary>
        /// v1.26.8: bloqueia os comandos da arma que usam a mão esquerda (verificar carregador/câmara, esvaziar câmara,
        /// retirar carregador, recarregar, lanterna/laser, inspecionar) enquanto o R-12 está na mão esquerda — sem isso a animação
        /// manda a mão esquerda buscar o carregador e ele fica "voando" porque a mão já segura o rádio.
        /// Target: Class1730.TranslateCommand(ECommand) (FirearmHandsInputTranslator, o tradutor de teclas da arma do jogador local).
        /// Devolve Ignore sem executar o comando; os comandos de mão direita (disparo, modo de tiro, recarga) não são tocados.
        /// </summary>
        internal class HideoutCameraModePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(EFT.Hideout.HideoutCameraController), nameof(EFT.Hideout.HideoutCameraController.SetActiveState));

            // state == true: câmera isométrica do hideout ativa. state == false: o botão "Entrar" passou o controle ao personagem (primeira pessoa).
            [PatchPostfix]
            static void Postfix(bool state)
            {
                Audio.RemoteSpeaker.HideoutFirstPerson = !state;
            }
        }

        internal class RadioBlockLeftHandCommandsPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Class1730), nameof(Class1730.TranslateCommand));
            }

            [PatchPrefix]
            static bool Prefix(EFT.InputSystem.ECommand command, ref EFT.InputSystem.InputNode.ETranslateResult __result)
            {
                switch (command)
                {
                    case EFT.InputSystem.ECommand.CheckAmmo:
                    case EFT.InputSystem.ECommand.CheckChamber:
                    case EFT.InputSystem.ECommand.ChamberUnload:
                    case EFT.InputSystem.ECommand.UnloadMagazine:
                    case EFT.InputSystem.ECommand.ToggleTacticalDevice:
                    case EFT.InputSystem.ECommand.NextTacticalDevice:
                    case EFT.InputSystem.ECommand.ReleaseTactical:
                    case EFT.InputSystem.ECommand.ExamineWeapon:
                    case EFT.InputSystem.ECommand.ReloadWeapon:
                    case EFT.InputSystem.ECommand.QuickReloadWeapon:
                        break;
                    default:
                        return true;
                }

                if (!Radio.WalkieTalkieHandController.IsLocalRadioInHand) return true;
                if (VoIPPlugin.RadioBlockLeftHandCommands == null || !VoIPPlugin.RadioBlockLeftHandCommands.Value) return true;

                __result = EFT.InputSystem.InputNode.ETranslateResult.Ignore;
                return false;
            }
        }

        /// <summary>
        /// Evita NullReferenceException em GClass2725.method_8(Item) (GClass2725.cs:128) quando
        /// PlayerAnimator.SetUseLeftHand(true) dispara LeftHandInteractionEvents.OnTakeEvent sem
        /// um LeftHandItem nativo atribuído — impedindo que a exceção aborte o multicast delegate
        /// antes de chamar WalkieTalkieHandController.OnLeftHandTake.
        /// ref: 006-walkie-talkie-radio-hideout-02-spec-tech.md §7.1 (PA-04-01, AP-03)
        /// </summary>
        internal class LeftHandControllerNullItemPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                foreach (var m in typeof(GClass2725).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    if (m.ReturnType != typeof(void)) continue;
                    if (string.Equals(m.Name, nameof(EFT.ItemInHandSubsystem.ILeftHandController.ToggleHand), System.StringComparison.Ordinal))
                        continue;

                    var p = m.GetParameters();
                    if (p.Length == 1 && p[0].ParameterType == typeof(EFT.InventoryLogic.Item))
                    {
                        return m;
                    }
                }

                throw new System.MissingMethodException(
                    "Não foi possível localizar GClass2725.<method>(Item) -> void (excluindo ToggleHand).");
            }

            [PatchPrefix]
            static bool Prefix(EFT.InventoryLogic.Item item)
            {
                if (item == null) return false;
                // Item 036: quando o R-12 está ativo (ou na meia-animação de power), bloqueia GClass2725
                // de instanciar o último item nativo em cache (ex.: bússola) em cima do Walkie-Talkie.
                if (Radio.WalkieTalkieHandController.IsLocalRadioInHand
                    || Radio.WalkieTalkieHandController.IsHalfPowerAnimActive)
                {
                    return false;
                }
                return true;
            }
        }

        internal class GameWorldDisposePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
            }

            [PatchPrefix]
            static void Prefix()
            {
                Radio.ObservedRadioHandController.ResetStaticCounters(); // AUD-04-05.2
                if (Core.VoipController.Instance != null)
                {
                    Core.VoipController.Instance.SetGameStateChannel(false);
                    Core.VoipController.Instance.ResetVoipCaptureStartedFlag(); // AUD-03-11
                }
            }
        }

        // --- Patches para silenciar o Fika VOIP e evitar travamento no carregamento da raid ---
        // AUD-03-15: FikaVoipSendPatch/FikaVoipReceivePatch removidos — miravam
        // FikaVOIPClient.SendVoiceData/NetworkReceivedPacket, mas FikaClientInitializeVoipPatch/
        // FikaServerInitializeVoipPatch (abaixo) já bloqueiam InitializeVOIP() inteiro quando
        // EnableMod=true, e é lá que FikaVOIPClient é instanciado — os dois patches removidos
        // nunca eram exercitados em nenhum dos dois estados do mod (código morto confirmado).

        internal class FikaClientInitializeVoipPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Fika.Core.Networking.FikaClient), "InitializeVOIP");
            }

            [PatchPrefix]
            static bool Prefix(ref System.Threading.Tasks.Task __result)
            {
                if (VoIPPlugin.EnableMod != null && VoIPPlugin.EnableMod.Value)
                {
                    __result = System.Threading.Tasks.Task.CompletedTask;
                    return false; // Ignora o carregamento lento do Dissonance Scene e o loop de espera do VOIPClient
                }
                return true;
            }
        }

        internal class FikaServerInitializeVoipPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(Fika.Core.Networking.FikaServer), "InitializeVOIP");
            }

            [PatchPrefix]
            static bool Prefix(ref System.Threading.Tasks.Task __result)
            {
                if (VoIPPlugin.EnableMod != null && VoIPPlugin.EnableMod.Value)
                {
                    __result = System.Threading.Tasks.Task.CompletedTask;
                    return false; // Ignora o carregamento lento do Dissonance Scene e o loop de espera do VOIPServer
                }
                return true;
            }
        }

        internal class FikaFixVoipAudioDevicePatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                var type = AccessTools.TypeByName("Fika.Core.Main.GameMode.BaseGameController");
                return AccessTools.Method(type, "FixVOIPAudioDevice");
            }

            [PatchPrefix]
            static bool Prefix(ref System.Collections.IEnumerator __result)
            {
                if (VoIPPlugin.EnableMod != null && VoIPPlugin.EnableMod.Value)
                {
                    __result = EmptyEnumerator();
                    return false; // Silencia FixVOIPAudioDevice do FIKA que acessava DissonanceComms.Instance causando NRE
                }
                return true;
            }

            private static System.Collections.IEnumerator EmptyEnumerator()
            {
                yield break;
            }
        }

        internal class FikaObservedPlayerInitVoipPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                var type = AccessTools.TypeByName("Fika.Core.Main.Players.ObservedPlayer");
                return AccessTools.Method(type, "InitVoip");
            }

            [PatchPrefix]
            static bool Prefix()
            {
                if (VoIPPlugin.EnableMod != null && VoIPPlugin.EnableMod.Value)
                {
                    return false; // Silencia o InitVoip do ObservedPlayer que chamava Dissonance
                }
                return true;
            }
        }

        internal class FikaPlayerInitVoipPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                var type = AccessTools.TypeByName("Fika.Core.Main.Players.FikaPlayer");
                return AccessTools.Method(type, "InitVoip");
            }

            [PatchPrefix]
            static bool Prefix()
            {
                if (VoIPPlugin.EnableMod != null && VoIPPlugin.EnableMod.Value)
                {
                    return false; // Silencia o InitVoip do FikaPlayer
                }
                return true;
            }
        }

        /// <summary>
        /// Item 017: notifica bots quando o jogador usa o atalho rápido de grito/provocação
        /// nativo ("Double F1"). Único caller de ActivateCommand é QuickMumbleStart
        /// (ref: Assembly-CSharp/EFT/GamePlayerOwner.cs:614-624), confirmado por grep em todo
        /// o Assembly — patchear aqui em vez de QuickMumbleStart porque esse atalho é sensível
        /// a contexto (porta trancada, loot, corpo, cooperação têm prioridade sobre o grito
        /// genérico) e só ActivateCommand expõe qual EPhraseTrigger foi de fato resolvido.
        /// </summary>
        internal class QuickMumbleBotNotifyPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                // ref: Assembly-CSharp/EFT.UI.Gestures/GesturesQuickPanel.cs:381
                return AccessTools.Method(typeof(EFT.UI.Gestures.GesturesQuickPanel), nameof(EFT.UI.Gestures.GesturesQuickPanel.ActivateCommand));
            }

            [PatchPostfix]
            static void Postfix(EPhraseTrigger __result)
            {
                // Só o grito/provocação genérico (fallback sem contexto) — não frases
                // contextuais (porta, loot, corpo, cooperação) resolvidas pela mesma tecla.
                if (__result != EPhraseTrigger.MumblePhrase) return;

                if (!Singleton<GameWorld>.Instantiated) return;
                var player = Singleton<GameWorld>.Instance.MainPlayer;
                if (player == null) return;

                Core.VoipController.Instance?.botVoiceBridge?.TriggerNativeShout(player);
            }
        }

        internal class BoundSlotViewRefreshSelectViewPatch : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                var type = AccessTools.TypeByName("EFT.UI.DragAndDrop.BoundSlotView");
                return AccessTools.Method(type, "RefreshSelectView");
            }

            [PatchFinalizer]
            static System.Exception? Finalizer(System.Exception? __exception)
            {
                // AUD-03-18: antes suprimia QUALQUER exceção incondicionalmente — agora só a
                // NullReferenceException que motivou o patch (spawn de arma no coop); qualquer
                // outra exceção volta a subir normalmente, em vez de ser silenciada pra sempre
                // nesse método usado por toda a UI de drag-and-drop do jogo.
                if (__exception is System.NullReferenceException)
                {
                    // Absorve NRE de BoundSlotView durante o spawn da raid no coop, permitindo que o ciclo de equipar a arma termine com sucesso
                    return null;
                }
                return __exception;
            }
        }
    }
}