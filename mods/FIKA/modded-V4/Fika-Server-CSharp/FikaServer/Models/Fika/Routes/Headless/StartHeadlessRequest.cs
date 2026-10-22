using System.Text.Json.Serialization;
using FikaServer.Models.Fika.Routes.Client;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Utils;

namespace FikaServer.Models.Fika.Routes.Headless;

public record StartHeadlessRequest : IRequestData
{
    [JsonPropertyName("headlessSessionID")]
    public string HeadlessSessionID { get; set; } = string.Empty;

    [JsonPropertyName("time")]
    public DateTimeEnum Time { get; set; }

    [JsonPropertyName("locationId")]
    public string LocationId { get; set; } = string.Empty;

    [JsonPropertyName("spawnPlace")]
    public PlayersSpawnPlace SpawnPlace { get; set; }

    [JsonPropertyName("metabolismDisabled")]
    public bool MetabolismDisabled { get; set; }

    [JsonPropertyName("timeAndWeatherSettings")]
    public TimeAndWeatherSettings? TimeAndWeatherSettings { get; set; }

    [JsonPropertyName("botSettings")]
    public BotSettings? BotSettings { get; set; }

    [JsonPropertyName("wavesSettings")]
    public WavesSettings? WavesSettings { get; set; }

    [JsonPropertyName("side")]
    public SideType Side { get; set; }

    [JsonPropertyName("customRaidSettings")]
    public FikaCustomRaidSettings? CustomRaidSettings { get; set; }

    [JsonPropertyName("useEvent")]
    public bool UseEvent { get; set; }

    // ref: item 010 (portado do modded-V2-instavel) — senha opcional pra proteger a sala
    // headless; propagada via WebSocket até o registro da sala no SPT.
    [JsonPropertyName("password")]
    public string? Password { get; set; }
}