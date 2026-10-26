using System;
using System.Linq;
using System.Reflection;
using EFT;
using EFT.Animations;
using EFT.InputSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using Comfort.Common;
using EFT.AssetsManager;
using UnityEngine;

namespace CameraRotationMod.Patches
{
    // EFT 0.16.9 semantic mappings & 4.1 readiness (AP-09):
    // GClass2055 = SpawnOperation (operação de equip/spawn da arma nas mãos) // ref: CR-06-05
    using ChamberWeaponClass = EFT.Player.FirearmController.GClass2055;
    // GClass2016 = ReloadExternalMagOperation (animação e eventos de recarga de carregador externo) // ref: CR-06-05
    using ReloadWeaponClass = EFT.Player.FirearmController.GClass2016;
    // GClass2006 = ReloadExternalMagResult (cálculo e execução das operações de inventário na recarga) // ref: CR-06-05
    using ReloadExternalMagResultClass = EFT.Player.FirearmController.GClass2006;
    // DefaultWeaponOperationClass / Class1268 = Operações de disparo de arma bolt-action
    using DefaultWeaponOpClass = EFT.Player.FirearmController.DefaultWeaponOperationClass;
    using ClientBoltOpClass = EFT.ClientFirearmController.Class1268;
    // GClass2037 = IdleWeaponOperation (operação idle/padrão da arma nas mãos) // ref: CR-06-05
    using IdleWeaponOpClass = EFT.Player.FirearmController.GClass2037;
    // GClass2005 = InstallMagResult (instalação de magazine pelo inventário) // ref: CR-06-05
    using InstallMagResultClass = EFT.Player.FirearmController.GClass2005;
    // GClass2039 = InstallMagOperation (animação e eventos de instalação de magazine pelo inventário) // ref: CR-06-05
    using InstallMagOperationClass = EFT.Player.FirearmController.GClass2039;

    public static class ManualChamberingState
    {
        public static bool BlockChambering = false;

        // Default FALSE — alinhado ao RealismMod.
        // Vira `true` apenas via RechamberRound (puxar ferrolho manual), quando a arma já possui bala na câmara ou quando a feature está desligada.
        public static bool CanLoadChamber = false;

        // Flag de "raid recém-iniciada" — setada no GameWorldOnGameStartedPatch
        public static bool JustSpawned = false;

        // Flag para autorizar o ciclo de bolt action via Shift+T (Manual Bolt Action)
        public static bool AllowManualBoltActionCycle = false;

        /// <summary>
        /// Armas de ferrolho cujo ciclo manual ficou PENDENTE (id da arma -> cartucho deflagrado). O jogo já
        /// chambra o próximo cartucho no instante do tiro (Player.cs PrepareShot); o ciclo é só animação. Como
        /// o vanilla nunca guarda "falta ciclar" (qualquer outra ação cicla antes), a pendência é nossa:
        /// persiste através de troca de arma e zera no fim da raid.
        /// </summary>
        public static readonly System.Collections.Generic.Dictionary<string, AmmoItemClass> PendingCycle =
            new System.Collections.Generic.Dictionary<string, AmmoItemClass>();

        public static bool IsPending(Weapon weapon) => weapon != null && PendingCycle.ContainsKey(weapon.Id);

        /// <summary>True enquanto a animação do ciclo manual pendente está tocando (usado para ejetar o estojo).</summary>
        public static bool PendingCycleAnimating = false;

        /// <summary>Instante (unscaled) em que a última operação de recarga do jogador começou (salvaguarda de IdleStart).</summary>
        public static float ReloadStartedAt = 0f;

        /// <summary>True durante o PrepareShot (method_7) de um tiro com ciclo manual: o PopTo que alimentaria a câmara é adiado.</summary>
        public static bool DeferChamberFeed = false;

        /// <summary>Armas que devem ao jogador a alimentação da câmara (adiada no tiro; feita ao ciclar).</summary>
        public static readonly System.Collections.Generic.HashSet<string> FeedOwed = new System.Collections.Generic.HashSet<string>();

        /// <summary>
        /// Armas cujo ferrolho/capa está sendo MANTIDO aberto (trava de ferrolho) além da recarga: o jogo sempre o
        /// fecha na recarga; aqui seguramos o estado até o jogador "soltar" a trava com o ciclo manual (Shift + T).
        /// </summary>
        public static readonly System.Collections.Generic.HashSet<string> SlideHeldOpen = new System.Collections.Generic.HashSet<string>();

        /// <summary>True enquanto a animação do ciclo manual "legado" (câmara vazia -> Shift + T) está tocando.</summary>
        public static bool LegacyRackAnimating = false;

        /// <summary>True enquanto reaplicamos uma pane adiada (evita que nossos patches a adiem de novo).</summary>
        public static bool ApplyingDeferredMalf = false;

        /// <summary>
        /// Pane (Jam/Slide/Feed) sorteada no tiro, guardada para ser aplicada só quando o jogador ciclar a arma.
        /// </summary>
        public sealed class DeferredMalfunction
        {
            public Weapon.EMalfunctionState State;
            public AmmoItemClass AmmoToFire;
            public AmmoItemClass AmmoWillBeLoadedToChamber;
            public AmmoItemClass FedAmmo;
            public float HoldPoint;
        }

        public static readonly System.Collections.Generic.Dictionary<string, DeferredMalfunction> DeferredMalfunctions =
            new System.Collections.Generic.Dictionary<string, DeferredMalfunction>();

        public static void Reset()
        {
            PendingCycle.Clear();
            DeferredMalfunctions.Clear();
            FeedOwed.Clear();
            SlideHeldOpen.Clear();
            LegacyRackAnimating = false;
            DeferChamberFeed = false;
            PendingCycleAnimating = false;
            ApplyingDeferredMalf = false;
            ForcedMalfunctionDebug.Enabled = false;
            BlockChambering = false;
            CanLoadChamber = false;
            JustSpawned = false;
            AllowManualBoltActionCycle = false;
        }
    }

    public static class ManualChamberingPatches
    {
        /// <summary>
        /// CR-03-03 / CR-04-03: Limpeza defensiva do Transform e instâncias 3D na câmara (patron_in_weapon).
        /// Remove qualquer GameObject residual devolvendo à pool da Unity quando ChamberAmmoCount == 0,
        /// cobrindo armas de câmara única e multi-barrel.
        /// </summary>
        public static void CleanResidualChamberModel(Player.FirearmController fc)
        {
            if (fc == null || fc.Weapon == null || fc.Weapon.ChamberAmmoCount > 0) return;
            try
            {
                var wm = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();
                if (wm != null)
                {
                    wm.DestroyAllPatronsInWeapon();
                    if (wm.Transform_0 != null)
                    {
                        for (int ch = 0; ch < wm.Transform_0.Length; ch++)
                        {
                            Transform t = wm.Transform_0[ch];
                            if (t == null) continue;
                            for (int i = t.childCount - 1; i >= 0; i--)
                            {
                                var child = t.GetChild(i);
                                if (child != null && child.gameObject != null)
                                {
                                    AssetPoolObject.ReturnToPool(child.gameObject);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] CleanResidualChamberModel: {ex.Message}");
            }
        }

        /// <summary>
        /// CR-03-04: Identificação estrita de escopetas de bomba (Pump Action).
        /// Exclui escopetas semi/automáticas como Saiga-12, AA-12, MP-153 e MP-155.
        /// </summary>
        public static bool IsPumpActionShotgun(Weapon weapon)
        {
            if (weapon == null || weapon.Template == null) return false;
            string templateId = weapon.Template._id;
            if (templateId == "5a7828548dc32e5a9c28b516"      // Remington Model 870 12g
                || templateId == "54491c4f4bdc2db1078b4568"   // Izhmash MP-133 12g
                || templateId == "5e848cc2988a8701445df1e8"   // TOZ KS-23M 23x75 (ID corrigido; o anterior não existe no banco)
                || templateId == "5e870397991fd70db46995c8")  // Mossberg 590A1 12g
                return true;
            // Benelli M3 alterna pump (single) e semiautomático: só o modo pump entra; semi segue o vanilla.
            // MC-255 (cano duplo) NÃO é pump — recarrega abrindo o cano — e fica fora da lista de propósito.
            if (templateId == "6259b864ebedf17603599e88")     // Benelli M3 Super 90
                return weapon.SelectedFireMode == Weapon.EFireMode.single;
            return false;
        }

        /// <summary>
        /// Ferrolho/ferrolho-capa TRAVADO ABERTO após o último tiro: a arma tem trava de ferrolho, o carregador está
        /// presente porém vazio e a câmara vazia — a mesma condição em que o próprio jogo liga o BoltCatch no animator
        /// (Player.cs: IsBoltCatch &amp;&amp; ChamberAmmoCount == 0 &amp;&amp; mag != null &amp;&amp; mag.Count == 0 &amp;&amp; !ManualBoltCatch).
        /// Nos patches que "restauram" o animator ao voltar ao Idle, esse estado NÃO deve ser desfeito.
        /// </summary>
        public static bool IsSlideLockedOpen(Weapon w)
        {
            if (w == null) return false;
            if (ManualChamberingState.SlideHeldOpen.Contains(w.Id)) return true; // mantido aberto além da recarga
            if (HoldOpenReload.IsRunLocked(w)) return true; // recarga em andamento: o Reset da operação já vê o carregador NOVO
            if (!w.IsBoltCatch || w.ManualBoltCatch || w.ChamberAmmoCount != 0) return false;
            var mag = w.GetCurrentMagazine();
            return mag != null && mag.Count == 0;
        }

        /// <summary>
        /// A arma, nas mãos do jogador local, está sujeita ao ciclo manual (ferrolho com animator que segura o ciclo, ou pump)?
        /// </summary>
        public static bool IsManualCycleWeapon(Player.FirearmController fc)
        {
            var w = fc?.Weapon;
            if (w == null || fc.FirearmsAnimator == null || !w.HasChambers || w.Chambers.Length != 1) return false;
            var player = Traverse.Create(fc).Field<Player>("_player").Value;
            if (player == null || !player.IsYourPlayer) return false;
            if (IsPumpActionShotgun(w)) return Plugin._EnableManualPumpAction?.Value == true;
            return Plugin._EnableManualBoltAction?.Value == true && ManualBoltHoldReleasePatch.AnimatorHasBoltParam(fc);
        }

        /// <summary>
        /// Alimenta a câmara de verdade a partir do carregador/tubo (o que o vanilla faz no instante do tiro e que adiamos
        /// até o ciclo manual): move o cartucho, mostra o modelo 3D e atualiza os contadores do animator.
        /// </summary>
        public static void FeedChamberNow(Player.FirearmController fc)
        {
            var w = fc?.Weapon;
            if (w == null) return;
            ManualChamberingState.FeedOwed.Remove(w.Id);
            try
            {
                if (w.Chambers == null || w.Chambers.Length != 1 || w.Chambers[0].ContainedItem != null) return;
                var mag = w.GetCurrentMagazine();
                if (mag == null || mag.Count <= 0) return;
                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null) return;

                var r = mag.Cartridges.PopTo(player.InventoryController, w.Chambers[0].CreateItemAddress());
                if (r.Failed || r.Value == null) return;
                var live = r.Value.ResultItem as AmmoItemClass;
                var wm = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();
                if (wm != null && live != null) wm.SetRoundIntoWeapon(live, 0);
                if (fc.FirearmsAnimator != null)
                {
                    fc.FirearmsAnimator.SetAmmoInChamber(w.ChamberAmmoCount);
                    fc.FirearmsAnimator.SetAmmoOnMag(w.GetCurrentMagazineCount());
                }
            }
            catch (Exception ex) { ThrottledLog.Error("FeedChamberNow", ex); }
        }

        /// <summary>
        /// Ponto (tempo normalizado do estado FIRE) em que a animação de tiro das pumps é interrompida, logo ANTES
        /// de o bombeamento começar. O animator das escopetas não tem BoltActionReload: o bombeamento faz parte do
        /// clipe de tiro e não há parâmetro que o segure. Valores = (primeiro evento de bombeamento no estado FIRE
        /// do animator, extraído do bundle da arma) menos uma folga; ajuste fino via F12 (Manual Pump Hold Point Offset).
        /// </summary>
        public static float PumpHoldPoint(Weapon weapon)
        {
            float basePoint;
            switch (weapon?.Template?._id)
            {
                case "54491c4f4bdc2db1078b4568": basePoint = 0.29f; break;  // MP-133   (PumpBack 0.305)
                case "5a7828548dc32e5a9c28b516": basePoint = 0.30f; break;  // 870      (PumpForward 0.318 / DelAmmoChamber 0.352; PumpBack 0.021 é anômalo)
                case "5e848cc2988a8701445df1e8": basePoint = 0.36f - 0.05f; break;  // KS-23M   (PumpBack 0.374; testada: precisa de -0.15 no total, ou seja -0.05 além do offset global de -0.1)
                case "5e870397991fd70db46995c8": basePoint = 0.225f; break; // Mossberg (PumpBack 0.238)
                case "6259b864ebedf17603599e88": basePoint = 0.14f; break;  // Benelli  (PumpBack 0.153)
                default: basePoint = 0.30f; break;
            }
            float offset = Plugin._ManualPumpHoldOffset != null ? Plugin._ManualPumpHoldOffset.Value : 0f;
            return Mathf.Clamp(basePoint + offset, 0.05f, 0.95f);
        }

        /// <summary>
        /// Verifica se o jogador local é um cliente convidado em sessão cooperativa do FIKA.
        /// </summary>
        public static bool IsFikaGuestClient()
        {
            try
            {
                return Fika.Core.Main.Utils.FikaBackendUtils.ClientType == Fika.Core.Main.Utils.EClientType.Client;
            }
            catch
            {
                return false;
            }
        }

        // ref: CR-06-02 - Cache estático do FieldInfo de IsObservedAI (FIKA) para evitar reflexão dinâmica repetida
        private static FieldInfo _fikaObservedAiField;
        private static bool _fikaFieldResolved = false;

        /// <summary>
        /// Determina se um jogador é humano (o jogador local OU um companheiro humano remoto em coop/FIKA).
        /// Retorna false se o jogador for um bot de IA (Scavs, Bosses, PMCs de IA), garantindo que a IA
        /// continue estritamente no fluxo vanilla de recarga automática.
        /// </summary>
        public static bool IsHumanPlayer(Player player)
        {
            if (player == null) return false;
            if (player.IsYourPlayer) return true;
            if (player.IsAI) return false;

            // Fika compatibility: no cliente coop, bots replicados possuem IsObservedAI = true
            // ref: CR-06-02 - Resolução com cache estático
            try
            {
                if (!_fikaFieldResolved)
                {
                    _fikaObservedAiField = AccessTools.Field(player.GetType(), "IsObservedAI");
                    _fikaFieldResolved = true;
                }

                if (_fikaObservedAiField != null && (bool)_fikaObservedAiField.GetValue(player))
                    return false;
            }
            catch { }

            return true;
        }

        /// <summary>
        /// Determina se um InventoryController pertence a um jogador humano (local ou companheiro remoto no FIKA).
        /// </summary>
        public static bool IsHumanInventory(TraderControllerClass controller)
        {
            if (controller == null) return false;
            var gw = Singleton<GameWorld>.Instance;
            if (gw == null) return false;

            if (gw.MainPlayer != null && controller == gw.MainPlayer.InventoryController)
                return true;

            // ref: CR-06-01 - Fast-path O(1) nativo do EFT via ProfileId no dicionário interno
            if (!string.IsNullOrEmpty(controller.ID))
            {
                var player = gw.GetAlivePlayerByProfileID(controller.ID);
                if (player != null)
                    return IsHumanPlayer(player);
            }

            // Fallback defensivo O(N) caso o ProfileId não esteja indexado de imediato
            var players = gw.AllAlivePlayersList;
            if (players != null)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    var p = players[i];
                    if (p != null && p.InventoryController == controller)
                    {
                        return IsHumanPlayer(p);
                    }
                }
            }

            return false;
        }
    }

    public class ManualChamberingComponent : MonoBehaviour
    {
        public Player Player;
        public Player.FirearmController FirearmController;
        public WeaponManagerClass WeaponStateClass;
        public AmmoItemClass Bullet;
        public float Timer = 0f;
        public int Phase = 0;

        /// <summary>Não-nulo = ciclo VISUAL de arma com ciclo pendente (sem alterar inventário).</summary>
        public string PendingCycleWeaponId = null;

        /// <summary>Com PendingCycleWeaponId: toca o estado nativo "apertar a trava" (ferrolho mantido aberto) em vez do RECHAMBER.</summary>
        public bool ReleaseSlideMode = false;

        /// <summary>Revólver em ação simples: o Shift + T toca o estado FIRE ARM (engatilhar o cão).</summary>
        public bool CockHammerMode = false;

