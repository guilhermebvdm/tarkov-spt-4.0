using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;
using TRLImmersiveCombatMedicine;
using TRLImmersiveCombatMedicine.Helpers;
using TRLImmersiveCombatMedicine.Fika;

namespace TRLImmersiveCombatMedicine.Trauma
{
    [HarmonyPatch(typeof(Player), "LateUpdate")]
    class MainLoopPatch
    {
        static void Postfix(Player __instance)
        {
            // ref: CR-01-02 (item 028) — conduz a desorientação de bots ANTES do master: desligar o mod no meio do efeito não pode
            // deixar modificador/cap presos. Contador-gated: custo zero fora do efeito.
            if (TraumaBotDaze.ActiveCount > 0 && __instance != null && __instance.IsAI && __instance.HealthController.IsAlive)
                TraumaBotDaze.Tick(__instance, Time.time);

            if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return;
            if (__instance == null || !__instance.HealthController.IsAlive) return;

            string id = __instance.ProfileId;
            float now = Time.time;

            // Verifica se este jogador (seja você ou outro) tem um timer de desmaio ativo
            bool isTimerActive = TraumaState.BlackoutTimers.ContainsKey(id);

            // --- LÓGICA DE DESMAIO (BLACKOUT) ---
            if (TRLImmersiveCombatMedicinePlugin.ConfigBlackoutEnabled.Value && isTimerActive)
            {
                // CASO 1: AINDA ESTÁ DESMAIADO
                if (now < TraumaState.BlackoutTimers[id])
                {
                    // 1. Força a postura deitada
                    if (__instance.IsAI && __instance.AIData?.BotOwner != null)
                    {
                        AggroHelper.PauseBot(__instance);
                        // v1.21.3: o ICM prevalece sobre a IA — o bot desmaiado não anda nem atira (antes o SAIN o fazia rastejar depois de 2–3 s)
                        BotOwner bo = __instance.AIData.BotOwner;
                        bo.Mover?.MovementPause(0.5f);   // ref: BotMover.cs:392
                        bo.ShootData?.BlockFor(0.3f);    // ref: ShootData.cs:339
                    }
                    
                    if (!__instance.MovementContext.IsInPronePose)
                    {
                        __instance.MovementContext.IsInPronePose = true;
                    }

                    // 3. Força arma baixada e sem stamina visual
                    if (__instance.HandsController is IFirearmHandsController firearm) firearm.SetAim(false);
                    if (__instance.Physical != null)
                    {
                        __instance.Physical.Stamina.Current = 0f;
                        __instance.Physical.HandsStamina.Current = 0f;
                    }

                    // 4. Segurança Local (Redundância para o Bot não atirar)
                    if (!__instance.IsAI) AggroHelper.NeutralizeAggro(__instance);
                }
                // CASO 2: ACABOU O TEMPO (ACORDANDO)
                else
                {
                    // Limpa os timers de blackout (MAS mantém em FaintedPlayerIds e GraceTimers!)
                    TraumaState.BlackoutTimers.Remove(id);
                    TraumaState.BlackoutStartTimes.Remove(id);

                    // Lógica de recuperação (Levantar ou ficar deitado)
                    if (__instance.IsAI && __instance.AIData?.BotOwner != null)
                    {
                        AggroHelper.UnpauseBot(__instance);
                        // v1.21.3: diagnóstico — quanto o bot se deslocou durante o desmaio (deve ser ~0)
                        if (TraumaState.BotFaintStartPos.TryGetValue(id, out Vector3 startPos))
                        {
                            float moved = Vector3.Distance(startPos, __instance.Transform.position);
                            if (moved > 0.5f) TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Blackout] bot {id} se deslocou {moved:0.0} m durante o desmaio (a IA ainda o mexeu)");
                            TraumaState.BotFaintStartPos.Remove(id);
                        }

                        // ref: CR-01-19 — bot não tem grace period (o branch de grace é
                        // !IsAI): sem esta remoção, todo bot que desmaiou uma vez ficava
                        // PERMANENTEMENTE em FaintedPlayerIds — invisível aos outros bots.
                        // ref: CR-02 — via SyncFaintStatus(false) para TAMBÉM avisar os
                        // peers (o true do desmaio do bot é broadcast; sem o false, os
                        // clients ficavam com espelho órfão e o bot permanentemente mudo).
                        FikaBridge.SyncFaintStatus(__instance, false);
                        TraumaState.GraceTimers.Remove(id);
                        // ref: CR-04-13 — cooldown de re-desmaio do bot (sem grace,
                        // um hit forte no frame do wake re-derrubava em loop)
                        TraumaState.BotFaintCooldowns[id] = now + 8f;

                        if (__instance.Physical != null) __instance.Physical.Stamina.Current = __instance.Physical.Stamina.TotalCapacity;

                        // ref: item 028 — bot acorda desorientado (no-op se desligado ou intensidade 0)
                        TraumaBotDaze.Begin(__instance, now);
                    }
                    else
                    {
                        // Jogador humano acorda, mas sem stamina
                        if (__instance.Physical != null) __instance.Physical.Stamina.Current = 0f;

                        // ref: CR-04 — grace de 5s ancorado no WAKE (idempotente com o
                        // WakeLocalPlayer do Plugin; requisito: proteção começa com o
                        // jogador já consciente e controlando)
                        TraumaState.GraceTimers[id] = now + 5f;
                    }
                }
            }
            // Limpeza de segurança (caso desative o mod no meio da raid)
            else if (!TRLImmersiveCombatMedicinePlugin.ConfigBlackoutEnabled.Value && isTimerActive)
            {
                TraumaState.BlackoutTimers.Remove(id);
                TraumaState.BlackoutStartTimes.Remove(id);
            }

            // --- OUTRAS MECÂNICAS ---

            // Grace Period (Tempo de graça pós-acordar)
            if (!__instance.IsAI && TraumaState.GraceTimers.ContainsKey(id))
            {
                if (now > TraumaState.GraceTimers[id])
                {
                    TraumaState.GraceTimers.Remove(id);
                    FikaBridge.SyncFaintStatus(__instance, false);
                    AggroHelper.RestoreAggro(__instance);
                }
                else
                {
                    AggroHelper.NeutralizeAggro(__instance);
                }
            }
        }
    }
}
