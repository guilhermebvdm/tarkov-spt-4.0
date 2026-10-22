using System.Text.Json.Serialization;

namespace FikaServer.Models.Fika.Routes.Raid.Join;

public record FikaRaidJoinResponse
{
    [JsonPropertyName("serverId")]
    public string ServerId { get; set; } = string.Empty;

    [JsonPropertyName("serverGuid")]
    public Guid ServerGuid { get; set; } = default;

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    [JsonPropertyName("gameVersion")]
    public string GameVersion { get; set; } = string.Empty;

    [JsonPropertyName("crc32")]
    public uint CRC32 { get; set; }

    [JsonPropertyName("raidCode")]
    public string RaidCode { get; set; } = string.Empty;

    // ref: item 010 (portado do modded-V2-instavel) — mesmo padrão nullable já usado por
    // StartHeadlessResponse.Error (RaidController.HandleRaidStartHeadless) — null quando o join
    // deu certo; populado quando a partida não existe mais ou a senha está errada.
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
