using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using TarkovRedLine.BotMeter.Core;
using TarkovRedLine.BotMeter.Output;

static class T
{
    static int _fail, _ok;

    static void Check(bool cond, string what)
    {
        if (cond) { _ok++; Console.WriteLine("  ok   " + what); }
        else { _fail++; Console.WriteLine("  FAIL " + what); }
    }

    static bool Near(double a, double b, double tolRel) => Math.Abs(a - b) <= Math.Abs(b) * tolRel;

    static string Str(LineBuilder b) => Encoding.ASCII.GetString(b.Buffer, 0, b.Length);

    static int Main()
    {
        Console.WriteLine("Probe: tempo próprio com aninhamento");
        Probe.MainThreadId = Environment.CurrentManagedThreadId;
        Probe.Active = true;
        Probe.Epoch++;
        Probe.ResetAll();
        Tok a = Probe.Enter();
        Thread.Sleep(20);
        Tok b = Probe.Enter();
        Thread.Sleep(40);
        Probe.Exit(Sys.Path, b);
        Probe.Exit(Sys.Brain, a);
        double selfA = Probe.TicksToMs(Probe.SelfTicks[Sys.Brain]);
        double selfB = Probe.TicksToMs(Probe.SelfTicks[Sys.Path]);
        double inclA = Probe.TicksToMs(Probe.InclTicks[Sys.Brain]);
        Check(Near(selfA, 20, 0.5), $"self(brain) ~ 20 ms (deu {selfA:F1})");
        Check(Near(selfB, 40, 0.5), $"self(path) ~ 40 ms (deu {selfB:F1})");
        Check(Near(inclA, 60, 0.4), $"incl(brain) ~ 60 ms (deu {inclA:F1})");
        Check(Near(selfA + selfB, inclA, 0.02), "soma dos próprios = inclusivo do pai (sem contar duas vezes)");
        Check(Probe.Calls[Sys.Brain] == 1 && Probe.Calls[Sys.Path] == 1, "contagem de chamadas");

        Console.WriteLine("Probe: mesmo sistema aninhado nele mesmo");
        Probe.ResetAll();
        Tok o = Probe.Enter();
        Thread.Sleep(10);
        Tok i = Probe.Enter();
        Thread.Sleep(10);
        Probe.Exit(Sys.Path, i);
        Probe.Exit(Sys.Path, o);
        double selfSum = Probe.TicksToMs(Probe.SelfTicks[Sys.Path]);
        Check(Near(selfSum, 20, 0.5), $"self soma ~ 20 ms, sem dobrar (deu {selfSum:F1})");

        Console.WriteLine("Probe: outra thread e sessão antiga");
        Probe.ResetAll();
        var th = new Thread(() =>
        {
            Tok t = Probe.Enter();
            Thread.Sleep(15);
            Probe.Exit(Sys.Vision, t);
        });
        th.Start();
        th.Join();
        double off = Probe.TicksToMs(Probe.OffThreadTicks[Sys.Vision]);
        Check(Near(off, 15, 0.6), $"tempo fora da thread principal registrado à parte (deu {off:F1})");
        Check(Probe.SelfTicks[Sys.Vision] == 0, "não entra no tempo do frame");

        Tok old = Probe.Enter();
        Probe.Epoch++;
        Probe.Exit(Sys.Brain, old);
        Check(Probe.Calls[Sys.Brain] == 0, "Exit de uma sessão anterior é ignorado (época)");

        Probe.Active = false;
        Check(Probe.Enter().Kind == 0, "inativo: Enter devolve token ignorado");

        Console.WriteLine("Probe: pilha desbalanceada se recupera no fim do frame");
        Probe.Active = true;
        Probe.Epoch++;
        Probe.Enter();
        Probe.Enter();
        Probe.ResetFrame();
        Tok r = Probe.Enter();
        Probe.Exit(Sys.Brain, r);
        Check(Probe.Calls[Sys.Brain] == 1, "ResetFrame zera a profundidade");

        Console.WriteLine("Probe: custo do gancho");
        Probe.Calibrate();
        Check(Probe.HookNs > 0 && Probe.HookNs < 2000, $"par Enter/Exit custa {Probe.HookNs:F0} ns");

        Console.WriteLine("LogHistogram");
        var h = new LogHistogram();
        for (int k = 1; k <= 100; k++) h.Add(k);
        Check(Near(h.Percentile(0.50), 50, 0.25), $"p50 ~ 50 (deu {h.Percentile(0.50):F1})");
        Check(Near(h.Percentile(0.95), 95, 0.25), $"p95 ~ 95 (deu {h.Percentile(0.95):F1})");
        Check(Near(h.Percentile(0.99), 99, 0.25), $"p99 ~ 99 (deu {h.Percentile(0.99):F1})");
        Check(h.Max == 100f && h.Count == 100 && Near(h.Sum, 5050, 0.001), "max, contagem e soma exatos");
        var e = new LogHistogram();
        Check(e.Percentile(0.5) == 0f, "vazio devolve 0");
        e.Add(float.NaN);
        e.Add(-3f);
        e.Add(5000f);
        Check(e.Count == 3 && e.Max == 5000f, "NaN e negativo viram 0; valor enorme cabe no último bucket");

        Console.WriteLine("LineBuilder");
        var lb = new LineBuilder(256);
        lb.Int(-123).Ch(',').Int(0).Ch(',').Int(long.MaxValue).Ch(',').Int(long.MinValue);
        Check(Str(lb) == "-123,0,9223372036854775807,-9223372036854775808", "inteiros, incluindo extremos: " + Str(lb));
        lb.Clear();
        lb.Ms(1.2345).Ch(',').Ms(0).Ch(',').Ms(12.0).Ch(',').Ms(double.NaN).Ch(',').Ms(-4).Ch(',').Ms(0.05);
        Check(Str(lb) == "1.235,0.000,12.000,0.000,0.000,0.050", "Ms: " + Str(lb));
        lb.Clear();
        lb.Ms2(0).Ch(',').Ms2(1.236).Ch(',').Ms2(0.004).Ch(',').Ms2(12.5).Ch(',').Ms2(0.07);
        Check(Str(lb) == "0,1.24,0,12.50,0.07", "Ms2: " + Str(lb));
        lb.Clear();
        lb.Str("a\"b\\c\né");
        Check(Str(lb) == "\"a\\\"b\\\\c??\"", "Str escapa aspas e barra; fora do ASCII vira '?': " + Str(lb));
        var small = new LineBuilder(4);
        small.Raw("abcdefgh");
        Check(small.Overflow && small.Length == 0, "estouro marca Overflow sem escrever pela metade");

        Console.WriteLine("FileSink");
        string dir = Path.Combine(Path.GetTempPath(), "botmeter-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "raid_a.jsonl");
        var sink = new FileSink(path, append: false);
        byte[] l1 = Encoding.ASCII.GetBytes("{\"k\":\"h\"}\n");
        byte[] l2 = Encoding.ASCII.GetBytes("{\"k\":\"w\"}\n");
        Check(sink.TryWrite(l1, l1.Length) && sink.TryWrite(l2, l2.Length), "duas linhas aceitas");
        Check(!sink.TryWrite(new byte[200_000], 200_000), "linha maior que o bloco é descartada e contada");
        sink.Dispose();
        Check(File.ReadAllText(path) == "{\"k\":\"h\"}\n{\"k\":\"w\"}\n", "conteúdo e ordem preservados");
        Check(sink.Dropped == 1 && !sink.Failed, "descartes contados, sem falha");
        var sink2 = new FileSink(path, append: true);
        byte[] l3 = Encoding.ASCII.GetBytes("{\"k\":\"r\"}\n");
        sink2.TryWrite(l3, l3.Length);
        sink2.Dispose();
        Check(File.ReadAllText(path).EndsWith("{\"k\":\"r\"}\n") && File.ReadAllLines(path).Length == 3, "append continua o arquivo");

        var s3 = new FileSink(Path.Combine(dir, "raid_busy.jsonl"), append: false);
        bool blocked = false;
        try { using var x = new FileStream(Path.Combine(dir, "raid_busy.jsonl"), FileMode.Append, FileAccess.Write, FileShare.Read); }
        catch (IOException) { blocked = true; }
        Check(blocked, "segunda instância não consegue abrir para escrita o arquivo em uso");
        s3.Dispose();

        Console.WriteLine("Retention");
        foreach (string f in Directory.GetFiles(dir)) File.Delete(f);
        for (int k = 0; k < 6; k++)
        {
            string f = Path.Combine(dir, $"raid_{k}.jsonl");
            File.WriteAllBytes(f, new byte[1000]);
            File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddMinutes(-60 + k * 10));
        }
        Retention.Apply(dir, maxFiles: 3, maxBytes: long.MaxValue);
        string[] left = Directory.GetFiles(dir);
        Array.Sort(left);
        Check(left.Length == 3 && left[0].EndsWith("raid_3.jsonl") && left[2].EndsWith("raid_5.jsonl"), "mantém os 3 mais recentes");
        Retention.Apply(dir, maxFiles: 100, maxBytes: 1500);
        Check(Directory.GetFiles(dir).Length == 1 && Directory.GetFiles(dir)[0].EndsWith("raid_5.jsonl"), "limite de tamanho apaga os antigos, nunca o mais recente");
        Retention.Apply(dir, maxFiles: 1, maxBytes: 1);
        Check(Directory.GetFiles(dir).Length == 1, "o mais recente nunca é apagado, mesmo acima do limite");
        var busy = new FileSink(Path.Combine(dir, "raid_old.jsonl"), append: false);
        File.SetLastWriteTimeUtc(Path.Combine(dir, "raid_old.jsonl"), DateTime.UtcNow.AddDays(-2));
        Retention.Apply(dir, maxFiles: 1, maxBytes: long.MaxValue);
        Check(File.Exists(Path.Combine(dir, "raid_old.jsonl")), "arquivo aberto por outra instância não é apagado");
        busy.Dispose();
        Directory.Delete(dir, true);

        FileSinkFailure();
        Pacer();
        ContinuationRules();
        JsonLines();

        Console.WriteLine($"\n{_ok} ok, {_fail} falhas");
        return _fail == 0 ? 0 : 1;
    }

