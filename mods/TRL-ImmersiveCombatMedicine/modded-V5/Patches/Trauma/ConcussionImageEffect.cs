using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// v1.20.10 — com FSR/DLSS o shader da concussão roda ANTES do upscaler, na resolução de renderização, junto com o resto da imagem, pendurado no
    /// DeathFade do jogo (as pálpebras). Motivo (log real da câmera): a ordem dos efeitos é "... DeathFade (nº 32) ... SSAA (nº 64) ... SSAAImpl (nº 70)";
    /// o upscaler (SSAA) é um dos ÚLTIMOS. O CommandBuffer (zoom para o canto / retângulo reduzido) e um componente próprio no FIM da cadeia (a imagem
    /// congelava, 1.20.9) caem DEPOIS dele. O DeathFade está habilitado o tempo todo, roda antes do SSAA e já recebe origem/destino na resolução certa
    /// (DeathFade.cs:116-127); um Postfix no desenho dele (o método (RenderTexture source, RenderTexture destination) que não é o OnRenderImage) aplica o nosso
    /// shader sobre o destino. O gancho fica inativo (um bool) fora do efeito. Se o método não for achado, o chamador cai para o CommandBuffer.
    /// </summary>
    internal static class ConcussionImageEffect
    {
        private static readonly int SrcId = Shader.PropertyToID("_ICM_Src");
        internal static Material Mat;
        internal static bool Active;
        private static bool _installed, _installTried, _warned;

        /// <summary>Instala o gancho uma vez. false = indisponível (o efeito usa o CommandBuffer).</summary>
        internal static bool Install()
        {
            if (_installTried) return _installed;
            _installTried = true;
            try
            {
                MethodInfo draw = null;
                foreach (MethodInfo m in AccessTools.GetDeclaredMethods(typeof(DeathFade)))
                {
                    if (m.Name == "OnRenderImage") continue;
                    ParameterInfo[] p = m.GetParameters();
                    if (p.Length == 2 && p[0].ParameterType == typeof(RenderTexture) && p[1].ParameterType == typeof(RenderTexture)) { draw = m; break; }
                }
                if (draw == null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Concussao] DeathFade: método de desenho não encontrado; efeito de imagem indisponível (usa o CommandBuffer)");
                    return false;
                }
                var h = new Harmony("com.trl.immersivecombatmedicine.concussionfx");
                h.Patch(draw, postfix: new HarmonyMethod(typeof(ConcussionImageEffect), nameof(Postfix)));
                _installed = true;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Concussao] gancho no desenho do DeathFade: {draw.Name}");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Concussao] gancho do DeathFade falhou: {ex.Message}");
            }
            return _installed;
        }

        /// <summary>Roda depois que o DeathFade desenhou no destino (nesta resolução, antes do upscaler). Parado: um bool.</summary>
        static void Postfix(RenderTexture destination)
        {
            if (!Active || Mat == null || destination == null) return;
            RenderTexture tmp = null;
            try
            {
                RenderTextureDescriptor d = destination.descriptor;
                d.depthBufferBits = 0;
                d.msaaSamples = 1;
                tmp = RenderTexture.GetTemporary(d);
                Graphics.Blit(destination, tmp);        // cópia da imagem atual (origem do shader)
                Shader.SetGlobalTexture(SrcId, tmp);
                Graphics.SetRenderTarget(destination);   // viewport = o destino inteiro, na resolução deste estágio
                Mat.SetPass(0);
                Graphics.DrawProceduralNow(MeshTopology.Triangles, 3);
            }
            catch (Exception ex)
            {
                if (!_warned) { _warned = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Concussao] efeito de imagem: {ex.Message}"); }
            }
            finally
            {
                if (tmp != null) RenderTexture.ReleaseTemporary(tmp);
            }
        }
    }
}
