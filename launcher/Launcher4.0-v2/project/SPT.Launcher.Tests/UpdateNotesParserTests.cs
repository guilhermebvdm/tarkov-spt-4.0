using System.Collections.Generic;
using SPT.Launcher.Base.Helpers;
using SPT.Launcher.Controllers;
using Xunit;

namespace SPT.Launcher.Tests
{
    public class UpdateNotesParserTests
    {
        [Fact]
        public void ParseLine_RecognizesTitleCorrectly()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string> { "**Título da Atualização**" }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });

            Assert.Single(releases);
            var release = releases[0];
            Assert.Equal("v1.0.0", release.Version);
            Assert.Single(release.Lines);
            Assert.Equal(UpdateLineType.Title, release.Lines[0].Type);
            Assert.True(release.Lines[0].IsTitle);
            Assert.Equal("Título da Atualização", release.Lines[0].Text);
        }

        [Fact]
        public void ParseLine_RecognizesTopicCorrectly()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string> { "* Tópico de melhoria" }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var line = releases[0].Lines[0];

            Assert.Equal(UpdateLineType.Topic, line.Type);
            Assert.True(line.IsTopic);
            Assert.Equal("Tópico de melhoria", line.Text);
        }

        [Fact]
        public void ParseLine_RecognizesAddedCorrectly()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string> { "+ Recurso adicionado com sucesso" }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var line = releases[0].Lines[0];

            Assert.Equal(UpdateLineType.Added, line.Type);
            Assert.True(line.IsAdded);
            Assert.Equal("Recurso adicionado com sucesso", line.Text);
        }

        [Fact]
        public void ParseLine_RecognizesRemovedCorrectly()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string> { "- Recurso legado removido" }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var line = releases[0].Lines[0];

            Assert.Equal(UpdateLineType.Removed, line.Type);
            Assert.True(line.IsRemoved);
            Assert.Equal("Recurso legado removido", line.Text);
        }

        [Fact]
        public void ParseLine_RecognizesNormalTextCorrectly()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string> { "Texto explicativo normal sem símbolos" }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var line = releases[0].Lines[0];

            Assert.Equal(UpdateLineType.Normal, line.Type);
            Assert.True(line.IsNormal);
            Assert.Equal("Texto explicativo normal sem símbolos", line.Text);
        }

        [Fact]
        public void ParseLine_HandlesTextBlobWithNewlines()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.2.0",
                Text = "**Novidades**\n+ Adicionado item A\n- Removido item B\n* Observação\nTexto final"
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var release = releases[0];

            Assert.Equal(5, release.Lines.Count);
            Assert.Equal(UpdateLineType.Title, release.Lines[0].Type);
            Assert.Equal(UpdateLineType.Added, release.Lines[1].Type);
            Assert.Equal(UpdateLineType.Removed, release.Lines[2].Type);
            Assert.Equal(UpdateLineType.Topic, release.Lines[3].Type);
            Assert.Equal(UpdateLineType.Normal, release.Lines[4].Type);
        }

        [Fact]
        public void ParseLine_IgnoresComments()
        {
            var update = new ServerManager.TrlUpdateReleaseDto
            {
                Version = "1.0.0",
                Notes = new List<string>
                {
                    "// Este é um comentário interno",
                    "# Outro comentário que não deve ser exibido",
                    "+ Item real exibido"
                }
            };

            var releases = UpdateNotesParser.ParseReleases(new[] { update });
            var release = releases[0];

            Assert.Single(release.Lines);
            Assert.Equal(UpdateLineType.Added, release.Lines[0].Type);
            Assert.Equal("Item real exibido", release.Lines[0].Text);
        }

        [Fact]
        public void EmptyUpdates_ReturnsEmptyList()
        {
            var releases = UpdateNotesParser.ParseReleases(null);
            Assert.Empty(releases);
        }
    }
}