    static void FileSinkFailure()
    {
        Console.WriteLine("FileSink: gravação que falha");
        var bad = new FileSink(new ThrowStream(), "x");
        byte[] l = Encoding.ASCII.GetBytes("{\"k\":\"w\"}\n");
        Check(bad.TryWrite(l, l.Length), "a linha é aceita (a falha só aparece na thread de gravação)");
        for (int i = 0; i < 200 && !bad.Failed; i++) Thread.Sleep(10);
        Check(bad.Failed, "a falha da gravação é registrada em Failed");
        int before = bad.Dropped;
        Check(!bad.TryWrite(l, l.Length) && bad.Dropped == before + 1, "com falha, a linha seguinte é descartada e contada");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        bad.Dispose();
        Check(sw.ElapsedMilliseconds < 2500, $"Dispose não trava com o fluxo em falha ({sw.ElapsedMilliseconds} ms)");
    }

    static void Pacer()
    {
        Console.WriteLine("SessionPacer: tempo do frame e fases");
        var p = new SessionPacer(0, -1);
        Check(p.Phase == 'c' && p.WindowLength == 1.0, "nasce em carregando, janela de 1 s");
        Check(p.FrameMs(10.0) < 0, "primeiro frame não tem duração");
        Check(Near(p.FrameMs(10.016), 16, 0.01), "frame = intervalo entre dois fechamentos");
        Check(!p.TryAdvance(100), "carregando não passa para regime antes do tempo");
        Check(p.OnGameStarted(30) && p.Phase == 'i' && p.StartedAt == 30, "OnGameStarted: carregando vira início");
        Check(!p.OnGameStarted(31), "um segundo OnGameStarted não muda nada");
        Check(!p.TryAdvance(89.9) && p.TryAdvance(90) && p.Phase == 'r' && p.WindowLength == 10.0, "início dura 60 s e vira regime com janela de 10 s");

        var mid = new SessionPacer(500, 10);
        Check(mid.Phase == 'i' && Near(mid.StartedAt, 490, 0.001), "sessão aberta 10 s depois do aviso começa em início");
        Check(mid.TryAdvance(550) && mid.Phase == 'r', "e vira regime quando completam 60 s do aviso");
        Check(new SessionPacer(500, 100).Phase == 'r', "sessão aberta 100 s depois do aviso começa em regime");

        var lost = new SessionPacer(0, -1);
        Check(!lost.TryAdvance(599) && lost.TryAdvance(601) && lost.Phase == 'r', "sem OnGameStarted, o carregamento vira regime após 10 min");

        var w = new SessionPacer(0, -1);
        w.StartWindow(5);
        Check(!w.WindowDue(5.9) && w.WindowDue(6.0), "janela de carregamento vence em 1 s");

        Console.WriteLine("SessionPacer: orçamento de picos");
        var s = new SessionPacer(0, -1);
        bool detail;
        int sent = 0;
        for (int k = 0; k < 6; k++)
        {
            double t = 10 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                Check(!detail, "picos do carregamento não levam detalhe");
                s.CommitSpike(t, detail);
                sent++;
            }
        }
        Check(sent == 3, $"carregamento permite 3 picos (deu {sent})");
        Check(!s.CanSpike(10 + 5, 0, out detail) && s.SpikesSkipped >= 3, "acima do orçamento, o pico é descartado e contado");

