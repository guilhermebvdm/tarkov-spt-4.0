using System.Text.Json.Serialization;

namespace FikaServer.Models.Fika.Routes.Raid.Host;

public record FikaRaidGethostResponse
{
    [JsonPropertyName("ips")]
    public string[] Ips { get; set; } = [];

    [JsonPropertyName("serverGuid")]
    public Guid ServerGuid { get; set; } = default;

    [JsonPropertyName("port")]
    public ushort Port { get; set; }

    [JsonPropertyName("natPunch")]
    public bool NatPunch { get; set; }

    [JsonPropertyName("useFikaNatPunchServer")]
    public bool UseFikaNatPunchServer { get; set; }

    [JsonPropertyName("isHeadless")]
    public bool IsHeadless { get; set; }

    // ref: CR-02-01 — populado quando a senha fornecida não bate com a da partida; o
    // cliente deve checar este campo ANTES de usar Ips/Port (que ficam vazios nesse caso).
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
