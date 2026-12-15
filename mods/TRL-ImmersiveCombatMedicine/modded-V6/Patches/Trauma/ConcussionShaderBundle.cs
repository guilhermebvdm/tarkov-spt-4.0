using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 030 — carga única do bundle do shader. Estado estático da SESSÃO (o Shader fica carregado; nada por raid).
    /// O arquivo é liberado por Unload(false) logo após a carga: dá para trocá-lo com o jogo aberto (vale na próxima sessão).
    /// </summary>
    internal static class ConcussionShaderBundle
    {
        internal const string FileName = "icm_concussion.bundle";

        internal enum State { NotTried, Loaded, Failed }

        internal static State Status { get; private set; } = State.NotTried;
        internal static Shader Shader { get; private set; }
        /// <summary>v1.24.0: shader das pálpebras próprias (no mesmo bundle). null em bundle antigo (as pálpebras ficam indisponíveis; a concussão segue).</summary>
        internal static Shader LidsShader { get; private set; }

        /// <summary>Idempotente. Chamada no início da raid (pré-carga) e, se preciso, na 1ª ativação. Um único aviso por sessão em falha. true = shader disponível.</summary>
        internal static bool EnsureLoaded()
        {
            if (Status != State.NotTried) return Status == State.Loaded;
            var sw = Stopwatch.StartNew();
            string path = Path.Combine(TRLImmersiveCombatMedicinePlugin.PluginDir ?? "", FileName);
            try
            {
                if (!File.Exists(path))
                    return Fail($"bundle não encontrado em '{path}' — copie {FileName} para a pasta do plugin (o balanço de câmera continua funcionando).");

                AssetBundle bundle = AssetBundle.LoadFromFile(path); // mesmo padrão do mod de escadas (LaddersLoader.cs:61)
                if (bundle == null)
                    return Fail($"não foi possível abrir '{FileName}' (provável bundle de outra versão do Unity; o jogo é 2022.3.43f1).");

                Shader[] shaders = bundle.LoadAllAssets<Shader>();
                bundle.Unload(false); // libera o arquivo; o Shader já carregado continua válido
                if (shaders == null || shaders.Length == 0 || shaders[0] == null) return Fail("o bundle não contém nenhum shader.");
                Shader conc = null, lids = null;
                foreach (Shader s in shaders)                                   // por NOME: a ordem de LoadAllAssets não é garantida
                {
                    if (s == null) continue;
                    if (s.name == "Hidden/ICM/Concussion") conc = s;
                    else if (s.name == "Hidden/ICM/Lids") lids = s;
                }
                if (conc == null) conc = shaders[0];                            // bundle antigo com um só shader
                if (!conc.isSupported) return Fail($"o shader '{conc.name}' não é suportado por esta placa de vídeo/API gráfica.");
                if (lids != null && lids.isSupported) LidsShader = lids;

                Shader = conc;
                double loadMs = sw.Elapsed.TotalMilliseconds;
                double warmMs = WarmUp(Shader); // PA-01-03: cria o programa de GPU AGORA (início da raid), não na 1ª tecla
                Status = State.Loaded;
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    $"[Concussao] bundle carregado: {FileName} ({new FileInfo(path).Length / 1024} KB) em {loadMs:0.#} ms (aquecimento {warmMs:0.#} ms)");
                return true;
            }
            catch (System.Exception ex)
            {
                return Fail("exceção ao carregar o bundle: " + ex.Message);
            }
        }

        // PA-01-03: um Blit 4x4 com o material força a criação do programa de GPU (compilação preguiçosa do driver) fora do efeito.
        private static double WarmUp(Shader sh)
        {
            var sw = Stopwatch.StartNew();
            Material m = null;
            RenderTexture b = null;
            RenderTexture prev = RenderTexture.active;
            try
            {
                m = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                m.SetFloat("_Zoom", 1f);
                b = RenderTexture.GetTemporary(4, 4, 0, RenderTextureFormat.DefaultHDR);
                Graphics.SetRenderTarget(b);
                m.SetPass(0);
                Graphics.DrawProceduralNow(MeshTopology.Triangles, 3); // mesmo desenho do efeito (triângulo de tela cheia)
            }
            finally
            {
                RenderTexture.active = prev;
                if (b != null) RenderTexture.ReleaseTemporary(b);
                if (m != null) Object.Destroy(m);
            }
            return sw.Elapsed.TotalMilliseconds;
        }

        private static bool Fail(string why)
        {
            Status = State.Failed;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("[Concussao] camada visual indisponível: " + why);
            return false;
        }
    }
}