        s.OnGameStarted(60);
        int startSent = 0, startDetail = 0;
        for (int k = 0; k < 30; k++)
        {
            double t = 100 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                if (detail) startDetail++;
                s.CommitSpike(t, detail);
                startSent++;
            }
        }
        Check(startSent == 20 && startDetail == 20, $"início permite 20 picos, todos com detalhe (deu {startSent}/{startDetail})");

        Check(s.TryAdvance(60 + 61) && s.Phase == 'r', "início vira regime");
        int regSent = 0, regDetail = 0;
        for (int k = 0; k < 60; k++)
        {
            double t = 1000 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                if (detail) regDetail++;
                s.CommitSpike(t, detail);
                regSent++;
            }
        }
        Check(s.SpikesSent == 50 && regSent == 27, $"o teto de 50 picos por raid vale (total {s.SpikesSent}, regime {regSent})");
        Check(regDetail == 0 && s.SpikesDetail == 20, "o detalhe para nos 20 primeiros");

        var g = new SessionPacer(0, 200);
        Check(g.CanSpike(1000, 0, out detail), "regime aceita o primeiro pico");
        g.CommitSpike(1000, detail);
        Check(!g.CanSpike(1004.9, 0, out detail) && g.CanSpike(1005.0, 0, out detail), "mínimo de 5 s entre picos");
        Check(!g.CanSpike(2000, SessionPacer.MaxSpikeFileBytes, out detail), "arquivo de 1 MB ou mais não recebe mais picos");
    }

    static string Head(string map, string raid) =>
        "{\"k\":\"h\",\"v\":1,\"map\":\"" + map + "\",\"raid\":\"" + raid + "\"}\n";

    static string MakeRaidFile(string dir, string name, string content, int ageMin)
    {
        string f = Path.Combine(dir, name);
        File.WriteAllText(f, content);
        File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddMinutes(-ageMin));
        return f;
    }

    static void ContinuationRules()
    {
        Console.WriteLine("Continuation: reconexão na mesma raid");
        string d = Path.Combine(Path.GetTempPath(), "botmeter-cont-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        const long cap = 2 * 1024 * 1024;
        string win = "{\"k\":\"w\"}\n";
        string end = "{\"k\":\"e\",\"reason\":\"destroy\"}\n";

        string a = MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        ContinuationResult r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && !r.NeedsNewline && !r.AfterEnd, "arquivo sem linha de fim, mesmo mapa e mesma raid: continua");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win + "{\"k\":\"w\",\"x\"", 5);
        r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && r.NeedsNewline, "última linha cortada: a linha de reconexão começa por uma quebra");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win + end, 5);
        r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && r.AfterEnd, "queda de rede ou saída normal gravam a linha de fim: com o identificador igual, continua");

        r = Continuation.TryFind(d, "factory4_day", "", 30, cap);
        Check(r.Path == null, "sem identificador da raid, arquivo com linha de fim é outra raid");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "") + win, 5);
        r = Continuation.TryFind(d, "factory4_day", "", 30, cap);
        Check(r.Path == a, "sem identificador e sem linha de fim, o mesmo mapa recente continua");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        Check(Continuation.TryFind(d, "bigmap", "abc", 30, cap).Path == null, "outro mapa: arquivo novo");
        Check(Continuation.TryFind(d, "factory4_day", "xyz", 30, cap).Path == null, "outra raid: arquivo novo");
        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 45);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == null, "gravado há mais de 30 min: arquivo novo");
        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, 10).Path == null, "arquivo no teto de tamanho: arquivo novo");

        string b = MakeRaidFile(d, "raid_b.jsonl", Head("factory4_day", "abc") + win, 1);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == b, "entre vários, usa o mais recente");
        Check(Continuation.TryFind(Path.Combine(d, "nao-existe"), "m", "r", 30, cap).Path == null, "pasta inexistente: sem erro");

        Console.WriteLine("Continuation: mapa conhecido só depois da abertura");
        string headNoMap = "{\"k\":\"h\",\"v\":1,\"map\":\"\",\"raid\":\"abc\"}\n";
        string mapLine = "{\"k\":\"m\",\"t\":3.2,\"map\":\"factory4_day\"}\n";
        File.Delete(Path.Combine(d, "raid_b.jsonl"));
        a = MakeRaidFile(d, "raid_a.jsonl", headNoMap + win + mapLine + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == a, "mapa na linha m: continua com o mesmo mapa");
        Check(Continuation.TryFind(d, "bigmap", "abc", 30, cap).Path == null, "mapa na linha m diferente do atual: arquivo novo");
        Check(Continuation.TryFind(d, "", "abc", 30, cap).Path == a, "mapa atual ainda desconhecido: a raid decide");
        Check(Continuation.TryFind(d, "", "", 30, cap).Path == null, "sem raid e sem mapa nos dois lados: não dá para saber, arquivo novo");
        a = MakeRaidFile(d, "raid_a.jsonl", headNoMap + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "", 30, cap).Path == null, "sem identificador da raid e com mapa desconhecido no arquivo: arquivo novo");

        Directory.Delete(d, true);
    }

    /// <summary>Uma linha do arquivo é um JSON válido terminado em exatamente uma quebra de linha.</summary>
    static bool IsJsonLine(string line, string what, out JsonElement root)
    {
        root = default;
        string body = line.TrimStart('\n');
        bool oneNewline = body.EndsWith("\n") && body.IndexOf('\n') == body.Length - 1;
        try
        {
            using var doc = JsonDocument.Parse(body.TrimEnd('\n'));
            root = doc.RootElement.Clone();
        }
        catch (Exception e)
        {
            Console.WriteLine("  (JSON inválido em " + what + ": " + e.Message + ")\n  " + line);
            return false;
        }
        return oneNewline && root.ValueKind == JsonValueKind.Object;
    }

    static string TakeLine(LineBuilder b)
    {
        string s = Encoding.ASCII.GetString(b.Buffer, 0, b.Length);
        b.Clear();
        return s;
    }

    static bool Arr(JsonElement e, string name, int len) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array && v.GetArrayLength() == len;

    static void JsonLines()
    {
        Console.WriteLine("Formato do arquivo: cada linha é um JSON válido");
        var b = new LineBuilder(64 * 1024);
        var samples = new List<string>();

        // Cabeçalho, com texto que exige escape.
        var h = new HeaderData
        {
            Meter = "0.1.0", Eft = 40087, Map = "", Mode = "client", Join = "reconnect", Raid = "9f1c2d3e4a5b",
            Inst = "3b1f0a9c77d24e11", Utc = "2026-10-30T12:00:00Z", Continues = "raid_20261030_115500_000_factory4_day_3b1f0a9c.jsonl",
            MidRaid = true, SinceStartS = 12.5, FocusGate = true, HookNs = 180.2, HookNsRaw = 57.3, Light0 = false,
            Mem0Mb = 2048, Retained0 = 40, RetainedGone0 = 12, Cpu = "AMD Ryzen \"X\" \\ é", Cores = 8, RamMb = 32768, Gpu = "NVIDIA GeForce RTX",
            VramMb = 12288, Res = "2560x1440", Quality = 3,
            Mods = new[] { "com.fika.core@2.10.5", "me.sol.sain@4.8.0" }, PatchMissing = new[] { "fika_remote", "mover(light)" },
        };
        LineWriters.Header(b, h);
        string line = TakeLine(b);
        samples.Add(line);
        bool ok = IsJsonLine(line, "cabeçalho", out JsonElement r);
        Check(ok && r.GetProperty("k").GetString() == "h" && r.GetProperty("map").GetString() == "", "cabeçalho: JSON válido, mapa vazio permitido");
        Check(ok && r.GetProperty("hw").GetProperty("cpu").GetString() == "AMD Ryzen \"X\" \\ ?", "cabeçalho: aspas, barra e caractere fora do ASCII");
        Check(ok && Arr(r, "mods", 2) && Arr(r, "sys", Sys.Count) && Arr(r, "patch_missing", 2), "cabeçalho: listas de mods, sistemas e ausentes");
        Check(ok && r.GetProperty("retained0").GetInt32() == 40 && r.GetProperty("retained_gone0").GetInt32() == 12, "cabeçalho: tamanho da lista estática e entradas zumbis");
        LineWriters.Header(b, new HeaderData());
        Check(IsJsonLine(TakeLine(b), "cabeçalho vazio", out _), "cabeçalho com todos os campos vazios continua válido");

        // Linhas pequenas.
        LineWriters.Own(b, "layer_a", "SAIN");
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "own", out r) && r.GetProperty("owner").GetString() == "SAIN", "linha own");
        LineWriters.MapKnown(b, 3.25, "factory4_day");
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "m", out r) && r.GetProperty("map").GetString() == "factory4_day", "linha m (mapa conhecido depois)");
        LineWriters.Reconnect(b, false, "2026-10-30T12:05:00Z", true);
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "r", out r) && r.GetProperty("after_end").GetInt32() == 1, "linha r (reconexão)");
        LineWriters.Reconnect(b, true, "2026-10-30T12:05:00Z", false);
        string cut = TakeLine(b);
        Check(cut.StartsWith("\n{") && IsJsonLine(cut, "r com quebra", out _), "linha r depois de uma linha cortada começa por quebra de linha");
        LineWriters.End(b, 1234.5, "destroy", 98765, 7, 3, -1, false, 0, false, 2100, 41, 8, 25);
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "e", out r) && r.GetProperty("reason").GetString() == "destroy" && r.GetProperty("died").GetInt32() == 0
            && r.GetProperty("retained_gone1").GetInt32() == 25, "linha e (fim), com as entradas zumbis da lista estática");

        // Janela nas três fases, com bots, remotos e off-thread.
        foreach (char ph in new[] { 'c', 'i', 'r' })
        {
            Probe.ResetAll();
            var w = new Window();
            w.Reset(0, ph);
            for (int i = 0; i < 100; i++)
            {
                w.Frames++;
                w.Frame.Add(16f + i % 7);
                w.Self[Sys.Brain].Add(2.5f + i % 3);
                w.Self[Sys.Path].Add(i % 10 == 0 ? 4.2f : 0f);
            }
            w.Calls[Sys.Brain] = 100; w.ActiveFrames[Sys.Brain] = 100; w.InclMs[Sys.Brain] = 300.5;
            w.Calls[Sys.Path] = 20; w.ActiveFrames[Sys.Path] = 10; w.InclMs[Sys.Path] = 42;
            w.Close.Add(0.03f);
            w.GcCollections = 1; w.AllocSumKb = 120.5; w.AllocMaxKb = 40;
            w.AddBots(new BotCounts { Available = true, Awake = 12, Asleep = 3, Dead = 5, Retained = 40, RetainedDead = 7, RetainedGone = 25, RemoteKnown = true, Remote = 9 });
            var off = new double[Sys.Count];
            off[Sys.SainBot] = 7.25;
            w.Write(b, 10.0, 0.012, false, 0, off);
            line = TakeLine(b);
            if (ph == 'r') samples.Add(line);
            ok = IsJsonLine(line, "janela " + ph, out r);
            Check(ok && r.GetProperty("ph").GetString() == ph.ToString() && Arr(r, "frame", 4), $"janela '{ph}': JSON válido, fase e percentis");
            Check(ok && r.GetProperty("bots").GetProperty("on").GetInt32() == 1 && Arr(r.GetProperty("bots"), "awake", 3)
                && Arr(r.GetProperty("bots"), "remote", 3) && r.GetProperty("bots").GetProperty("retained_gone").GetInt32() == 25,
                $"janela '{ph}': contagens de bots, de jogadores remotos e da lista estática");
            Check(ok && Arr(r.GetProperty("sys").GetProperty("brain"), "self", 4) && r.GetProperty("sys").GetProperty("sain_bot").GetProperty("off").GetDouble() > 7
                && Arr(r.GetProperty("meter"), "close", 4), $"janela '{ph}': sistemas, tempo fora da thread principal e custo do medidor");
        }

        // Janela vazia, com NaN, infinito e valores enormes.
        var w2 = new Window();
        w2.Reset(0, 'r');
        w2.Frames = 1;
        w2.Frame.Add(float.NaN);
        w2.Frame.Add(1e9f);
        w2.Self[Sys.Brain].Add(-5f);
        w2.AllocSumKb = double.NaN;
        w2.Write(b, 5.0, double.PositiveInfinity, true, 3, new double[Sys.Count]);
        ok = IsJsonLine(TakeLine(b), "janela extrema", out r);
        Check(ok && r.GetProperty("bots").GetProperty("on").GetInt32() == 0 && Arr(r.GetProperty("bots"), "dead", 3), "janela sem bots, com NaN e infinito: válida, contagens zeradas");

        // Lista estática: -1 (não achada) é número válido, e o último valor conhecido vale na janela de 1 s sem censo.
        var w3 = new Window();
        w3.Reset(0, 'c');
        w3.Frames = 1;
        w3.Frame.Add(16f);
        w3.Write(b, 1.0, 0, false, 0, new double[Sys.Count]);
        ok = IsJsonLine(TakeLine(b), "janela antes do censo", out r);
        Check(ok && r.GetProperty("bots").GetProperty("retained").GetInt32() == -1 && r.GetProperty("bots").GetProperty("retained_gone").GetInt32() == -1,
            "janela antes do primeiro censo: lista estática -1 (desconhecida), e não 0");
        w3.AddBots(new BotCounts { Retained = -1, RetainedDead = -1, RetainedGone = -1 });
        w3.Write(b, 2.0, 0, false, 0, new double[Sys.Count]);
        Check(IsJsonLine(TakeLine(b), "lista não achada", out r) && r.GetProperty("bots").GetProperty("retained").GetInt32() == -1, "lista estática não achada: -1 e JSON válido");
        w3.AddBots(new BotCounts { Retained = 40, RetainedDead = 3, RetainedGone = 30 });
        w3.Reset(1.0, 'c');
        w3.Frames = 1;
        w3.Frame.Add(16f);
        w3.Write(b, 2.0, 0, false, 0, new double[Sys.Count]);
        ok = IsJsonLine(TakeLine(b), "janela sem censo", out r);
        Check(ok && r.GetProperty("bots").GetProperty("retained").GetInt32() == 40 && r.GetProperty("bots").GetProperty("retained_gone").GetInt32() == 30,
            "janela de 1 s sem censo repete o último valor conhecido da lista estática");

        // Pico: com a caixa-preta cheia, sem ela, com ela vazia, e estouro do buffer.
        Probe.ResetAll();
        Probe.SelfTicks[Sys.Brain] = System.Diagnostics.Stopwatch.Frequency / 100;
        var ring = new FrameRing();
        for (int i = 0; i < 1200; i++) ring.Push(i * 0.005f, 5f + i % 50);
        LineWriters.Spike(b, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 10, 2, 1, ring, 6f);
        line = TakeLine(b);
        ok = IsJsonLine(line, "pico com detalhe", out r);
        bool rows = ok && r.TryGetProperty("d", out var d) && d.GetArrayLength() > 100 && d[0].GetArrayLength() == 2 + Sys.Count;
        Check(ok && r.GetProperty("map").GetString() == "factory4_day" && r.GetProperty("dom").GetString() == "brain" && Arr(r, "bots", 3), "pico: mapa, sistema dominante e bots");
        Check(rows, $"pico: detalhe dos últimos 5 s com {2 + Sys.Count} colunas por frame ({line.Length} bytes)");
        Check(line.Length < 60 * 1024, "pico com a caixa-preta cheia cabe no buffer da sessão (60 KB)");
        LineWriters.Spike(b, 6.0, 'i', 85.0, "other", 0.0, "", 0, 0, 0, null, 6f);
        ok = IsJsonLine(TakeLine(b), "pico sem detalhe", out r);
        Check(ok && !r.TryGetProperty("d", out _), "pico sem detalhe e com mapa vazio: válido, sem o campo d");
        LineWriters.Spike(b, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 1, 1, 1, new FrameRing(), 6f);
        ok = IsJsonLine(TakeLine(b), "pico com caixa-preta vazia", out r);
        Check(ok && r.TryGetProperty("d", out var d0) && d0.GetArrayLength() == 0, "pico com caixa-preta vazia: d é uma lista vazia");
        var tiny = new LineBuilder(100);
        LineWriters.Spike(tiny, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 1, 1, 1, ring, 6f);
        Check(tiny.Overflow, "buffer pequeno demais marca Overflow (a sessão regrava o pico sem o detalhe)");

        // Exemplo de pico para o arquivo de amostras: caixa-preta pequena.
        Probe.ResetAll();
        Probe.SelfTicks[Sys.Brain] = System.Diagnostics.Stopwatch.Frequency / 100;
        var small = new FrameRing();
        for (int i = 0; i < 8; i++) small.Push(5.0f + i * 0.1f, 14f + i * 9f);
        LineWriters.Spike(b, 5.8, 'r', 85.0, "brain", 60.0, "factory4_day", 12, 3, 5, small, 5.8f);
        samples.Add(TakeLine(b));

        string? file = Environment.GetEnvironmentVariable("BOTMETER_SAMPLES");
        if (!string.IsNullOrEmpty(file)) File.WriteAllText(file, string.Concat(samples));
    }
}

/// <summary>Fluxo cuja gravação sempre falha, para testar o FileSink.</summary>
sealed class ThrowStream : Stream
{
    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new IOException("disco cheio (simulado)");
}
