using HarmonyLib;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using BepInEx.Logging;
using System;
using System.Reflection;
using TRLImmersiveCombatMedicine;
using TRLImmersiveCombatMedicine.Helpers;

namespace TRLImmersiveCombatMedicine.Medical
{
    /// <summary>
    /// Harmony Prefix em Player.MedsController.ObservedMedsControllerClass.method_5
    /// Redireciona DoMedEffect para o paciente e faz bridge do EffectRemovedEvent.
    /// </summary>
    [HarmonyPatch]
    public static class MedicHealPatch
    {
        private static ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("BandAid_Patch");

        public static bool IsRedirectingHeal = false;
        public static Player CurrentPatient = null;

        // Timestamp para diagnóstico de timing
        public static float RedirectStartTime = 0f;

        // Flag para bloquear method_5 "fantasma" após cleanup
        // Fica true durante toda a operação de cura, incluindo a transição
        public static bool BandAidHealActive = false;

        // 077 — velocidade EXTRA da animação de cura de ALIADO (setada pelo HealRoutine antes de SetInHands;
        // 1 = sem efeito). É 1/timeMult: se o operador é Médico com Swift Surgeon (efeito ×0.5), a animação corre
        // ~2× mais rápido, casando com o UseTime encurtado do ICM. Multiplica o valor-base de SetUseTimeMultiplier.
        public static float AllyAnimSpeedMult = 1f;

        private static MethodInfo _method8Cached = null;
        private static MethodInfo _method9Cached = null;
        private static object _currentObservedMedsControllerClass = null;
        private static IHealthController _subscribedPatientHc = null;

        // 022 — XP de HP restaurado (ExpForHeal), acumulado em FLOAT durante toda a operação de
        // cura atual e truncado para int UMA ÚNICA VEZ em CleanupPatientSubscription. Truncar por
        // tick perderia quase todo o XP em curas graduais pequenas (mesmo padrão do vanilla,
        // ref: Assembly-CSharp/GClass2266.cs:256-264, method_1 — acumula em Float_0, trunca 1x).
        private static float _pendingHealthXp = 0f;

        // Fix Salewa (sessão 2026-07-12): quando o DoMedEffect redirecionado ao paciente
        // retorna não-null, o MedEffect NATIVO já cura HP ao longo do tempo, remove
        // bleeds/fraturas no Residue() e consome HpResource do item. O HealRoutine
        // consulta esta flag para NÃO aplicar MedicalLogic.ApplyTreatment em dobro.
        public static bool NativeMedEffectApplied = false;

        // ref: CR-03 — última parte aplicada pelo redirect (p/ toast de conclusão)
        public static EBodyPart LastAppliedPart = EBodyPart.Common;

        // Cache de reflection (csharp-best-practices §3): resolvido 1x por tipo.
        // Nomes reais no SPT 4.0 são PascalCase (públicos: MedsController_0/Queue_0/Float_0,
        // Player.cs:19444/19453/19456); camelCase mantido como fallback + resolução por
        // TIPO como rede final (rename-proof entre builds do EFT).
        private static Type _fieldsOwnerType;
        private static FieldInfo _fiMedsController, _fiQueue, _fiFloat, _fiFirearmsAnimator;

        private static void EnsureFieldCache(Type owner)
        {
            if (_fieldsOwnerType == owner) return;
            _fieldsOwnerType = owner;
            _fiMedsController = ResolveField(owner, "MedsController_0", "medsController_0", typeof(Player.MedsController));
            _fiQueue = ResolveField(owner, "Queue_0", "queue_0", typeof(System.Collections.Generic.Queue<EBodyPart>));
            _fiFloat = ResolveField(owner, "Float_0", "float_0", typeof(float));
            _fiFirearmsAnimator = AccessTools.Field(typeof(Player.MedsController), "firearmsAnimator_0") 
                               ?? AccessTools.Field(typeof(Player.MedsController), "_firearmsAnimator");
        }

        private static FieldInfo ResolveField(Type owner, string pascalName, string camelName, Type fieldType)
        {
            var fi = AccessTools.Field(owner, pascalName) ?? AccessTools.Field(owner, camelName);
            if (fi == null)
            {
                foreach (var f in owner.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (f.FieldType == fieldType) { fi = f; break; }
                }
            }
            return fi;
        }

        private static readonly EBodyPart[] AllBodyParts = new EBodyPart[]
        {
            EBodyPart.Head, EBodyPart.Chest, EBodyPart.Stomach,
            EBodyPart.LeftArm, EBodyPart.RightArm,
            EBodyPart.LeftLeg, EBodyPart.RightLeg
        };

