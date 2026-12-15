using EFT;
using TRLImmersiveCombatMedicine.Fika;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 034 — o bloco do desmaio que vivia inline no Postfix de DamageTriggerPatch (itens 007/008), EXTRAÍDO sem mudar o comportamento, para ser
    /// reusado pelo desmaio por esforço e pelo apagão da 3ª concussão. O Postfix de dano chama TraumaFaint.Start(player, "dano") no ramo shouldFaint.
    /// </summary>
    internal static class TraumaFaint
    {
        /// <summary>reason só para o log ("dano", "esforço", "apagão (3ª concussão)").</summary>
        internal static void Start(Player player, string reason)
        {
            if (player == null) return;
            string id = player.ProfileId;
            float now = Time.time;
            // guarda de reentrada (o Postfix de dano já checa antes; os novos chamadores — esforço e apagão — passam por aqui)
            if (TraumaState.BlackoutTimers.ContainsKey(id) || TraumaState.FaintedPlayerIds.Contains(id)) return;

            // Configura Timers
            // ref: CR-04 — GraceTimers NÃO nasce aqui: o grace de 5s é ancorado no WAKE (Plugin.WakeLocalPlayer / MainLoopPatch).
            // ref: item 008 — sorteio uniforme min-max; min>max (config inválida) normalizado via Mathf.Min/Max; Random.Range(float,float) é
            // inclusivo nos DOIS extremos (com min==max devolve exatamente esse valor). Wake, rampa visual, contusion, pacote de sync e espelhos
            // derivam do deadline gravado em BlackoutTimers.
            float configuredMin = TRLImmersiveCombatMedicinePlugin.ConfigBlackoutDurationMin.Value;
            float configuredMax = TRLImmersiveCombatMedicinePlugin.ConfigBlackoutDurationMax.Value;
            float rollMin = Mathf.Min(configuredMin, configuredMax);
            float rollMax = Mathf.Max(configuredMin, configuredMax);
            float duration = Random.Range(rollMin, rollMax); // ref: MedicalLogic.cs:366 — mesmo idioma (Range, não .value)
            TraumaState.BlackoutTimers[id] = now + duration;
            TraumaState.BlackoutStartTimes[id] = now;
            if (player.IsAI) TraumaState.BotFaintStartPos[id] = player.Transform.position; // diagnóstico do deslocamento durante o desmaio
            if (player.IsYourPlayer) TraumaState.BlackoutAudioDelay = TRLImmersiveCombatMedicinePlugin.ConfigBlackoutAudioDelay.Value; // item 027: capturado na entrada

            // ref: item 008 — log de verificação estatística (1 evento por desmaio)
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Blackout] {id} duração sorteada: {duration:F1}s ({reason}; min={rollMin:F0} max={rollMax:F0})");

            // Efeitos Locais
            // ref: CR-04-12 — SEM DoStun no entry: o ToggleDowned do frame seguinte pausava o efeito e o RETOMAVA no wake (~2-4s de
            // "tela suja" pós-consciência). O impacto visual do blackout já vem do DeathFade/FastBlur do Fika.
            if (player.Physical != null) player.Physical.Stamina.Current = 0f;

            // Guarda de escada: se o jogador desmaiar enquanto escala (Climbable Ladders), remove o controller para que a gravidade atue
            // e o jogador caia ao solo naturalmente.
            var ladderController = player.gameObject.GetComponent("PlayerLadderController");
            if (ladderController != null)
            {
                Object.Destroy(ladderController);
                player.MovementContext.ResetFlying();
            }

            bool wasProne = player.MovementContext.IsInPronePose;
            player.MovementContext.IsInPronePose = true;
            if (!wasProne && player.MovementContext.IsInPronePose) TraumaPose.PlayDive(player, "desmaio"); // item: mergulho ao desmaiar (se o prone foi aceito)
            if (player.HandsController is IFirearmHandsController firearm) firearm.SetAim(false);

            // Sincroniza o status "Desmaiado" via Fika (ou localmente): coloca o ID na lista negra dos bots no Host
            FikaBridge.SyncFaintStatus(player, true);

            // ref: item 033/034 — o desmaio prevalece: marca o instante (o 2º Postfix de ApplyDamageInfo ignora este golpe) e encerra o choque
            TraumaState.LastFaintAt[id] = now;
            if (player.IsYourPlayer)
            {
                ConcussionShockMeter.OnFaintStarted();
                // item 027: a concussão visual (sem zunido) ANTES de escurecer, enquanto o personagem cai; o escurecimento do FIKA espera o lead (Plugin.Update)
                float lead = TRLImmersiveCombatMedicinePlugin.ConfigBlackoutBlurLead.Value;
                TraumaState.BlackoutBlurLead = lead;
                if (lead > 0.01f && PlayerGate.IsFikaPlayer(player)) ConcussionShockMeter.StartFaintLead(lead);
            }
        }
    }
}
