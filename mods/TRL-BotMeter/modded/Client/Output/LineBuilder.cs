// Output/LineBuilder.cs
using System;

namespace TarkovRedLine.BotMeter.Output;

/// <summary>Monta uma linha JSON em um buffer de bytes pré-alocado. Só ASCII; não aloca.</summary>
internal sealed class LineBuilder
{
    readonly byte[] _b;
    int _n;

    public LineBuilder(int capacity) => _b = new byte[capacity];

    public int Length => _n;
    public byte[] Buffer => _b;
    public bool Overflow { get; private set; }

    public void Clear()
    {
        _n = 0;
        Overflow = false;
    }

    bool Room(int k)
    {
        if (_n + k <= _b.Length) return true;
        Overflow = true;
        return false;
    }

    public LineBuilder Ch(char c)
    {
        if (Room(1)) _b[_n++] = (byte)c;
        return this;
    }

    /// <summary>Texto fixo em ASCII (chaves e pontuação do JSON).</summary>
    public LineBuilder Raw(string s)
    {
        if (!Room(s.Length)) return this;
        for (int i = 0; i < s.Length; i++) _b[_n++] = (byte)s[i];
        return this;
    }

    public LineBuilder Int(long v)
    {
        Span<byte> tmp = stackalloc byte[20];
        int i = tmp.Length;
        bool neg = v < 0;
        ulong u = neg ? (ulong)(-(v + 1)) + 1UL : (ulong)v;
        do
        {
            tmp[--i] = (byte)('0' + (int)(u % 10UL));
            u /= 10UL;
        } while (u != 0);
        if (neg) tmp[--i] = (byte)'-';
        int len = tmp.Length - i;
        if (!Room(len)) return this;
        for (; i < tmp.Length; i++) _b[_n++] = tmp[i];
        return this;
    }

    /// <summary>Número com 3 casas decimais (milissegundos). Valores inválidos viram 0.</summary>
    public LineBuilder Ms(double v)
    {
        if (double.IsNaN(v) || double.IsInfinity(v) || v < 0) v = 0;
        long scaled = (long)(v * 1000.0 + 0.5);
        Int(scaled / 1000);
        Ch('.');
        long frac = scaled % 1000;
        if (frac < 100) Ch('0');
        if (frac < 10) Ch('0');
        return Int(frac);
    }

    /// <summary>Como Ms, mas com 2 casas e "0" para zero (detalhe por frame da caixa-preta, para economizar bytes).</summary>
    public LineBuilder Ms2(double v)
    {
        if (double.IsNaN(v) || double.IsInfinity(v) || v <= 0.004) return Ch('0');
        long scaled = (long)(v * 100.0 + 0.5);
        Int(scaled / 100);
        Ch('.');
        long frac = scaled % 100;
        if (frac < 10) Ch('0');
        return Int(frac);
    }

    /// <summary>String entre aspas. Escapa aspas e barra; caractere fora do ASCII imprimível vira '?'.</summary>
    public LineBuilder Str(string? s)
    {
        Ch('"');
        if (s != null)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"' || c == '\\')
                {
                    Ch('\\');
                    Ch(c);
                }
                else if (c >= ' ' && c < 127)
                {
                    Ch(c);
                }
                else
                {
                    Ch('?');
                }
            }
        }
        return Ch('"');
    }

    public LineBuilder Nl() => Ch('\n');
}
