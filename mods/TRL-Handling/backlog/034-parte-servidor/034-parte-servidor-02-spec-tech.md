# 034 — Parte de servidor · Spec Técnica

**Mod:** TRL-Handling
**Spec funcional:** [034-parte-servidor-01-spec.md](034-parte-servidor-01-spec.md)
**Criado:** 2026-12-14

> Fonte primária de verdade: o servidor SPT em `references/spt-source/Libraries/` e a DLL `SPT.Common.dll` do cliente (descompilada com `ilspycmd`). Este item não toca o Assembly do EFT.

Memória do mod: não existe. Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (obrigatório). Sem pacote FIKA neste item.

### Termos criados nesta spec

**Documento de valores** — o JSON que a parte de servidor guarda em `config/values.json` e envia ao cliente: versão do formato, valores escalares (base, mínimo e máximo do ajuste) e curvas.<br>
**Fonte de valores** — a classe `HandlingValues` do cliente, único ponto onde as mecânicas leem o documento recebido.<br>
**Recurso que precisa dos valores** — recurso que só liga com o documento recebido; por padrão, todo recurso de mecânica.

## 1. Estratégia

**Servidor.** Projeto C# novo em `modded/Server/` (net9.0, pacotes SPT 4.0.2, o mesmo modelo do `mods/CustomClasses/modded/Server/`, que roda no SPT 4.0.13 instalado). Três classes:
- os metadados do mod;
- o carregador do documento, que roda uma vez quando o servidor sobe (`IOnLoad`, ordem `PostSptModLoader + 1`, [OnLoadOrder.cs:16](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/DI/OnLoadOrder.cs#L16)). Ele lê `config/values.json` da pasta do mod ([ModHelper.cs:10](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/Helpers/ModHelper.cs#L10)), valida e guarda a resposta já serializada;
- uma rota estática `GET /trl/handling/values` ([Router.cs:66](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/DI/Router.cs#L66), `RouteAction<EmptyRequestData>` em `:184`), que devolve essa resposta sem recalcular.

Documento com defeito: a resposta passa a ser `{"formatVersion":0,"error":"<motivo>"}`; nada lança para fora do `OnLoad`.

**Cliente.** No início de cada sessão, `SessionLifecycle.Begin` chama `ValuesClient.RequestIfNeeded`, que pede o documento **só se** nunca pediu ou se o último pedido falhou.
- **O pedido:** `RequestHandler.GetJsonAsync` do `SPT.Common` (`SPT.Common.Http.RequestHandler`, descompilado: `public static async Task<string> GetJsonAsync(string path)`). O cliente HTTP do SPT lança exceção em resposta sem sucesso e tenta de novo até 3 vezes (`SPT.Common.Http.Client`, `retries = 3`, `if (!response.IsSuccessStatusCode) throw`).
- **A espera:** uma corrotina no próprio plugin espera a tarefa sem bloquear o quadro e roda só enquanto o pedido está em andamento. Aos 5 s sem resposta, avisa no log uma vez e continua esperando. Quando a resposta chega, ela é aplicada **na thread principal**, de dentro da corrotina, sem depender de para onde o `await` do SPT volta.
- **A fonte de valores:** `HandlingValues` guarda o documento só na memória.
- **A trava:** `SessionLifecycle.Sync` ganha a condição `(!f.NeedsServerValues || HandlingValues.IsLoaded)`, e `Feature.NeedsServerValues` vale `IsMechanic` por padrão. Assim o cronômetro liga sem servidor e as mecânicas não.
- **A chegada:** com o documento recebido, o cliente chama `Sync`, que liga as mecânicas na sessão em andamento.

**Ajuste fino.** `HandlingValues.TryResolve(nome, deslocamento, out valor)` retorna `base + deslocamento` com o deslocamento limitado ao `[min, max]` do servidor; sem a base, retorna false e o chamador não aplica nada. Neste item só a build Debug usa (`Dev Probe Offset`).

**Projeto do cliente.** O `.csproj` do cliente está em `modded/`, e o SDK compila todo `.cs` abaixo dele. Por isso ganha `<Compile Remove="Server/**" />` (e o mesmo para `None`/`Content`), além das referências `SPT.Common` e `Newtonsoft.Json`. O `/compile-mod` acha os dois `.csproj` (`find -maxdepth 3`, `compile-mod.sh:212`) e classifica o de servidor pela referência `SPTarkov.` (`:77-79`). Com `--install`, ele copia a pasta `config/` para `SPT/user/mods/TRL-Handling/` (`:557-565`) **por cima** da instalada: a proteção do script só vale com `config/classes/` (`:389-392`, PA-01-02). Antes do H-005 (editor que grava no servidor), separar o arquivo gravado pelo editor ou generalizar o script. Neste item ninguém instala.

**Alternativas descartadas:**
- Pedido síncrono (`GetJson`) no início da raid: trava a tela pelo tempo da rede, e com host FIKA remoto isso pode passar de 1 s.
- Pedido no `Awake`: a skill proíbe rede no boot.
- Guardar o documento em arquivo no cliente: anularia a D-17.

## 2. Pontos de patch

Nenhum patch novo no Assembly do EFT. Pontos de integração:

| Alvo | Tipo | Motivo |
|---|---|---|
| `modded/Core/SessionLifecycle.cs` `Begin` | Chamada | Pede o documento no início da sessão (raid ou hideout) |
| `modded/Core/SessionLifecycle.cs` `Sync` | Condição | Recurso que precisa dos valores só liga com o documento recebido |
| [`SPTarkov.Server.Core/DI/Router.cs:66`](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/DI/Router.cs#L66) `StaticRouter` | Rota nova | `GET /trl/handling/values` |
| [`SPTarkov.Server.Core/DI/OnLoadOrder.cs:16`](../../../../references/spt-source/Libraries/SPTarkov.Server.Core/DI/OnLoadOrder.cs#L16) `IOnLoad` | Carga | Lê e valida `config/values.json` uma vez |

## 3. Novas propriedades F12 (BepInEx)

| Seção | Chave | Tipo | Padrão | Faixa | Avançada | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `9. Debug` | `Dev Probe Offset` | float | `0` | -2 a 2 | — | Só na build de desenvolvimento: deslocamento aplicado ao valor de prova do servidor, para conferir o limite do ajuste fino. Não existe na build Release. |

## 4. Arquivos do mod

| Path | Ação | Resumo |
|---|---|---|
| `modded/TRL-Handling.csproj` | MODIFICAR | Versão 0.2.0; `Compile Remove="Server/**"`; referências `SPT.Common` e `Newtonsoft.Json` |
| `modded/Plugin.cs` | MODIFICAR | Versão 0.2.0; `Instance` estático para a corrotina |
| `modded/Core/HandlingConfig.cs` | MODIFICAR | Chave Debug `Dev Probe Offset` |
| `modded/Core/Feature.cs` | MODIFICAR | `NeedsServerValues` |
| `modded/Core/SessionLifecycle.cs` | MODIFICAR | Pedido no `Begin`; condição no `Sync` |
| `modded/Core/HandlingValues.cs` | CRIAR | Fonte de valores e ajuste fino limitado |
| `modded/Core/ValuesClient.cs` | CRIAR | Pedido em segundo plano, espera, validação e publicação |
| `modded/Features/DevTestFeature.cs` | MODIFICAR | Loga base, deslocamento e resultado do valor de prova |
| `modded/Server/TRL-Handling.Server.csproj` | CRIAR | net9.0, `Library`, pacotes SPT 4.0.2, versão 0.2.0, assembly `TRL-Handling-Server` |
| `modded/Server/HandlingServerMetadata.cs` | CRIAR | Metadados do mod no servidor |
| `modded/Server/HandlingValuesStore.cs` | CRIAR | Carga, validação e resposta pronta |
| `modded/Server/HandlingValuesRouter.cs` | CRIAR | Rota `GET /trl/handling/values` |
| `modded/Server/config/values.json` | CRIAR | Documento de valores com o valor de prova |
| `mods/TRL-Handling/README.md`, `CHANGELOG.md`, `PROPRIEDADES.md` | MODIFICAR | Instalação da parte de servidor; 0.2.0; chave nova |
| `mods/TRL-Handling/docs/03-testes-em-jogo.md` | MODIFICAR | Testes T-034 |

## 5. Stubs de código

```csharp
// modded/Core/HandlingValues.cs
using System.Collections.Generic;

namespace TarkovRedLine.Handling.Core;

internal readonly struct ScalarValue
{
    internal readonly float Base;
    internal readonly float Min;   // menor deslocamento que o jogador pode aplicar
    internal readonly float Max;   // maior deslocamento que o jogador pode aplicar

    internal ScalarValue(float b, float min, float max) { Base = b; Min = min; Max = max; }
}

/// <summary>
/// Fonte de valores (D-17): único ponto onde as mecânicas leem o documento enviado pela parte de servidor.
/// Só memória; nunca gravado em arquivo. Escrito uma vez por execução do jogo, na thread principal.
/// </summary>
internal static class HandlingValues
{
    internal const int ExpectedFormatVersion = 1;

    private static Dictionary<string, ScalarValue>? _scalars;
    private static Dictionary<string, float[]>? _curves;

    internal static bool IsLoaded => _scalars != null;
    internal static string ServerModVersion { get; private set; } = "?";

    internal static void Publish(Dictionary<string, ScalarValue> scalars, Dictionary<string, float[]> curves, string serverModVersion)
    {
        _curves = curves;
        ServerModVersion = serverModVersion;
        _scalars = scalars;   // por último: IsLoaded só fica true com tudo pronto
    }

    internal static bool TryGetScalar(string name, out ScalarValue value)
    {
        value = default;
        return _scalars != null && _scalars.TryGetValue(name, out value);
    }

    /// <summary>Ajuste fino: base + deslocamento limitado ao [Min, Max] do servidor. False sem a base: não aplicar nada.</summary>
    internal static bool TryResolve(string name, float offset, out float result)
    {
        result = 0f;
        if (!TryGetScalar(name, out ScalarValue v)) return false;
        float o = offset < v.Min ? v.Min : (offset > v.Max ? v.Max : offset);
        result = v.Base + o;
        return true;
    }

    /// <summary>Curva em pares achatados (tempo, valor, tempo, valor...), tempos crescentes.</summary>
    internal static bool TryGetCurve(string name, out float[] keys)
    {
        keys = System.Array.Empty<float>();
        return _curves != null && _curves.TryGetValue(name, out keys!);
    }
}
```

```csharp
// modded/Core/ValuesClient.cs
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
/// Pede o documento de valores à parte de servidor (D-17). Um pedido por execução do jogo; nova tentativa
/// no início da sessão seguinte só se o anterior falhou. Nunca bloqueia o quadro.
/// </summary>
internal static class ValuesClient
{
    internal const string Route = "/trl/handling/values";
    private const float SlowAfterSeconds = 5f;

    private enum State { Idle, InFlight, Loaded, Failed }
    private static State _state = State.Idle;

    /// <summary>Chamado na thread principal, no início de cada sessão.</summary>
    internal static void RequestIfNeeded()
    {
        if (_state == State.InFlight || _state == State.Loaded) return;
        Task<string> task;
        try
        {
            task = RequestHandler.GetJsonAsync(Route);   // SPT.Common.Http.RequestHandler (descompilado)
        }
        catch (Exception ex)
        {
            Fail("o pedido não saiu: " + ex.Message);
            return;
        }
        _state = State.InFlight;
        Plugin.Instance.StartCoroutine(Await(task));
    }

    // Corrotina do plugin: roda só enquanto o pedido está em andamento e aplica o resultado na thread principal.
    private static IEnumerator Await(Task<string> task)
    {
        long started = Stopwatch.GetTimestamp();
        float startedAt = Time.realtimeSinceStartup;
        bool warned = false;
        Plugin.Log.LogInfo("[TRL-Handling] Pedindo os valores ao servidor (" + Route + ").");
        while (!task.IsCompleted)
        {
            if (!warned && Time.realtimeSinceStartup - startedAt > SlowAfterSeconds)
            {
                warned = true;
                Plugin.Log.LogWarning("[TRL-Handling] Servidor sem resposta em 5 s; as mecânicas seguem desligadas até a resposta chegar.");
            }
            yield return null;
        }
        double ms = (Stopwatch.GetTimestamp() - started) * 1000.0 / Stopwatch.Frequency;
        if (task.IsFaulted || task.IsCanceled)
        {
            Exception? ex = task.Exception?.GetBaseException();   // lido: evita exceção não observada
            Fail($"sem resposta do servidor ({ms:F0} ms): {ex?.Message ?? "cancelado"}. A parte de servidor do TRL-Handling está instalada no servidor SPT?");
            yield break;
        }
        Apply(task.Result, ms);
    }

    private static void Apply(string json, double ms)
    {
        ValuesDocument? doc;
        try { doc = JsonConvert.DeserializeObject<ValuesDocument>(json); }
        catch (Exception ex) { Fail("documento ilegível: " + ex.Message); return; }

        if (doc == null || doc.FormatVersion != HandlingValues.ExpectedFormatVersion)
        {
            string got = doc == null ? "vazio" : doc.FormatVersion.ToString();
            string why = doc?.Error != null ? " (servidor: " + doc.Error + ")" : string.Empty;
            Fail($"formato do servidor {got}, esperado {HandlingValues.ExpectedFormatVersion}{why}");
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
        Plugin.Log.LogInfo($"[TRL-Handling] Valores recebidos em {ms:F0} ms: formato {doc.FormatVersion}, servidor {HandlingValues.ServerModVersion}, {scalars.Count} escalares, {curves.Count} curvas.");
        SessionLifecycle.Sync();   // liga as mecânicas na sessão em andamento, se houver
    }

    private static void Fail(string reason)
    {
        _state = State.Failed;
        Plugin.Log.LogWarning("[TRL-Handling] Valores do servidor indisponíveis: " + reason + ". Mecânicas desligadas; nova tentativa no início da próxima sessão.");
    }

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
}
```

Mudanças no código do H-001 (trechos):

```csharp
// Plugin.cs
internal static Plugin Instance = null!;                        // campo novo
public const string Version = "0.2.0";                          // era 0.1.0
// no Awake, primeira linha:
Instance = this;

// Core/Feature.cs
internal virtual bool NeedsServerValues => IsMechanic;          // D-17: mecânica só liga com os valores do servidor

// Core/SessionLifecycle.cs — Begin, logo depois de criar a sessão:
ValuesClient.RequestIfNeeded();
// Core/SessionLifecycle.cs — Sync, na condição want:
&& (!f.NeedsServerValues || HandlingValues.IsLoaded)

// Core/HandlingConfig.cs (#if DEBUG)
internal readonly ConfigEntry<float> DevProbeOffset;
DevProbeOffset = cfg.Bind("9. Debug", "Dev Probe Offset", 0f, new ConfigDescription(
    "Só na build de desenvolvimento: deslocamento aplicado ao valor de prova do servidor, para conferir o limite do ajuste fino.",
    new AcceptableValueRange<float>(-2f, 2f)));

// Features/DevTestFeature.cs — OnEnable, depois da falha de teste:
float offset = Plugin.Cfg.DevProbeOffset.Value;
if (HandlingValues.TryResolve("debug.probe", offset, out float v) && HandlingValues.TryGetScalar("debug.probe", out ScalarValue s))
    Plugin.Log.LogInfo($"[TRL-Handling] Valor de prova: base {s.Base}, deslocamento pedido {offset}, limites [{s.Min}, {s.Max}], resultado {v}.");
```

```csharp
// modded/Server/HandlingServerMetadata.cs
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace TarkovRedLine.Handling.Server;

public record HandlingServerMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.trl.handling";
    public override string Name { get; init; } = "TRL-Handling";
    public override string Author { get; init; } = "Tarkov Red Line";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("0.2.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string License { get; init; } = "All rights reserved";   // licença decidida no item de publicação
}
```

```csharp
// modded/Server/HandlingValuesStore.cs
using System.Reflection;
using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace TarkovRedLine.Handling.Server;

/// <summary>
/// Lê config/values.json uma vez quando o servidor sobe, valida e guarda a resposta já serializada (D-17).
/// Defeito no documento: resposta de erro, nunca exceção para fora (o servidor SPT segue de pé).
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostSptModLoader + 1)]   // ref: spt-source OnLoadOrder.cs:16
public class HandlingValuesStore(
    ModHelper modHelper,
    FileUtil fileUtil,
    JsonUtil jsonUtil,
    ISptLogger<HandlingValuesStore> logger) : IOnLoad
{
    public const int FormatVersion = 1;

    public string Response { get; private set; } = "{\"formatVersion\":0,\"error\":\"documento ainda não carregado\"}";

    public Task OnLoad()
    {
        try
        {
            string path = System.IO.Path.Combine(
                modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "config", "values.json"); // ref: ModHelper.cs:10
            if (!fileUtil.FileExists(path))   // ref: FileUtil.cs:58
            {
                SetError("arquivo de valores ausente: " + path);
                return Task.CompletedTask;
            }
            ValuesFile? doc = jsonUtil.Deserialize<ValuesFile>(fileUtil.ReadFile(path));   // ref: JsonUtil.cs:47, FileUtil.cs:63
            string? problem = Validate(doc);
            if (problem != null)
            {
                SetError(problem);
                return Task.CompletedTask;
            }
            doc!.ModVersion = "0.2.0";
            Response = jsonUtil.Serialize(doc) ?? throw new InvalidOperationException("serialização vazia");   // ref: JsonUtil.cs:174
            logger.Info($"[TRL-Handling] Documento de valores carregado: formato {doc.FormatVersion}, {doc.Scalars!.Count} escalares, {doc.Curves!.Count} curvas.");
        }
        catch (Exception ex)
        {
            SetError("falha ao ler o documento: " + ex.Message);
        }
        return Task.CompletedTask;
    }

    private void SetError(string reason)
    {
        logger.Error("[TRL-Handling] " + reason + ". O cliente fica com as mecânicas desligadas.");
        Response = jsonUtil.Serialize(new ValuesFile { FormatVersion = 0, Error = reason }) ?? "{\"formatVersion\":0}";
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
    [JsonPropertyName("base")] public float Base { get; set; }
    [JsonPropertyName("min")] public float Min { get; set; }
    [JsonPropertyName("max")] public float Max { get; set; }
}
```

```csharp
// modded/Server/HandlingValuesRouter.cs
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;

namespace TarkovRedLine.Handling.Server;

/// <summary>GET /trl/handling/values — devolve a resposta pronta do HandlingValuesStore (ref: spt-source Router.cs:66, :184).</summary>
[Injectable]
public class HandlingValuesRouter(JsonUtil jsonUtil, HandlingValuesStore store) : StaticRouter(jsonUtil,
[
    new RouteAction<EmptyRequestData>("/trl/handling/values",
        (url, info, sessionId, output) => new ValueTask<string>(store.Response))
]);
```

`modded/Server/config/values.json`:

```json
{
  "formatVersion": 1,
  "scalars": {
    "debug.probe": { "base": 1.0, "min": -0.5, "max": 0.5 }
  },
  "curves": {
    "debug.probe": [0.0, 0.0, 1.0, 1.0]
  }
}
```

## 6. Fluxo de dados

```
servidor sobe → HandlingValuesStore.OnLoad → config/values.json → valida → Response (pronta)
sessão começa (raid ou hideout) → SessionLifecycle.Begin → ValuesClient.RequestIfNeeded
  → RequestHandler.GetJsonAsync("/trl/handling/values") → HandlingValuesRouter → store.Response
  → corrotina do plugin espera (5 s: aviso no log) → Apply na thread principal
  → HandlingValues.Publish → SessionLifecycle.Sync → mecânicas ligam (chave geral e própria permitindo)
falha (rota ausente, erro, formato diferente) → estado Failed → próxima sessão tenta de novo
ajuste fino (H-003 em diante) → HandlingValues.TryResolve(nome, deslocamento do F12) → base + deslocamento limitado
```

## 7. Riscos e dependências

- **Versão do pacote SPT no servidor:** 4.0.2, a mesma do CustomClasses, que roda no SPT 4.0.13 instalado. O ChangeHelmetVisor usa 4.0.11. Se a restauração do NuGet falhar sem internet, usar a versão que estiver no cache local.
- **Corrotina no plugin:** o `Plugin` é um `BaseUnityPlugin` que vive o jogo todo. A corrotina só existe enquanto há pedido em andamento, e no fim do pedido ela termina.
- **Thread da resposta:** a resposta é lida dentro da corrotina, na thread principal. O código não depende do contexto de sincronização do Unity.
- **FIKA:** cada cliente e o headless pedem ao servidor SPT ao qual estão conectados (`RequestHandler.Host`), que é o do host. Não há pacote novo.
- **Rota com nome único:** `/trl/handling/values`; a do TRL-Mobility deve usar `/trl/mobility/...`. Para o servidor SPT, as duas partes são mods diferentes, com GUIDs diferentes.
- **Segurança:** a rota não exige sessão e devolve só valores de ajuste, sem dado de perfil.
- **Recurso de teste:** a partir deste item, o `DevTestFeature` (mecânica) só liga com o documento recebido. Isso muda o roteiro do H-001: o T-001-04 e o T-001-05 passam a exigir a parte de servidor instalada.

## 8. Checklist de implementação

- [x] Cliente: `HandlingValues`, `ValuesClient`; mudanças em `Plugin`, `Feature`, `SessionLifecycle`, `HandlingConfig`, `DevTestFeature`; `.csproj` com `Compile Remove` e referências; versão 0.2.0.
- [x] Servidor: `.csproj`, metadados, `HandlingValuesStore`, `HandlingValuesRouter`, `config/values.json`; versão 0.2.0.
- [x] Compilar Release pelo `/compile-mod TRL-Handling` (sem instalar) e Debug do cliente por `dotnet build -c Debug`.
- [x] README (instalação das duas partes), CHANGELOG 0.2.0, PROPRIEDADES (`Dev Probe Offset`).
- [x] Testes T-034 na lista única `docs/03-testes-em-jogo.md`; ajustar T-001-04 e T-001-05.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Usa a sessão do H-001; o pedido vale para a execução do jogo, não para a raid; resposta fora de sessão só publica valores (`Sync` sem sessão não liga nada) |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Nenhum patch novo |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum alvo do EFT |
| 4 | Mudança de estado via API canônica do EFT — AP-04 | N/A | Não muda estado do jogo |
| 5 | Estado entre raids | ✅ | Documento vale para a execução inteira (critério da spec); estado do pedido em `ValuesClient._state`; nada da sessão guardado |
| 6 | Semântica/defaults/faixas de cada ConfigEntry — AP-05 | ✅ | `Dev Probe Offset` 0, faixa -2 a 2, só Debug (§3) |
| 7 | Re-invocação de método patcheado — AP-07 | N/A | Nenhum patch |
| 8 | Flags/caches validados contra o contexto atual — AP-08 | ✅ | `Apply` chama `Sync`, que confere a sessão atual antes de ligar |
| 9 | Patch-point reconfirmado no dump — AP-09 | ✅ | Linhas do servidor lidas em `references/spt-source` (§1, §5); `RequestHandler` descompilado da DLL instalada |
| 10 | Skill EFT como lever — AP-10 | N/A | Nenhuma |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote |

## Revisão 01 aplicada (2026-12-14)

O código entregue difere dos stubs da §5 nestes pontos (o asbuild e o código em `modded/` valem sobre os stubs):

- **PA-01-01:** `HandlingValuesStore` com `[Injectable(InjectionType.Singleton, TypePriority = …)]`.
- **PA-01-03:** o pedido corre em `Task.Run(() => RequestHandler.GetJsonAsync(Route))`.
- **PA-01-04:** aviso de falha uma vez por execução (`_warnedFailure`); as tentativas seguintes só na depuração.
- **PA-01-05:** `error` testado antes do formato; a divergência loga a versão do mod no servidor e no cliente. O documento de erro substitui o "não envia documento" da spec funcional.
- **PA-01-06:** o cliente recebe motivo genérico; o caminho do arquivo fica só no log do servidor.
- **PA-01-07:** `Apply` dentro de try/catch na corrotina.
- **PA-01-08:** a versão no servidor vem do assembly (`<Version>` do `.csproj`).
- **PA-01-09:** `.csproj` do servidor como o do TRL-Mobility; GUID `com.trl.handling.server`, assembly `TRL-Handling.Server`.
- **PA-01-11:** `[JsonRequired]` em `base`, `min` e `max`.
- **PA-01-13:** `TryGetCurve` atribui só no sucesso.
- **PA-01-14:** `Core/ItemLog.cs` novo (H-001 e H-034); todo log do cliente passa por ele, e o servidor usa o prefixo `[TRL-Handling][H-034]`. `ThrottledLog.Error` recebe o log do item.
- **PA-01-15:** comentário em `Feature.SetActive` marca o ponto único do aviso futuro (H-035).
- `#pragma warning disable CS0649` nos campos de JSON preenchidos pelo Newtonsoft.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada via `/create-technical-spec` |
| 2026-12-14 | Review 01 aplicada (PA-01-01 a PA-01-15); código entregue via `/code-mod` |