        void Update()
        {
            if (Phase == 0) return;

            Timer += Time.deltaTime;

            if (PendingCycleWeaponId != null)
            {
                UpdatePendingCycle();
                return;
            }

            // Mesmo problema do ciclo pendente: clipe RECHAMBER (~0.67 s) < 1 s com o gatilho ligado = bombeia 2x.
            if (Phase == 2 && FirearmController != null && FirearmController.FirearmsAnimator != null
                && !_legacyReleased && IsInRechamberState(FirearmController))
            {
                _legacyReleased = true;
                FirearmController.FirearmsAnimator.Rechamber(false);
            }
            if (Phase != 2) _legacyReleased = false;

            if (_dryRackLockPending && Phase == 2 && FirearmController != null && FirearmController.FirearmsAnimator != null && FirearmController.Weapon != null)
            {
                float lockPt = Plugin._DryRackSlideLockPoint != null ? Plugin._DryRackSlideLockPoint.Value : 0.45f;
                if (RechamberTime(FirearmController) >= lockPt) ApplyDryRackLock(FirearmController);
            }

            if (_dryRackHammerPending)
            {
                if (Phase == 0) _dryRackHammerPending = false;
                else if (Phase == 2 && FirearmController != null && FirearmController.FirearmsAnimator != null && FirearmController.Weapon != null)
                {
                    float armPoint = Plugin._DryRackHammerArmPoint != null ? Plugin._DryRackHammerArmPoint.Value : 0.42f;
                    if (RechamberTime(FirearmController) >= armPoint)
                    {
                        FirearmController.Weapon.Armed = true; // Rearma percussor mecânico
                        FirearmController.FirearmsAnimator.SetHammerArmed(true);
                        _dryRackHammerPending = false;
                    }
                }
            }

            // Phase 1: Esperar a arma ir pro centro (Stance 0) antes de rodar a animação
            if (Phase == 1 && Timer >= 0.2f)
            {
                if (FirearmController != null && FirearmController.FirearmsAnimator != null)
                {
                    if (Player != null && Player.BodyAnimatorCommon != null)
                    {
                        Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
                    }

                    if (Bullet != null && WeaponStateClass != null)
                    {
                        Plugin.Logger.LogInfo("[ManualChamber] Stance alcançada. Executando animação e abastecendo câmara.");
                        ManualChamberingState.LegacyRackAnimating = true;
                        WeaponStateClass.RemoveAllShells();
                        FirearmController.FirearmsAnimator.SetAmmoInChamber(1f);
                        FirearmController.FirearmsAnimator.SetAmmoOnMag(FirearmController.Weapon.GetCurrentMagazineCount());
                        WeaponStateClass.SetRoundIntoWeapon(Bullet, 0);
                        FirearmController.FirearmsAnimator.Rechamber(true);
                    }
                    else
                    {
                        Plugin.Logger.LogInfo("[ManualChamber] Stance alcançada. Dry Rack (manuseio no seco).");
                        ManualChamberingState.LegacyRackAnimating = true;
                        if (WeaponStateClass != null) WeaponStateClass.RemoveAllShells();
                        // Para o Animator Controller autorizar a transição de puxar o ferrolho (Rechamber),
                        // informamos temporariamente SetAmmoInChamber(1f) e SetAmmoCountForRemove(1).
                        // Como a câmara física está vazia (Bullet == null e RemoveAllShells), nenhuma bala 3D é criada nem ejetada.
                        FirearmController.FirearmsAnimator.SetAmmoInChamber(1f);
                        FirearmController.FirearmsAnimator.SetAmmoCountForRemove(1);
                        FirearmController.FirearmsAnimator.SetFire(false);
                        FirearmController.FirearmsAnimator.SetInventory(false);
                        FirearmController.FirearmsAnimator.SetAmmoOnMag(FirearmController.Weapon.GetCurrentMagazineCount());
                        FirearmController.FirearmsAnimator.Rechamber(true);
                        // O cão arma no momento em que o operador puxa o ferrolho (ver _dryRackHammerPending), não já no começo
                        // do gesto — armar aqui fazia o cão recuar antes de o ferrolho se mover.
                        _dryRackHammerPending = true;

                        // Carregador encaixado porém vazio: depois do puxão o ferrolho TRAVA para trás (seguidor do carregador).
                        var lw = FirearmController.Weapon;
                        var lm = lw?.GetCurrentMagazine();
                        _dryRackLockApplied = false;
                        _dryRackLockPending = Plugin._KeepSlideOpenOnReload?.Value == true && lw != null && lw.IsBoltCatch
                            && !lw.ManualBoltCatch && lw.ChamberAmmoCount == 0 && lm != null && lm.Count == 0
                            && HoldOpenReload.CanPlayRelease(FirearmController);
                    }
                }
                Phase = 2;
                Timer = 0f;
            }
            // Phase 2: Parar o trigger da animação e restaurar postura após ciclo completo (~1.0s)
            else if (Phase == 2 && Timer >= 1.0f)
            {
                if (FirearmController != null && FirearmController.FirearmsAnimator != null)
                {
                    FirearmController.FirearmsAnimator.Rechamber(false);
                    ManualChamberingState.LegacyRackAnimating = false;
                    if (_dryRackLockPending && FirearmController.Weapon != null) ApplyDryRackLock(FirearmController); // clipe curto demais
                    // Trava de ferrolho mantida aberta e ainda não solta pelo evento da animação: solta agora
                    // (exceto a trava que o próprio Dry Rack acabou de aplicar).
                    if (!_dryRackLockApplied && FirearmController.Weapon != null && ManualChamberingState.SlideHeldOpen.Remove(FirearmController.Weapon.Id))
                        FirearmController.FirearmsAnimator.SetBoltCatch(false);
                    _dryRackLockApplied = false;
                    FirearmController.FirearmsAnimator.SetAmmoInChamber(0f);
                    FirearmController.FirearmsAnimator.SetAmmoCountForRemove(0);
                    if (FirearmController.Weapon != null)
                    {
                        FirearmController.Weapon.Armed = true;
                        if (FirearmController.Weapon.ChamberAmmoCount == 0)
                        {
                            ManualChamberingPatches.CleanResidualChamberModel(FirearmController);
                        }
                    }
                    FirearmController.FirearmsAnimator.SetHammerArmed(true);
                    _dryRackHammerPending = false;
                }
                if (Player != null && Player.BodyAnimatorCommon != null)
                {
                    Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
                }
                // PR-01: Restaura a postura do jogador para não ficar travado na Stance 0
                StanceManager.EndActionStance();
                Phase = 0;
                Timer = 0f;
            }
        }

        private bool _sawRechamber;
        private bool _legacyReleased;
        private bool _dryRackHammerPending;
        private bool _dryRackLockPending;
        private bool _dryRackLockApplied;
        private bool _pendingHammerArmed;

        private void ApplyDryRackLock(Player.FirearmController fc)
        {
            _dryRackLockPending = false;
            _dryRackLockApplied = true;
            ManualChamberingState.SlideHeldOpen.Add(fc.Weapon.Id);
            fc.FirearmsAnimator.SetBoltCatch(true);
            Plugin.Logger.LogInfo("[ManualChamber] Dry Rack com carregador vazio: ferrolho travado para trás (" + fc.Weapon.Template._name + ").");
        }
        private bool _camoraSynced;

        /// <summary>Tempo normalizado do clipe RECHAMBER (ou -1 se o animator não está nele).</summary>
        private static float RechamberTime(Player.FirearmController fc)
        {
            try
            {
                var an = fc.FirearmsAnimator;
                var info = an.Animator.GetCurrentAnimatorStateInfo(1);
                string prefix = an.FullIdleStateName.Substring(0, an.FullIdleStateName.Length - "IDLE".Length);
                return info.IsName(prefix + "RECHAMBER") || info.IsName(prefix + "PA RECHAMBER") ? info.normalizedTime : -1f;
            }
            catch { return -1f; }
        }

        private static bool IsInRechamberState(Player.FirearmController fc)
        {
            try
            {
                var an = fc.FirearmsAnimator;
                var info = an.Animator.GetCurrentAnimatorStateInfo(1);
                // "Hands.IDLE" -> prefixo "Hands."; a Benelli M3 em modo pump usa "PA RECHAMBER" em vez de "RECHAMBER".
                string prefix = an.FullIdleStateName.Substring(0, an.FullIdleStateName.Length - "IDLE".Length);
                return info.IsName(prefix + "RECHAMBER") || info.IsName(prefix + "PA RECHAMBER");
            }
            catch { return false; }
        }

        /// <summary>
        /// Ciclo manual de arma com pendência: toca só a animação (estado RECHAMBER no Idle — os eventos
        /// DelAmmoChamber/ShellEject/AddAmmoInChamber são no-op na operação Idle, então o inventário não muda;
        /// o próximo cartucho já está chambrado desde o tiro) e limpa a pendência.
        /// </summary>
        private void UpdatePendingCycle()
        {
            var fc = FirearmController;
            bool stillInHands = fc != null && Player != null && Player.HandsController == fc && fc.FirearmsAnimator != null && fc.Weapon != null;
            if (!stillInHands)
            {
                // Trocou de arma no meio: aborta sem limpar a pendência (o ferrolho não chegou a ciclar).
                ManualChamberingState.PendingCycleAnimating = false;
                ReleaseSlideMode = false;
                CockHammerMode = false;
                StanceManager.EndActionStance();
                PendingCycleWeaponId = null;
                Phase = 0;
                Timer = 0f;
                return;
            }

            if (CockHammerMode)
            {
                UpdateCockHammer(fc);
                return;
            }

            if (Phase == 1 && Timer >= 0.2f)
            {
                // Pane adiada: em vez do ciclo normal, a arma "trava" agora (clipe de pane + operação de pane).
                if (ManualChamberingState.DeferredMalfunctions.TryGetValue(PendingCycleWeaponId, out var deferred))
                {
                    try { ApplyDeferredMalfunction(fc, deferred); }
                    catch (Exception ex) { ThrottledLog.Error("ApplyDeferredMalfunction", ex); }
                    ManualChamberingState.DeferredMalfunctions.Remove(PendingCycleWeaponId);
                    ManualChamberingState.PendingCycle.Remove(PendingCycleWeaponId);
                    StanceManager.EndActionStance();
                    PendingCycleWeaponId = null;
                    Phase = 0;
                    Timer = 0f;
                    return;
                }

                // Ferrolho mantido aberto: toca o gesto nativo de "apertar a trava" (a capa vai para frente e chambra).
                if (ReleaseSlideMode)
                {
                    if (Player.BodyAnimatorCommon != null)
                        Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
                    ManualChamberingState.FeedOwed.Add(fc.Weapon.Id);
                    ManualChamberingState.PendingCycleAnimating = true;
                    _sawRechamber = false;
                    float blend = Plugin._KeepSlideOpenReleaseBlend != null ? Plugin._KeepSlideOpenReleaseBlend.Value : 0.12f;
                    ManualBoltHoldReleasePatch.CrossFadeTo(fc, HoldOpenReload.ReleaseStateFullName(fc), blend);
                    Plugin.Logger.LogInfo("[ManualChamber] Soltando a trava do ferrolho (estado nativo " + HoldOpenReload.ReleaseStateFullName(fc) + ").");
                    Phase = 2;
                    Timer = 0f;
                    return;
                }

                _pendingHammerArmed = false;
                if (Player.BodyAnimatorCommon != null)
                    Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
                // A transição Idle->RECHAMBER exige AmmoInChamber > 0; após o último tiro a câmara lógica pode estar vazia.
                fc.FirearmsAnimator.SetAmmoInChamber(1f);
                fc.FirearmsAnimator.SetFire(false);
                fc.FirearmsAnimator.SetInventory(false);
                fc.FirearmsAnimator.Rechamber(true);
                ManualChamberingState.PendingCycleAnimating = true;
                _sawRechamber = false;
                Plugin.Logger.LogInfo("[ManualChamber] Ciclo manual da arma pendente: tocando animação do ferrolho.");
                Phase = 2;
                Timer = 0f;
            }
            else if (Phase == 2)
            {
                // O clipe RECHAMBER das pumps dura ~0.67 s: com o gatilho Rechamber ligado por 1 s fixo, o animator voltava
                // ao Idle e entrava em RECHAMBER de novo (2º bombeamento, sem ejetar). Soltamos o gatilho assim que o
                // estado RECHAMBER começa e só encerramos quando o animator volta a outro estado.
                bool inRechamber = ReleaseSlideMode ? HoldOpenReload.IsInReleaseState(fc) : IsInRechamberState(fc);
                // O cão arma no meio do gesto (ponto configurável), não de uma vez no fim — senão ele "teleporta" para trás.
                if (!ReleaseSlideMode && !_pendingHammerArmed)
                {
                    float armPt = Plugin._DryRackHammerArmPoint != null ? Plugin._DryRackHammerArmPoint.Value : 0.42f;
                    if (RechamberTime(fc) >= armPt)
                    {
                        fc.Weapon.Armed = true;
                        fc.FirearmsAnimator.SetHammerArmed(true);
                        _pendingHammerArmed = true;
                    }
                }
                if (inRechamber && !_sawRechamber)
                {
                    _sawRechamber = true;
                    fc.FirearmsAnimator.Rechamber(false);
                }
                bool done = (_sawRechamber && !inRechamber && Timer > 0.3f) || Timer >= 2.5f;
                if (!done) return;

                fc.FirearmsAnimator.Rechamber(false);
                fc.FirearmsAnimator.SetAmmoInChamber(fc.Weapon.ChamberAmmoCount);
                fc.Weapon.Armed = true;
                if (!_pendingHammerArmed) fc.FirearmsAnimator.SetHammerArmed(true);
                _pendingHammerArmed = false;
                if (ManualChamberingState.SlideHeldOpen.Remove(fc.Weapon.Id)) fc.FirearmsAnimator.SetBoltCatch(false);
                ReleaseSlideMode = false;
                // Garantia: se o evento AddAmmoInChamber não pagou a alimentação adiada, paga agora.
                if (ManualChamberingState.FeedOwed.Contains(fc.Weapon.Id)) ManualChamberingPatches.FeedChamberNow(fc);
                // Modelo 3D da câmara: troca o estojo deflagrado (se estava à mostra) pelo cartucho vivo chambrado.
                try
                {
                    var wm = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();
                    var live = fc.Weapon.Chambers != null && fc.Weapon.Chambers.Length > 0
                        ? fc.Weapon.Chambers[0].ContainedItem as AmmoItemClass : null;
                    if (wm != null && live != null) wm.SetRoundIntoWeapon(live, 0);
                    else ManualChamberingPatches.CleanResidualChamberModel(fc);
                }
                catch (Exception ex) { ThrottledLog.Error("PendingCycleModel", ex); }
                if (Player.BodyAnimatorCommon != null)
                    Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
                ManualChamberingState.PendingCycle.Remove(PendingCycleWeaponId);
                ManualChamberingState.PendingCycleAnimating = false;
                StanceManager.EndActionStance();
                PendingCycleWeaponId = null;
                Phase = 0;
                Timer = 0f;
            }
        }

        /// <summary>
        /// Revólver em ação simples com o cão baixo (pendente): toca o estado nativo FIRE ARM (engatilhar) e, quando ele
        /// termina, arma o cão e limpa a pendência. Não mexe em munição: o cilindro já girou no tiro.
        /// </summary>
        private void UpdateCockHammer(Player.FirearmController fc)
        {
            if (Phase == 1 && Timer >= 0.2f)
            {
                if (Player.BodyAnimatorCommon != null)
                    Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
                _sawRechamber = false;
                _camoraSynced = false;
                // NÃO sincroniza o índice do tambor aqui: o IDLE é um blend por CamoraIndex e o FIRE ARM escolhe o clipe pelo
                // CamoraFireIndex. Mudar o índice agora fazia o idle (que sai no cross-fade) girar o tambor para a posição
                // nova e o clipe de engatilhar recomeçar da antiga: dois giros, um para cada lado.
                float blend = Plugin._KeepSlideOpenReleaseBlend != null ? Plugin._KeepSlideOpenReleaseBlend.Value : 0.12f;
                ManualBoltHoldReleasePatch.CrossFadeTo(fc, ManualRevolverHammer.CockStateFullName(fc), blend);
                Plugin.Logger.LogInfo("[ManualChamber] Engatilhando o revólver (estado nativo " + ManualRevolverHammer.CockStateFullName(fc) + ").");
                Phase = 2;
                Timer = 0f;
            }
            else if (Phase == 2)
            {
                bool inCock = ManualRevolverHammer.IsInCockState(fc);
                if (inCock) _sawRechamber = true;
                // O clipe de engatilhar já termina com o tambor na posição nova; o idle (blend por CamoraIndex) só precisa
                // do índice novo quando o FIRE ARM está acabando, para a volta ao idle não girar nada.
                if (inCock && !_camoraSynced && ManualRevolverHammer.CockTime(fc) >= 0.9f)
                {
                    ManualRevolverHammer.SyncCamora(fc);
                    _camoraSynced = true;
                }
                bool done = (_sawRechamber && !inCock && Timer > 0.3f) || Timer >= 2.5f;
                if (!done) return;
                if (!_camoraSynced) ManualRevolverHammer.SyncCamora(fc);
                _camoraSynced = false;

                fc.Weapon.Armed = true;
                fc.FirearmsAnimator.SetHammerArmed(true);
                if (Player.BodyAnimatorCommon != null)
                    Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
                ManualChamberingState.PendingCycle.Remove(PendingCycleWeaponId);
                StanceManager.EndActionStance();
                CockHammerMode = false;
                PendingCycleWeaponId = null;
                Phase = 0;
                Timer = 0f;
                Plugin.Logger.LogInfo("[ManualChamber] Revólver engatilhado.");
            }
        }

