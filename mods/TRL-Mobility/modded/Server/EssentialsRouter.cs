using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace TarkovRedLine.Mobility.Server;

/// <summary>
/// GET /trl/mobility/essentials: sends the author's values and curves to the client (reanalysis D13).
/// The same answer for every player: per-player choices stay in each client's F12.
/// Pattern: mods/CustomClasses/modded/Server/SkillMultipliersRouter.cs (StaticRouter + RouteAction).
/// </summary>
[Injectable]
public class EssentialsRouter : StaticRouter
{
    public const string Route = "/trl/mobility/essentials";

    public EssentialsRouter(JsonUtil jsonUtil, ISptLogger<EssentialsRouter> logger)
        : base(jsonUtil, GetRoutes(jsonUtil, logger))
    {
    }

    private static List<RouteAction> GetRoutes(JsonUtil jsonUtil, ISptLogger<EssentialsRouter> logger)
    {
        // Serialized once: the catalog is constant for the server's lifetime.
        EssentialsResponse catalog = EssentialsCatalog.Build();
        string json = jsonUtil.Serialize(catalog) ?? "{}";
        logger.Info($"[TRL-Mobility][M-010] TRL-Mobility-Server {catalog.Version} ready at {Route}.");
        return
        [
            new RouteAction<EmptyRequestData>(Route, (url, info, sessionId, output) => new ValueTask<string>(json)),
        ];
    }
}