        static MethodBase TargetMethod()
        {
            Type class1172 = AccessTools.Inner(
                AccessTools.Inner(typeof(Player), "MedsController"),
                "ObservedMedsControllerClass"
            );
            if (class1172 == null) { Logger.LogError("Não encontrou ObservedMedsControllerClass!"); return null; }

            var method = AccessTools.Method(class1172, "method_5");
            if (method == null) { Logger.LogError("Não encontrou method_5!"); return null; }

            _method8Cached = AccessTools.Method(class1172, "method_8");
            _method9Cached = AccessTools.Method(class1172, "method_9");
            Logger.LogInfo($"MedicHealPatch alvo: {method.DeclaringType.FullName}.{method.Name}");
            return method;
        }

        // 022 — mecanismo 1 (HealExperience por efeito curável). Dispara 1x por efeito
        // realmente resolvido (Bleeding/Fracture/Intoxication/Pain), dentro de MedEffect.Residue()
        // no paciente. ref: Assembly-CSharp/EFT.HealthSystem/IHealthController.cs:64 (HealerDoneEvent)
        // ref: Assembly-CSharp/GInterface326.cs (IExperienceHealthEffect.HealExperience)
        private static void OnPatientHealerDone(IEffect effect)
        {
            try
            {
                int amount = (effect as GInterface326)?.HealExperience ?? 0;
                if (amount <= 0) return;

                var doctor = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
                HealXpCredit.CreditHealXp(doctor, amount);
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"OnPatientHealerDone: {ex.Message}");
            }
        }

