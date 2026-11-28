using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace TRLVolumetricSmoke
{
    [BepInPlugin("com.trl.volumetricsmoke", "TRL-VolumetricSmoke", "1.0.0")]
    public class TRLVolumetricSmokePlugin : BaseUnityPlugin
    {
        public static ConfigEntry<bool> EnableVolumetricMode;
        public static ConfigEntry<bool> EnableWindPhysics;
        public static ConfigEntry<float> SmokeGrowthDuration;

        private void Awake()
        {
            EnableVolumetricMode = Config.Bind(
                "01. Graphics",
                "Enable Volumetric Smoke",
                true,
                new ConfigDescription("Ativa a renderização volumétrica estilo CS2 com reação a tiros. Desative se estiver em uma GPU de entrada.", null, new ConfigurationManagerAttributes { Order = 100 })
            );

            EnableWindPhysics = Config.Bind(
                "02. Physics & Wind",
                "Enable Wind Physics",
                true,
                new ConfigDescription("Desloca a fumaça e a área de oclusão de acordo com o vetor de vento da cena.", null, new ConfigurationManagerAttributes { Order = 90 })
            );

            SmokeGrowthDuration = Config.Bind(
                "03. Timing",
                "Smoke Growth Duration",
                6f,
                new ConfigDescription("Tempo em segundos para a fumaça atingir seu volume total (evita expansão abrupta instantânea).", new AcceptableValueRange<float>(1f, 15f), new ConfigurationManagerAttributes { Order = 80 })
            );

            Logger.LogInfo("TRL-VolumetricSmoke 1.0.0 inicializado.");
        }
    }
}
