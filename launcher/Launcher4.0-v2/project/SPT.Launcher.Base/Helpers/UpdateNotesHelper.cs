using System;

namespace SPT.Launcher.Base.Helpers
{
    /// <summary>
    /// Item 036: Lógica de decisão para auto-exibição do modal de notas de atualização pós-login.
    /// Compara versões conhecidas do Launcher e do Servidor contra as versões já visualizadas.
    /// </summary>
    public static class UpdateNotesHelper
    {
        public static bool ShouldShowAutoUpdateNotes(
            string currentLauncher,
            string lastSeenLauncher,
            string currentServer,
            string lastSeenServer,
            bool hasUpdates)
        {
            if (!hasUpdates)
            {
                return false;
            }

            bool isNewLauncher = !string.IsNullOrWhiteSpace(currentLauncher) &&
                                 !string.Equals(currentLauncher.Trim(), (lastSeenLauncher ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);

            bool isNewServer = !string.IsNullOrWhiteSpace(currentServer) &&
                               !string.Equals(currentServer.Trim(), (lastSeenServer ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);

            return isNewLauncher || isNewServer;
        }
    }
}