        // 022 — mecanismo 2 (ExpForHeal por HP restaurado). Só ACUMULA — o crédito real
        // (truncado 1x) acontece em CleanupPatientSubscription, ao fim da operação de cura.
        // ref: Assembly-CSharp/EFT.HealthSystem/IHealthController.cs:50 (HealthChangedEvent)
        // ref: Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs:3933-3954 (ChangeHealth)
        private static void OnPatientHealthChanged(EBodyPart bodyPart, float diff, DamageInfoStruct damageInfo)
        {
            if (diff <= 0f) return; // diff negativo = dano, não cura — não conta pra XP

            try
            {
                // ref: Assembly-CSharp/BackendConfigSettingsClass.cs:2258,642,531 (Experience.Heal.ExpForHeal)
                float expForHeal = Comfort.Common.Singleton<BackendConfigSettingsClass>.Instance.Experience.Heal.ExpForHeal;
                _pendingHealthXp += expForHeal * diff;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"OnPatientHealthChanged: {ex.Message}");
            }
        }

        private static void OnPatientEffectRemoved(IEffect effect)
        {
            // ref: CR-01-08 — o method_8 vanilla reage a GInterface376 (marcador do
            // MedEffect em progresso, Player.cs:19617); GInterface350 é marcador de
            // efeito tipo painkiller (só Berserk implementa) e mantinha o bridge inerte.
            if (!(effect is GInterface376))
                return;

            try
            {
                CleanupPatientSubscription();
                if (_currentObservedMedsControllerClass != null && _method8Cached != null)
                {
                    // G9: Bridge só executa se temos instância válida
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("Bridge: MedEffect do paciente terminou → notificando method_8");
                    _method8Cached.Invoke(_currentObservedMedsControllerClass, new object[] { effect });
                }
                else
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogWarning("Bridge: EffectRemoved mas _currentObservedMedsControllerClass ou _method8Cached é null — ignorando");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Erro no bridge EffectRemoved: {ex.Message}");
            }
        }

        /// <summary>
        /// ref: CR-02 — cancela o MedEffect NATIVO criado no PACIENTE pelo redirect.
        /// Os aborts cancelavam só o controller do MÉDICO (vazio no redirect) — o
        /// paciente continuava curando e o item sendo consumido DEPOIS do "Abortado!".
        /// Paciente local apenas (remoto não tem MedEffect nativo).
        /// </summary>
        private static IEffect _currentPatientEffect;
        private static MethodInfo _forceResidueCached;

        /// <summary>
        /// ref: CR-04-14 — limpeza do rastreamento no SUCESSO da cura: sem isso a
        /// referência estática ao MedEffect (e ao AHC do paciente) atravessava raids
        /// e um abort futuro poderia força-residuar efeito de cura ANTIGA já concluída.
        /// </summary>
        public static void ClearNativeEffectTracking()
        {
            _currentPatientEffect = null;
            NativeMedEffectApplied = false;
        }

        public static void CancelNativePatientEffect()
        {
            if (!NativeMedEffectApplied) return;
            try
            {
                if (_currentPatientEffect != null)
                {
                    if (_forceResidueCached == null)
                        _forceResidueCached = AccessTools.Method(_currentPatientEffect.GetType(), "ForceResidue");
                    _forceResidueCached.Invoke(_currentPatientEffect, null);
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("CancelNativePatientEffect: MedEffect DO redirect força-residuado (cancel direcionado).");
                }
                else
                {
                    // Fallback: referência perdida — cancel blanket (comportamento antigo)
                    CurrentPatient?.ActiveHealthController?.CancelApplyingItem();
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogWarning("CancelNativePatientEffect: sem referência do efeito — CancelApplyingItem blanket usado como fallback.");
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"CancelNativePatientEffect: {ex.Message}");
            }
            _currentPatientEffect = null;
            NativeMedEffectApplied = false;
        }

        /// <summary>
        /// true se a instância é a operação de meds que ESTE redirect está acompanhando.
        /// Usado pelo AnimCleanupPatch para ignorar method_9 de operações de bots/peers.
        /// </summary>
        public static bool IsCurrentInstance(object instance)
        {
            return instance != null && ReferenceEquals(instance, _currentObservedMedsControllerClass);
        }

        public static void CleanupPatientSubscription()
        {
            if (_subscribedPatientHc != null)
            {
                _subscribedPatientHc.EffectRemovedEvent -= OnPatientEffectRemoved;
                _subscribedPatientHc.HealerDoneEvent -= OnPatientHealerDone;       // 022
                _subscribedPatientHc.HealthChangedEvent -= OnPatientHealthChanged; // 022
                _subscribedPatientHc = null;
            }
            // NÃO limpar _currentObservedMedsControllerClass aqui — pode ser necessário para ForceFinishAnimation

            // 022 — trunca UMA VEZ o XP de HP acumulado na operação que está terminando
            // (mesmo padrão do vanilla method_1, GClass2266.cs:256-264: acumula em float,
            // trunca 1x). Fora do guard acima de propósito — roda mesmo em double-cleanup.
            if (_pendingHealthXp > 0f)
            {
                int flushed = (int)_pendingHealthXp;
                if (flushed > 0)
                {
                    var doctor = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
                    HealXpCredit.CreditHealXp(doctor, flushed);
                }
                _pendingHealthXp = 0f;
            }
        }

        /// <summary>
        /// Força finalização da animação chamando method_9 diretamente.
        /// Usado pelo HealRoutine quando não há MedEffect ativo (DoMedEffect retornou null).
        /// </summary>
        public static void ForceFinishAnimation()
        {
            if (_currentObservedMedsControllerClass != null && _method9Cached != null)
            {
                try
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("ForceFinishAnimation: chamando method_9 diretamente");
                    _method9Cached.Invoke(_currentObservedMedsControllerClass, null);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"ForceFinishAnimation erro: {ex.Message}");
                }
            }
            _currentObservedMedsControllerClass = null;
            BandAidHealActive = false;
        }

        /// <summary>
        /// Resolve o Player dono da operação de meds (via MedsController_0._player).
        /// null se não conseguir resolver.
        /// </summary>
        internal static Player ResolveOperationOwner(object __instance)
        {
            try
            {
                EnsureFieldCache(__instance.GetType());
                if (_fiMedsController == null) return null;
                var medsController = _fiMedsController.GetValue(__instance);
                if (medsController == null) return null;
                var playerField = AccessTools.Field(typeof(Player.ItemHandsController), "_player");
                return playerField?.GetValue(medsController) as Player;
            }
            catch { return null; }
        }

        static bool Prefix(object __instance)
        {
            // ref: fix mão travada 2026-07-12 — bots (e peers) usam o MESMO
            // ObservedMedsControllerClass para os meds DELES. Interceptar operação
            // alheia sobrescrevia _currentObservedMedsControllerClass com a instância
            // do bot → ForceFinishAnimation finalizava a operação errada e a do médico
            // ficava órfã (mão presa até o HANB). Só interceptamos o MainPlayer.
            Player operationOwner = ResolveOperationOwner(__instance);
            var localMainPlayer = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
            bool isDoctorOperation = operationOwner != null && localMainPlayer != null && operationOwner == localMainPlayer;

            // ref: CR-02 — FAIL-CLOSED durante redirect: se os campos foram renomeados
            // (update do EFT) e o owner não resolve, devolver ao original durante um
            // redirect ativo executaria DoMedEffect no MÉDICO + dupla aplicação no
            // wake do HealRoutine. Bloquear e logar é o modo de falha seguro.
            if (operationOwner == null && (IsRedirectingHeal || BandAidHealActive))
            {
                Logger.LogError("method_5: ownership guard DEGRADADO (owner não resolvido — campos renomeados?) durante redirect — bloqueando operação por segurança.");
                return false;
            }

            // Diagnóstico sob debug toggle
            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
            {
                float timeSinceRedirect = UnityEngine.Time.time - RedirectStartTime;
                Logger.LogInfo($"🔍 method_5 | owner={operationOwner?.Profile?.Nickname ?? "?"} | doutorOp={isDoctorOperation} | IsRedirecting={IsRedirectingHeal} | BandAidActive={BandAidHealActive} | Patient={CurrentPatient?.Profile?.Nickname ?? "null"} | T+{timeSinceRedirect:F1}s");
            }

            if (!isDoctorOperation)
                return true; // meds de bot/peer: nunca interceptar nem bloquear

            if (!IsRedirectingHeal || CurrentPatient == null)
            {
                // G5: Se BandAidHealActive=true, bloquear self-heal vanilla DO MÉDICO
                // para evitar que _currentObservedMedsControllerClass seja sobrescrito por outra instância
                if (BandAidHealActive)
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("method_5: BLOQUEADO (BandAidHealActive — protegendo _currentObservedMedsControllerClass)");
                    return false;
                }
                return true;
            }

            try
            {
                EnsureFieldCache(__instance.GetType());
                if (_fiMedsController == null) { Logger.LogWarning("Campo MedsController não encontrado (nome nem tipo)"); return true; }
                var medsController = _fiMedsController.GetValue(__instance);

                var doctor = operationOwner;

                var item = ((Player.AbstractHandsController)medsController).Item;
                if (item == null) { Logger.LogWarning("Item é null"); return true; }

                var queue = _fiQueue != null
                    ? (System.Collections.Generic.Queue<EBodyPart>)_fiQueue.GetValue(__instance)
                    : null;
                EBodyPart bodyPart1 = EBodyPart.Common;
                if (queue != null && queue.Count > 0)
                    bodyPart1 = queue.Peek();

                // Sem o campo de amount, passar null deixa o jogo decidir pelo item
                float? amount = _fiFloat != null ? (float?)(float)_fiFloat.GetValue(__instance) : null;

                var patientHc = CurrentPatient.ActiveHealthController;

                // === PACIENTE REMOTO OU BOT LOCAL (IsAI): não injetar MedEffect nativo ===
                // - ObservedCoopPlayer não tem ActiveHC → DoMedEffect impossível.
                // - Bot local (IsAI): injetar MedEffect nativo no ActiveHC do bot faz a IA/HandsController do bot
                //   repetir a animação de medkit e travar as mãos dele ao finalizar sem possuir o item.
                // A animação roda normalmente no médico, e MedicalLogic.ApplyTreatment aplica o tratamento no final.
                if (patientHc == null || CurrentPatient.IsAI)
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo($"Paciente remoto ({CurrentPatient.Profile?.Nickname}) — sem ActiveHC. Animação sem MedEffect.");
                    _currentObservedMedsControllerClass = __instance;

                    if (_fiFirearmsAnimator != null)
                    {
                        var anim = _fiFirearmsAnimator.GetValue(medsController);
                        if (anim != null)
                        {
                            var setMult = AccessTools.Method(anim.GetType(), "SetUseTimeMultiplier");
                            setMult?.Invoke(anim, new object[] { 1f * AllyAnimSpeedMult });   // 077 — acelera se Médico
                        }
                    }

                    var method6Remote = AccessTools.Method(__instance.GetType(), "method_6");
                    method6Remote?.Invoke(__instance, null);

                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("✅ Animação para paciente remoto — ForceFinishAnimation será chamado após UseTime");
                    return false;
                }

                if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                    Logger.LogInfo($"method_5: DoMedEffect no paciente {CurrentPatient.Profile.Nickname} | bodyPart={bodyPart1} | amount={(amount.HasValue ? amount.Value.ToString("F1") : "auto")} | item={item.ShortName.Localized()}");

                EBodyPart appliedPart = bodyPart1;
                IEffect result = patientHc.DoMedEffect(item, bodyPart1, amount);

                if (result == null)
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo($"DoMedEffect retornou NULL para bodyPart={bodyPart1} — tentando fallback...");
                    foreach (var bp in AllBodyParts)
                    {
                        result = patientHc.DoMedEffect(item, bp, amount);
                        if (result != null)
                        {
                            appliedPart = bp;
                            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                                Logger.LogInfo($"✅ Cura redirecionada para {CurrentPatient.Profile.Nickname} em {bp} (fallback)");
                            break;
                        }
                    }
                }
                else
                {
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo($"✅ Cura redirecionada para {CurrentPatient.Profile.Nickname} em {bodyPart1}");
                }

                if (result == null)
                {
                    // DoMedEffect falhou em todas as body parts.
                    // NÃO retornar true (original rodaria → DoMedEffect no médico → null → animação cancela!)
                    // Em vez disso, manter a animação tocando sem MedEffect.
                    // O tratamento real será aplicado por MedicalLogic.ApplyTreatment no final do HealRoutine.
                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("DoMedEffect NULL em todas body parts — mantendo animação sem MedEffect");
                    
                    // Armazenar instância para ForceFinishAnimation poder chamar method_9 depois
                    _currentObservedMedsControllerClass = __instance;

                    if (_fiFirearmsAnimator != null)
                    {
                        var animator2 = _fiFirearmsAnimator.GetValue(medsController);
                        if (animator2 != null)
                        {
                            var setMultMethod2 = AccessTools.Method(animator2.GetType(), "SetUseTimeMultiplier");
                            setMultMethod2?.Invoke(animator2, new object[] { 1f * AllyAnimSpeedMult });   // 077
                        }
                    }

                    var method6Alt = AccessTools.Method(__instance.GetType(), "method_6");
                    method6Alt?.Invoke(__instance, null);

                    if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                        Logger.LogInfo("✅ Animação mantida (sem MedEffect) — ForceFinishAnimation será chamado após UseTime");
                    return false;
                }

                // MedEffect nativo criado no paciente → HealRoutine NÃO deve duplicar
                // via MedicalLogic.ApplyTreatment (cura + consumo aconteceriam 2x).
                NativeMedEffectApplied = true;
                _currentPatientEffect = result; // ref: CR-03-02 — p/ cancel direcionado

                // Feedback do membro-alvo no HUD: se aplicou em Common, o jogo escolheu
                // a parte internamente — IEffect expõe BodyPart tipado (ref: CR-03,
                // reflection era desnecessária).
                if (appliedPart == EBodyPart.Common && result != null)
                {
                    try { appliedPart = result.BodyPart; } catch { }
                }
                LastAppliedPart = appliedPart;
                BandAidUI.Instance?.ShowTreatment(appliedPart, item.ShortName?.Localized());

                // Bridge: subscrever EffectRemovedEvent do paciente
                CleanupPatientSubscription();
                _currentObservedMedsControllerClass = __instance;
                _subscribedPatientHc = CurrentPatient.HealthController;
                _subscribedPatientHc.EffectRemovedEvent += OnPatientEffectRemoved;
                _subscribedPatientHc.HealerDoneEvent += OnPatientHealerDone;       // 022 — XP de efeito
                _subscribedPatientHc.HealthChangedEvent += OnPatientHealthChanged; // 022 — XP de HP
                _pendingHealthXp = 0f; // 022 — nova operação de cura começa do zero

                // Replicar "else" do method_5 original
                float num = doctor.Skills.SurgerySpeed.Value / 100f;
                EBodyPart checkPart = bodyPart1;
                if (bodyPart1 == EBodyPart.Common && queue != null && queue.Count > 0)
                    checkPart = queue.Peek();

                try
                {
                    ValueStruct bodyPartHealth = CurrentPatient.HealthController.GetBodyPartHealth(checkPart);
                    if ((double)bodyPartHealth.Maximum - (double)bodyPartHealth.Current < 10.0)
                        num += 0.2f;
                }
                catch { }

                if (_fiFirearmsAnimator != null)
                {
                    var animator = _fiFirearmsAnimator.GetValue(medsController);
                    if (animator != null)
                    {
                        var setMultMethod = AccessTools.Method(animator.GetType(), "SetUseTimeMultiplier");
                        setMultMethod?.Invoke(animator, new object[] { (1f + num) * AllyAnimSpeedMult });   // 077
                    }
                }

                var method6 = AccessTools.Method(__instance.GetType(), "method_6");
                method6?.Invoke(__instance, null);

                if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                    Logger.LogInfo("✅ method_5 redirecionado com sucesso — animação continua");
                return false;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Erro no MedicHealPatch: {ex}");
                return true;
            }
        }
    }

    /// <summary>
    /// Postfix em ObservedMedsControllerClass.method_9 (cleanup/finalização).
    /// Reseta IsRedirectingHeal quando method_9 executa durante redirect.
    /// Também loga stack trace para diagnóstico.
    /// </summary>
    [HarmonyPatch]
    public static class AnimCleanupPatch
    {
        private static ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("BandAid_SPY");

        static MethodBase TargetMethod()
        {
            Type class1172 = AccessTools.Inner(
                AccessTools.Inner(typeof(Player), "MedsController"),
                "ObservedMedsControllerClass"
            );
            return AccessTools.Method(class1172, "method_9");
        }

        [HarmonyPostfix]
        static void Postfix(object __instance)
        {
            float timeSinceRedirect = UnityEngine.Time.time - MedicHealPatch.RedirectStartTime;

            if (!MedicHealPatch.IsRedirectingHeal)
            {
                // G4: Não é nosso redirect — early return para evitar triplo reset
                return;
            }

            // ref: fix mão travada 2026-07-12 — method_9 de operação de BOT/peer
            // terminando durante o redirect não pode resetar o estado do médico.
            if (!MedicHealPatch.IsCurrentInstance(__instance))
            {
                if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                    Logger.LogInfo("AnimCleanupPatch: method_9 de outra instância (bot/peer) durante redirect — ignorado.");
                return;
            }

            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
            {
                // Capturar quem chamou method_9
                var stackTrace = new System.Diagnostics.StackTrace(true);
                Logger.LogInfo($"=== 🔍 method_9 (CLEANUP) durante redirect | T+{timeSinceRedirect:F1}s ===");
                for (int i = 0; i < Math.Min(stackTrace.FrameCount, 10); i++)
                {
                    var frame = stackTrace.GetFrame(i);
                    var method = frame.GetMethod();
                    if (method != null)
                        Logger.LogInfo($"  [{i}] {method.DeclaringType?.FullName}.{method.Name}");
                }
                Logger.LogInfo($"=== FIM ===");
            }

            // Limpar estado do redirect
            if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                Logger.LogInfo("AnimCleanupPatch: method_9 executou → IsRedirectingHeal = false");
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();
        }
    }

    /// <summary>
    /// Harmony Prefix em ObservedMedsControllerClass.method_8(IEffect effect).
    /// No EFT Vanilla (Player.cs:19615), method_8 é o callback nativo do EffectRemovedEvent.
    /// Em autocura, method_8 chama method_4() (fila de membros) e, quando vazia, method_9() (cleanup/abort).
    /// Ao curar um aliado, a expiração de efeitos intermediários no paciente (ou efeitos no próprio médico)
    /// disparava este callback e abortava a animação prematuramente no 1º segundo.
    /// Este patch suprime method_8 durante BandAidHealActive, garantindo a duração total da animação.
    /// </summary>
    [HarmonyPatch]
    public static class MedsMethod8Patch
    {
        private static ManualLogSource Logger = BepInEx.Logging.Logger.CreateLogSource("BandAid_Method8");

        static MethodBase TargetMethod()
        {
            Type class1172 = AccessTools.Inner(
                AccessTools.Inner(typeof(Player), "MedsController"),
                "ObservedMedsControllerClass"
            );
            return AccessTools.Method(class1172, "method_8");
        }

        [HarmonyPrefix]
        static bool Prefix(object __instance)
        {
            Player operationOwner = MedicHealPatch.ResolveOperationOwner(__instance);
            var localMainPlayer = Comfort.Common.Singleton<GameWorld>.Instance?.MainPlayer;
            bool isDoctorOperation = operationOwner != null && localMainPlayer != null && operationOwner == localMainPlayer;

            // Se é o médico aplicando cura em aliado via BandAid, suprimir method_8 (que chamaria method_9 prematuramente)
            if (isDoctorOperation && MedicHealPatch.BandAidHealActive)
            {
                if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)
                    Logger.LogInfo("MedsMethod8Patch: method_8 suprimido durante BandAidHealActive (preservando duração integral da animação).");
                return false;
            }
            return true; // Autocura normal e bots seguem fluxo nativo
        }
    }
}
