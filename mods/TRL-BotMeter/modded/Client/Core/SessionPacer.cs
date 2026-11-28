// Core/SessionPacer.cs
using System;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Regras de tempo de uma sessão, sem nenhuma dependência do Unity (por isso é testável): tempo do frame,
/// fases (c carregando, i início, r regime), duração da janela e orçamento de picos.
/// Todos os tempos são segundos do relógio monotônico da sessão.
/// </summary>
internal sealed class SessionPacer
{
    public const double LoadingWindowS = 1.0, StartWindowS = 1.0, RegimeWindowS = 10.0;
    public const double StartPhaseS = 60.0;
    /// <summary>Rede de segurança: se o OnGameStarted nunca chegar, a fase c vira regime depois disto.</summary>
    public const double MaxLoadingS = 600.0;
    public const int MaxSpikes = 50, MaxLoadingSpikes = 3, MaxStartSpikes = 20, MaxDetailSpikes = 20;
    public const double MinSpikeGapS = 5.0;
    /// <summary>Acima deste tamanho de arquivo o medidor para de gravar picos.</summary>
    public const long MaxSpikeFileBytes = 1024 * 1024;

    public char Phase { get; private set; }
    public double WindowStart { get; private set; }
    /// <summary>Instante em que o jogo avisou o fim do carregamento (ou -1 se ainda não avisou).</summary>
    public double StartedAt { get; private set; } = -1;

    public int SpikesSent { get; private set; }
    public int SpikesSkipped { get; private set; }
    public int SpikesDetail { get; private set; }
    int _spikesLoading, _spikesStart;

    double _prevClose = -1, _lastSpikeT = -1e9;
    readonly double _t0;

    /// <param name="sinceStartS">Segundos desde o OnGameStarted, quando a sessão abre depois dele (senão, negativo).</param>
    public SessionPacer(double now, double sinceStartS)
    {
        _t0 = now;
        WindowStart = now;
        if (sinceStartS < 0)
        {
            Phase = 'c';
        }
        else
        {
            StartedAt = now - sinceStartS;
            Phase = sinceStartS < StartPhaseS ? 'i' : 'r';
        }
    }

    /// <summary>
    /// Tempo do frame em ms: intervalo entre dois fechamentos de frame consecutivos, na mesma base do Probe
    /// (Time.unscaledDeltaTime seria o frame anterior). Devolve -1 no primeiro frame.
    /// </summary>
    public double FrameMs(double now)
    {
        double prev = _prevClose;
        _prevClose = now;
        return prev < 0 ? -1 : (now - prev) * 1000.0;
    }

    /// <summary>O jogo avisou o fim do carregamento: c vira i. Devolve true se a fase mudou.</summary>
    public bool OnGameStarted(double now)
    {
        if (Phase != 'c') return false;
        Phase = 'i';
        StartedAt = now;
        return true;
    }

    /// <summary>i vira r depois de 60 s do início; c vira r se o aviso nunca chegou. Devolve true se a fase mudou.</summary>
    public bool TryAdvance(double now)
    {
        if (Phase == 'i' && now - StartedAt >= StartPhaseS) { Phase = 'r'; return true; }
        if (Phase == 'c' && now - _t0 >= MaxLoadingS) { Phase = 'r'; return true; }
        return false;
    }

    public double WindowLength => Phase == 'r' ? RegimeWindowS : (Phase == 'i' ? StartWindowS : LoadingWindowS);

    public bool WindowDue(double now) => now - WindowStart >= WindowLength;

    public void StartWindow(double now) => WindowStart = now;

    /// <summary>Decide se um pico pode ser gravado agora. Não altera contadores (ver CommitSpike).</summary>
    public bool CanSpike(double now, long fileBytes, out bool detail)
    {
        bool budget = Phase == 'r'
            || (Phase == 'c' ? _spikesLoading < MaxLoadingSpikes : _spikesStart < MaxStartSpikes);
        bool allowed = SpikesSent < MaxSpikes && budget
            && now - _lastSpikeT >= MinSpikeGapS && fileBytes < MaxSpikeFileBytes;
        if (!allowed)
        {
            SpikesSkipped++;
            detail = false;
            return false;
        }
        // O carregamento não grava detalhe: não tem sistema da IA para mostrar.
        detail = Phase != 'c' && SpikesDetail < MaxDetailSpikes;
        return true;
    }

    /// <summary>Registra o pico gravado. detailUsed é false se o detalhe foi descartado por não caber na linha.</summary>
    public void CommitSpike(double now, bool detailUsed)
    {
        SpikesSent++;
        if (Phase == 'c') _spikesLoading++;
        else if (Phase == 'i') _spikesStart++;
        if (detailUsed) SpikesDetail++;
        _lastSpikeT = now;
    }
}
