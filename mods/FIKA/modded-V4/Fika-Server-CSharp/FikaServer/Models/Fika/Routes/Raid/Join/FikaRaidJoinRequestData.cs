using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Utils;

namespace FikaServer.Models.Fika.Routes.Raid.Join;

public record FikaRaidJoinRequestData : IRequestData
{
    [JsonPropertyName("serverId")]
    public string ServerId { get; set; } = string.Empty;
    [JsonPropertyName("profileId")]
    public string ProfileId { get; set; } = string.Empty;

    // ref: item 010 (portado do modded-V2-instavel) — senha opcional pra invasão de raid.
    [JsonPropertyName("password")]
    public string? Password { get; set; }
}
