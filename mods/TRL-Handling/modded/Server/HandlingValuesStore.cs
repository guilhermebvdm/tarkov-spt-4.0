using System.Reflection;
using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace TarkovRedLine.Handling.Server;

/// <summary>
/// H-034 (D-17): lê config/values.json uma vez quando o servidor sobe, valida e guarda a resposta já serializada.
/// Documento com defeito: resposta de erro com motivo genérico (o caminho fica só no log do servidor), nunca exceção
/// para fora — o servidor SPT segue de pé.
/// SINGLETON (PA-01-01): a instância que roda OnLoad tem de ser a mesma que o roteador recebe; o padrão do
/// [Injectable] é Scoped e registra uma instância por interface (ref: spt-source SPTarkov.DI/Annotations/Injectable.cs:7).
/// </summary>
[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.PostSptModLoader + 1)]   // ref: OnLoadOrder.cs:16
public class HandlingValuesStore(
    ModHelper modHelper,
    FileUtil fileUtil,
    JsonUtil jsonUtil,
    ISptLogger<HandlingValuesStore> logger) : IOnLoad
{
    public const int FormatVersion = 1;
    private const string Tag = "[TRL-Handling][H-034] ";

    // PA-01-08: versão vinda do próprio assembly (csproj <Version>), sem cópia à mão.
    public static readonly string ModVersion = typeof(HandlingValuesStore).Assembly.GetName().Version?.ToString(3) ?? "?";

    public string Response { get; private set; } = "{\"formatVersion\":0,\"error\":\"documento ainda não carregado\"}";

    public Task OnLoad()
    {
        try
        {
            string path = System.IO.Path.Combine(
                modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "config", "values.json"); // ref: ModHelper.cs:10
            if (!fileUtil.FileExists(path))   // ref: FileUtil.cs:58
            {
                SetError("arquivo de valores ausente", "não existe " + path);
                return Task.CompletedTask;
            }
            ValuesFile? doc = jsonUtil.Deserialize<ValuesFile>(fileUtil.ReadFile(path));   // ref: JsonUtil.cs:47, FileUtil.cs:63
            string? problem = Validate(doc);
            if (problem != null)
            {
                SetError(problem, problem + " em " + path);
                return Task.CompletedTask;
            }
            doc!.ModVersion = ModVersion;
            Response = jsonUtil.Serialize(doc) ?? throw new InvalidOperationException("serialização vazia");   // ref: JsonUtil.cs:174
            logger.Info($"{Tag}TRL-Handling.Server {ModVersion}: documento de valores carregado (formato {doc.FormatVersion}, {doc.Scalars!.Count} escalares, {doc.Curves!.Count} curvas), rota /trl/handling/values.");
        }
        catch (Exception ex)
        {
            SetError("documento de valores ilegível", ex.Message);
        }
        return Task.CompletedTask;
    }

    private void SetError(string clientReason, string serverDetail)
    {
        logger.Error($"{Tag}{serverDetail}. Os clientes ficam com as mecânicas desligadas.");
        Response = jsonUtil.Serialize(new ValuesFile { FormatVersion = 0, ModVersion = ModVersion, Error = clientReason })
                   ?? "{\"formatVersion\":0,\"error\":\"erro\"}";
    }

    private static string? Validate(ValuesFile? doc)
    {
        if (doc == null) return "documento vazio";
        if (doc.FormatVersion != FormatVersion) return $"formato {doc.FormatVersion}, esperado {FormatVersion}";
        if (doc.Scalars == null || doc.Curves == null) return "faltam 'scalars' ou 'curves'";
        foreach (var kv in doc.Scalars)
        {
            ScalarEntry s = kv.Value;
            if (s == null || !float.IsFinite(s.Base) || !float.IsFinite(s.Min) || !float.IsFinite(s.Max) || s.Min > s.Max)
                return $"escalar '{kv.Key}' inválido";
        }
        foreach (var kv in doc.Curves)
        {
            float[] k = kv.Value;
            if (k == null || k.Length < 4 || k.Length % 2 != 0) return $"curva '{kv.Key}' sem pares (tempo, valor)";
            for (int i = 0; i < k.Length; i++) if (!float.IsFinite(k[i])) return $"curva '{kv.Key}' com valor inválido";
            for (int i = 2; i < k.Length; i += 2) if (k[i] <= k[i - 2]) return $"curva '{kv.Key}' com tempos fora de ordem";
        }
        return null;
    }
}

/// <summary>Formato do documento de valores. Cada item futuro (H-003 a H-005) amplia esta classe junto com o JSON.</summary>
public class ValuesFile
{
    [JsonPropertyName("formatVersion")] public int FormatVersion { get; set; }
    [JsonPropertyName("modVersion")] public string? ModVersion { get; set; }
    [JsonPropertyName("error")] public string? Error { get; set; }
    [JsonPropertyName("scalars")] public Dictionary<string, ScalarEntry>? Scalars { get; set; }
    [JsonPropertyName("curves")] public Dictionary<string, float[]>? Curves { get; set; }
}

public class ScalarEntry
{
    [JsonRequired, JsonPropertyName("base")] public float Base { get; set; }   // PA-01-11: sem o campo, documento recusado
    [JsonRequired, JsonPropertyName("min")] public float Min { get; set; }
    [JsonRequired, JsonPropertyName("max")] public float Max { get; set; }
}