        /// <summary>
        /// Replica o que o vanilla faz em OnFireEvent -> method_11 (Player.cs), só que no momento em que o jogador cicla:
        /// restaura a pane no estado da arma, examina, aciona o clipe de pane e troca para a operação de pane.
        /// </summary>
        private void ApplyDeferredMalfunction(Player.FirearmController fc, ManualChamberingState.DeferredMalfunction d)
        {
            var w = fc.Weapon;
            ManualChamberingState.ApplyingDeferredMalf = true;
            try
            {
                w.MalfState.State = d.State;
                w.MalfState.AmmoToFire = d.AmmoToFire;
                w.MalfState.AmmoWillBeLoadedToChamber = d.AmmoWillBeLoadedToChamber;
                w.MalfState.MalfunctionedAmmo = d.FedAmmo ?? d.AmmoToFire;
                Player.InventoryController.ExamineMalfunction(w, true);

                var an = fc.FirearmsAnimator;
                an.SetFire(false);
                an.Malfunction((int)d.State);
                // As transições para o clipe de pane (TO JAM / TO SLIDE / TO FEED) saem do estado FIRE: recolocamos o
                // animator nele no FIM do clipe (0.995) para a transição disparar sem repetir o bombeamento do FIRE.
                an.Animator.Play(an.FullFireStateName, 1, d.HoldPoint);

                var current = fc.CurrentOperation;
                if (current != null) current.State = EFT.Player.EOperationState.Finished;
                fc.InitiateOperation<EFT.Player.FirearmController.GClass2049>().Start();
                Plugin.Logger.LogInfo("[ManualChamber] Pane adiada aplicada ao ciclar: " + d.State);
            }
            finally
            {
                ManualChamberingState.ApplyingDeferredMalf = false;
            }
        }
    }

