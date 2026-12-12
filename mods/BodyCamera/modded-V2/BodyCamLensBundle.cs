using System;
using System.IO;
using UnityEngine;

namespace BodyCamera
{
    // Item 002 (A3) — one load per game session of bodycam_lens.bundle, which holds the one-pass lens shader.
    // Same pattern as the ICM loader (mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionShaderBundle.cs:27-49):
    // LoadFromFile, Unload(false) to free the file, isSupported check, one warning when it fails.
    // The bundle lives next to BodyCamera.dll (BepInEx\plugins\BodyCamera\), path taken from the DLL like
    // BodyCamSounds.SoundRoot. Missing or unsupported: the lens stays off, everything else keeps working.
    internal static class BodyCamLensBundle
    {
        internal const string FileName = "bodycam_lens.bundle";
        private const string ShaderName = "BodyCam/LensOnePass";

        private enum State { NotTried, Loaded, Failed }

        private static State _state = State.NotTried;

        internal static Shader Shader { get; private set; }

        internal static string BundlePath()
        {
            string dll = typeof(BodyCamLensBundle).Assembly.Location;
            return Path.Combine(Path.GetDirectoryName(dll) ?? ".", FileName);
        }

        // Idempotent; true = shader ready.
        internal static bool EnsureLoaded()
        {
            if (_state != State.NotTried)
                return _state == State.Loaded;

            string path = BundlePath();

            try
            {
                if (!File.Exists(path))
                    return Fail("file not found: " + path + " - copy " + FileName + " next to BodyCamera.dll.");

                AssetBundle bundle = AssetBundle.LoadFromFile(path);

                if (bundle == null)
                    return Fail("could not open " + FileName + " (built with another Unity version? The game uses 2022.3.43f1).");

                Shader[] shaders = bundle.LoadAllAssets<Shader>();
                bundle.Unload(false); // frees the file; the loaded Shader stays valid

                Shader found = null;

                if (shaders != null)
                {
                    foreach (Shader s in shaders)
                    {
                        if (s != null && s.name == ShaderName)
                            found = s;
                    }
                }

                if (found == null)
                    return Fail("the bundle has no shader named " + ShaderName + ".");

                if (!found.isSupported)
                    return Fail("shader " + ShaderName + " is not supported by this graphics card / API.");

                Shader = found;
                _state = State.Loaded;
                Plugin.Log.LogInfo("[BodyCamera] Lens shader loaded from " + FileName + ".");
                return true;
            }
            catch (Exception ex)
            {
                return Fail("error while loading " + FileName + ": " + ex.Message);
            }
        }

        private static bool Fail(string why)
        {
            _state = State.Failed;
            Plugin.Log.LogWarning("[BodyCamera] Lens effects disabled: " + why);
            return false;
        }
    }
}
