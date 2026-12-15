namespace TRLImmersiveCombatMedicine.Contract
{
    /// <summary>
    /// Item 031 — contrato PÚBLICO e ESTÁVEL do ICM para outros mods (ex.: TRL-SpeakFromTarkov 019). NÃO renomear nem mudar a assinatura sem subir Version.
    /// Como ler (sem reflexão por quadro): dependência suave (GUID "com.trl.immersivecombatmedicine") + referência de compilação à DLL, acessando esta
    /// classe só a partir de uma classe isolada chamada depois de confirmar que o plugin está carregado. Atualizada 1x por quadro, na thread principal.
    /// Sem o ICM, quem lê trata como zero/falso; o ICM não depende de quem lê.
    /// </summary>
    public static class IcmAudioContract
    {
        public const int Version = 1;

        /// <summary>Nível de "ouvido ferido" 0..1: já com dissipação gradual, redução do headset (só fonte acústica) e agravante por esforço. 0 com o áudio desligado.</summary>
        public static float HearingLevel { get; internal set; }

        /// <summary>Jogador local desmaiado (ICM) ou caído (FIKA).</summary>
        public static bool IsFaintedOrDowned { get; internal set; }
    }
}
