using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Utils;

namespace FikaServer.Models.Fika.Routes.Raid;

public record FikaRaidServerIdRequestData : IRequestData
{
    [JsonPropertyName("serverId")]
    public string ServerId { get; set; } = string.Empty;

    // ref: CR-02-01 — senha opcional pra validar HandleRaidGetHost antes de liberar
    // ServerGuid/Ips/Port. Não usada por HandleRaidGetSettings (mesmo DTO, endpoint não
    // sensível a credencial).
    [JsonPropertyName("password")]
    public string? Password { get; set; }
}
