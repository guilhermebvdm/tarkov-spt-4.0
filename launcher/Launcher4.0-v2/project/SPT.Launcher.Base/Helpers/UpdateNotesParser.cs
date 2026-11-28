using System;
using System.Collections.Generic;
using SPT.Launcher.Controllers;

namespace SPT.Launcher.Base.Helpers
{
    public enum UpdateLineType
    {
        Title,
        Topic,
        Added,
        Removed,
        Normal,
        Empty
    }

    public class UpdateLineItem
    {
        public UpdateLineType Type { get; set; }
        public string Text { get; set; } = string.Empty;

        public bool IsTitle => Type == UpdateLineType.Title;
        public bool IsTopic => Type == UpdateLineType.Topic;
        public bool IsAdded => Type == UpdateLineType.Added;
        public bool IsRemoved => Type == UpdateLineType.Removed;
        public bool IsNormal => Type == UpdateLineType.Normal;
        public bool IsEmpty => Type == UpdateLineType.Empty;
    }

    public class UpdateReleaseGroup
    {
        public string Version { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public bool HasDate => !string.IsNullOrWhiteSpace(Date);
        public List<UpdateLineItem> Lines { get; set; } = new();
    }

    /// <summary>
    /// Item 035: Parser de notas de atualização do servidor.
    /// Converte linhas markdown simplificadas em itens estruturados:
    /// "**" = título, "*" = tópico, "+" = adicionado, "-" = removido, sem símbolo = normal.
    /// </summary>
    public static class UpdateNotesParser
    {
        public static UpdateLineItem ParseLine(string raw)
        {
            if (raw == null)
            {
                return new UpdateLineItem { Type = UpdateLineType.Empty };
            }

            string trimmed = raw.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return new UpdateLineItem { Type = UpdateLineType.Empty };
            }

            // Comentários: linhas iniciadas com // ou # são ignoradas e não exibidas no modal
            if (trimmed.StartsWith("//") || trimmed.StartsWith("#"))
            {
                return null;
            }

            // **Título
            if (trimmed.StartsWith("**"))
            {
                string text = trimmed.Trim('*').Trim();
                return new UpdateLineItem
                {
                    Type = UpdateLineType.Title,
                    Text = text
                };
            }

            // * Tópico
            if (trimmed.StartsWith("*"))
            {
                string text = trimmed.Substring(1).Trim();
                return new UpdateLineItem
                {
                    Type = UpdateLineType.Topic,
                    Text = text
                };
            }

            // + Adicionado (verde)
            if (trimmed.StartsWith("+"))
            {
                string text = trimmed.Substring(1).Trim();
                return new UpdateLineItem
                {
                    Type = UpdateLineType.Added,
                    Text = text
                };
            }

            // - Removido (vermelho)
            if (trimmed.StartsWith("-"))
            {
                string text = trimmed.Substring(1).Trim();
                return new UpdateLineItem
                {
                    Type = UpdateLineType.Removed,
                    Text = text
                };
            }

            // Texto normal
            return new UpdateLineItem
            {
                Type = UpdateLineType.Normal,
                Text = trimmed
            };
        }

        public static List<UpdateReleaseGroup> ParseReleases(IEnumerable<ServerManager.TrlUpdateReleaseDto> updates)
        {
            var groups = new List<UpdateReleaseGroup>();
            if (updates == null) return groups;

            foreach (var update in updates)
            {
                var group = new UpdateReleaseGroup
                {
                    Version = string.IsNullOrWhiteSpace(update.Version) ? string.Empty : $"v{update.Version.TrimStart('v', 'V')}",
                    Date = update.Date?.Trim() ?? string.Empty
                };

                var linesToProcess = new List<string>();
                if (update.Notes != null && update.Notes.Count > 0)
                {
                    linesToProcess.AddRange(update.Notes);
                }
                else if (!string.IsNullOrWhiteSpace(update.Text))
                {
                    linesToProcess.AddRange(update.Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None));
                }

                foreach (var line in linesToProcess)
                {
                    var item = ParseLine(line);
                    if (item != null)
                    {
                        group.Lines.Add(item);
                    }
                }

                groups.Add(group);
            }

            return groups;
        }
    }
}
