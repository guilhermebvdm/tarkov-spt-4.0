using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;

namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// v1.21.0 — as opções de calibragem da concussão (seções 14–18 e as de concussão do desmaio) já estão calibradas pelo usuário: saem do F12. O código
    /// continua lendo ConfigEntry (nada mais mudou), mas ligado a um ConfigFile PRÓPRIO que o ConfigurationManager não lista, que nunca é salvo em
    /// disco e que não lê nenhum arquivo: os valores são sempre os PADRÕES do código (os valores calibrados do usuário). Para mudar um valor, muda-se o
    /// padrão no código e recompila-se. Fica no F12 só a chave geral "Concussion Enabled".
    /// </summary>
    internal static class ConcussionInternalConfig
    {
        internal static readonly ConfigFile File = Create();

        private static ConfigFile Create()
        {
            var cf = new ConfigFile(Path.Combine(BepInEx.Paths.ConfigPath, "TRL-ICM.concussion.internal.cfg"), false); // saveOnInit=false: não cria o arquivo
            cf.SaveOnConfigSet = false;                                                                        // Bind nunca grava
            return cf;
        }
    }

    /// <summary>Chave geral da concussão (F12, "1. Geral (Trauma)" → "Concussion Enabled"). Desligada = o jogo volta ao comportamento nativo da concussão.</summary>
    internal static class ConcussionMaster
    {
        internal static bool On = true;
        internal static event Action Changed;

        internal static void Init(ConfigEntry<bool> entry, ConfigFile config)
        {
            On = entry.Value;
            config.SettingChanged += (s, a) =>
            {
                if (a.ChangedSetting != null && ReferenceEquals(a.ChangedSetting, entry)) { On = entry.Value; Changed?.Invoke(); }
            };
        }

        internal static void Raise() { Changed?.Invoke(); }
    }
}
