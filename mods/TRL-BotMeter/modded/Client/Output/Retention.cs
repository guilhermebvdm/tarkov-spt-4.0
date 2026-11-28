// Output/Retention.cs
using System;
using System.IO;
using System.Linq;

namespace TarkovRedLine.BotMeter.Output;

internal static class Retention
{
    public const string Pattern = "raid_*.jsonl";

    /// <summary>
    /// Mantém no máximo maxFiles arquivos e maxBytes no total, apagando os mais antigos primeiro.
    /// Nunca apaga o arquivo mais recente nem o que está aberto por outra instância do jogo (a exclusão falha e é pulada).
    /// </summary>
    public static void Apply(string dir, int maxFiles, long maxBytes)
    {
        FileInfo[] files;
        try
        {
            files = new DirectoryInfo(dir).GetFiles(Pattern).OrderByDescending(f => f.LastWriteTimeUtc).ToArray();
        }
        catch (Exception)
        {
            return;
        }

        long total = 0;
        for (int i = 0; i < files.Length; i++)
        {
            total += files[i].Length;
            bool overLimit = i >= maxFiles || total > maxBytes;
            if (i == 0 || !overLimit) continue;
            long len = files[i].Length;
            try
            {
                files[i].Delete();
                total -= len;
            }
            catch (Exception)
            {
                // em uso por outra instância, ou sem permissão: fica
            }
        }
    }
}
