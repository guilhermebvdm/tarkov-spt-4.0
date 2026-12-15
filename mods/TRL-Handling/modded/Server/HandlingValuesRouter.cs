using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;

namespace TarkovRedLine.Handling.Server;

/// <summary>H-034: GET /trl/handling/values — devolve a resposta pronta do HandlingValuesStore (ref: spt-source Router.cs:66, :184).</summary>
[Injectable]
public class HandlingValuesRouter(JsonUtil jsonUtil, HandlingValuesStore store) : StaticRouter(jsonUtil,
[
    new RouteAction<EmptyRequestData>("/trl/handling/values",
        (url, info, sessionId, output) => new ValueTask<string>(store.Response))
]);
