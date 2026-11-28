// Core/Continuation.cs
using System;
using System.IO;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Resultado da procura de um arquivo para continuar na reconexão.</summary>
internal readonly struct ContinuationResult
{
    public readonly string? Path;
    /// <summary>O último byte do arquivo não é uma quebra de linha (linha cortada): a linha de reconexão começa por uma.</summary>
    public readonly bool NeedsNewline;
    /// <summary>O arquivo já tinha a linha de fim (a sessão anterior terminou, por exemplo numa queda de rede).</summary>
    public readonly bool AfterEnd;

    public ContinuationResult(string? path, bool needsNewline, bool afterEnd)
    {
        Path = path;
        NeedsNewline = needsNewline;
        AfterEnd = afterEnd;
    }
}

/// <summary>Regra de continuação do arquivo na reconexão (nunca reescreve linhas já gravadas). Sem dependência do Unity.</summary>
internal static class Continuation
{
    const int MaxHeadLines = 5;

    /// <summary>
    /// O arquivo mais recente continua se: é da mesma raid (pelo identificador, se existir); o mapa, quando os dois lados o
    /// conhecem, é o mesmo; foi gravado há pouco tempo; ainda cabe no teto. O mapa do arquivo vem do cabeçalho ou da linha
    /// "m" (o jogo só o atribui no fim do carregamento), nas primeiras linhas. A linha de fim não impede a continuação
    /// quando o identificador da raid confere (queda de rede e saída para o menu também a gravam). Sem identificador da raid,
    /// só continua se os dois lados conhecem o mapa e ele é o mesmo, e o arquivo não tem linha de fim.
    /// </summary>
    public static ContinuationResult TryFind(string dir, string map, string raid, int maxAgeMin, long maxBytes)
    {
        try
        {
            FileInfo? last = null;
            foreach (FileInfo f in new DirectoryInfo(dir).GetFiles(Retention.Pattern))
            {
                if (last == null || f.LastWriteTimeUtc > last.LastWriteTimeUtc) last = f;
            }
            if (last == null || (DateTime.UtcNow - last.LastWriteTimeUtc).TotalMinutes > maxAgeMin) return default;

            using var fs = new FileStream(last.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (fs.Length >= maxBytes) return default;
            using var sr = new StreamReader(fs, System.Text.Encoding.ASCII, false, 4096, true);
            string? head = sr.ReadLine();
            if (head == null || !head.Contains("\"k\":\"h\"")) return default;

            string fileMap = StringField(head, "map");
            for (int n = 1; fileMap.Length == 0 && n < MaxHeadLines; n++)
            {
                string? line = sr.ReadLine();
                if (line == null) break;
                if (line.Contains("\"k\":\"m\"")) fileMap = StringField(line, "map");
            }

            if (map.Length > 0 && fileMap.Length > 0 && map != fileMap) return default;
            bool sameRaidId = raid.Length > 0 && StringField(head, "raid") == raid;
            if (raid.Length > 0 && !sameRaidId) return default;
            if (raid.Length == 0 && (map.Length == 0 || map != fileMap)) return default;

            long take = Math.Min(fs.Length, 512);
            var tail = new byte[take];
            fs.Seek(-take, SeekOrigin.End);
            int read = fs.Read(tail, 0, tail.Length);
            string t = System.Text.Encoding.ASCII.GetString(tail, 0, read);
            bool ended = t.Contains("\"k\":\"e\"");
            if (ended && !sameRaidId) return default; // sem identificador, uma raid que terminou é outra raid
            bool needsNewline = read > 0 && tail[read - 1] != (byte)'\n';
            return new ContinuationResult(last.FullName, needsNewline, ended);
        }
        catch (Exception)
        {
            return default;
        }
    }

    /// <summary>Valor de um campo de texto simples ("chave":"valor") da linha, ou vazio.</summary>
    static string StringField(string line, string key)
    {
        string k = "\"" + key + "\":\"";
        int i = line.IndexOf(k, StringComparison.Ordinal);
        if (i < 0) return "";
        i += k.Length;
        int j = line.IndexOf('"', i);
        return j < 0 ? "" : line.Substring(i, j - i);
    }
}
