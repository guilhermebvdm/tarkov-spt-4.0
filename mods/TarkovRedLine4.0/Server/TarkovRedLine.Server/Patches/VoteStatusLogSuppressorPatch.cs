using HarmonyLib;
using Microsoft.AspNetCore.Http;

namespace TarkovRedLine.Server.Patches;

/// <summary>
/// Silencia só a linha "[Pedido do cliente]" do core (SptLoggerMiddleware.LogRequest, ver
/// references/spt-source/SPTarkov.Server/Logger/SptLoggerMiddleware.cs) para o poll de
/// /redline/vote/status. Com N jogadores conectados fazendo esse poll o tempo todo, o console
/// do SPT enchia de ruído mesmo sem nenhuma votação rolando — o tráfego em si já foi reduzido
/// (poll adaptativo no RedLineRestart), isto aqui só tira a linha do log. Nenhuma outra rota
/// (de qualquer mod) é afetada; se o core renomear/mover o método, o patch só deixa de ser
/// aplicado (fail-open — o log volta a aparecer, nada quebra).
/// </summary>
public static class VoteStatusLogSuppressorPatch
{
    public static void Apply(Harmony harmony)
    {
        // SptLoggerMiddleware vive no host executável (SPTarkov.Server), não em nenhum pacote
        // NuGet que os mods referenciam — por nome qualificado via reflection, não typeof().
        // Já está carregado no processo (é o próprio host que carregou este mod), então acha sempre.
        var middlewareType = AccessTools.TypeByName("SPTarkov.Server.Logger.SptLoggerMiddleware");
        if (middlewareType is null)
        {
            return;
        }

        var target = AccessTools.Method(middlewareType, "LogRequest");
        if (target is null)
        {
            return;
        }

        harmony.Patch(target, prefix: new HarmonyMethod(typeof(VoteStatusLogSuppressorPatch), nameof(Prefix)));
    }

    public static bool Prefix(HttpContext context)
    {
        var path = context.Request.Path.Value;
        return path == null || !path.Contains("/redline/vote/status");
    }
}
