using System.Text.Json.Serialization;
using FikaServer.Models.Enums;
using SPTarkov.Server.Core.Models.Common;

namespace FikaServer.Models.Fika.Presence;

public sealed record FikaRaidPresence
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("side")]
    public EFikaSide Side { get; set; }

    [JsonPropertyName("time")]
    public EFikaTime Time { get; set; }

    [JsonPropertyName("started")]
    public bool Started { get; set; }

    [JsonPropertyName("matchId")]
    public MongoId MatchId { get; set; }

    // ref: CR-02-02 — sem este campo, o cliente (MainMenuUIScript, ponto de entrada "lista
    // de jogadores online") não tinha como saber se a raid exige senha, e sempre mostrava
    // o campo de senha mesmo em raids públicas.
    [JsonPropertyName("hasPassword")]
    public bool HasPassword { get; set; }
}
