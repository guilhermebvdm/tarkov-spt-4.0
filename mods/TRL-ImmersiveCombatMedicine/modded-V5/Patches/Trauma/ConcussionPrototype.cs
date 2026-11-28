using System;
using Comfort.Common;
using EFT;
using EFT.Animations;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Itens 029/030 (rev. item 033) — apresentação VISUAL da concussão PRÓPRIA: shader sobre a imagem viva (ConcussionShaderView, item 030) + balanço
    /// de câmera nos 3 eixos (ConcussionLookPatch, item 029). O NÍVEL vem do medidor de choque (ConcussionShockMeter.VisualLevel): a tecla de
    /// teste (padrão: ponto do teclado numérico) apenas adiciona uma FONTE DE TESTE ao medidor; não há mais envelope próprio, multiplicador de ADS
    /// nem saída pós-duração (a dissipação dos últimos 5 s é do medidor). Estado estático LIMPO por ResetAll (AP-01).
    /// Local ao jogador (nenhum pacote de rede; Player.HeadRotation — que o FIKA transmite — não é tocado).
    /// </summary>
    internal static class ConcussionPrototype
    {
        private static bool _on;
        private static float _k;               // nível visual efetivo (suavizado só na SUBIDA)
        private static float _lastLogAt;
        private static Vector3 _maxApplied;    // |sway| máximo por eixo na janela de 1 s (log)
        private static Vector3 _lastSway;
        private static int _lastSwayFrame = -1;

        // medição (resumo ao fim do efeito)
        private static double _frameMsMax;
        private static double _fpsDuringSum;
        private static int _fpsDuringFrames;
        private static float _fpsPre;
        private static bool _visualApplied;
        // janela de 2 s de FPS ANTES do efeito (só roda fora do efeito)
        private static float _winSum;
        private static int _winFrames;
        private static float _lastWinFps;

        private static readonly ConcussionShaderView View = new ConcussionShaderView();

        /// <summary>PA-01-09 (029): resolvido UMA vez em Init() com try/catch (null = balanço indisponível). Nunca em inicializador estático de patch.</summary>
        internal static AccessTools.FieldRef<ProceduralWeaponAnimation, Vector3> HeadVec; // ref: ProceduralWeaponAnimation.cs:488

        internal static bool SwayActive => _on && _k > 0.0005f && HeadVec != null && TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayEnabled.Value;
        internal static int ResidualCount => (_on ? 1 : 0) + View.AllocatedCount;
        /// <summary>FPS médio da janela de 2 s antes do efeito (item 031 reaproveita a medida no resumo do áudio).</summary>
        internal static float WindowFps => _lastWinFps;

        /// <summary>Chamado UMA vez no Awake, DEPOIS dos Config.Bind da seção 14 e de ConcussionVisualCfg.Init().</summary>
        internal static void Init()
        {
            try { HeadVec = AccessTools.FieldRefAccess<ProceduralWeaponAnimation, Vector3>("_headRotationVec"); }
            catch (Exception ex)
            {
                HeadVec = null;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Concussao] _headRotationVec indisponível, balanço desligado: {ex.Message}");
            }
        }

        // ------------------------------------------------------------------ Tick (TOPO de Plugin.Update, DEPOIS de ConcussionShockMeter.Tick, antes de qualquer early-return)
        internal static void Tick(float now)
        {
            // chave mestra 'Ativar Mod' — desligar o mod encerra o efeito (limpeza garantida) e deixa a tecla inerte
            if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value)
            {
                if (_on) End("mod desligado", immediate: true);
                return;
            }

            if (!_on && ConcussionShockMeter.VisualLevel <= 0.0005f) return; // custo ~0 sem choque

            TrackFps(Time.unscaledDeltaTime);

            float target = ConcussionShockMeter.VisualLevel;
            float pulseK = Mathf.Max(ConcussionEffort.PulseLevel, ConcussionEffort.VertigoLevel); // item 034: pulso da sub-concussão (só visão dupla)
            float warn = ConcussionEffort.WarnLevel;    // item 034: aviso de esforço (só vinheta)
            bool nearPulse = (ConcussionEffort.NextPulseAt > 0f && now >= ConcussionEffort.NextPulseAt - 0.6f)
                             || (ConcussionEffort.PulseEndAt > 0f && now <= ConcussionEffort.PulseEndAt + 1f); // pré-anexa 0,6 s antes e solta 1 s depois
            if (!_on && target <= 0.0005f && pulseK <= 0.0005f && warn <= 0.0005f && !nearPulse) return;

            // 027: a concussão visual do desmaio (antes/sob o escurecimento) vale com o jogador "desmaiado" enquanto estiver vivo
            if (!TryGetLocalPlayer(out Player me) || !(PlayerGate.IsActive(me) || (ConcussionShockMeter.FaintLeadActive && me.HealthController != null && me.HealthController.IsAlive)))
            {
                if (_on) End("estado do personagem mudou (desmaio/queda/morte)", immediate: true);
                return;
            }

            if (!_on) Start(now);

            // subida suavizada pelo "Ramp In" (a descida já é suave: dissipação final do medidor)
            float rampIn = (ConcussionShockMeter.HasKind(EShockKind.Wake) || ConcussionShockMeter.FaintLeadActive) ? 0.05f : TRLImmersiveCombatMedicinePlugin.ConfigConcussionRampIn.Value; // acordar: visão zuada já no 1º quadro
            if (target >= _k) _k = rampIn <= 0f ? target : Mathf.MoveTowards(_k, target, Time.deltaTime / rampIn);
            else _k = target;

            if (_k <= 0.0005f && target <= 0.0005f && pulseK <= 0.0005f && warn <= 0.0005f && !nearPulse)
            {
                End("fim", immediate: false);
                return;
            }

            // item 030: shader sobre a imagem viva. k = nível do medidor × intensidade (mirar NÃO muda o efeito — decisão do usuário, 2026-11-11)
            bool ads = me.HandsController != null && me.HandsController.IsAiming; // ref: Player.cs:25879
            float k = _k * ConcussionVisualCfg.Intensity;
            if (ConcussionVisualCfg.Wanted && (k > 0f || pulseK > 0f || warn > 0f || nearPulse) && !ConcussionVisualCfg.BlockedByUpscaler) // 'Disable With Upscaler' (PA-01-04)
            {
                if (ConcussionShaderBundle.Status == ConcussionShaderBundle.State.NotTried) ConcussionShaderBundle.EnsureLoaded(); // fallback da pré-carga
                if (ConcussionShaderBundle.Status == ConcussionShaderBundle.State.Loaded)
                {
                    if (!View.IsActive) View.Begin();
                    if (View.IsActive)
                    {
                        View.Tick(now, k, pulseK, warn, ads && IsOpticAds(me)); // a guarda de transição (mira com luneta / renderização) vive dentro do View
                        _visualApplied = true;
                    }
                }
            }
            else if (View.IsActive) View.End(); // desanexa o buffer e libera o material

            double dtMs = Time.unscaledDeltaTime * 1000.0;
            _fpsDuringSum += Time.unscaledDeltaTime;
            _fpsDuringFrames++;
            if (dtMs > _frameMsMax) _frameMsMax = dtMs;
            if (now - _lastLogAt >= 1f) LogSecond(now);
        }

        private static void Start(float now)
        {
            _on = true;
            _k = 0f;
            _frameMsMax = 0;
            _fpsDuringSum = 0;
            _fpsDuringFrames = 0;
            _fpsPre = _lastWinFps;
            _lastLogAt = now;
            _maxApplied = Vector3.zero;
            _visualApplied = false;
            ConcussionVisualCfg.RefreshUpscaler(); // lê as flags DLSS/FSR uma vez por efeito (PA-01-04)
            if (HeadVec == null && TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayEnabled.Value)
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Concussao] balanço de câmera indisponível (campo da cabeça não resolvido); só o visual roda.");
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] ligada nivel={ConcussionShockMeter.VisualLevel:0.00} intensidade={TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value:0.##}");
        }

        // Balanço: duas senoides por eixo, |valor| ≤ 1, f ≤ 1,31 Hz (período ≥ 0,76 s — conforto: ≤ 2 ciclos/s). Mirar NÃO reduz (decisão do usuário).
        internal static Vector3 SwayAt(float t)
        {
            float k = _k * TRLImmersiveCombatMedicinePlugin.ConfigConcussionIntensity.Value;
            if (k <= 0f) return Vector3.zero;
            float p = Wave(t, 0.41f, 1.13f, 0.0f, 1.7f);
            float y = Wave(t, 0.53f, 0.97f, 2.1f, 0.6f);
            float r = Wave(t, 0.37f, 1.31f, 4.0f, 3.2f);
            return new Vector3(p * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayPitch.Value,
                               y * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayYaw.Value,
                               r * TRLImmersiveCombatMedicinePlugin.ConfigConcussionSwayRoll.Value) * k;
        }

        private static float Wave(float t, float f1, float f2, float ph1, float ph2) =>
            0.6f * Mathf.Sin(6.2831853f * f1 * t + ph1) + 0.4f * Mathf.Sin(6.2831853f * f2 * t + ph2);

        internal static void NoteSwayApplied(Vector3 s)
        {
            _lastSway = s;
            _lastSwayFrame = Time.frameCount;
            _maxApplied = new Vector3(Mathf.Max(_maxApplied.x, Mathf.Abs(s.x)), Mathf.Max(_maxApplied.y, Mathf.Abs(s.y)), Mathf.Max(_maxApplied.z, Mathf.Abs(s.z)));
        }

        // ------------------------------------------------------------------ guardas
        private static bool TryGetLocalPlayer(out Player me)
        {
            me = Singleton<GameWorld>.Instance?.MainPlayer; // AP-02: só o jogador local
            return me != null;
        }

        // Mirando com luneta? Mesmo critério do SPT-Dynamic-External-Resolution (CurrentScope.IsOptic). Só chamado com ADS ativo; qualquer falha = false.
        private static bool IsOpticAds(Player me)
        {
            try
            {
                ProceduralWeaponAnimation pwa = me.ProceduralWeaponAnimation;
                return pwa != null && pwa.CurrentScope.IsOptic; // ref: ProceduralWeaponAnimation.cs:791; Player.cs:25889
            }
            catch { return false; }
        }

        // F12 aberto com foco num campo de texto: o "." é digitação, não dispara o efeito
        private static bool TextFieldFocused() => GUIUtility.keyboardControl != 0;

        // ------------------------------------------------------------------ fim
        /// <summary>immediate=true (desmaio/queda/morte/ResetAll) desfaz o balanço do quadro corrente.</summary>
        internal static void End(string why, bool immediate)
        {
            if (!_on) return;
            if (immediate && _lastSwayFrame == Time.frameCount && HeadVec != null)
            {
                // remove o que este quadro já somou (o Look só reaplica o vetor limpo no próximo)
                Player me = Singleton<GameWorld>.Instance?.MainPlayer;
                ProceduralWeaponAnimation pwa = me != null ? me.ProceduralWeaponAnimation : null;
                if (pwa != null)
                {
                    try { HeadVec(pwa) -= _lastSway; }
                    catch { /* melhor esforço */ }
                }
            }
            _on = false;
            _k = 0f;
            int suspensions = View.Suspensions;
            View.End(); // libera o material e o CommandBuffer, desanexa da câmera
            LogSummary(why, suspensions);
        }

        internal static void Fail(string where, Exception ex)
        {
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"[Concussao] {where}: {ex.Message}");
            End("erro em " + where, immediate: true);
        }

        /// <summary>Início E fim de raid (TraumaState.ResetAll) — idempotente.</summary>
        internal static void ResetAll()
        {
            if (_on) End("fim de raid", immediate: true);
            else View.End();
            _k = 0f;
            _lastSwayFrame = -1;
            _winSum = 0f;
            _winFrames = 0;
            _lastWinFps = 0f;
        }

        // ------------------------------------------------------------------ medição
        private static void TrackFps(float dt)
        {
            if (_on) return; // janela pré-efeito só fora do efeito
            _winSum += dt;
            _winFrames++;
            if (_winSum >= 2f)
            {
                _lastWinFps = _winFrames / _winSum;
                _winSum = 0f;
                _winFrames = 0;
            }
        }

        private static void LogSecond(float now)
        {
            _lastLogAt = now;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] nivel={_k:0.00} balanco max pitch={_maxApplied.x:0.##} yaw={_maxApplied.y:0.##} roll={_maxApplied.z:0.##} graus");
            _maxApplied = Vector3.zero;
        }

        private static void LogSummary(string why, int suspensions)
        {
            double fpsDuring = _fpsDuringSum > 0 ? _fpsDuringFrames / _fpsDuringSum : 0;
            string pre = _fpsPre > 0f ? _fpsPre.ToString("0.#") : "n/d";
            string visual = _visualApplied
                ? "aplicado"
                : ConcussionVisualCfg.BlockedByUpscaler ? "bloqueado-upscaler"
                : ConcussionShaderBundle.Status == ConcussionShaderBundle.State.Failed ? "indisponivel"
                : !ConcussionVisualCfg.Wanted ? "desligado" : "nao-aplicado";
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                $"[Concussao] resumo ({why}): visual={visual} suspensoes={suspensions} quadro-max={_frameMsMax:0.#}ms fps-durante={fpsDuring:0.#} " +
                $"fps-antes={pre} imagens-alocadas={View.AllocatedCount} (custo de GPU = fps-durante x fps-antes)");
        }
    }
}
