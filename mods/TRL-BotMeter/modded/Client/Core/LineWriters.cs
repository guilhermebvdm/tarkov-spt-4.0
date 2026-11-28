// Core/LineWriters.cs
using System;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Dados do cabeçalho do arquivo. A Session preenche com o que lê do jogo; o texto é montado em LineWriters.</summary>
internal sealed class HeaderData
{
    public string Meter = "", Map = "", Mode = "", Join = "", Raid = "", Inst = "", Utc = "", Continues = "";
    public int Eft;
    public bool MidRaid, FocusGate, Light0;
    public double SinceStartS, HookNs, HookNsRaw;
    public long Mem0Mb;
    public int Retained0, RetainedGone0;
    public string Cpu = "", Gpu = "", Res = "";
    public int Cores, RamMb, VramMb, Quality;
    public string[] Mods = Array.Empty<string>();
    public string[] PatchMissing = Array.Empty<string>();
}

/// <summary>
/// Texto de cada tipo de linha do arquivo (h cabeçalho, own dono da camada, m mapa, r reconexão, s pico, e fim),
/// sem dependência do Unity: os testes validam cada uma com um leitor de JSON. A janela (w) está em Window.Write.
/// </summary>
internal static class LineWriters
{
    public static void Header(LineBuilder b, HeaderData h)
    {
        b.Raw("{\"k\":\"h\",\"v\":1,\"meter\":").Str(h.Meter).Raw(",\"eft\":").Int(h.Eft);
        b.Raw(",\"map\":").Str(h.Map).Raw(",\"mode\":").Str(h.Mode).Raw(",\"join\":").Str(h.Join);
        b.Raw(",\"raid\":").Str(h.Raid).Raw(",\"inst\":").Str(h.Inst).Raw(",\"utc\":").Str(h.Utc);
        b.Raw(",\"continues\":").Str(h.Continues);
        // Sessão aberta depois do aviso de início de raid (por exemplo, medidor religado no F12): quanto já tinha passado.
        b.Raw(",\"midraid\":").Int(h.MidRaid ? 1 : 0).Raw(",\"since_start_s\":").Ms(h.SinceStartS);
        b.Raw(",\"focus_gate\":").Int(h.FocusGate ? 1 : 0);
        b.Raw(",\"hook_ns\":").Ms(h.HookNs).Raw(",\"hook_ns_raw\":").Ms(h.HookNsRaw);
        b.Raw(",\"light0\":").Int(h.Light0 ? 1 : 0);
        b.Raw(",\"mem0_mb\":").Int(h.Mem0Mb).Raw(",\"retained0\":").Int(h.Retained0).Raw(",\"retained_gone0\":").Int(h.RetainedGone0);

        // Hardware básico. Não grava nome da máquina, do usuário do sistema nem identificador do aparelho.
        b.Raw(",\"hw\":{\"cpu\":").Str(h.Cpu).Raw(",\"cores\":").Int(h.Cores);
        b.Raw(",\"ram_mb\":").Int(h.RamMb).Raw(",\"gpu\":").Str(h.Gpu);
        b.Raw(",\"vram_mb\":").Int(h.VramMb).Raw(",\"res\":").Str(h.Res).Raw(",\"q\":").Int(h.Quality).Ch('}');

        b.Raw(",\"mods\":[");
        for (int i = 0; i < h.Mods.Length; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(h.Mods[i]);
        }
        b.Raw("],\"sys\":[");
        for (int i = 0; i < Sys.Count; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(Sys.Names[i]);
        }
        b.Raw("],\"patch_missing\":[");
        for (int i = 0; i < h.PatchMissing.Length; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(h.PatchMissing[i]);
        }
        b.Raw("]}").Nl();
    }

    /// <summary>Dono (assembly) de um slot de camada do BigBrain.</summary>
    public static void Own(LineBuilder b, string slot, string owner) =>
        b.Raw("{\"k\":\"own\",\"slot\":").Str(slot).Raw(",\"owner\":").Str(owner).Raw("}").Nl();

    /// <summary>O mapa só ficou conhecido depois da abertura do arquivo (o jogo o atribui no fim do carregamento).</summary>
    public static void MapKnown(LineBuilder b, double t, string map) =>
        b.Raw("{\"k\":\"m\",\"t\":").Ms(t).Raw(",\"map\":").Str(map).Raw("}").Nl();

    /// <summary>Reconexão na mesma raid. Se a última linha do arquivo foi cortada, começa por uma quebra de linha.</summary>
    public static void Reconnect(LineBuilder b, bool needsNewline, string utc, bool afterEnd)
    {
        if (needsNewline) b.Nl();
        b.Raw("{\"k\":\"r\",\"utc\":").Str(utc).Raw(",\"join\":\"reconnect\",\"after_end\":").Int(afterEnd ? 1 : 0).Raw("}").Nl();
    }

    /// <summary>Pico de frame. ring é a caixa-preta dos últimos 5 s; null grava o pico sem o detalhe.</summary>
    public static void Spike(LineBuilder b, double t, char phase, double ms, string dom, double domMs, string map,
        int awake, int asleep, int dead, FrameRing? ring, float ringNow)
    {
        b.Raw("{\"k\":\"s\",\"t\":").Ms(t).Raw(",\"ph\":\"").Ch(phase).Raw("\",\"ms\":").Ms(ms);
        b.Raw(",\"map\":").Str(map).Raw(",\"dom\":").Str(dom).Raw(",\"dom_ms\":").Ms(domMs);
        b.Raw(",\"bots\":[").Int(awake).Ch(',').Int(asleep).Ch(',').Int(dead).Ch(']');
        ring?.Dump(b, ringNow, 5f);
        b.Ch('}').Nl();
    }

    public static void End(LineBuilder b, double t, string reason, long frames, int spikesSent, int spikesSkipped,
        double deathT, bool died, int dropped, bool truncated, long mem1Mb, int retained1, int retainedDead1, int retainedGone1)
    {
        b.Raw("{\"k\":\"e\",\"t\":").Ms(t).Raw(",\"reason\":").Str(reason).Raw(",\"frames\":").Int(frames);
        b.Raw(",\"spikes\":[").Int(spikesSent).Ch(',').Int(spikesSkipped).Raw("],\"death_t\":").Ms(Math.Max(0, deathT));
        b.Raw(",\"died\":").Int(died ? 1 : 0).Raw(",\"drop\":").Int(dropped).Raw(",\"trunc\":").Int(truncated ? 1 : 0);
        b.Raw(",\"mem1_mb\":").Int(mem1Mb).Raw(",\"retained1\":").Int(retained1);
        b.Raw(",\"retained_dead1\":").Int(retainedDead1).Raw(",\"retained_gone1\":").Int(retainedGone1).Raw("}").Nl();
    }
}
