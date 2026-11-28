// Output/FileSink.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace TarkovRedLine.BotMeter.Output;

/// <summary>
/// Gravador em segundo plano. A thread principal só copia a linha para um bloco pré-alocado (sem tocar no disco);
/// uma thread própria grava. Sem bloco livre, a linha é descartada e contada: nunca bloqueia o frame.
/// </summary>
internal sealed class FileSink : IDisposable
{
    const int BlockSize = 64 * 1024;
    const int BlockCount = 8;

    readonly object _gate = new();
    readonly Queue<(byte[] Buf, int Len)> _ready = new();
    readonly Stack<byte[]> _free = new();
    readonly Thread _thread;
    readonly Stream _fs;

    bool _stop;
    int _dropped;
    long _written;
    volatile bool _failed;

    public string Path { get; }
    public bool Failed => _failed;
    public int Dropped => _dropped;
    public long BytesWritten => Interlocked.Read(ref _written);

    public FileSink(string path, bool append)
        : this(new FileStream(path, append ? FileMode.Append : FileMode.CreateNew, FileAccess.Write, FileShare.Read, 4096), path)
    {
    }

    /// <summary>Para testes: grava em um fluxo qualquer (por exemplo, um que falha) em vez de um arquivo.</summary>
    internal FileSink(Stream stream, string path)
    {
        Path = path;
        _fs = stream;
        _written = stream.CanSeek ? stream.Length : 0;
        for (int i = 0; i < BlockCount; i++) _free.Push(new byte[BlockSize]);

        _thread = new Thread(Run) { IsBackground = true, Name = "TRL-BotMeter writer" };
        _thread.Start();
    }

    /// <summary>Entrega uma linha ao gravador. Devolve false se foi descartada.</summary>
    public bool TryWrite(byte[] src, int len)
    {
        if (_failed || len <= 0 || len > BlockSize) { Interlocked.Increment(ref _dropped); return false; }
        lock (_gate)
        {
            if (_stop || _free.Count == 0) { _dropped++; return false; }
            byte[] blk = _free.Pop();
            Buffer.BlockCopy(src, 0, blk, 0, len);
            _ready.Enqueue((blk, len));
            Monitor.Pulse(_gate);
        }
        return true;
    }

    void Run()
    {
        while (true)
        {
            (byte[] Buf, int Len) item;
            lock (_gate)
            {
                while (_ready.Count == 0 && !_stop) Monitor.Wait(_gate);
                if (_ready.Count == 0) break;
                item = _ready.Dequeue();
            }
            try
            {
                _fs.Write(item.Buf, 0, item.Len);
                Flush(false);
                Interlocked.Add(ref _written, item.Len);
            }
            catch (Exception)
            {
                _failed = true;
            }
            lock (_gate) _free.Push(item.Buf);
        }
        try { Flush(true); } catch (Exception) { _failed = true; }
    }

    void Flush(bool toDisk)
    {
        if (_fs is FileStream f) f.Flush(toDisk);
        else _fs.Flush();
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _stop = true;
            Monitor.PulseAll(_gate);
        }
        _thread.Join(2000);
        try { _fs.Dispose(); } catch (Exception) { /* já registrado em _failed */ }
    }
}
