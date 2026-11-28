// Core/Session.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.BotMeter.Context;
using TarkovRedLine.BotMeter.Output;
using TarkovRedLine.BotMeter.Patches;
using UnityEngine;
using UnityEngine.Rendering;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Uma raid medida nesta máquina: do primeiro frame do mundo até o OnDestroy. Teardown idempotente.</summary>
internal sealed class Session
{
    public static Session? Current { get; private set; }

    /// <summary>Acima deste tamanho de arquivo (teto rígido) o medidor para de gravar tudo, menos a linha final.</summary>
    const long HardCapBytes = 2 * 1024 * 1024;
    const double MeterBudgetMs = 0.1;
    /// <summary>Uma sessão que nunca saiu do carregamento e durou menos que isto é "saída antes de carregar": o arquivo é apagado.</summary>
    const double DiscardLoadingBelowS = 120.0;

    // Mundo e instante do último OnGameStarted, guardados mesmo sem sessão aberta (sessão aberta depois do aviso, por
    // exemplo ao religar o medidor no F12, começa direto em início ou regime).
    static int _startedWorldId;
    static double _startedRealT = -1;

    readonly GameWorld _world;
    readonly FileSink _sink;
    readonly SessionPacer _p;
    readonly bool _checkFocus, _appended;
    readonly LineBuilder _line = new(60 * 1024);
    readonly Window _w = new();
    readonly FrameRing _ring = new();
    readonly double[] _offMs = new double[Sys.Count];
    readonly bool[] _ownWritten = new bool[3];
    readonly double _t0;

    string _map;
    double _nextCensus, _deathT = -1;
    int _gcPrev, _lightStreak, _windowsWritten;
    long _memPrev, _frames;
    bool _ending, _ended, _truncated, _skipNext;
    BotCounts _last;

    Session(GameWorld world, FileSink sink, SessionPacer pacer, string map, bool checkFocus, bool appended)
    {
        _world = world;
        _sink = sink;
        _p = pacer;
        _map = map;
        _checkFocus = checkFocus;
        _appended = appended;
        _t0 = Time.realtimeSinceStartupAsDouble;
        _gcPrev = GC.CollectionCount(0);
        _memPrev = GC.GetTotalMemory(false);
        _w.Reset(0, _p.Phase);
    }

    double Now => Time.realtimeSinceStartupAsDouble - _t0;

    /// <summary>Caminho do arquivo desta sessão (só para o log de diagnóstico do FrameLoop).</summary>
    internal string FilePath => _sink.Path;

    /// <summary>O jogo avisou o fim do carregamento (postfix de GameWorld.OnGameStarted). Vale com ou sem sessão aberta.</summary>
    public static void NoteGameStarted(GameWorld gw)
    {
        _startedWorldId = gw.GetInstanceID();
        _startedRealT = Time.realtimeSinceStartupAsDouble;
        Current?.OnGameStarted();
    }

    /// <summary>Segundos desde o OnGameStarted deste mundo, ou -1 se a sessão abre antes do aviso.</summary>
    static double StartedSince(GameWorld gw) =>
        _startedRealT >= 0 && _startedWorldId == gw.GetInstanceID() ? Time.realtimeSinceStartupAsDouble - _startedRealT : -1;

    public static Session? TryBegin(GameWorld gw, string dir)
    {
        FileSink? sink = null;
        try
        {
            Directory.CreateDirectory(dir);
            // O jogo só atribui o mapa no fim do carregamento (BaseLocalGame-1.cs:574, NetworkGame-1.cs:551): pode estar vazio aqui.
            string map = gw.LocationId ?? "";
            string raid = FikaBridge.RaidId();
            string join = FikaBridge.JoinKind();
            string inst = InstallId(dir);
            // O arquivo novo ainda vai nascer: a pasta termina com no máximo "Max Files" arquivos.
            Retention.Apply(dir, Math.Max(1, MeterConfig.MaxFiles.Value - 1), MeterConfig.MaxTotalMb.Value * 1024L * 1024L);

            // Reconexão na mesma raid: continua o arquivo anterior se as condições batem; senão abre um novo que aponta para ele.
            ContinuationResult cont = default;
            if (join == "reconnect") cont = Continuation.TryFind(dir, map, raid, 30, HardCapBytes);

            bool appended = false;
            if (cont.Path != null)
            {
                try
                {
                    sink = new FileSink(cont.Path, append: true);
                    appended = true;
                }
                catch (IOException)
                {
                    sink = null; // aberto por outra instância: cai para arquivo novo
                }
            }
            sink ??= OpenNew(dir, map, inst);

            // Servidor sem janela (batchmode, sem GPU ou headless do FIKA) pode reportar "sem foco" o tempo todo.
            bool checkFocus = !Application.isBatchMode
                && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null
                && FikaBridge.Mode() != "headless";

            double since = StartedSince(gw);
            Sys.ResetOwners();
            var s = new Session(gw, sink, new SessionPacer(0, since), map, checkFocus, appended);
            if (appended) s.WriteReconnect(cont.NeedsNewline, cont.AfterEnd);
            else s.WriteHeader(join, raid, inst, cont.Path == null ? "" : Path.GetFileName(cont.Path), since, checkFocus);

            Probe.ResetAll();
            Probe.Epoch++;
            Probe.Active = true;
            Current = s;
            return s;
        }
        catch (Exception e)
        {
            BotMeterPlugin.Log.LogWarning("session start failed, meter disabled: " + e.Message);
            MeterConfig.SelfDisabled = true;
            try { sink?.Dispose(); } // não deixa o arquivo e a thread de gravação abertos
            catch (Exception) { /* nada a fazer */ }
            return null;
        }
    }

