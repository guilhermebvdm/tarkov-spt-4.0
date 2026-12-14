using System.Collections.Generic;
using BepInEx.Logging;
using System.Reflection;
using EFT;
using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    public static class TraumaState
    {
        public static ManualLogSource Logger;
        public static FieldInfo PlayerField;
        // Acesso rápido (delegate) ao campo _player de MovementContext — hot path do CanSprintPatch; null = usa PlayerField.
        public static AccessTools.FieldRef<MovementContext, Player> PlayerRef;

        // --- LISTA DE IDs DESMAIADOS (HOST AUTHORITY) ---
        // O Host usa isso para filtrar a visao dos bots
        public static HashSet<string> FaintedPlayerIds = new HashSet<string>();

        // Timers normais
        // ref: spec 003 §4 (D10) — ImpactTimers/LegPenaltyTimers/BotLegsBrokenStartTimes removidos junto com o
        // sistema legado de pernas (escritores e consumidores saíram em MovementPatches/HealthPatches/InputPatches)
        // ref: spec 005 §1.7 (D10) — AimingFatigueTimers removido junto com a fadiga de mira legada de braços
        // (escritor único saiu do MovementPatches; o cancela-ADS é do TraumaArmsConsumer, timer por evento)
        public static readonly Dictionary<string, float> BlackoutTimers = new Dictionary<string, float>();
        public static readonly Dictionary<string, float> BlackoutStartTimes = new Dictionary<string, float>();
        public static readonly Dictionary<string, float> GraceTimers = new Dictionary<string, float>();
        public static readonly Dictionary<string, float> VoiceCooldowns = new Dictionary<string, float>();
        public static float EffectIntensity = 0f;
        /// <summary>Item 027: atraso do áudio capturado na ENTRADA do desmaio do jogador local (-1 = não capturado: lê o F12 na hora). Muda só no próximo desmaio.</summary>
        public static float BlackoutAudioDelay = -1f;
        /// <summary>Item 027: segundos de concussão visual antes do escurecimento, capturados na entrada do desmaio (-1 = sem captura).</summary>
        public static float BlackoutBlurLead = -1f;
        /// <summary>Item 027: instante do ToggleDowned(true) adiado do jogador local (-1 = nenhum pendente).</summary>
        public static float DownedPendingAt = -1f;

        // item 033: instante (Time.time) do último desmaio de cada jogador — o 2º Postfix de ApplyDamageInfo ignora o golpe que acabou de desmaiar
        public static readonly Dictionary<string, float> LastFaintAt = new Dictionary<string, float>();
        /// <summary>v1.21.3: posição do bot no início do desmaio (diagnóstico de deslocamento durante o desmaio).</summary>
        public static readonly Dictionary<string, UnityEngine.Vector3> BotFaintStartPos = new Dictionary<string, UnityEngine.Vector3>();

        // ref: CR-01-27 — renovação de DoContusion por intervalo (não por frame)
        // ref: CR-04-13 — cooldown de re-desmaio de bots (humanos usam o grace)
        public static readonly Dictionary<string, float> BotFaintCooldowns = new Dictionary<string, float>();

        // Faint State Trackers
        public static bool IsFainted = false;

        /// <summary>
        /// ref: CR-01-09/13 — limpeza TOTAL do estado de trauma (início E fim de raid).
        /// Estáticos vivem a sessão inteira; qualquer campo fora desta lista vaza entre raids.
        /// </summary>
        public static void ResetAll()
        {
            Fika.FikaBridge.OnRaidEnded(); // ref: item 026 — desinscreve GameWorld.OnPersonAdd e limpa caches de tracking (AP-01/AP-04)
            TraumaBotDaze.ResetAll(); // ref: item 028 — desfaz modificadores/caps de bots desorientados (início E fim de raid)
            ConcussionPrototype.ResetAll(); // ref: item 029 — encerra a concussão própria, libera RenderTextures e desanexa o buffer (início E fim de raid)
            ConcussionBlink.ResetAll();
            DeathFadeHost.ResetAll();
            TraumaWakeConcussion.ResetAll(); // ref: item 027 — concussão pendente do despertar
            ConcussionAudio.ResetAll(); // ref: item 031 — restaura o mixer, destrói a fonte do zunido e os filtros, volume global = 1 (início E fim de raid)
            ConcussionMove.ResetAll(); // ref: item 032 — remove a causa de velocidade, zera as referências do jogador local e solta os bots retidos
            ConcussionEffort.ResetAll(); // ref: item 034 — barra, sub-concussão, acúmulo, proteção de desmaio (início E fim de raid)
            ConcussionShockMeter.ResetAll(); // ref: item 033 — fontes, tickets, máscaras e proteção de remédio (início E fim de raid)
            ConcussionTriggers.Unbind(); // ref: item 033 — desinscreve o ApplyDamageEvent da queda
            ConcussionBotShock.ResetAll(); // ref: item 033
            ConcussionLids.ResetAll(); // ref: v1.23.0 — solta o DeathFade (início E fim de raid)
            ImpactReaction.ResetAll(); // ref: item 035 — registros, cache, driver do jogador e entradas de bots (início E fim de raid)
            FractureBreachHistory.ResetAll(); // ref: item 044 — histórico de fraturas na raid (perna/braço direito) e breach pendente
            LastFaintAt.Clear();
            BotFaintStartPos.Clear();
            FaintedPlayerIds.Clear();
            BlackoutTimers.Clear();
            BlackoutStartTimes.Clear();
            GraceTimers.Clear();
            VoiceCooldowns.Clear();
            BotFaintCooldowns.Clear();
            EffectIntensity = 0f;
            BlackoutAudioDelay = -1f;
            BlackoutBlurLead = -1f;
            DownedPendingAt = -1f;
            IsFainted = false;
        }
    }
}
