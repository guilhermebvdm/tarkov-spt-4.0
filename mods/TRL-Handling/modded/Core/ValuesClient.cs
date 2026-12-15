using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SPT.Common.Http;
using UnityEngine;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Pede o documento de valores à parte de servidor (H-034, D-17). Um pedido por execução do jogo; nova tentativa no
/// início da sessão seguinte só se o anterior falhou. Nunca bloqueia o quadro: o pedido corre numa tarefa de fundo e
/// uma corrotina do plugin aplica o resultado na thread principal.
/// </summary>
internal static class ValuesClient
{
    internal const string Route = "/trl/handling/values";
    private const float SlowAfterSeconds = 5f;

    private enum State { Idle, InFlight, Loaded, Failed }
    private static State _state = State.Idle;
    private static bool _warnedFailure;   // PA-01-04: aviso de falha uma vez por execução do jogo

    private static ItemLog Log => ItemLog.Server;

    /// <summary>Chamado na thread principal, no início de cada sessão.</summary>
    internal static void RequestIfNeeded()
    {
        if (_state == State.InFlight || _state == State.Loaded) return;
        // PA-01-03: Task.Run tira da thread principal o que roda depois de cada await interno do SPT.Common
        // (leitura do corpo, descompactação, UTF-8), que não usa ConfigureAwait(false).
        Task<string> task = Task.Run(() => RequestHandler.GetJsonAsync(Route));   // SPT.Common.Http.RequestHandler (descompilado)
        _state = State.InFlight;
        Plugin.Instance.StartCoroutine(Await(task));
    }

    // Corrotina do plugin: existe só enquanto o pedido está em andamento.
    private static IEnumerator Await(Task<string> task)
    {
        long started = Stopwatch.GetTimestamp();
        float startedAt = Time.realtimeSinceStartup;
        bool warnedSlow = false;
        Log.Info("Pedindo os valores ao servidor (" + Route + ").");
        while (!task.IsCompleted)
        {
            if (!warnedSlow && Time.realtimeSinceStartup - startedAt > SlowAfterSeconds)
            {
                warnedSlow = true;
                Log.Warn("Servidor sem resposta em 5 s; as mecânicas seguem desligadas até a resposta chegar.");
            }
            yield return null;
        }
        double ms = (Stopwatch.GetTimestamp() - started) * 1000.0 / Stopwatch.Frequency;
        if (task.IsFaulted || task.IsCanceled)
        {
            Exception? ex = task.Exception?.GetBaseException();   // lido: evita exceção não observada
            Fail($"sem resposta do servidor ({ms:F0} ms): {ex?.Message ?? "cancelado"}. A parte de servidor do TRL-Handling está instalada no servidor SPT? As linhas ERROR da fonte \"Client\" logo acima são as tentativas do próprio SPT");
            yield break;
        }
        try { Apply(task.Result, ms); }
        catch (Exception ex) { Fail("falha ao aplicar os valores: " + ex); }   // PA-01-07: nunca fica preso "em andamento"
    }

    private static void Apply(string json, double ms)
    {
        ValuesDocument? doc;
        try { doc = JsonConvert.DeserializeObject<ValuesDocument>(json); }
        catch (Exception ex) { Fail("documento ilegível: " + ex.Message); return; }

        if (doc == null) { Fail("documento vazio"); return; }
        if (doc.Error != null)   // PA-01-05: defeito no servidor tem mensagem própria
        {
            Fail("a parte de servidor está com defeito (" + doc.Error + "); veja o log do servidor SPT");
            return;
        }
        if (doc.FormatVersion != HandlingValues.ExpectedFormatVersion)
        {
            Fail($"formato {doc.FormatVersion} no servidor (TRL-Handling {doc.ModVersion ?? "?"}), esperado {HandlingValues.ExpectedFormatVersion} pelo cliente (TRL-Handling {Plugin.Version})");
            return;
        }

        var scalars = new Dictionary<string, ScalarValue>(StringComparer.Ordinal);
        if (doc.Scalars != null)
            foreach (KeyValuePair<string, ScalarDto> kv in doc.Scalars)
                if (kv.Value != null && kv.Value.Min <= kv.Value.Max)
                    scalars[kv.Key] = new ScalarValue(kv.Value.Base, kv.Value.Min, kv.Value.Max);

        var curves = new Dictionary<string, float[]>(StringComparer.Ordinal);
        if (doc.Curves != null)
            foreach (KeyValuePair<string, float[]> kv in doc.Curves)
                if (kv.Value != null && kv.Value.Length >= 4 && kv.Value.Length % 2 == 0)
                    curves[kv.Key] = kv.Value;

        HandlingValues.Publish(scalars, curves, doc.ModVersion ?? "?");
        _state = State.Loaded;
        Log.Info($"Valores recebidos em {ms:F0} ms: formato {doc.FormatVersion}, servidor TRL-Handling {HandlingValues.ServerModVersion}, {scalars.Count} escalares, {curves.Count} curvas.");
        SessionLifecycle.Sync();   // liga as mecânicas na sessão em andamento, se houver
    }

    private static void Fail(string reason)
    {
        _state = State.Failed;
        if (_warnedFailure) { if (Log.On) Log.Debug("Nova tentativa falhou: " + reason + "."); return; }
        _warnedFailure = true;
        Log.Warn("Valores do servidor indisponíveis: " + reason + ". Mecânicas desligadas; nova tentativa no início de cada sessão (este aviso sai uma vez).");
    }

#pragma warning disable CS0649 // campos preenchidos pelo Newtonsoft por reflexão
    private sealed class ValuesDocument
    {
        [JsonProperty("formatVersion")] public int FormatVersion;
        [JsonProperty("modVersion")] public string? ModVersion;
        [JsonProperty("error")] public string? Error;
        [JsonProperty("scalars")] public Dictionary<string, ScalarDto>? Scalars;
        [JsonProperty("curves")] public Dictionary<string, float[]>? Curves;
    }

    private sealed class ScalarDto
    {
        [JsonProperty("base")] public float Base;
        [JsonProperty("min")] public float Min;
        [JsonProperty("max")] public float Max;
    }
#pragma warning restore CS0649
}