    /// <summary>Abre um arquivo novo. Se o nome já existir (religar o medidor no mesmo instante), tenta com sufixo antes de desistir.</summary>
    static FileSink OpenNew(string dir, string map, string inst)
    {
        string baseName = NewName(map, inst);
        for (int i = 0; ; i++)
        {
            string name = i == 0 ? baseName : baseName.Substring(0, baseName.Length - ".jsonl".Length) + "_" + (i + 1) + ".jsonl";
            string path = Path.Combine(dir, name);
            try { return new FileSink(path, append: false); }
            catch (IOException) when (i < 4 && File.Exists(path)) { /* nome em uso: próximo sufixo */ }
        }
    }

    static string NewName(string map, string inst)
    {
        char[] m = map.Length == 0 ? "unk".ToCharArray() : map.ToCharArray();
        for (int i = 0; i < m.Length; i++) if (!char.IsLetterOrDigit(m[i])) m[i] = '_';
        return "raid_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") + "_" + new string(m) + "_" + inst.Substring(0, 8) + ".jsonl";
    }

    /// <summary>Identificador aleatório da instalação (não é ligado a nenhuma conta).</summary>
    static string InstallId(string dir)
    {
        string p = Path.Combine(dir, "install.id");
        try
        {
            if (File.Exists(p)) { string t = File.ReadAllText(p).Trim(); if (t.Length >= 8) return t; }
            string id = Guid.NewGuid().ToString("N");
            File.WriteAllText(p, id);
            return id;
        }
        catch (Exception)
        {
            return Guid.NewGuid().ToString("N");
        }
    }

    void Emit()
    {
        if (!_line.Overflow && !_sink.Failed) _sink.TryWrite(_line.Buffer, _line.Length);
        _line.Clear();
    }

    static string UtcNow() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

    void WriteHeader(string join, string raid, string inst, string continues, double since, bool focusGate)
    {
        BotCounts c = BotCensus.Sample();
        bool noGpu = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;

        var mods = new List<string>();
        foreach (var kv in Chainloader.PluginInfos) mods.Add(kv.Key + "@" + kv.Value.Metadata.Version);
        // Ganchos de alta frequência já removidos pelo modo leve nesta execução do jogo: também não aparecem nos dados.
        var missing = new List<string>(PatchRegistry.Missing);
        foreach (string m in PatchRegistry.LightRemoved) missing.Add(m + "(light)");

        var h = new HeaderData
        {
            Meter = BotMeterPlugin.Version, Eft = BotMeterPlugin.EftBuild, Map = _map, Mode = FikaBridge.Mode(),
            Join = join, Raid = raid, Inst = inst, Utc = UtcNow(), Continues = continues,
            MidRaid = since >= 0, SinceStartS = Math.Max(0, since), FocusGate = focusGate,
            HookNs = Probe.HookNs, HookNsRaw = Probe.HookNsRaw, Light0 = PatchRegistry.LightMode,
            Mem0Mb = GC.GetTotalMemory(false) / (1024 * 1024), Retained0 = c.Retained, RetainedGone0 = c.RetainedGone,
            // Hardware básico. Não grava nome da máquina, do usuário do sistema nem identificador do aparelho.
            Cpu = SystemInfo.processorType, Cores = SystemInfo.processorCount, RamMb = SystemInfo.systemMemorySize,
            Gpu = noGpu ? "n/d" : SystemInfo.graphicsDeviceName, VramMb = noGpu ? 0 : SystemInfo.graphicsMemorySize,
            Res = Screen.width + "x" + Screen.height, Quality = QualitySettings.GetQualityLevel(),
            Mods = mods.ToArray(), PatchMissing = missing.ToArray(),
        };
        LineWriters.Header(_line, h);
        Emit();
    }

    void WriteReconnect(bool needsNewline, bool afterEnd)
    {
        LineWriters.Reconnect(_line, needsNewline, UtcNow(), afterEnd);
        Emit();
    }

    /// <summary>Se o mapa ainda não era conhecido na abertura, grava a linha "m" assim que o jogo o atribuir.</summary>
    void LearnMap(double now)
    {
        if (_map.Length > 0) return;
        string m = _world.LocationId ?? "";
        if (m.Length == 0) return;
        _map = m;
        LineWriters.MapKnown(_line, now, m);
        Emit();
    }

    public void OnGameStarted()
    {
        if (_ended || _ending || _p.Phase != 'c') return;
        double now = Now;
        LearnMap(now);
        RollWindow(now);
        _p.OnGameStarted(now);
        _w.Reset(now, _p.Phase);
        _p.StartWindow(now);
        CheckSinkFailure();
    }

    /// <summary>Chamado pelo FrameLoop no LateUpdate, uma vez por frame. Fecha o frame que acabou.</summary>
    public void CloseFrame()
    {
        if (_ended || _ending || _truncated) return;
        long c0 = Stopwatch.GetTimestamp();
        double now = Now;

        // Tempo do frame = intervalo entre dois fechamentos, na mesma base do Probe. Time.unscaledDeltaTime seria o
        // frame anterior: o pico apontaria para o sistema errado.
        double frameMs = _p.FrameMs(now);
        bool skip = frameMs < 0 || _skipNext;
        _skipNext = false;

        if (_checkFocus && !Application.isFocused)
        {
            _w.UnfocusedFrames++;
            _skipNext = true; // o primeiro frame depois de voltar o foco carrega todo o tempo parado
            Probe.ResetFrame();
            return;
        }
        if (skip)
        {
            Probe.ResetFrame();
            return;
        }

        if (_p.TryAdvance(now))
        {
            RollWindow(now);
            _w.Reset(now, _p.Phase);
            _p.StartWindow(now);
            if (CheckSinkFailure()) return;
        }

        _frames++;
        _w.Frames++;
        _w.Frame.Add((float)frameMs);
        for (int s = 0; s < Sys.Count; s++)
        {
            _w.Self[s].Add((float)Probe.TicksToMs(Probe.SelfTicks[s]));
            if (Probe.Calls[s] > 0)
            {
                _w.ActiveFrames[s]++;
                _w.Calls[s] += Probe.Calls[s];
                _w.InclMs[s] += Probe.TicksToMs(Probe.InclTicks[s]);
            }
        }

        // Alocação por frame (aproximada): diferença do heap gerenciado quando não houve coleta no frame.
        int gc = GC.CollectionCount(0);
        long mem = GC.GetTotalMemory(false);
        if (gc != _gcPrev)
        {
            _w.GcCollections += gc - _gcPrev;
            _gcPrev = gc;
        }
        else
        {
            double kb = (mem - _memPrev) / 1024.0;
            if (kb > 0)
            {
                _w.AllocSumKb += kb;
                if (kb > _w.AllocMaxKb) _w.AllocMaxKb = kb;
            }
        }
        _memPrev = mem;

        _ring.Push((float)now, (float)frameMs);
        if (frameMs >= MeterConfig.SpikeMs.Value) OnSpike(now, (float)frameMs);
        Probe.ResetFrame();

        if (now >= _nextCensus)
        {
            _nextCensus = now + 1.0;
            _last = BotCensus.Sample();
            _w.AddBots(_last);
            PollDeath(now);
            LearnMap(now);
        }

        if (_p.WindowDue(now))
        {
            RollWindow(now);
            _w.Reset(now, _p.Phase);
            _p.StartWindow(now);
            if (CheckSinkFailure()) return;
        }

        _w.Close.Add((float)Probe.TicksToMs(Stopwatch.GetTimestamp() - c0));
    }

    void PollDeath(double now)
    {
        if (_deathT >= 0) return;
        var p = _world.MainPlayer;
        if (p != null && p.HealthController != null && !p.HealthController.IsAlive) _deathT = now;
    }

    void OnSpike(double now, float frameMs)
    {
        if (!_p.CanSpike(now, _sink.BytesWritten, out bool detail)) return;

        int dom = -1;
        long best = 0;
        for (int s = 0; s < Sys.Count; s++)
        {
            if (Probe.SelfTicks[s] > best) { best = Probe.SelfTicks[s]; dom = s; }
        }
        double domMs = Probe.TicksToMs(best);
        string domName = dom >= 0 && domMs >= frameMs * 0.5 ? Sys.Names[dom] : "other";

        for (int attempt = 0; attempt < 2; attempt++)
        {
            LineWriters.Spike(_line, now, _p.Phase, frameMs, domName, domMs, _map,
                _last.Awake, _last.Asleep, _last.Dead, detail ? _ring : null, (float)now);
            if (!_line.Overflow) break;
            _line.Clear();
            detail = false; // não coube com o detalhe: grava o pico sem ele
        }
        Emit();
        _p.CommitSpike(now, detail);
    }

    /// <summary>Fecha a janela atual e grava a linha. Nunca chama End: o chamador confere CheckSinkFailure depois.</summary>
    void RollWindow(double endT)
    {
        if (_truncated || (_w.Frames == 0 && _w.UnfocusedFrames == 0)) return;
        if (_sink.BytesWritten >= HardCapBytes)
        {
            _truncated = true; // raid muito longa: para de medir e de gravar, só a linha final ainda sai
            Probe.Active = false;
            return;
        }

        long calls = 0;
        for (int s = 0; s < Sys.Count; s++)
        {
            calls += _w.Calls[s];
            long off = System.Threading.Interlocked.Exchange(ref Probe.OffThreadTicks[s], 0);
            _offMs[s] = Probe.TicksToMs(off);
        }

        for (int i = 0; i < 3; i++)
        {
            string owner = Sys.OwnerOf(Sys.LayerA + i);
            if (_ownWritten[i] || owner.Length == 0) continue;
            _ownWritten[i] = true;
            LineWriters.Own(_line, Sys.Names[Sys.LayerA + i], owner);
            Emit();
        }

        double hookEstMs = calls * Probe.HookNs / 1e6;
        _w.Write(_line, endT, hookEstMs, PatchRegistry.LightMode, _sink.Dropped, _offMs);
        Emit();
        _windowsWritten++;

        // Autoproteção: se o custo do próprio medidor passa da meta por 3 janelas seguidas, tira os ganchos de alta frequência.
        double perFrame = (_w.Close.Sum + hookEstMs) / Math.Max(1, _w.Frames);
        if (perFrame > MeterBudgetMs) _lightStreak++;
        else _lightStreak = 0;
        if (_lightStreak >= 3 && !PatchRegistry.LightMode) PatchRegistry.EnterLightMode();
    }

    /// <summary>Se a gravação falhou, desliga o medidor e fecha a sessão. Chamado só de fora de RollWindow e End.</summary>
    bool CheckSinkFailure()
    {
        if (!_sink.Failed || _ended || _ending) return false;
        MeterConfig.SelfDisabled = true;
        BotMeterPlugin.Log.LogWarning("write failed, meter disabled for this session");
        End("sink_failed");
        return true;
    }

    public void End(string reason)
    {
        if (_ended || _ending) return;
        _ending = true;
        double now = Now;
        try
        {
            LearnMap(now);
            RollWindow(now);
            BotCounts c = BotCensus.Sample();
            LineWriters.End(_line, now, reason, _frames, _p.SpikesSent, _p.SpikesSkipped, _deathT, _deathT >= 0,
                _sink.Dropped, _truncated, GC.GetTotalMemory(false) / (1024 * 1024), c.Retained, c.RetainedDead, c.RetainedGone);
            Emit();
        }
        catch (Exception)
        {
            // fim de sessão nunca lança para o jogo
        }
        finally
        {
            _ended = true;
            Probe.Active = false;
            if (Current == this) Current = null;
            _sink.Dispose();
            DiscardIfEmpty(now);
        }
    }

    /// <summary>
    /// Saída antes de a raid começar (a sessão nunca saiu do carregamento e durou pouco) ou arquivo novo sem nenhuma janela
    /// nem pico: não fica na pasta. Arquivo continuado (reconexão) nunca é apagado. Uma sessão longa que ficou no
    /// carregamento (o aviso de início nunca chegou) é mantida: as janelas de carregamento têm valor.
    /// </summary>
    void DiscardIfEmpty(double now)
    {
        if (_appended) return;
        bool leftBeforeLoaded = _p.Phase == 'c' && now < DiscardLoadingBelowS;
        bool noData = _windowsWritten == 0 && _p.SpikesSent == 0;
        if (!leftBeforeLoaded && !noData) return;
        try { File.Delete(_sink.Path); }
        catch (Exception) { /* fica; a retenção cuida */ }
    }
}
