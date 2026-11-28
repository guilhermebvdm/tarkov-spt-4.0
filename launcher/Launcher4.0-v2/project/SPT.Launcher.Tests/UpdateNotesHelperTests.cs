using SPT.Launcher.Base.Helpers;
using Xunit;

namespace SPT.Launcher.Tests
{
    public class UpdateNotesHelperTests
    {
        [Fact]
        public void ShouldShowAutoUpdateNotes_ReturnsFalse_WhenNoUpdatesAvailable()
        {
            // Mesmo que a versão seja diferente, se o servidor não tem notas cadastradas, não deve exibir
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: "2.11.4",
                lastSeenLauncher: "2.11.3",
                currentServer: "1.0.1",
                lastSeenServer: "1.0.0",
                hasUpdates: false);

            Assert.False(result);
        }

        [Fact]
        public void ShouldShowAutoUpdateNotes_ReturnsTrue_WhenFirstRunAndUpdatesExist()
        {
            // Primeira execução após a feature: lastSeen vazio
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: "2.11.4",
                lastSeenLauncher: "",
                currentServer: "1.0.1",
                lastSeenServer: "",
                hasUpdates: true);

            Assert.True(result);
        }

        [Fact]
        public void ShouldShowAutoUpdateNotes_ReturnsFalse_WhenVersionsMatch()
        {
            // Mesma versão do launcher e do servidor já vista anteriormente
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: "2.11.4",
                lastSeenLauncher: "2.11.4",
                currentServer: "1.0.1",
                lastSeenServer: "1.0.1",
                hasUpdates: true);

            Assert.False(result);
        }

        [Fact]
        public void ShouldShowAutoUpdateNotes_ReturnsTrue_WhenLauncherUpdated()
        {
            // Launcher atualizou de 2.11.3 para 2.11.4
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: "2.11.4",
                lastSeenLauncher: "2.11.3",
                currentServer: "1.0.1",
                lastSeenServer: "1.0.1",
                hasUpdates: true);

            Assert.True(result);
        }

        [Fact]
        public void ShouldShowAutoUpdateNotes_ReturnsTrue_WhenServerUpdated()
        {
            // Servidor lançou 1.0.2 com novas notas
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: "2.11.4",
                lastSeenLauncher: "2.11.4",
                currentServer: "1.0.2",
                lastSeenServer: "1.0.1",
                hasUpdates: true);

            Assert.True(result);
        }

        [Fact]
        public void ShouldShowAutoUpdateNotes_IgnoresWhitespaceAndCasing()
        {
            // Versões equivalentes com espaços ou variação de caixa
            bool result = UpdateNotesHelper.ShouldShowAutoUpdateNotes(
                currentLauncher: " 2.11.4 ",
                lastSeenLauncher: "2.11.4",
                currentServer: "v1.0.1",
                lastSeenServer: "V1.0.1 ",
                hasUpdates: true);

            Assert.False(result);
        }
    }
}
