using System.Text.Json.Serialization;

namespace TarkovRedLine.Mobility.Server;

/// <summary>
/// The author's tuning work (reanalysis D13): base values, factory values of each player adjustment,
/// the limits of each adjustment and the curves the mechanics depend on. Compiled into the server DLL,
/// so a copy of the client DLL alone has nothing to run with. Each mechanic item (003-009) adds its keys here.
/// </summary>
public static class EssentialsCatalog
{
    public const int Schema = 1;

    public static EssentialsResponse Build() => new()
    {
        Schema = Schema,
        Mod = "com.trl.mobility",
        Version = "0.12.4",
        Values = new Dictionary<string, EssentialValue>
        {
            // Channel check used by the client "Dev Test Feature" (item 001). No game effect.
            ["devtest.sample"] = new() { Base = 1.0, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.5, AdjustMax = 1.5 },
            // Item 009. Crouch/prone: base x1.5 = the old mod's default (today's feel); final x1..x5 like the old range.
            ["pose.speed"] = new() { Base = 1.5, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.6667, AdjustMax = 3.3334 },
            // Q/E lean: base x1.0, because the old mod's lean multiplier never had effect (reanalysis D11 / §5.5),
            // so x1.0 is what players have today; the player can raise it up to x5.
            ["lean.speed"] = new() { Base = 1.0, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 1.0, AdjustMax = 5.0 },
            // Item 003 (user, 2026-12-14 23:42): general speed x0.8, walk and sprint; the game's weight influence stays
            // native on top. Final: walk x0.1..x1.4 (above that the game's own cap of 1 cuts it), sprint x0.1..x2.0.
            ["walk.speed"] = new() { Base = 0.8, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.125, AdjustMax = 1.75 },
            ["sprint.speed"] = new() { Base = 0.8, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.125, AdjustMax = 2.5 },
            // Item 004 (old mod defaults). Speed x1.25 (final x1..x2, the old range); pose threshold 0.5 (final 0.1..1);
            // stamina surcharge 0/s (final 0..30/s).
            ["crouchrun.speed"] = new() { Base = 1.25, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.8, AdjustMax = 1.6 },
            ["crouchrun.pose"] = new() { Base = 0.5, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -0.4, AdjustMax = 0.5 },
            ["crouchrun.stamina"] = new() { Base = 0.0, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = 0.0, AdjustMax = 30.0 },
            // Item 005 (old mod defaults). Speed x1.25 (final x1..x2); stamina surcharge 8/s (final 0..30/s);
            // slow-crawl floor 0.4 (final 0.1..1).
            ["pronerun.speed"] = new() { Base = 1.25, Mode = AdjustMode.Multiplier, Factory = 1.0, AdjustMin = 0.8, AdjustMax = 1.6 },
            ["pronerun.stamina"] = new() { Base = 8.0, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -8.0, AdjustMax = 22.0 },
            ["pronerun.floor"] = new() { Base = 0.4, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -0.3, AdjustMax = 0.6 },
            // Item 006 (2026-12-14 23:39). Final = max(I, I + strength x (cap - I)); strength 0..1, cap 0.1..0.9
            // (at inertia 1 the game's sprint does not accelerate).
            ["inertia.cap"] = new() { Base = 0.7, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -0.6, AdjustMax = 0.2 },
            ["inertia.strength"] = new() { Base = 0.3, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -0.3, AdjustMax = 0.7 },
            // Item 007. Extra oxygen drain while breath is held: 5/s (old mod default), final 0..50/s.
            ["breath.oxygen"] = new() { Base = 5.0, Mode = AdjustMode.Offset, Factory = 0.0, AdjustMin = -5.0, AdjustMax = 45.0 },
        },
        Curves = new Dictionary<string, double[][]>
        {
            ["devtest.curve"] = [[0.0, 0.0], [1.0, 1.0]],
        },
    };
}

public sealed record EssentialsResponse
{
    [JsonPropertyName("schema")] public int Schema { get; init; }
    [JsonPropertyName("mod")] public string Mod { get; init; } = "";
    [JsonPropertyName("version")] public string Version { get; init; } = "";
    [JsonPropertyName("values")] public Dictionary<string, EssentialValue> Values { get; init; } = new();
    [JsonPropertyName("curves")] public Dictionary<string, double[][]> Curves { get; init; } = new();
}

public enum AdjustMode { Multiplier, Offset }

/// <summary>
/// Base = author's value. The player's F12 key holds an adjustment: a multiplier (final = Base * adj)
/// or an offset (final = Base + adj). Factory = default adjustment. AdjustMin/AdjustMax limit the adjustment.
/// </summary>
public sealed record EssentialValue
{
    [JsonPropertyName("base")] public double Base { get; init; }
    [JsonPropertyName("mode")] [JsonConverter(typeof(JsonStringEnumConverter))] public AdjustMode Mode { get; init; }
    [JsonPropertyName("factory")] public double Factory { get; init; }
    [JsonPropertyName("adjustMin")] public double AdjustMin { get; init; }
    [JsonPropertyName("adjustMax")] public double AdjustMax { get; init; }
}
