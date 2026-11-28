using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace TarkovRedLine.Server.Controllers;

public class ServerUpdateItem
{
    public string version { get; set; } = string.Empty;
    public string date { get; set; } = string.Empty;
    public List<string> notes { get; set; } = new();
    public string text { get; set; } = string.Empty;
}

public class ServerVersionInfo
{
    public string Version { get; set; } = ServerVersionController.DefaultServerVersion;
    public List<ServerUpdateItem> Updates { get; set; } = new();
}

[ApiController]
[Route(ModRouting.RoutePrefix + "redline/server")]
public class ServerVersionController : ControllerBase
{
    /// <summary>
    /// Fallback used when Launcher-Updater/server-version.json or .txt is missing or empty.
    /// </summary>
    internal const string DefaultServerVersion = "0.10.0-beta";

    private const string JsonVersionFileName = "server-version.json";
    private const string TxtVersionFileName = "server-version.txt";

    /// <summary>
    /// Helper unificado para carregar a versão e as notas de atualização (item 035).
    /// Suporta JSON estruturado (preferencial) e texto simples legado.
    /// </summary>
    internal static ServerVersionInfo GetServerVersionInfo()
    {
        var info = new ServerVersionInfo();

        try
        {
            string basePath = LauncherUpdaterController.GetUpdaterBasePath();
            string jsonPath = Path.Combine(basePath, JsonVersionFileName);
            string txtPath = Path.Combine(basePath, TxtVersionFileName);

            string targetPath = null;
            if (System.IO.File.Exists(jsonPath))
            {
                targetPath = jsonPath;
            }
            else if (System.IO.File.Exists(txtPath))
            {
                targetPath = txtPath;
            }

            if (!string.IsNullOrEmpty(targetPath))
            {
                string content = System.IO.File.ReadAllText(targetPath).Trim();
                if (!string.IsNullOrEmpty(content))
                {
                    if (content.StartsWith("{") || content.StartsWith("//") || content.StartsWith("/*"))
                    {
                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            ReadCommentHandling = JsonCommentHandling.Skip,
                            AllowTrailingCommas = true
                        };
                        var parsed = JsonSerializer.Deserialize<JsonElement>(content, options);

                        if (parsed.ValueKind == JsonValueKind.Object)
                        {
                            if (parsed.TryGetProperty("version", out var vProp) && vProp.ValueKind == JsonValueKind.String)
                            {
                                string vStr = vProp.GetString()?.Trim();
                                if (!string.IsNullOrEmpty(vStr)) info.Version = vStr;
                            }

                            if (parsed.TryGetProperty("updates", out var uProp) && uProp.ValueKind == JsonValueKind.Array)
                            {
                                var updatesList = JsonSerializer.Deserialize<List<ServerUpdateItem>>(uProp.GetRawText(), options);
                                if (updatesList != null) info.Updates = updatesList;
                            }
                        }
                    }
                    else
                    {
                        // Formato legado texto simples: usa a 1ª linha não-vazia
                        string firstLine = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                                  .FirstOrDefault()?.Trim();
                        if (!string.IsNullOrEmpty(firstLine))
                        {
                            info.Version = firstLine;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ServerVersionController] Warning lendo versão/updates: {ex.Message}");
        }

        return info;
    }

    /// <summary>
    /// GET /redline/server/version → { "version": "0.10.0-beta", "updates": [ ... ] }
    /// </summary>
    [HttpGet("version")]
    public IActionResult GetServerVersion()
    {
        var info = GetServerVersionInfo();
        return Ok(new { version = info.Version, updates = info.Updates });
    }

    /// <summary>
    /// GET /redline/server/updates → { "version": "0.10.0-beta", "updates": [ ... ] }
    /// </summary>
    [HttpGet("updates")]
    public IActionResult GetServerUpdates()
    {
        var info = GetServerVersionInfo();
        return Ok(new { version = info.Version, updates = info.Updates });
    }
}
