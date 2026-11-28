// MeterConfig.cs
using BepInEx.Configuration;

namespace TarkovRedLine.BotMeter;

internal static class MeterConfig
{
    public static ConfigEntry<bool> Enabled { get; private set; } = null!;
    public static ConfigEntry<float> SpikeMs { get; private set; } = null!;
    public static ConfigEntry<int> MaxFiles { get; private set; } = null!;
    public static ConfigEntry<int> MaxTotalMb { get; private set; } = null!;

    /// <summary>Ligado quando o medidor se desliga sozinho (erro, disco, versão do jogo). Vale até reiniciar o jogo.</summary>
    public static volatile bool SelfDisabled;

    public static void Bind(ConfigFile cfg)
    {
        Enabled = cfg.Bind(
            "General", "Enable Meter", true,
            new ConfigDescription(
                "Liga a medição de desempenho da IA dos bots. Cada raid gera um arquivo na pasta 'metrics' do mod, " +
                "só com tempos, contagens e contexto técnico (sem nome nem ID de jogador). Nada é enviado: você envia o arquivo manualmente. " +
                "Desligar fecha o arquivo da raid atual, mas não remove os ganchos do jogo: para custo zero, reinicie o jogo."));

        SpikeMs = cfg.Bind(
            "Advanced", "Spike Threshold Ms", 50f,
            new ConfigDescription(
                "Tempo de frame, em milissegundos, a partir do qual o medidor registra um pico com contexto. " +
                "Valores menores registram mais picos, mas o arquivo atinge o limite de tamanho mais cedo.",
                new AcceptableValueRange<float>(16f, 500f)));

        MaxFiles = cfg.Bind(
            "Advanced", "Max Files", 30,
            new ConfigDescription(
                "Quantidade máxima de arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. O mais recente nunca é apagado.",
                new AcceptableValueRange<int>(5, 200)));

        MaxTotalMb = cfg.Bind(
            "Advanced", "Max Total Size MB", 20,
            new ConfigDescription(
                "Tamanho total máximo, em megabytes, dos arquivos de raid guardados. Ao passar disso, os mais antigos são apagados.",
                new AcceptableValueRange<int>(5, 200)));
    }
}