    /// <summary>
    /// Intercepta o Spawn/Equip de arma nas mãos (GClass2055.Start).
    /// Bloqueia o carregamento automático da primeira bala no spawn da raid ou ao equipar arma com câmara vazia.
    /// Exclusivo para o jogador local (bots seguem o fluxo vanilla).
    /// </summary>
    public class StartEquipWeapPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ChamberWeaponClass).GetMethods(BindingFlags.Public | BindingFlags.Instance).First(m =>
                m.GetParameters().Length == 1
                && m.GetParameters()[0].Name == "onWeaponAppear");
        }

        [PatchPrefix]
        private static bool Prefix(ChamberWeaponClass __instance, Action onWeaponAppear)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value) return true;

                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return true;

                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                // Exclusividade do jogador local: bots e armas estacionárias seguem o vanilla
                if (player == null || !player.IsYourPlayer || player.MovementContext == null || player.MovementContext.CurrentState == null || player.MovementContext.CurrentState.Name == EPlayerState.Stationary) return true;

                // Ferrolho travado aberto (último tiro, ou mantido aberto na recarga) deve VOLTAR travado ao reequipar: o
                // vanilla recria o controlador com BoltCatch=false e o nosso Draw tático também o derrubava — a capa voltava
                // para frente depois de trocar de arma. Se a câmara ganhou cartucho desde então, o "mantido aberto" cai.
                bool slideKeptOpen = false;
                try
                {
                    var ew = fc.Weapon;
                    bool held = ManualChamberingState.SlideHeldOpen.Contains(ew.Id);
                    if (held && ew.ChamberAmmoCount != 0) { ManualChamberingState.SlideHeldOpen.Remove(ew.Id); held = false; }
                    var em = ew.GetCurrentMagazine();
                    slideKeptOpen = held || (ew.IsBoltCatch && !ew.ManualBoltCatch && ew.ChamberAmmoCount == 0 && em != null && em.Count == 0);
                }
                catch { }

                int chamberAmmoCount = __instance.Weapon_0.ChamberAmmoCount;
                bool isSpawnEquip = ManualChamberingState.JustSpawned;
                ManualChamberingState.JustSpawned = false;

                if (__instance.Weapon_0.HasChambers && chamberAmmoCount == 0)
                {
                    bool blockThisEquip = isSpawnEquip ? Plugin._ManualChamberingOnRaidStart.Value : true;
                    if (blockThisEquip)
                    {
                        ManualChamberingState.CanLoadChamber = false;
                        ManualChamberingState.BlockChambering = true;
                        Plugin.Logger.LogDebug($"[ManualChamber] Equip vazio: auto-chamber BLOQUEADO (spawn={isSpawnEquip})");
                    }
                }
                else
                {
                    ManualChamberingState.CanLoadChamber = true;
                    ManualChamberingState.BlockChambering = false;
                }

                Action wrappedOnWeaponAppear = () =>
                {
                    try
                    {
                        if (ManualChamberingState.BlockChambering && chamberAmmoCount == 0 && __instance.FirearmsAnimator_0 != null)
                        {
                            __instance.FirearmsAnimator_0.SetAmmoInChamber(0f);
                        }
                    }
                    catch { }
                    onWeaponAppear?.Invoke();
                };

                __instance.Action_0 = wrappedOnWeaponAppear;
                __instance.Start();
                __instance.FirearmsAnimator_0.SetActiveParam(active: true);
                __instance.FirearmsAnimator_0.SetLayerWeight(__instance.FirearmsAnimator_0.LACTIONS_LAYER_INDEX, 0);
                __instance.Player_0.BodyAnimatorCommon.SetFloat(PlayerAnimator.WEAPON_SIZE_MODIFIER_PARAM_HASH, __instance.Weapon_0.CalculateCellSize().X);

                int currentMagazineCount = __instance.Weapon_0.GetCurrentMagazineCount();
                __instance.MagazineItemClass = __instance.Weapon_0.GetCurrentMagazine();
                __instance.FirearmController_0.AmmoInChamberOnSpawn = chamberAmmoCount;
                if (__instance.Weapon_0.HasChambers)
                {
                    // CR-02-03: Para inibir a animação de engatilhamento no saque, se a câmara estiver vazia e o
                    // bloqueio ativo, definimos temporariamente AmmoInChamber = 1f e BoltCatch = false no Animator.
                    // O Mecanim seleciona o clipe de Draw Tático (empunhar direto sem puxar ferrolho).
                    // Ao final do Draw (wrappedOnWeaponAppear) ou Reset, restauramos para 0f.
                    float animChamberCount = (ManualChamberingState.BlockChambering && chamberAmmoCount == 0) ? 1f : chamberAmmoCount;
                    __instance.FirearmsAnimator_0.SetAmmoInChamber(animChamberCount);
                    if (ManualChamberingState.BlockChambering && chamberAmmoCount == 0)
                    {
                        // Draw tático (AmmoInChamber=1) sem puxar o ferrolho; a trava só cai se não estava travado aberto.
                        __instance.FirearmsAnimator_0.SetBoltCatch(slideKeptOpen);
                        if (slideKeptOpen) Plugin.Logger.LogDebug("[ManualChamber] Equip: ferrolho travado aberto preservado.");
                    }
                }
                else
                {
                    __instance.FirearmsAnimator_0.SetHammerArmed(__instance.Weapon_0.Armed);
                }
                if (__instance.Weapon_0.GetCurrentMagazine() is CylinderMagazineItemClass cylinderMagazineItemClass)
                {
                    bool hammerArmed = !__instance.Weapon_0.CylinderHammerClosed;
                    __instance.FirearmsAnimator_0.SetHammerArmed(hammerArmed);
                    __instance.FirearmsAnimator_0.SetCamoraIndex(cylinderMagazineItemClass.CurrentCamoraIndex);
                    for (int i = 0; i < cylinderMagazineItemClass.Count; i++)
                    {
                        if (cylinderMagazineItemClass.Camoras[i].ContainedItem != null)
                        {
                            __instance.Weapon_0.ShellsInChambers[i] = null;
                            __instance.WeaponManagerClass.RemoveShellInWeapon(i);
                        }
                    }
                }
                if (__instance.Weapon_0.IsMultiBarrel)
                {
                    for (int j = 0; j < __instance.Weapon_0.Chambers.Length; j++)
                    {
                        if (__instance.Weapon_0.Chambers[j].ContainedItem != null)
                        {
                            __instance.Weapon_0.ShellsInChambers[j] = null;
                            __instance.WeaponManagerClass.RemoveShellInWeapon(j);
                        }
                    }
                }
                __instance.FirearmsAnimator_0.SetAmmoOnMag(currentMagazineCount);
                __instance.Player_0.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
                __instance.Player_0.Skills.OnWeaponDraw(__instance.Weapon_0);

                bool compatible = (__instance.Bool_1 = __instance.MagazineItemClass == null || __instance.MagazineItemClass.IsAmmoCompatible(__instance.Weapon_0.Chambers));
                __instance.FirearmsAnimator_0.SetAmmoCompatible(compatible);
                if (__instance.Bool_1 && __instance.MagazineItemClass != null && __instance.MagazineItemClass.Count > 0 && __instance.FirearmController_0.Item.Chambers.Length != 0 && __instance.Weapon_0.MalfState.State == Weapon.EMalfunctionState.Misfire)
                {
                    __instance.FirearmsAnimator_0.SetLayerWeight(__instance.FirearmsAnimator_0.MALFUNCTION_LAYER_INDEX, 0);
                }

                if (ManualChamberingState.CanLoadChamber && __instance.MagazineItemClass != null && chamberAmmoCount == 0 && currentMagazineCount > 0 && compatible && __instance.FirearmController_0.Item.Chambers.Length != 0)
                {
                    Weapon.EMalfunctionState state = __instance.FirearmController_0.Item.MalfState.State;
                    if (state == Weapon.EMalfunctionState.Misfire)
                    {
                        __instance.FirearmController_0.Item.MalfState.ChangeStateSilent(Weapon.EMalfunctionState.None);
                    }
                    GStruct154<GInterface424> gStruct = __instance.MagazineItemClass.Cartridges.PopTo(player.InventoryController, __instance.FirearmController_0.Item.Chambers[0].CreateItemAddress());
                    __instance.FirearmController_0.Item.MalfState.ChangeStateSilent(state);
                    if (gStruct.Value != null)
                    {
                        __instance.WeaponManagerClass.RemoveAllShells();
                        __instance.Player_0.UpdatePhones();
                        __instance.AmmoItemClass = (AmmoItemClass)gStruct.Value.ResultItem;
                    }
                }

                return false;
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualChamber] StartEquip {ex.Message}"); return true; }
        }
    }

    /// <summary>
    /// CR-02-03: Restaura AmmoInChamber = 0f caso a operação de Draw seja interrompida
    /// abruptamente antes de WeaponAppeared (ex: troca rápida de arma).
    /// </summary>
    public class StartEquipResetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ChamberWeaponClass), nameof(ChamberWeaponClass.Reset));
        }

        [PatchPrefix]
        private static void Prefix(ChamberWeaponClass __instance)
        {
            try
            {
                if (ManualChamberingState.BlockChambering && __instance.FirearmsAnimator_0 != null && __instance.Weapon_0 != null && __instance.Weapon_0.ChamberAmmoCount == 0)
                {
                    __instance.FirearmsAnimator_0.SetAmmoInChamber(0f);
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Intercepta o cálculo e criação da operação de recarga externa (GClass2006.Run).
    /// Quando a câmara estiver vazia e _ManualChamberingOnReload estiver ativo para o MainPlayer,
    /// suprime a geração de PopNewAmmoResult, fazendo o EFT concluir o reload sem carregar a câmara.
    /// Bots e outros jogadores no coop seguem o fluxo vanilla.
    /// </summary>
    public class ReloadExternalMagChamberPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ReloadExternalMagResultClass), nameof(ReloadExternalMagResultClass.Run));
        }

        [PatchPrefix]
        private static bool Prefix(
            TraderControllerClass itemController,
            Weapon weapon,
            MagazineItemClass nextMagazine,
            bool quickReload,
            bool isKnownMalfunction,
            ItemAddress vestTargetAddress,
            ref GStruct156<ReloadExternalMagResultClass> __result)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value || !Plugin._ManualChamberingOnReload.Value)
                    return true;

                // Convidado FIKA: a supressão de câmara local ocorre normalmente (UX manual).
                // O inventário do host será atualizado via ChamberStateSyncPacket quando o
                // convidado puxar o ferrolho (RechamberRound). Não retornar early aqui garante
                // que o convidado também experiencie a mecânica manual sem breaking change.
                //
                // Nota: em versões anteriores havia early-return aqui (CanLoadChamber=true) para
                // evitar PlayerIsBusyError. Isso foi removido pois o sync via pacote resolve o
                // problema de forma mais correta — o host recebe o estado real via rede.

                // Guarda de Jogador: Executa para o MainPlayer local e companheiros humanos no coop/FIKA (bots seguem vanilla)
                if (!ManualChamberingPatches.IsHumanInventory(itemController))
                    return true;

                if (weapon == null || weapon.IsStationaryWeapon || !weapon.HasChambers || weapon.Chambers.Length != 1)
                    return true;

                bool isLocalPlayer = Singleton<GameWorld>.Instance?.MainPlayer?.InventoryController == itemController;

                // Se a câmara já tem munição (reload tático com bala na câmara), o reload vanilla roda normalmente
                if (weapon.ChamberAmmoCount > 0)
                {
                    if (isLocalPlayer)
                    {
                        ManualChamberingState.CanLoadChamber = true;
                        ManualChamberingState.BlockChambering = false;
                    }
                    return true;
                }

                HoldOpenReload.NoteRun(isLocalPlayer ? weapon : null);

                // CÂMARA VAZIA + MANUAL CHAMBERING ON RELOAD:
                // Executa a operação de reload mas SUPRIME a colocação automática de munição na câmara (PopNewAmmoResult = null)
                Slot slot = weapon.Chambers[0];
                AmmoItemClass ammoItemClass = slot?.ContainedItem as AmmoItemClass;
                MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
                Slot magazineSlot = weapon.GetMagazineSlot();

                Weapon.EMalfunctionState state = weapon.MalfState.State;
                if (state == Weapon.EMalfunctionState.Misfire)
                {
                    weapon.MalfState.ChangeStateSilent(Weapon.EMalfunctionState.None);
                }

                GStruct154<GClass3410> gStruct = ((ammoItemClass == null || !weapon.MustBoltBeOpennedForExternalReload) ? default(GStruct154<GClass3410>) : InteractionsHandlerClass.Remove(ammoItemClass, itemController));
                weapon.MalfState.ChangeStateSilent(state);
                if (gStruct.Failed)
                {
                    __result = gStruct.Error;
                    return false;
                }

                GStruct154<GClass3410> gStruct2 = default(GStruct154<GClass3410>);
                GStruct154<GClass3411> gStruct3 = default(GStruct154<GClass3411>);
                if (currentMagazine != null)
                {
                    if (vestTargetAddress != null)
                    {
                        gStruct3 = InteractionsHandlerClass.Move(currentMagazine, vestTargetAddress, itemController);
                        if (gStruct3.Failed)
                        {
                            gStruct.Value?.RollBack();
                            __result = gStruct3.Error;
                            return false;
                        }
                    }
                    else
                    {
                        gStruct2 = InteractionsHandlerClass.Remove(currentMagazine, itemController);
                        if (gStruct2.Failed)
                        {
                            gStruct.Value?.RollBack();
                            __result = gStruct2.Error;
                            return false;
                        }
                    }
                }

                GStruct154<GClass3411> gStruct4 = InteractionsHandlerClass.Move(nextMagazine, magazineSlot.CreateItemAddress(), itemController);
                if (gStruct4.Failed)
                {
                    gStruct2.Value?.RollBack();
                    gStruct3.Value?.RollBack();
                    gStruct.Value?.RollBack();
                    __result = gStruct4.Error;
                    return false;
                }

                bool flag = nextMagazine.IsAmmoCompatible(weapon.Chambers);

                // gStruct5 (PopNewAmmoResult) é omitido (fica null), mantendo a câmara vazia!
                if (isLocalPlayer)
                {
                    ManualChamberingState.CanLoadChamber = false;
                    ManualChamberingState.BlockChambering = true;
                }
                Plugin.Logger.LogDebug("[ManualChamber] Reload com câmara vazia: auto-chamber bloqueado, mantendo câmara vazia.");

                __result = new ReloadExternalMagResultClass(
                    itemController,
                    gStruct.Value,
                    gStruct2.Value,
                    gStruct3.Value,
                    gStruct4.Value,
                    null, // PopNewAmmoResult = null
                    weapon,
                    flag,
                    quickReload,
                    isKnownMalfunction);

                return false;
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] ReloadExternalMagChamberPatch {ex}");
                return true;
            }
        }
    }

    public class StartReloadResetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ReloadWeaponClass).GetMethods(BindingFlags.Public | BindingFlags.Instance).First(m =>
                m.Name == "Start"
                && m.GetParameters().Length == 2
                && m.GetParameters()[1].ParameterType == typeof(Callback));
        }

        [PatchPrefix]
        private static void Prefix(ReloadWeaponClass __instance)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value) return;
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;

                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return;

                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                if (Plugin._ManualChamberingOnReload.Value && fc.Weapon.ChamberAmmoCount == 0)
                {
                    if (player.IsYourPlayer)
                    {
                        ManualChamberingState.CanLoadChamber = false;
                        ManualChamberingState.BlockChambering = true;
                    }
                    // Informa temporariamente ao Mecanim AmmoInChamber = 1f para que ele selecione
                    // a transição suave de Tactical Reload / Hands.RELOAD END sem ciclar o ferrolho.
                    if (player.IsYourPlayer) ManualChamberingState.ReloadStartedAt = Time.unscaledTime;
                    // Ferrolho travado aberto (último tiro)? Então deixamos o reload VANILLA correr (sem fingir câmara
                    // ocupada nem destravar): o animator segue RELOAD IN -> RELOAD CATCH END e nós cortamos ANTES do
                    // gesto de "apertar a trava". O ferrolho fica aberto até o Shift + T.
                    bool holdOpen = HoldOpenReload.TryBegin(fc);
                    if (!holdOpen) __instance.FirearmsAnimator_0.SetAmmoInChamber(1f);
                    if (!fc.Weapon.MustBoltBeOpennedForExternalReload && !holdOpen)
                    {
                        __instance.FirearmsAnimator_0.SetBoltCatch(false);
                    }
                    Plugin.Logger.LogDebug("[ManualChamber] Reload start: câmara vazia forçada para Tactical Reload no Animator");
                }
                else
                {
                    if (player.IsYourPlayer)
                    {
                        ManualChamberingState.CanLoadChamber = true;
                        ManualChamberingState.BlockChambering = false;
                    }
                    Plugin.Logger.LogDebug("[ManualChamber] Reload start: flags resetadas (CanLoad=true, Block=false)");
                }
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualChamber] StartReloadReset {ex.Message}"); }
        }

        [PatchPostfix]
        private static void Postfix(ReloadWeaponClass __instance)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value || !Plugin._ManualChamberingOnReload.Value) return;
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;

                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null || fc.Weapon.ChamberAmmoCount > 0) return;

                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                // Garante que o Mecanim mantenha AmmoInChamber = 1f após o Start()
                if (__instance.FirearmsAnimator_0 != null)
                {
                    if (!ManualChamberingState.SlideHeldOpen.Contains(fc.Weapon.Id)) __instance.FirearmsAnimator_0.SetAmmoInChamber(1f);
                    if (!fc.Weapon.MustBoltBeOpennedForExternalReload && !ManualChamberingState.SlideHeldOpen.Contains(fc.Weapon.Id))
                    {
                        __instance.FirearmsAnimator_0.SetBoltCatch(false);
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Restaura AmmoInChamber = 0f no Animator quando o evento OnIdleStartEvent dispara na operação Idle,
    /// indicando que o clipe de recarga concluiu suavemente o retorno para a empunhadura (Idle).
    /// </summary>
    public class IdleStartEventPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponOpClass), nameof(IdleWeaponOpClass.OnIdleStartEvent));
        }

        [PatchPostfix]
        private static void Postfix(IdleWeaponOpClass __instance)
        {
            try
            {
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;
                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                var weapon = __instance.Weapon_0;
                var animator = __instance.FirearmsAnimator_0;

                // ref: CR-06-03 - Garante que a arma e o animator correspondam ao FirearmController ativo nas mãos
                if (player.HandsController is Player.FirearmController fc && fc.Weapon == weapon && animator != null && weapon.ChamberAmmoCount == 0)
                {
                    animator.SetAmmoInChamber(0f);
                    // Não destrava o ferrolho que travou aberto no último tiro (um tiro seco volta ao Idle e disparava este reset).
                    if (!weapon.MustBoltBeOpennedForExternalReload && !ManualChamberingPatches.IsSlideLockedOpen(weapon))
                    {
                        animator.SetBoltCatch(false);
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Restaura AmmoInChamber = 0f no Animator caso a operação de recarga ainda esteja ativa
    /// quando o clipe disparar OnIdleStartEvent.
    /// </summary>
    public class ReloadIdleStartEventPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ReloadWeaponClass), nameof(ReloadWeaponClass.OnIdleStartEvent));
        }

        [PatchPostfix]
        private static void Postfix(ReloadWeaponClass __instance)
        {
            try
            {
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;
                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                var weapon = __instance.Weapon_0;
                var animator = __instance.FirearmsAnimator_0;
                if (weapon != null && animator != null && weapon.ChamberAmmoCount == 0)
                {
                    animator.SetAmmoInChamber(0f);
                    // Não destrava o ferrolho que travou aberto no último tiro (um tiro seco volta ao Idle e disparava este reset).
                    if (!weapon.MustBoltBeOpennedForExternalReload && !ManualChamberingPatches.IsSlideLockedOpen(weapon))
                    {
                        animator.SetBoltCatch(false);
                    }
                }

                // Salvaguarda: Se a recarga atingiu OnIdleStartEvent (retorno à postura idle)
                // e o estado da operação ainda não estiver Finalizado (State != Finished),
                // invoca SwitchToIdlingState() para emitir CommandStatus.Succeed e destravar
                // o inventário (evitando que o magazine fique indefinidamente piscando em List_0).
                // O IdleStart também dispara com a animação AINDA no Idle logo depois do Start (o clipe de Idle repete o
                // evento): forçar o fim ali abortava a recarga no começo e deixava a operação incoerente com a animação
                // (mão travada, relatado com a arma sem carregador). Só forçamos depois que o carregador assentou
                // (Bool_5) ou se a recarga não progrediu em > 1 s — ainda destrava o inventário, sem abortar cedo demais.
                if (player.IsYourPlayer && __instance.State != Player.EOperationState.Finished)
                {
                    float sinceStart = Time.unscaledTime - ManualChamberingState.ReloadStartedAt;
                    if (!__instance.Bool_5 && sinceStart <= 1.0f) return;

                    // ref: CR-06-06 - Log de warning rate-limited para evitar poluição do console
                    ThrottledLog.Warning("ManualChamber", "ReloadIdleStartEvent: Operação de recarga ainda pendente no retorno a idle. Forçando SwitchToIdlingState() para destravar o inventário.");
                    Plugin.Logger.LogDebug("[ManualChamber] Reload pendente forçado: magInserted=" + __instance.Bool_5 + " magAppeared=" + __instance.Bool_4 +
                        " desdeStart=" + sinceStart.ToString("0.00") + "s estadoAnimator=" + (HoldOpenReload.CurrentStateName(__instance.FirearmController_0) ?? "?"));
                    __instance.SwitchToIdlingState();
                    // bool_1 = "recarga em andamento" (bloqueia o gatilho no Idle); o IdleStart que perdemos o limparia.
                    try { Traverse.Create(__instance.FirearmController_0).Field("bool_1").SetValue(false); } catch { }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] ReloadIdleStartEventPatch: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// CR-02-02: Restaura AmmoInChamber = 0f caso a operação de reload seja interrompida
    /// abruptamente antes do fim (ex: sprint imediato).
    /// </summary>
    public class ReloadResetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ReloadWeaponClass), nameof(ReloadWeaponClass.Reset));
        }

        [PatchPrefix]
        private static void Prefix(ReloadWeaponClass __instance)
        {
            try
            {
                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                if (player.IsYourPlayer && __instance.Weapon_0 != null) HoldOpenReload.AbortIfNotInserted(__instance.Weapon_0);

                if (__instance.FirearmsAnimator_0 != null && __instance.Weapon_0 != null && __instance.Weapon_0.ChamberAmmoCount == 0)
                {
                    __instance.FirearmsAnimator_0.SetAmmoInChamber(0f);
                    if (!ManualChamberingPatches.IsSlideLockedOpen(__instance.Weapon_0))
                        __instance.FirearmsAnimator_0.SetBoltCatch(false);
                }

                // ref: CR-06-04 - Reset defensivo de estado se a recarga do jogador local for interrompida antes do fim
                if (player.IsYourPlayer)
                {
                    ManualChamberingState.BlockChambering = false;
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Intercepta a instalação de magazine via inventário (GClass2005.Run).
    /// Quando a câmara estiver vazia e _ManualChamberingOnReload estiver ativo para o MainPlayer,
    /// suprime a colocação automática de munição na câmara (PopTo), deixando PopNewAmmoResult = null (HasNewAmmo = false).
    /// Assim, ao inserir o magazine, o EFT encerra a operação no evento OnMagInsertedToWeapon chamando method_5 (Idle),
    /// sem puxar o ferrolho e mantendo a câmara vazia.
    /// </summary>
    public class InstallMagChamberPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InstallMagResultClass), nameof(InstallMagResultClass.Run));
        }

        [PatchPrefix]
        private static bool Prefix(
            InventoryController inventoryController,
            Weapon weapon,
            string playerId,
            ref GStruct156<InstallMagResultClass> __result)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value || !Plugin._ManualChamberingOnReload.Value)
                    return true;

                // Guarda de Jogador: Executa para o MainPlayer local e companheiros humanos no coop/FIKA (bots seguem vanilla)
                if (!ManualChamberingPatches.IsHumanInventory(inventoryController))
                    return true;

                if (weapon == null || weapon.IsStationaryWeapon || !weapon.HasChambers || weapon.Chambers.Length != 1)
                    return true;

                bool isLocalPlayer = Singleton<GameWorld>.Instance?.MainPlayer?.InventoryController == inventoryController;

                // Se a câmara já tem munição, segue o fluxo vanilla normal
                if (weapon.ChamberAmmoCount > 0)
                {
                    if (isLocalPlayer)
                    {
                        ManualChamberingState.CanLoadChamber = true;
                        ManualChamberingState.BlockChambering = false;
                    }
                    return true;
                }

                HoldOpenReload.NoteRun(isLocalPlayer ? weapon : null);

                // CÂMARA VAZIA:
                // Instala o carregador mas SUPRIME a alimentação automática para a câmara
                Slot slot = weapon.Chambers[0];
                MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
                bool ammoCompatible = currentMagazine != null && currentMagazine.IsAmmoCompatible(weapon.Chambers);

                GStruct154<GClass3410> removeResult = default(GStruct154<GClass3410>);
                if (slot != null && weapon.MustBoltBeOpennedForExternalReload && slot.ContainedItem != null)
                {
                    removeResult = InteractionsHandlerClass.Remove(slot.ContainedItem, inventoryController, false);
                }
                if (removeResult.Failed)
                {
                    __result = removeResult.Error;
                    return false;
                }

                Weapon.EMalfunctionState state = weapon.MalfState.State;
                bool isMalfClearable = state == Weapon.EMalfunctionState.None || (state == Weapon.EMalfunctionState.Feed && weapon.MalfState.IsKnownMalfunction(playerId));
                if (isMalfClearable && state != Weapon.EMalfunctionState.None)
                {
                    weapon.MalfState.ChangeStateSilent(Weapon.EMalfunctionState.None);
                }

                // SUPRIME O POPTO: deixamos popNewAmmoResult = null
                if (isMalfClearable && state != Weapon.EMalfunctionState.None)
                {
                    weapon.MalfState.ChangeStateSilent(state);
                }

                if (isLocalPlayer)
                {
                    ManualChamberingState.CanLoadChamber = false;
                    ManualChamberingState.BlockChambering = true;
                }
                Plugin.Logger.LogDebug("[ManualChamber] InstallMag (inventário): auto-chamber suprimido, mantendo câmara vazia e HasNewAmmo = false.");

                __result = new InstallMagResultClass(weapon, currentMagazine, ammoCompatible, removeResult.Value, null);
                return false;
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] InstallMagChamberPatch: {ex}");
                return true;
            }
        }
    }

    /// <summary>
    /// Configura os parâmetros do Animator ao iniciar a inserção de magazine pelo inventário.
    /// Se a câmara estiver vazia, define temporariamente AmmoInChamber = 1f e BoltCatch = false
    /// para que o Mecanim execute suavemente a transição MAG IN NOT CHAMBERED para Idle sem puxar o ferrolho.
    /// </summary>
    public class InstallMagStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(InstallMagOperationClass),
                nameof(InstallMagOperationClass.Start),
                new Type[] { typeof(InstallMagResultClass), typeof(Callback) });
        }

        [PatchPrefix]
        private static void Prefix(InstallMagOperationClass __instance, InstallMagResultClass insertMagResult, Callback callback)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value || !Plugin._ManualChamberingOnReload.Value) return;
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;

                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                var weapon = __instance.Weapon_0;
                if (weapon == null || weapon.ChamberAmmoCount > 0) return;

                if (__instance.FirearmsAnimator_0 != null)
                {
                    bool holdOpen = HoldOpenReload.TryBegin(__instance.FirearmController_0);
                    if (!holdOpen) __instance.FirearmsAnimator_0.SetAmmoInChamber(1f);
                    if (!weapon.MustBoltBeOpennedForExternalReload && !holdOpen)
                    {
                        __instance.FirearmsAnimator_0.SetBoltCatch(false);
                    }
                }
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualChamber] InstallMagStartPatch: {ex.Message}"); }
        }

        [PatchPostfix]
        private static void Postfix(InstallMagOperationClass __instance, InstallMagResultClass insertMagResult, Callback callback)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value || !Plugin._ManualChamberingOnReload.Value) return;
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;

                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                var weapon = __instance.Weapon_0;
                if (weapon == null || weapon.ChamberAmmoCount > 0) return;

                if (__instance.FirearmsAnimator_0 != null)
                {
                    if (!ManualChamberingState.SlideHeldOpen.Contains(weapon.Id)) __instance.FirearmsAnimator_0.SetAmmoInChamber(1f);
                    if (!weapon.MustBoltBeOpennedForExternalReload && !ManualChamberingState.SlideHeldOpen.Contains(weapon.Id))
                    {
                        __instance.FirearmsAnimator_0.SetBoltCatch(false);
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Salvaguarda no evento OnMagInsertedToWeapon da inserção de magazine pelo inventário.
    /// Se a câmara estiver vazia e a operação ainda não estiver Finalizada (State != Finished),
    /// força method_5() para emitir Callback_0.Succeed() e destravar o inventário,
    /// impedindo terminantemente que o carregador pisque indefinidamente.
    /// </summary>
    public class InstallMagInsertedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InstallMagOperationClass), nameof(InstallMagOperationClass.OnMagInsertedToWeapon));
        }

        [PatchPostfix]
        private static void Postfix(InstallMagOperationClass __instance)
        {
            try
            {
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;
                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                var weapon = __instance.Weapon_0;
                if (weapon == null) return;

                HoldOpenReload.OnMagInserted(weapon);

                // Se a câmara estiver vazia e a operação ainda não estiver Finalizada,
                // invoca method_5() para concluir a transação de inventário imediatamente (apenas jogador local).
                if (player.IsYourPlayer && weapon.ChamberAmmoCount == 0 && __instance.State != Player.EOperationState.Finished)
                {
                    // ref: CR-06-06 - Log de warning rate-limited para evitar poluição do console
                    ThrottledLog.Warning("ManualChamber", "InstallMag: Forçando method_5() no OnMagInsertedToWeapon para destravar o inventário.");
                    __instance.method_5();
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] InstallMagInsertedPatch: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Restaura AmmoInChamber = 0f no Animator caso a operação de inserção seja interrompida (Reset)
    /// e garante que qualquer callback pendente seja concluído com segurança para não travar o inventário.
    /// </summary>
    public class InstallMagResetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InstallMagOperationClass), nameof(InstallMagOperationClass.Reset));
        }

        [PatchPrefix]
        private static void Prefix(InstallMagOperationClass __instance)
        {
            try
            {
                if (Singleton<GameWorld>.Instance?.MainPlayer == null) return;
                var player = __instance.Player_0;
                if (player == null || !ManualChamberingPatches.IsHumanPlayer(player)) return;

                if (__instance.Weapon_0 != null && __instance.Weapon_0.ChamberAmmoCount == 0)
                {
                    if (__instance.FirearmsAnimator_0 != null)
                    {
                        __instance.FirearmsAnimator_0.SetAmmoInChamber(0f);
                        if (!ManualChamberingPatches.IsSlideLockedOpen(__instance.Weapon_0))
                            __instance.FirearmsAnimator_0.SetBoltCatch(false);
                    }
                }

                // Salvaguarda: se a operação for resetada com callback pendente, conclui para não travar o inventário local
                if (player.IsYourPlayer && __instance.Callback_0 != null)
                {
                    // ref: CR-06-06 - Log de warning rate-limited para evitar poluição do console
                    ThrottledLog.Warning("ManualChamber", "InstallMagReset: Callback pendente no Reset. Concluindo para não travar o inventário.");
                    var cb = __instance.Callback_0;
                    __instance.Callback_0 = null;
                    cb.Succeed();
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Gerencia a funcionalidade de Manual Bolt Action em rifles de ferrolho.
    /// Impede o ciclo automático ao soltar o mouse em SetTriggerPressed(),
    /// mantendo a cápsula deflagrada na câmara até que o jogador aperte Shift + T.
    /// </summary>
    public class ManualBoltActionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(DefaultWeaponOpClass), nameof(DefaultWeaponOpClass.SetTriggerPressed));
        }

        [PatchPrefix]
        private static bool Prefix(DefaultWeaponOpClass __instance, bool pressed)
        {
            try
            {
                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return true;

                bool isPump = ManualChamberingPatches.IsPumpActionShotgun(fc.Weapon);
                bool enabled = isPump ? (Plugin._EnableManualPumpAction?.Value == true) : (Plugin._EnableManualBoltAction?.Value == true);
                if (!enabled) return true;

                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return true;

                // Atualiza o estado lógico do gatilho
                fc.IsTriggerPressed &= pressed;

                // Se o ciclo não foi disparado explicitamente pelo Shift + T, mantém o ferrolho parado
                if (!ManualChamberingState.AllowManualBoltActionCycle)
                {
                    __instance.FirearmsAnimator_0.SetBoltActionReload(false);
                    return false; // bloqueia chamada nativa que acionaria o ferrolho ao soltar o mouse
                }
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualBolt] SetTriggerPressed {ex.Message}"); }
            return true;
        }
    }

    /// <summary>Apoio do engatilhar manual de revólver (família Rhino): estado FIRE ARM do animator.</summary>
    public static class ManualRevolverHammer
    {
        public const string CockState = "FIRE ARM";
        private static readonly System.Collections.Generic.Dictionary<string, bool> _hasCock =
            new System.Collections.Generic.Dictionary<string, bool>();

        public static string Prefix(Player.FirearmController fc)
        {
            string idle = fc.FirearmsAnimator.FullIdleStateName; // "Hands.IDLE"
            return idle.Substring(0, idle.Length - "IDLE".Length);
        }

        public static string CockStateFullName(Player.FirearmController fc) => Prefix(fc) + CockState;

        /// <summary>Tempo normalizado do FIRE ARM (ou -1 se o animator não está nele).</summary>
        public static float CockTime(Player.FirearmController fc)
        {
            try
            {
                var info = fc.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1);
                return info.IsName(CockStateFullName(fc)) ? info.normalizedTime : -1f;
            }
            catch { return -1f; }
        }

        /// <summary>O animator está saindo (cross-fade) do estado atual para o FIRE ARM?</summary>
        public static bool IsLeavingToCock(Player.FirearmController fc)
        {
            try
            {
                var a = fc.FirearmsAnimator.Animator;
                return a.IsInTransition(1) && a.GetNextAnimatorStateInfo(1).IsName(CockStateFullName(fc));
            }
            catch { return false; }
        }

        public static bool IsInCockState(Player.FirearmController fc)
        {
            try { return fc.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1).IsName(CockStateFullName(fc)); }
            catch { return false; }
        }

        private static readonly System.Collections.Generic.HashSet<string> _diagLogged = new System.Collections.Generic.HashSet<string>();

        /// <summary>Uma linha de log por modelo de revólver: por que o engatilhar manual entra (ou não).</summary>
        public static void LogOnce(Player.FirearmController fc)
        {
            try
            {
                var w = fc?.Weapon;
                if (w == null || !_diagLogged.Add(w.TemplateId)) return;
                bool local = Traverse.Create(fc).Field<Player>("_player").Value?.IsYourPlayer == true;
                Plugin.Logger.LogDebug("[ManualChamber] Revólver detectado: " + w.Template._name + " classe=" + w.GetType().Name +
                    " modo=" + w.FireMode.FireMode + " recurso=" + (Plugin._EnableManualRevolverHammer?.Value == true) +
                    " temFIREARM=" + HasCockState(fc) + " jogadorLocal=" + local);
            }
            catch { }
        }

        public static bool HasCockState(Player.FirearmController fc)
        {
            try
            {
                string id = fc.Weapon.TemplateId;
                if (_hasCock.TryGetValue(id, out bool cached)) return cached;
                bool has = false;
                object unity = Traverse.Create(fc.FirearmsAnimator.Animator).Field("Animator_0").GetValue();
                if (unity != null)
                {
                    var t = unity.GetType();
                    int hash = (int)t.GetMethod("StringToHash", new[] { typeof(string) }).Invoke(null, new object[] { CockStateFullName(fc) });
                    has = (bool)t.GetMethod("HasState", new[] { typeof(int), typeof(int) }).Invoke(unity, new object[] { 1, hash });
                }
                _hasCock[id] = has;
                return has;
            }
            catch { return false; }
        }

        /// <summary>
        /// Leva o índice de câmara do animator ao valor real do cilindro (o tiro em ação simples o mantém no valor anterior
        /// para o tambor não girar antes de engatilhar).
        /// </summary>
        public static void SyncCamora(Player.FirearmController fc)
        {
            try
            {
                var cyl = fc?.Weapon?.GetCurrentMagazine() as CylinderMagazineItemClass;
                if (cyl != null && fc.FirearmsAnimator != null) fc.FirearmsAnimator.SetCamoraIndex(cyl.CurrentCamoraIndex);
            }
            catch { }
        }

        /// <summary>Revólver do jogador local, recurso ligado e com a animação de engatilhar.</summary>
        public static bool Applies(Player.FirearmController fc)
        {
            var w = fc?.Weapon;
            if (w == null || fc.FirearmsAnimator == null || !(w is RevolverItemClass)) return false;
            if (Plugin._EnableManualRevolverHammer?.Value != true) return false;
            var player = Traverse.Create(fc).Field<Player>("_player").Value;
            if (player == null || !player.IsYourPlayer) return false;
            return HasCockState(fc);
        }
    }

    /// <summary>
    /// Revólver em ação simples: depois do tiro o clipe FIRE segue para FIRE ARM (engatilhar o cão, automático). Aqui
    /// cortamos para o Idle no fim do FIRE (depois do evento FireEnd) e marcamos a arma como PENDENTE; o vanilla encerra
    /// a operação no IdleStart. O Shift + T toca o FIRE ARM (ver ManualChamberingComponent.UpdateCockHammer).
    /// </summary>
    public class ManualRevolverHammerHoldPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(Player.FirearmController.GenericFireOperationClass),
                nameof(Player.FirearmController.GenericFireOperationClass.Update),
                new[] { typeof(float) });
        }

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance)
        {
            try
            {
                var op = __instance as Player.FirearmController.RevolverFireOperationClass;
                if (op == null || !op.Bool_1 || op.Action_0 != null) return; // Bool_1: o tiro já saiu; Action_0: troca pendente (vanilla)
                if (op.State == Player.EOperationState.Finished) return;

                var fc = op.FirearmController_0;
                if (fc == null) return;
                ManualRevolverHammer.LogOnce(fc);
                if (!ManualRevolverHammer.Applies(fc)) return;
                var w = fc.Weapon;
                if (ManualChamberingState.IsPending(w)) return;
                if (w.FireMode.FireMode == Weapon.EFireMode.doubleaction) return; // só ação simples (martelo aberto) engatilha sozinha

                var animator = fc.FirearmsAnimator;
                var info = animator.Animator.GetCurrentAnimatorStateInfo(1);
                float holdPoint = Plugin._ManualRevolverHoldPoint != null ? Plugin._ManualRevolverHoldPoint.Value : 0.80f;
                // Tiro seco (sem munição): o clipe DRY FIRE também segue sozinho para o FIRE ARM; Bool_5 = caminho de tiro seco.
                bool inFire = info.IsName(animator.FullFireStateName);
                bool inDry = op.Bool_5 && info.IsName(ManualRevolverHammer.Prefix(fc) + "DRY FIRE");
                // Plano B: o corte foi pulado (poucos quadros na janela) e o animator ja entrou no FIRE ARM sozinho.
                bool inAutoCock = ManualRevolverHammer.CockTime(fc) >= 0f;
                if (!(inFire || inDry || inAutoCock)) return;
                // O DRY FIRE é curto: com poucos quadros na janela [ponto, 1.0] o corte era perdido e o jogo engatilhava
                // sozinho. Ponto mais cedo (os eventos Disarm 0.7 / FireEnd 0.8 já passaram) e, se o animator já está em
                // transição para o FIRE ARM, cortamos na hora.
                float point = inDry ? Mathf.Min(holdPoint, 0.85f) : holdPoint;
                if (!inAutoCock && info.normalizedTime < point && !ManualRevolverHammer.IsLeavingToCock(fc)) return;

                ManualChamberingState.PendingCycle[w.Id] = null;
                Plugin.Logger.LogInfo("[ManualChamber] Revólver com o cão baixo após o " + (inDry ? "tiro seco" : "tiro") + (inAutoCock ? " [corte tardio]" : "") + " (" + w.Template._name + ", t=" +
                    info.normalizedTime.ToString("0.000") + "): ação simples, engatilhar PENDENTE (Shift + T).");
                // Encerra a operação de tiro AGORA (como o vanilla faz no IdleStart): sem isso a operação de fogo do revólver
                // continuava ativa e a mão não aceitava verificar tambor/câmara, recarregar, etc. enquanto estava pendente.
                fc.IsTriggerPressed = false;
                animator.SetFire(false);
                op.method_15();
                ManualBoltHoldReleasePatch.SmoothToIdle(fc);
            }
            catch (Exception ex) { ThrottledLog.Error("ManualRevolverHammerHold", ex); }
        }
    }

    /// <summary>
    /// Bug "mãos travadas": com Manual Bolt Action o ferrolho fica retido após o tiro e a mão ficava presa na
    /// operação de tiro (impedia trocar de arma e checar a câmara). Agora, quando a animação chega ao ponto de
    /// espera (fim do estado FIRE, onde o animator aguarda BoltActionReload), devolvemos a mão ao Idle com
    /// FastForward (caminho vanilla de "encerrar o tiro") e marcamos a arma como CICLO PENDENTE. O gatilho fica
    /// bloqueado e o Shift + T toca o ciclo (ver ManualChamberingComponent). A mira (ADS) é preservada.
    /// Ferrolhos: ponto de espera = fim do FIRE (o animator tem BoltActionReload). Pumps: o animator não tem o
    /// parâmetro e o bombeamento está dentro do clipe de tiro, então cortamos antes dele (PumpHoldPoint).
    /// </summary>
    public class ManualBoltHoldReleasePatch : ModulePatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, bool> _hasBoltParam =
            new System.Collections.Generic.Dictionary<string, bool>();

        internal static bool AnimatorHasBoltParam(Player.FirearmController fc)
        {
            string id = fc.Weapon.TemplateId;
            if (_hasBoltParam.TryGetValue(id, out bool cached)) return cached;
            bool has = false;
            try
            {
                has = (bool)Traverse.Create(fc.FirearmsAnimator)
                    .Method("HasParameter", new[] { typeof(int) }, new object[] { WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD })
                    .GetValue();
            }
            catch { }
            _hasBoltParam[id] = has;
            return has;
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(Player.FirearmController.GenericFireOperationClass),
                nameof(Player.FirearmController.GenericFireOperationClass.Update),
                new[] { typeof(float) });
        }

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance)
        {
            try
            {
                var op = __instance as DefaultWeaponOpClass;
                if (op == null || !op.Bool_1 || op.Action_0 != null) return; // Bool_1: o tiro já saiu; Action_0: há troca pendente (o vanilla cicla e guarda)
                if (op.State == Player.EOperationState.Finished) return;
                if (ManualChamberingState.AllowManualBoltActionCycle) return;

                var fc = op.FirearmController_0;
                if (fc == null || fc.Weapon == null || fc.FirearmsAnimator == null) return;

                // Ferrolho: o animator tem BoltActionReload e espera no fim do FIRE (0.98).
                // Pump: sem o parâmetro, o bombeamento está dentro do FIRE — cortamos antes dele (PumpHoldPoint).
                bool isPump = ManualChamberingPatches.IsPumpActionShotgun(fc.Weapon);
                float holdPoint;
                if (isPump)
                {
                    if (Plugin._EnableManualPumpAction?.Value != true) return;
                    holdPoint = ManualChamberingPatches.PumpHoldPoint(fc.Weapon);
                }
                else
                {
                    if (Plugin._EnableManualBoltAction?.Value != true) return;
                    holdPoint = 0.98f;
                }

                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return;
                if (!isPump && !AnimatorHasBoltParam(fc)) return;

                var animator = fc.FirearmsAnimator;
                var info = animator.Animator.GetCurrentAnimatorStateInfo(1);
                if (!info.IsName(animator.FullFireStateName) || info.normalizedTime < holdPoint) return;

                ManualChamberingState.PendingCycle[fc.Weapon.Id] = op.SingleShotData_0.AmmoToFire;
                Plugin.Logger.LogInfo("[ManualChamber] " + (isPump ? "Bomba" : "Ferrolho") + " retido após o tiro (" + fc.Weapon.Template._name +
                    ", t=" + info.normalizedTime.ToString("0.000") + "): mão liberada para o Idle, ciclo PENDENTE (Shift + T para ciclar).");
                if (isPump)
                {
                    // O clipe de tiro das escopetas não tem evento Disarm (o cão só é armado pelo bombeamento); como
                    // cortamos antes do bombeamento, o cão caiu no tiro e fica desarmado até o ciclo manual armar.
                    fc.IEventsConsumerOnDisarm();
                    // FastForward encerra o tiro E faz Animator.Play(Idle) — um salto seco que, nas pumps, teletransporta a
                    // arma para a posição de repouso. Aqui concluímos a operação e fazemos um cross-fade curto para o Idle.
                    op.Bool_3 = false;
                    op.method_13();
                    SmoothToIdle(fc);
                }
                else
                {
                    op.FastForward();
                }
            }
            catch (Exception ex)
            {
                ThrottledLog.Error("ManualBoltHoldRelease", ex);
            }
        }

        private const float IdleBlendSeconds = 0.15f;

        /// <summary>
        /// Vai para um estado da camada Hands com mistura (CrossFadeInFixedTime) em vez do corte seco de Animator.Play
        /// — evita o "teleporte" da pose. Sem reflexão disponível, cai no Play direto.
        /// </summary>
        internal static void CrossFadeTo(Player.FirearmController fc, string fullStateName, float seconds)
        {
            var an = fc.FirearmsAnimator;
            try
            {
                object unity = Traverse.Create(an.Animator).Field("Animator_0").GetValue();
                var m = unity?.GetType().GetMethod("CrossFadeInFixedTime", new[] { typeof(string), typeof(float), typeof(int) });
                if (m != null && seconds > 0.001f)
                {
                    m.Invoke(unity, new object[] { fullStateName, seconds, 1 });
                    return;
                }
            }
            catch { }
            an.Animator.Play(fullStateName, 1, 0f);
        }

        internal static void SmoothToIdle(Player.FirearmController fc)
        {
            var an = fc.FirearmsAnimator;
            try
            {
                // UnityEngine.Animator vive em UnityEngine.AnimationModule (não referenciado no projeto): via reflexão.
                object unity = Traverse.Create(an.Animator).Field("Animator_0").GetValue();
                if (unity != null)
                {
                    var m = unity.GetType().GetMethod("CrossFadeInFixedTime", new[] { typeof(string), typeof(float), typeof(int) });
                    if (m != null)
                    {
                        m.Invoke(unity, new object[] { an.FullIdleStateName, IdleBlendSeconds, 1 });
                        return;
                    }
                }
            }
            catch { }
            an.Animator.Play(an.FullIdleStateName, 1, 0.2f);
        }
    }

    /// <summary>
    /// Troca de arma ANTES de a animação chegar ao ponto de espera (janela curta do recuo): o HideWeapon vanilla
    /// solta o gatilho (SetTriggerPressed(false)) para o ferrolho ciclar e só então guarda a arma. Nosso
    /// ManualBoltActionPatch engolia essa chamada e a mão travava; aqui liberamos o ciclo durante o HideWeapon.
    /// </summary>
    public class ManualBoltHideAllowCyclePatch : ModulePatch
    {
        private static bool _setByUs;

        protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(DefaultWeaponOpClass), "HideWeapon");

        [PatchPrefix]
        private static void Prefix()
        {
            if (!ManualChamberingState.AllowManualBoltActionCycle)
            {
                ManualChamberingState.AllowManualBoltActionCycle = true;
                _setByUs = true;
            }
        }

        [PatchPostfix]
        private static void Postfix()
        {
            if (_setByUs)
            {
                ManualChamberingState.AllowManualBoltActionCycle = false;
                _setByUs = false;
            }
        }
    }

    /// <summary>
    /// Pane adiada: o jogo sorteia a pane (Jam/Slide/Feed) no PrepareShot e a ativa em OnFireEvent -> method_11, o que
    /// faz o animator sair do FIRE para o clipe de pane — ou seja, a pane acontecia "no ciclo" sem o jogador ciclar.
    /// Com o ciclo manual ligado, interceptamos method_11, guardamos a pane e seguimos como tiro normal; ela é
    /// aplicada quando o jogador cicla a arma (ver ManualChamberingComponent.ApplyDeferredMalfunction).
    /// Misfire (falha de ignição) não é afetado: acontece antes do tiro, sem ciclo.
    /// </summary>
    public static class MalfunctionDeferral
    {
        internal static bool ShouldDefer(DefaultWeaponOpClass op)
        {
            if (op == null || ManualChamberingState.ApplyingDeferredMalf) return false;
            var fc = op.FirearmController_0;
            var w = fc?.Weapon;
            if (w == null) return false;

            var st = w.MalfState.State;
            if (st != Weapon.EMalfunctionState.Jam && st != Weapon.EMalfunctionState.SoftSlide
                && st != Weapon.EMalfunctionState.HardSlide && st != Weapon.EMalfunctionState.Feed) return false;

            bool isPump = ManualChamberingPatches.IsPumpActionShotgun(w);
            bool enabled = isPump ? (Plugin._EnableManualPumpAction?.Value == true) : (Plugin._EnableManualBoltAction?.Value == true);
            if (!enabled) return false;

            var player = Traverse.Create(fc).Field<Player>("_player").Value;
            return player != null && player.IsYourPlayer;
        }
    }

    public class ManualMalfunctionDeferPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), "method_11");

        [PatchPrefix]
        private static bool Prefix(Player.FirearmController.GenericFireOperationClass __instance)
        {
            try
            {
                var op = __instance as DefaultWeaponOpClass;
                if (!MalfunctionDeferral.ShouldDefer(op)) return true;

                var w = op.Weapon_0;
                var data = op.SingleShotData_0;
                ManualChamberingState.DeferredMalfunctions[w.Id] = new ManualChamberingState.DeferredMalfunction
                {
                    State = w.MalfState.State,
                    AmmoToFire = data.AmmoToFire,
                    AmmoWillBeLoadedToChamber = data.AmmoWillBeLoadedToChamber,
                    FedAmmo = data.FedAmmo,
                    HoldPoint = 0.995f // fim do FIRE: o clipe de pane (TO JAM/SLIDE/FEED) já traz o próprio bombeamento; recolocar o FIRE no ponto de corte tocava um 2º
                };
                Plugin.Logger.LogInfo("[ManualChamber] Pane " + w.MalfState.State + " adiada (" + w.Template._name + "): será aplicada ao ciclar a arma.");
                w.MalfState.ChangeStateSilent(Weapon.EMalfunctionState.None);
                return false; // segue como tiro normal; o corte/retenção cuida do resto
            }
            catch (Exception ex)
            {
                ThrottledLog.Error("ManualMalfunctionDefer", ex);
                return true;
            }
        }
    }

    /// <summary>
    /// OnFireEvent chama ExamineMalfunction (brilho na tela, fala do personagem, notificação) imediatamente antes
    /// de method_11. Quando a pane vai ser adiada, o exame também é adiado — senão o jogador "veria" a pane que
    /// ainda não aconteceu. Ele roda de verdade quando a pane é reaplicada.
    /// </summary>
    public class ManualMalfunctionExamineDeferPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.PlayerOwnerInventoryController), nameof(Player.PlayerOwnerInventoryController.ExamineMalfunction));

        [PatchPrefix]
        private static bool Prefix(Weapon weapon)
        {
            try
            {
                if (ManualChamberingState.ApplyingDeferredMalf) return true;
                var fc = Singleton<GameWorld>.Instance?.MainPlayer?.HandsController as Player.FirearmController;
                if (fc == null || fc.Weapon != weapon) return true;
                var op = fc.CurrentOperation as DefaultWeaponOpClass;
                if (op == null || !op.Bool_1) return true; // só durante o tiro (OnFireEvent)
                return !MalfunctionDeferral.ShouldDefer(op);
            }
            catch { return true; }
        }
    }

    /// <summary>
    /// Ejeção do estojo no ciclo manual pendente: o evento ShellEject da animação RECHAMBER é no-op na operação Idle
    /// (quem ejeta o estojo no ciclo normal é a operação de tiro). Reproduzimos o que ela faz: StartSpawnShell.
    /// </summary>
    public class PendingCycleShellEjectPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GClass2013), nameof(Player.FirearmController.GClass2013.OnShellEjectEvent));

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GClass2013 __instance)
        {
            try
            {
                if (!ManualChamberingState.PendingCycleAnimating || !(__instance is IdleWeaponOpClass)) return;
                __instance.WeaponManagerClass?.StartSpawnShell(__instance.Player_0.Velocity * 0.66f);
            }
            catch (Exception ex) { ThrottledLog.Error("PendingCycleShellEject", ex); }
        }
    }

    /// <summary>
    /// Munição só "gasta" depois do ciclo: no vanilla o PrepareShot já move o próximo cartucho do carregador/tubo para a
    /// câmara no instante do tiro (a contagem cai e a arma parece ter um espaço livre) — mas fisicamente o cartucho só
    /// avança com o ciclo. Para armas de ciclo manual adiamos esse PopTo (devolvendo um resultado SIMULADO, que não move
    /// nada) e registramos a "dívida" (FeedOwed); a alimentação real acontece em FeedChamberNow, quando o jogador cicla.
    /// </summary>
    public class DeferChamberFeedScopePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), "method_7");

        [PatchPrefix]
        private static void Prefix(Player.FirearmController.GenericFireOperationClass __instance)
        {
            try
            {
                var op = __instance as DefaultWeaponOpClass;
                ManualChamberingState.DeferChamberFeed = op != null && ManualChamberingPatches.IsManualCycleWeapon(op.FirearmController_0);
            }
            catch { ManualChamberingState.DeferChamberFeed = false; }
        }

        [PatchPostfix]
        private static void Postfix() { ManualChamberingState.DeferChamberFeed = false; }
    }

    public class DeferChamberFeedPopPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(StackSlot), nameof(StackSlot.PopTo), new[] { typeof(TraderControllerClass), typeof(ItemAddress) });

        [PatchPrefix]
        private static bool Prefix(StackSlot __instance, TraderControllerClass itemController, ItemAddress to, ref GStruct154<GInterface424> __result)
        {
            try
            {
                if (!ManualChamberingState.DeferChamberFeed) return true;
                var chamber = to?.Container as Slot;
                var weapon = chamber?.ParentItem as Weapon;
                if (weapon == null || System.Array.IndexOf(weapon.Chambers, chamber) < 0) return true;
                if (__instance.Count <= 0) return true;

                Item item = null;
                foreach (var it in __instance.Items) item = it; // último = o que o PopTo vanilla usaria
                if (item == null) return true;

                __result = item.StackObjectsCount == 1
                    ? GClass1617.Cast<GClass3411, GInterface424>(InteractionsHandlerClass.Move(item, to, itemController, simulate: true))
                    : GClass1617.Cast<GClass3424, GInterface424>(InteractionsHandlerClass.SplitExact(item, 1, to, itemController, itemController, simulate: true));
                ManualChamberingState.FeedOwed.Add(weapon.Id);
                return false;
            }
            catch (Exception ex)
            {
                ThrottledLog.Error("DeferChamberFeedPop", ex);
                return true;
            }
        }
    }

    /// <summary>
    /// Fim NATURAL do tiro (sem o nosso corte — ex.: troca de arma durante o recuo, que deixa o jogo ciclar): a dívida de
    /// alimentação é paga aqui, já que o bombeamento/ferrolho foi feito pelo jogo.
    /// </summary>
    public class PayFeedOnNaturalFireEndPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), "method_10");

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance) => Pay(__instance);

        internal static void Pay(Player.FirearmController.GenericFireOperationClass op)
        {
            try
            {
                var fc = op?.FirearmController_0;
                var w = fc?.Weapon;
                if (w == null || !ManualChamberingState.FeedOwed.Contains(w.Id)) return;
                if (ManualChamberingState.IsPending(w)) return; // nosso corte: paga quando o jogador ciclar
                ManualChamberingPatches.FeedChamberNow(fc);
            }
            catch (Exception ex) { ThrottledLog.Error("PayFeedOnFireEnd", ex); }
        }
    }

    public class PayFeedOnNaturalFireEnd2Patch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GenericFireOperationClass), "method_12");

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GenericFireOperationClass __instance) => PayFeedOnNaturalFireEndPatch.Pay(__instance);
    }

    /// <summary>
    /// Ciclo manual pendente: o evento AddAmmoInChamber da animação RECHAMBER é no-op na operação Idle. É o momento
    /// em que o cartucho entra na câmara — alimentamos aqui, sincronizado com o bombeamento.
    /// </summary>
    public class PendingCycleFeedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.GClass2013), nameof(Player.FirearmController.GClass2013.OnAddAmmoInChamber));

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.GClass2013 __instance)
        {
            try
            {
                if (!(__instance is IdleWeaponOpClass)) return;
                var fc = __instance.FirearmController_0;
                if (fc?.Weapon == null) return;

                // Ciclo manual (câmara vazia -> Shift + T) com a trava mantida aberta: a capa vai para frente aqui.
                if ((ManualChamberingState.LegacyRackAnimating || ManualChamberingState.PendingCycleAnimating) && ManualChamberingState.SlideHeldOpen.Remove(fc.Weapon.Id))
                {
                    fc.FirearmsAnimator?.SetBoltCatch(false);
                    Plugin.Logger.LogInfo("[ManualChamber] Trava do ferrolho solta pelo ciclo manual.");
                }
                if (ManualChamberingState.PendingCycleAnimating && ManualChamberingState.FeedOwed.Contains(fc.Weapon.Id))
                    ManualChamberingPatches.FeedChamberNow(fc);
            }
            catch (Exception ex) { ThrottledLog.Error("PendingCycleFeed", ex); }
        }
    }

    /// <summary>
    /// Mantém o ferrolho/capa travado ABERTO depois da recarga. No vanilla, recarregar com o ferrolho travado leva a
    /// RELOAD IN -> RELOAD CATCH END (gesto de "apertar a trava": a capa vai para frente e chambra). Deixamos o reload
    /// vanilla correr e CORTAMOS para o Idle exatamente quando o animator entra em RELOAD CATCH END — antes do gesto. O
    /// momento é um estado do animator de cada arma (nada de tempo fixo). O Shift + T então toca esse mesmo estado
    /// (Animator.Play por nome — o Idle não tem transição para ele, mas a reprodução forçada não precisa de transição).
    /// </summary>
    public static class HoldOpenReload
    {
        private const string ReleaseState = "RELOAD CATCH END TO IDLE";
        private const string ReleaseStateInv = "RELOAD CATCH END";
        private const string ReleaseStateAlt = "RELOAD CATCH TO IDLE"; // M1911/M45A1: mesmo estado, outro nome

        private static bool IsReleaseName(System.Func<string, bool> isName, string pre) =>
            isName(pre + ReleaseState) || isName(pre + ReleaseStateAlt) || isName(pre + ReleaseStateInv);

        private static string _armedWeaponId;
        private static float _armedAt;
        private static float _insertedAt;  // 0 = o carregador ainda não assentou
        private static float _enteredAt;   // 0 = ainda não chegou ao RELOAD CATCH END
        private static string _runLockedWeaponId; // ferrolho travado detectado ANTES da troca de carregador (Run)
        private static float _runLockedAt;
        private static readonly System.Collections.Generic.Dictionary<string, string> _releaseStateByTemplate =
            new System.Collections.Generic.Dictionary<string, string>();

        /// <summary>No Run da recarga o carregador antigo ainda está na arma: presente e vazio + câmara vazia + trava.</summary>
        public static void NoteRun(Weapon w)
        {
            // "Travado" aqui = o ferrolho ESTA travado agora (registro persistente ou parametro do animator), e nao so a
            // condicao de dados "carregador vazio + camara vazia". Instalar um carregador vazio numa pistola SEM carregador
            // e com o ferrolho para a frente satisfaz a condicao de dados, e o ferrolho teleportava para tras.
            bool locked = false;
            try
            {
                if (w != null && w.IsBoltCatch && !w.ManualBoltCatch && w.ChamberAmmoCount == 0)
                {
                    var fc = Singleton<GameWorld>.Instance?.MainPlayer?.HandsController as Player.FirearmController;
                    locked = ManualChamberingState.SlideHeldOpen.Contains(w.Id)
                        || (fc != null && fc.Weapon == w && fc.FirearmsAnimator != null && fc.FirearmsAnimator.GetBoltCatch());
                }
            }
            catch { }
            _runLockedWeaponId = locked ? w.Id : null;
            _runLockedAt = Time.unscaledTime;
        }

        /// <summary>Entre o Run e o Start da recarga (janela curta) o ferrolho está "travado" mesmo com o carregador novo na arma.</summary>
        public static bool IsRunLocked(Weapon w)
        {
            return w != null && _runLockedWeaponId == w.Id && Time.unscaledTime - _runLockedAt < 3f;
        }

        private static string Prefix(Player.FirearmController fc)
        {
            string idle = fc.FirearmsAnimator.FullIdleStateName; // "Hands.IDLE"
            return idle.Substring(0, idle.Length - "IDLE".Length);
        }

        /// <summary>O animator desta arma tem o estado nativo de "apertar a trava"?</summary>
        public static bool CanPlayRelease(Player.FirearmController fc) => ResolveReleaseState(fc) != null;

        /// <summary>
        /// Estado nativo (curto) que "aperta a trava" nesta arma: as pistolas têm um estado próprio que volta ao Idle
        /// (RELOAD CATCH END TO IDLE); os fuzis só têm o RELOAD CATCH END (que sai sozinho para RELOAD END). Null = a
        /// arma não tem nenhum dos dois e o recurso fica desligado (reload vanilla).
        /// </summary>
        private static string ResolveReleaseState(Player.FirearmController fc)
        {
            try
            {
                string id = fc.Weapon.TemplateId;
                if (_releaseStateByTemplate.TryGetValue(id, out string cached)) return cached;
                string found = null;
                object unity = Traverse.Create(fc.FirearmsAnimator.Animator).Field("Animator_0").GetValue();
                if (unity != null)
                {
                    var t = unity.GetType();
                    var toHash = t.GetMethod("StringToHash", new[] { typeof(string) });
                    var hasState = t.GetMethod("HasState", new[] { typeof(int), typeof(int) });
                    foreach (var candidate in new[] { ReleaseState, ReleaseStateAlt, ReleaseStateInv })
                    {
                        int hash = (int)toHash.Invoke(null, new object[] { Prefix(fc) + candidate });
                        if ((bool)hasState.Invoke(unity, new object[] { 1, hash })) { found = candidate; break; }
                    }
                }
                _releaseStateByTemplate[id] = found;
                return found;
            }
            catch { return null; }
        }

        public static string ReleaseStateFullName(Player.FirearmController fc) => Prefix(fc) + (ResolveReleaseState(fc) ?? ReleaseState);

        private static readonly string[] _knownStates =
        {
            "IDLE", "RELOAD START EMPTY", "RELOAD START", "RELOAD OUT", "RELOAD IN", "RELOAD END", "RELOAD CHARGE END",
            "RELOAD CATCH END", "RELOAD CATCH END TO IDLE", "RELOAD CHARGE END TO IDLE", "RELOAD INVENTORY END", "RECHAMBER",
            "DRY FIRE", "DRY FIRE CATCH", "DRY FIRE DISARMED", "FIRE", "CHECK", "CHECK CHAMBER", "IDLE TO OUT", "OUT TO IDLE",
            "FIRE ARM", "DOUBLE_ACTION_FIRE", "DRY FIRE DOUBLE ACTION", "SWITCH HAMMER TO SINGLE", "ROLL CYLINDER", "ROLL END"
        };

        /// <summary>Nome (do rol conhecido) do estado atual da camada Hands — só para diagnóstico.</summary>
        public static string CurrentStateName(Player.FirearmController fc)
        {
            try
            {
                var info = fc.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1);
                string pre = Prefix(fc);
                foreach (var n in _knownStates) if (info.IsName(pre + n)) return n;
                return "hash:" + info.shortNameHash;
            }
            catch { return null; }
        }

        public static bool IsInReleaseState(Player.FirearmController fc)
        {
            try
            {
                var info = fc.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1);
                string pre = Prefix(fc);
                return IsReleaseName(info.IsName, pre);
            }
            catch { return false; }
        }

        public static bool TryBegin(Player.FirearmController fc)
        {
            try
            {
                bool runLocked = fc?.Weapon != null && IsRunLocked(fc.Weapon);
                _runLockedWeaponId = null; // sempre consome (inclusive com o recurso desligado)
                if (Plugin._KeepSlideOpenOnReload?.Value != true) return false;
                var w = fc?.Weapon;
                if (w == null || fc.FirearmsAnimator == null) return false;

                bool animBoltCatch = fc.FirearmsAnimator.GetBoltCatch();
                bool hasState = CanPlayRelease(fc);
                Plugin.Logger.LogDebug("[ManualChamber] HoldOpen check: " + w.Template._name + " isBoltCatch=" + w.IsBoltCatch +
                    " manualBoltCatch=" + w.ManualBoltCatch + " chamber=" + w.ChamberAmmoCount + " animatorBoltCatch=" + animBoltCatch +
                    " runLocked=" + runLocked + " hasCatchEndState=" + hasState);
                if (!w.IsBoltCatch || w.ManualBoltCatch || w.ChamberAmmoCount != 0 || !hasState) return false;
                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return false;
                if (!animBoltCatch && !runLocked) return false; // só se o ferrolho está de fato travado aberto

                // O Reset da operação pode ter derrubado o parâmetro antes do Start: restaura, senão o animator escolhe o
                // caminho "puxar a capa" (RELOAD CHARGE END) em vez de "apertar a trava" (RELOAD CATCH END).
                if (!animBoltCatch) fc.FirearmsAnimator.SetBoltCatch(true);

                ManualChamberingState.SlideHeldOpen.Add(w.Id);
                _armedWeaponId = w.Id;
                _armedAt = Time.unscaledTime;
                _insertedAt = 0f;
                _enteredAt = 0f;
                Plugin.Logger.LogInfo("[ManualChamber] Recarga com ferrolho travado aberto: reload vanilla, corte antes de 'apertar a trava' (" + w.Template._name + ").");
                return true;
            }
            catch { return false; }
        }

        public static void OnMagInserted(Weapon w)
        {
            if (w != null && w.Id == _armedWeaponId && _insertedAt <= 0f) _insertedAt = Time.unscaledTime;
        }

        public static void AbortIfNotInserted(Weapon w)
        {
            if (w != null && w.Id == _armedWeaponId && _insertedAt <= 0f)
            {
                ManualChamberingState.SlideHeldOpen.Remove(w.Id);
                _armedWeaponId = null;
            }
        }

        private static float _nextTrack;

        /// <summary>
        /// Dispara por conta própria o "carregador assentou" (o que o evento MagIn do clipe faria), para podermos cortar a
        /// recarga ANTES de o animator sair para o gesto de apertar a trava — em algumas pistolas essa saída acontece
        /// antes do evento MagIn, e o gesto (com o som do ferrolho fechando) já começava a tocar.
        /// </summary>
        private static void ForceMagInserted(Player.FirearmController fc)
        {
            try
            {
                var op = fc.CurrentOperation;
                if (op is ReloadWeaponClass || op is InstallMagOperationClass) op.OnMagInsertedToWeapon();
                if (_insertedAt <= 0f) OnMagInserted(fc.Weapon);
                if (_insertedAt <= 0f && fc.Weapon != null && fc.Weapon.Id == _armedWeaponId) _insertedAt = Time.unscaledTime;
            }
            catch (Exception ex) { ThrottledLog.Error("ForceMagInserted", ex); }
        }

        /// <summary>
        /// Trava de ferrolho "natural" (último tiro com carregador vazio) -> trava PERSISTENTE (SlideHeldOpen). O jogo só
        /// mantém o ferrolho para trás enquanto o carregador (vazio) estiver na arma; ao tirá-lo o ferrolho voltava para a
        /// frente. Na vida real a trava do ferrolho continua engatada: guardamos o estado e o SlideLockPersistPatch impede
        /// que o jogo o derrube. Só para armas que sabem soltar a trava (CanPlayRelease) e com o recurso ligado.
        /// </summary>
        public static void TrackNaturalLock()
        {
            if (Time.unscaledTime < _nextTrack) return;
            _nextTrack = Time.unscaledTime + 0.25f;
            if (Plugin._KeepSlideOpenOnReload?.Value != true) return;

            var fc = Singleton<GameWorld>.Instance?.MainPlayer?.HandsController as Player.FirearmController;
            var w = fc?.Weapon;
            if (w == null || fc.FirearmsAnimator == null) return;
            if (ManualChamberingState.PendingCycleAnimating || ManualChamberingState.LegacyRackAnimating) return;

            if (ManualChamberingState.SlideHeldOpen.Contains(w.Id))
            {
                // Câmara ganhou cartucho por outro caminho (ex.: carregada à mão): a capa já não está presa.
                if (_armedWeaponId == null && (w.ChamberAmmoCount != 0 || w.ManualBoltCatch))
                {
                    ManualChamberingState.SlideHeldOpen.Remove(w.Id);
                    fc.FirearmsAnimator.SetBoltCatch(false);
                }
                return;
            }
            if (_armedWeaponId != null) return; // recarga com hold-open em andamento
            if (!w.IsBoltCatch || w.ManualBoltCatch || w.ChamberAmmoCount != 0) return;
            var mag = w.GetCurrentMagazine();
            if (mag == null || mag.Count != 0) return;
            if (!fc.FirearmsAnimator.GetBoltCatch()) return; // só se o jogo de fato travou o ferrolho
            if (!CanPlayRelease(fc)) return;

            ManualChamberingState.SlideHeldOpen.Add(w.Id);
            Plugin.Logger.LogDebug("[ManualChamber] Trava do ferrolho registrada como persistente (" + w.Template._name + ").");
        }

        public static void Tick()
        {
            if (_armedWeaponId == null) return;

            var fc = Singleton<GameWorld>.Instance?.MainPlayer?.HandsController as Player.FirearmController;
            if (fc?.Weapon == null || fc.Weapon.Id != _armedWeaponId || fc.FirearmsAnimator == null || Time.unscaledTime - _armedAt > 20f)
            {
                ManualChamberingState.SlideHeldOpen.Remove(_armedWeaponId);
                _armedWeaponId = null;
                return;
            }

            // O animator entrou (ou está entrando) em RELOAD CATCH END?
            var an = fc.FirearmsAnimator;
            string pre = Prefix(fc);
            bool inCatchEnd = false;
            try
            {
                var cur = an.Animator.GetCurrentAnimatorStateInfo(1);

                // Corte ANTES do gesto: o RELOAD CATCH END dispara o evento Arm em t=0 e o OffBoltCatch (botão da trava) em
                // ~15%, e a saída de RELOAD IN para ele começa em ~81-93%. Se o carregador já assentou (MagIn, ~71%) e o
                // RELOAD IN passou do ponto configurado, cortamos agora — o gesto nem começa e o cão não é armado.
                float cutPoint = Plugin._KeepSlideOpenCutPoint != null ? Plugin._KeepSlideOpenCutPoint.Value : 0.72f;
                if (cur.IsName(pre + "RELOAD IN") && cur.normalizedTime >= cutPoint && _insertedAt <= 0f)
                    ForceMagInserted(fc); // M9A3: o evento MagIn (0.80) vem depois da saída para o gesto (0.77)
                if (_insertedAt > 0f && cur.IsName(pre + "RELOAD IN") && cur.normalizedTime >= cutPoint)
                {
                    _armedWeaponId = null;
                    Plugin.Logger.LogInfo("[ManualChamber] Ferrolho mantido aberto: cortando no fim do RELOAD IN (t=" + cur.normalizedTime.ToString("0.00") + "), antes do gesto de apertar a trava.");
                    ManualBoltHoldReleasePatch.SmoothToIdle(fc);
                    an.SetBoltCatch(true);
                    return;
                }

                inCatchEnd = IsReleaseName(cur.IsName, pre);
                if (!inCatchEnd && an.Animator.IsInTransition(1))
                {
                    var next = an.Animator.GetNextAnimatorStateInfo(1);
                    inCatchEnd = IsReleaseName(next.IsName, pre);
                }
            }
            catch { return; }
            if (!inCatchEnd) return;

            if (_enteredAt <= 0f) _enteredAt = Time.unscaledTime;
            float offset = Plugin._KeepSlideOpenCutOffset != null ? Plugin._KeepSlideOpenCutOffset.Value : 0f;
            if (Time.unscaledTime - _enteredAt < offset) return;

            _armedWeaponId = null;
            Plugin.Logger.LogInfo("[ManualChamber] Ferrolho mantido aberto: cortando em RELOAD CATCH END (+" + offset.ToString("0.00") + "s), antes de apertar a trava.");
            ManualBoltHoldReleasePatch.SmoothToIdle(fc);
            an.SetBoltCatch(true);
        }
    }

    /// <summary>
    /// Enquanto a trava do ferrolho estiver registrada como persistente (SlideHeldOpen), ignora os SetBoltCatch(false) que
    /// o jogo faz por conta própria (tirar o carregador, eventos OffBoltCatch de animações etc.). Nossos próprios fluxos de
    /// soltar a trava removem o registro antes de chamar, ou rodam com PendingCycleAnimating/LegacyRackAnimating ligado.
    /// </summary>
    public class SlideLockPersistPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(FirearmsAnimator), nameof(FirearmsAnimator.SetBoltCatch));

        [PatchPrefix]
        private static bool Prefix(FirearmsAnimator __instance, bool active)
        {
            if (active) return true;
            try
            {
                if (ManualChamberingState.SlideHeldOpen.Count == 0) return true;
                if (ManualChamberingState.PendingCycleAnimating || ManualChamberingState.LegacyRackAnimating) return true;
                if (Plugin._KeepSlideOpenOnReload?.Value != true) return true;

                var fc = Singleton<GameWorld>.Instance?.MainPlayer?.HandsController as Player.FirearmController;
                if (fc == null || fc.Weapon == null || fc.FirearmsAnimator != __instance) return true;
                if (!ManualChamberingState.SlideHeldOpen.Contains(fc.Weapon.Id)) return true;

                Plugin.Logger.LogDebug("[ManualChamber] SetBoltCatch(false) ignorado: trava do ferrolho persistente (" + fc.Weapon.Template._name + ").");
                return false;
            }
            catch { return true; }
        }
    }

    /// <summary>
    /// No tiro em ação simples o vanilla já manda o novo índice de câmara ao animator (o tambor gira no tiro) e depois gira
    /// de novo no FIRE ARM. Com o engatilhar manual, devolvemos o índice anterior ao animator logo após o PrepareShot e só o
    /// atualizamos quando o jogador engatilha (ManualRevolverHammer.SyncCamora).
    /// </summary>
    public class ManualRevolverCamoraHoldPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.RevolverFireOperationClass), nameof(Player.FirearmController.RevolverFireOperationClass.PrepareShot));

        [PatchPrefix]
        private static void Prefix(Player.FirearmController.RevolverFireOperationClass __instance, out int __state)
        {
            __state = -1;
            try { __state = __instance.CylinderMagazineItemClass != null ? __instance.CylinderMagazineItemClass.CurrentCamoraIndex : -1; }
            catch { }
        }

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.RevolverFireOperationClass __instance, int __state)
        {
            try
            {
                if (__state < 0) return;
                var fc = __instance.FirearmController_0;
                if (fc == null || !ManualRevolverHammer.Applies(fc)) return;
                if (fc.Weapon.FireMode.FireMode == Weapon.EFireMode.doubleaction) return;
                fc.FirearmsAnimator.SetCamoraIndex(__state);
            }
            catch (Exception ex) { ThrottledLog.Error("ManualRevolverCamoraHold", ex); }
        }
    }

    /// <summary>Tiro seco do revólver (method_14): mesmo tratamento do índice do tambor.</summary>
    public class ManualRevolverCamoraHoldDryPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player.FirearmController.RevolverFireOperationClass), nameof(Player.FirearmController.RevolverFireOperationClass.method_14));

        [PatchPrefix]
        private static void Prefix(Player.FirearmController.RevolverFireOperationClass __instance, out int __state)
        {
            __state = -1;
            try { __state = __instance.CylinderMagazineItemClass != null ? __instance.CylinderMagazineItemClass.CurrentCamoraIndex : -1; }
            catch { }
        }

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.RevolverFireOperationClass __instance, int __state)
        {
            try
            {
                if (__state < 0) return;
                var fc = __instance.FirearmController_0;
                if (fc == null || !ManualRevolverHammer.Applies(fc)) return;
                if (fc.Weapon.FireMode.FireMode == Weapon.EFireMode.doubleaction) return;
                fc.FirearmsAnimator.SetCamoraIndex(__state);
            }
            catch (Exception ex) { ThrottledLog.Error("ManualRevolverCamoraHoldDry", ex); }
        }
    }

    /// <summary>
    /// Instalar carregador pelo inventário (InstallMag) também precisa avisar o hold-open de que o carregador assentou;
    /// sem isso o corte só acontecia ao entrar no RELOAD CATCH END, e o cross-fade deixava o som do ferrolho fechando vazar.
    /// </summary>
    public class HoldOpenInstallMagInsertedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(InstallMagOperationClass), nameof(InstallMagOperationClass.OnMagInsertedToWeapon));

        [PatchPostfix]
        private static void Postfix(InstallMagOperationClass __instance)
        {
            try { HoldOpenReload.OnMagInserted(__instance.Weapon_0); } catch { }
        }
    }

    public class HoldOpenReloadMagInsertedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(ReloadWeaponClass), nameof(ReloadWeaponClass.OnMagInsertedToWeapon));

        [PatchPostfix]
        private static void Postfix(ReloadWeaponClass __instance)
        {
            try { HoldOpenReload.OnMagInserted(__instance.Weapon_0); } catch { }
        }
    }

    /// <summary>
    /// CR-02-01: Garante que cliques rápidos (tap no mouse) não ciclem o ferrolho no Start().
    /// </summary>
    public class ManualBoltActionStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(DefaultWeaponOpClass), nameof(DefaultWeaponOpClass.Start));
        }

        [PatchPostfix]
        private static void Postfix(DefaultWeaponOpClass __instance)
        {
            try
            {
                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return;

                bool isPump = ManualChamberingPatches.IsPumpActionShotgun(fc.Weapon);
                bool enabled = isPump ? (Plugin._EnableManualPumpAction?.Value == true) : (Plugin._EnableManualBoltAction?.Value == true);
                if (!enabled) return;

                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return;

                if (!ManualChamberingState.AllowManualBoltActionCycle)
                {
                    __instance.FirearmsAnimator_0.SetBoltActionReload(false);
                }
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualBolt] Start {ex.Message}"); }
        }
    }

    /// <summary>
    /// CR-02-04: Bloqueia o despacho automático de rede FIKA/cliente em Class1268.method_14
    /// até que o ciclo manual seja acionado via Shift + T.
    /// </summary>
    public class ManualBoltActionNetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ClientBoltOpClass), "method_14");
        }

        [PatchPrefix]
        private static bool Prefix(ClientBoltOpClass __instance, bool value)
        {
            try
            {
                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return true;

                bool isPump = ManualChamberingPatches.IsPumpActionShotgun(fc.Weapon);
                bool enabled = isPump ? (Plugin._EnableManualPumpAction?.Value == true) : (Plugin._EnableManualBoltAction?.Value == true);
                if (!enabled) return true;

                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return true;

                if (value && !ManualChamberingState.AllowManualBoltActionCycle)
                {
                    return false; // bloqueia pacote de rede automático
                }
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualBolt] method_14 {ex.Message}"); }
            return true;
        }
    }

    public class ManualChamberingInputPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GamePlayerOwner), nameof(GamePlayerOwner.TranslateCommand));
        }

        private static void RechamberRound(Player.FirearmController fc, Player player)
        {
            ManualChamberingState.CanLoadChamber = true;
            ManualChamberingState.BlockChambering = false;

            int currentMagazineCount = fc.Weapon.GetCurrentMagazineCount();
            MagazineItemClass mag = fc.Weapon.GetCurrentMagazine();
            if (mag == null) return;

            fc.FirearmsAnimator.SetAmmoInChamber(0f);
            fc.FirearmsAnimator.SetAmmoOnMag(currentMagazineCount);
            fc.FirearmsAnimator.SetAmmoCompatible(true);

            GStruct154<GInterface424> gstruct = mag.Cartridges.PopTo(player.InventoryController, fc.Item.Chambers[0].CreateItemAddress());
            WeaponManagerClass weaponStateClass = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();

            if (weaponStateClass != null && gstruct.Value != null)
            {
                Plugin.Logger.LogInfo("[ManualChamber] RechamberRound Iniciado: Aguardando transição de stance.");
                StanceManager.StartActionStance();

                var comp = player.gameObject.GetOrAddComponent<ManualChamberingComponent>();
                comp.Player = player;
                comp.FirearmController = fc;
                comp.WeaponStateClass = weaponStateClass;
                comp.Bullet = (AmmoItemClass)gstruct.Value.ResultItem;
                comp.PendingCycleWeaponId = null;
                comp.ReleaseSlideMode = false;
                comp.Phase = 1;
                comp.Timer = 0f;

                // Notificar o host (se for convidado FIKA) que a câmara foi carregada manualmente.
                // O host aplica PopTo autoritativo no inventário do jogador remoto.
                // Em sessão solo, SendChamberState é no-op (guarda IsClient interna).
                CameraRotationMod.Networking.FikaSyncManager.SendChamberState(
                    player.ProfileId, fc.Weapon.Id, chamberFilled: true);
            }
        }

        [PatchPrefix]
        private static bool Prefix(GamePlayerOwner __instance, ECommand command)
        {
            try
            {
                if (!Plugin._EnableManualChambering.Value && !Plugin._EnableManualBoltAction.Value && !Plugin._EnableManualPumpAction.Value) return true;

                if (command == ECommand.UnloadMagazine)
                {
                    var player = __instance.Player;
                    if (player != null && player.IsYourPlayer)
                    {
                        StanceManager.StartActionStance();
                    }
                }

                if (command == ECommand.ChamberUnload)
                {
                    var player = __instance.Player;
                    if (player == null || !player.IsYourPlayer) return true;

                    var fc = player.HandsController as Player.FirearmController;
                    if (fc == null || fc.Weapon == null) return true;

                    // CR-03-02: Se a arma estiver em pane mecânica (Jam, Feed, Misfire), preserva o pipeline vanilla
                    if (fc.Weapon.MalfState.State != Weapon.EMalfunctionState.None) return true;

                    // Ferrolho MANTIDO ABERTO na recarga: o Shift + T "aperta a trava" (estado nativo do animator).
                    if (ManualChamberingState.SlideHeldOpen.Contains(fc.Weapon.Id) && !(fc.CurrentOperation is DefaultWeaponOpClass)
                        && HoldOpenReload.CanPlayRelease(fc))
                    {
                        if (fc.IsAiming) fc.ToggleAim();
                        StanceManager.StartActionStance();
                        var rcomp = player.gameObject.GetOrAddComponent<ManualChamberingComponent>();
                        rcomp.Player = player;
                        rcomp.FirearmController = fc;
                        rcomp.WeaponStateClass = null;
                        rcomp.Bullet = null;
                        rcomp.PendingCycleWeaponId = fc.Weapon.Id;
                        rcomp.ReleaseSlideMode = true;
                        rcomp.Phase = 1;
                        rcomp.Timer = 0f;
                        return false;
                    }

                    // Ciclo manual PENDENTE (ferrolho retido após o tiro, mão já no Idle): toca só a animação.
                    if (ManualChamberingState.IsPending(fc.Weapon) && !(fc.CurrentOperation is DefaultWeaponOpClass))
                    {
                        if (fc.IsAiming) fc.ToggleAim();
                        StanceManager.StartActionStance();
                        var pcomp = player.gameObject.GetOrAddComponent<ManualChamberingComponent>();
                        pcomp.Player = player;
                        pcomp.FirearmController = fc;
                        pcomp.WeaponStateClass = null;
                        pcomp.Bullet = null;
                        pcomp.PendingCycleWeaponId = fc.Weapon.Id;
                        pcomp.ReleaseSlideMode = false;
                        pcomp.CockHammerMode = fc.Weapon is RevolverItemClass;
                        pcomp.Phase = 1;
                        pcomp.Timer = 0f;
                        return false;
                    }

                    // Caso 1: Sniper Bolt Action OU Escopeta Pump aguardando ciclo manual via comando de câmara
                    if ((Plugin._EnableManualBoltAction.Value || Plugin._EnableManualPumpAction.Value) && fc.Weapon.BoltAction && fc.CurrentOperation is DefaultWeaponOpClass boltOp)
                    {
                        Plugin.Logger.LogInfo("[ManualChamber] Ciclando ferrolho/bomba manual via comando de câmara");
                        StanceManager.StartActionStance();
                        ManualChamberingState.AllowManualBoltActionCycle = true;
                        boltOp.FirearmsAnimator_0.SetBoltActionReload(true);
                        if (boltOp is ClientBoltOpClass clientBoltOp)
                        {
                            clientBoltOp.method_14(true);
                        }
                        ManualChamberingState.AllowManualBoltActionCycle = false;
                        return false;
                    }

                    if (!Plugin._EnableManualChambering.Value) return true;

                    if (fc.Weapon.HasChambers && fc.Weapon.Chambers.Length == 1)
                    {
                        // Verifica se a câmara contém QUALQUER item físico (bala viva OU cápsula deflagrada)
                        bool chamberHasItem = fc.Weapon.FirstLoadedChamberSlot?.ContainedItem != null;
                        if (!chamberHasItem)
                        {
                            var mag = fc.Weapon.GetCurrentMagazine();
                            if (mag != null && mag.Count > 0)
                            {
                                if (fc.IsAiming) fc.ToggleAim();
                                RechamberRound(fc, player);
                                return false; 
                            }
                            else
                            {
                                // Dry Rack (ciclo de manuseio no seco com magazine vazio ou ausente)
                                if (fc.IsAiming) fc.ToggleAim();
                                StanceManager.StartActionStance();
                                var comp = player.gameObject.GetOrAddComponent<ManualChamberingComponent>();
                                comp.Player = player;
                                comp.FirearmController = fc;
                                comp.WeaponStateClass = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();
                                comp.Bullet = null;
                                comp.PendingCycleWeaponId = null;
                                comp.ReleaseSlideMode = false;
                                comp.Phase = 1;
                                comp.Timer = 0f;
                                return false;
                            }
                        }
                        else
                        {
                            // Esvaziamento nativo de câmara (bala viva OU cápsula deflagrada):
                            // NUNCA bloqueia. Deixa o pipeline do EFT executar o descarregamento nativo (GClass2024 / Rechamber)
                            Plugin.Logger.LogInfo("[ManualChamber] Câmara ocupada (bala ou cápsula). Permitindo esvaziamento nativo EFT.");
                            if (fc.IsAiming) fc.ToggleAim();
                            StanceManager.StartActionStance();
                            return true;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex) { Plugin.Logger.LogError($"[ManualChamber] ChamberInput {ex.Message}"); return true; }
        }
    }

    /// <summary>
    /// CR-03-03: Garante que o interior da câmara seja visualmente limpo antes de abrir o ferrolho
    /// na inspeção de câmara (CheckChamber), destruindo modelos 3D residuais quando a câmara estiver vazia.
    /// </summary>
    public class ChamberCheckModelCleanupPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponOpClass), nameof(IdleWeaponOpClass.CheckChamber));
        }

        [PatchPrefix]
        private static void Prefix(IdleWeaponOpClass __instance)
        {
            try
            {
                var fc = __instance.FirearmController_0;
                if (fc != null && fc.Weapon != null && fc.Weapon.ChamberAmmoCount == 0)
                {
                    ManualChamberingPatches.CleanResidualChamberModel(fc);
                }

                // Ciclo pendente: ao abrir o ferrolho o jogador vê o estojo deflagrado na câmara (a câmara lógica
                // já tem o próximo cartucho — ver ManualChamberingState.PendingCycle).
                if (fc != null && fc.Weapon != null && ManualChamberingState.PendingCycle.TryGetValue(fc.Weapon.Id, out var spent) && spent != null)
                {
                    var wm = Traverse.Create(fc).Field("weaponManagerClass").GetValue<WeaponManagerClass>();
                    wm?.SetRoundIntoWeapon(spent, 0);
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// CR-03-03: Limpa modelos 3D residuais quando uma operação de descarregar câmara conclui e retorna para Idle.
    /// </summary>
    public class ChamberUnloadModelCleanupPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player.FirearmController.RechamberOperationClass), nameof(Player.FirearmController.RechamberOperationClass.SwitchToIdle));
        }

        [PatchPostfix]
        private static void Postfix(Player.FirearmController.RechamberOperationClass __instance)
        {
            try
            {
                var fc = __instance.FirearmController_0;
                if (fc != null && fc.Weapon != null)
                {
                    if (fc.Weapon.ChamberAmmoCount == 0)
                    {
                        ManualChamberingPatches.CleanResidualChamberModel(fc);
                    }
                    fc.Weapon.Armed = true;
                    if (fc.FirearmsAnimator != null)
                    {
                        fc.FirearmsAnimator.SetHammerArmed(true);
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Corrige o esvaziamento de câmara quando o carregador está vazio ou ausente (Item_1 == null).
    /// No EFT vanilla, se Item_1 == null, OnShellEjectEvent transiciona prematuramente para Idle
    /// antes do evento RemoveAmmoFromChamber ser disparado, impedindo a remoção da munição da câmara.
    /// Este patch garante que a bala seja removida da câmara, ejetada e o percussor seja engatilhado.
    /// </summary>
    public class RechamberOperationEmptyMagFixPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player.FirearmController.RechamberOperationClass), nameof(Player.FirearmController.RechamberOperationClass.OnShellEjectEvent));
        }

        [PatchPrefix]
        private static void Prefix(Player.FirearmController.RechamberOperationClass __instance)
        {
            try
            {
                if (__instance == null || __instance.Weapon_0 == null) return;

                // Se não há próxima bala para alimentar do magazine (carregador vazio ou ausente)
                if (__instance.Item_1 == null)
                {
                    // Garante a remoção da munição da câmara antes do SwitchToIdle()
                    if (!__instance.Bool_0)
                    {
                        __instance.RemoveAmmoFromChamber();
                    }

                    // Garante que o percussor mecânico seja armado na puxada do ferrolho
                    __instance.Weapon_0.Armed = true;
                    if (__instance.FirearmsAnimator_0 != null)
                    {
                        __instance.FirearmsAnimator_0.SetHammerArmed(true);
                    }

                    // Se a arma possui bolt catch e o magazine está vazio, aciona a trava
                    var currentMag = __instance.Weapon_0.GetCurrentMagazine();
                    bool isExternal = __instance.Weapon_0.ReloadMode == Weapon.EReloadMode.ExternalMagazine || __instance.Weapon_0.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
                    bool hasAmmoInMag = currentMag != null && currentMag.Count > 0;
                    if (__instance.Weapon_0.IsBoltCatch && !hasAmmoInMag && ((isExternal && currentMag != null) || !isExternal))
                    {
                        __instance.OnOnOffBoltCatchEvent(true);
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] RechamberEmptyMagFix: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// CR-03-04: Ativa o modo de repetição manual (BoltAction = true) para escopetas pump-action
    /// quando a opção _EnableManualPumpAction estiver ligada no F12.
    /// </summary>
    public class WeaponBoltActionGetterPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertyGetter(typeof(Weapon), nameof(Weapon.BoltAction));
        }

        [PatchPostfix]
        private static void Postfix(Weapon __instance, ref bool __result)
        {
            try
            {
                if (!__result && Plugin._EnableManualPumpAction != null && Plugin._EnableManualPumpAction.Value)
                {
                    if (ManualChamberingPatches.IsPumpActionShotgun(__instance))
                    {
                        __result = true;
                    }
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// Ao pressionar o gatilho com câmara vazia (ou com ciclo manual pendente) garante o clique seco a cada tentativa.
    /// O estado do cão (Armed) NÃO é alterado aqui: é o animator/clipe que desarma (evento Disarm) e escolhe entre
    /// o clique armado (gatilho + cão) e o desarmado (só gatilho).
    /// </summary>
    public class DryFireFeedbackPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(IdleWeaponOpClass), nameof(IdleWeaponOpClass.SetTriggerPressed));
        }

        [PatchPrefix]
        private static bool Prefix(IdleWeaponOpClass __instance, bool pressed)
        {
            try
            {
                if (!pressed) return true;
                var fc = __instance.FirearmController_0;
                if (fc == null || fc.Weapon == null) return true;
                var player = Traverse.Create(fc).Field<Player>("_player").Value;
                if (player == null || !player.IsYourPlayer) return true;

                // Revólver com o cão baixo (ação simples): o gatilho não faz nada até engatilhar (Shift + T). Em ação dupla
                // dispara normalmente (a pendência cai: o jogador escolheu atirar sem engatilhar).
                if (fc.Weapon is RevolverItemClass && ManualChamberingState.IsPending(fc.Weapon))
                {
                    if (fc.Weapon.FireMode.FireMode == Weapon.EFireMode.doubleaction)
                    {
                        ManualChamberingState.PendingCycle.Remove(fc.Weapon.Id);
                        ManualRevolverHammer.SyncCamora(fc);
                        return true;
                    }
                    return false;
                }

                // Ciclo manual pendente: o gatilho não dispara até puxar o ferrolho (Shift + T). Só o clique seco.
                if (ManualChamberingState.IsPending(fc.Weapon))
                {
                    try
                    {
                        // A câmara lógica já tem o próximo cartucho, então o animator estaria em AmmoInChamber=1 e iria
                        // para o estado FIRE. O DRY FIRE exige AmmoInChamber < 1: informamos 0 só no clique (o vanilla
                        // restaura o valor real no soltar do gatilho) e acionamos o clique seco como no fluxo de câmara vazia.
                        fc.FirearmsAnimator.SetAmmoInChamber(0f);
                        fc.FirearmsAnimator.SetFire(true);
                        fc.IsTriggerPressed = true;
                        // NÃO desarmamos o cão aqui: o animator escolhe o clique pelo parâmetro Armed — armado = estado DRY FIRE
                        // (som do gatilho + som do cão, e o evento Disarm do próprio clipe desarma); desarmado = DRY FIRE
                        // DISARMED (só o som do gatilho). Desarmar antes fazia todo clique tocar só a variante "desarmada".
                        Plugin.Logger.LogDebug("[ManualChamber] Dry Fire (ciclo pendente): cão " + (fc.Weapon.Armed ? "ARMADO (2 sons)" : "desarmado (só gatilho)"));
                        fc.DryShot();
                    }
                    catch { }
                    return false;
                }

                if (fc.Weapon.HasChambers && fc.Weapon.ChamberAmmoCount == 0 && fc.Weapon.MalfState.State == Weapon.EMalfunctionState.None)
                {
                    // O vanilla já modela o clique: cão armado = som do gatilho + som do cão e o evento Disarm do clipe
                    // desarma; cão desarmado = só o som do gatilho (VPO: estado DRY FIRE DISARMED). Antes este patch
                    // desarmava o cão ANTES da animação, então o clique "armado" (dois sons) nunca era ouvido.
                    Plugin.Logger.LogDebug("[ManualChamber] Dry Fire: cão " + (fc.Weapon.Armed ? "ARMADO (2 sons)" : "desarmado (só gatilho)"));
                    return true;
                }
            }
            catch { }
            return true;
        }
    }

    /// <summary>
    /// Impede que o Animation Event IEventsConsumerOnArm() da inspeção de câmara (CheckChamber)
    /// arme indevidamente o cão quando a arma já estava desarmada (após Dry Fire).
    /// O cão só deve ser rearmado ao puxar o ferrolho até o fim (Dry Rack / Esvaziar câmara ou disparo real).
    /// </summary>
    public class CheckChamberArmPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.IEventsConsumerOnArm));
        }

        [PatchPrefix]
        private static bool Prefix(Player.FirearmController __instance)
        {
            try
            {
                if (__instance == null || __instance.Weapon == null) return true;

                // Se a operação atual for CheckChamber (GClass2038 do tipo CheckChamber)
                if (__instance.CurrentOperation is Player.FirearmController.GClass2038 utilityOp
                    && utilityOp.EutilityType_0 == Player.FirearmController.GClass2038.EUtilityType.CheckChamber)
                {
                    // Se o cão já estava desarmado antes da checagem de câmara, bloqueia o rearme
                    if (!__instance.Weapon.Armed)
                    {
                        Plugin.Logger.LogDebug("[ManualChamber] CheckChamber: suprimindo rearme indevido do cão no press check.");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[ManualChamber] CheckChamberArmPatch: {ex.Message}");
            }
            return true;
        }
    }
}
