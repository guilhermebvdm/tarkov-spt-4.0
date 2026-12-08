using UnityEngine;
using UnityEngine.UI;

namespace TRL_SpeakFromTarkov.UI
{
    /// <summary>
    /// Paleta oficial do TRL Design System mapeada 1:1 de TRL-Academy/client/UI/TrlTheme.cs
    /// e Launcher4.0-v2/Assets/Theme/Tokens.axaml:
    /// - Grafite neutro v2 (#0D0D0E / #131314 / #1B1B1D / #222225 / #29292C)
    /// - Accent tático Tan (#C7B48A / #D8C9A4 / #8F8560)
    /// - Hairlines neutros e R2 (cantos retos)
    /// - R1: Linha laser vermelha (#FF0000 fade nas pontas) — máximo 1 por janela
    /// </summary>
    internal static class TrlTheme
    {
        // Backgrounds
        public static readonly Color GroundDeep = Hex("#0D0D0E", 1f);
        public static readonly Color BgApp = Hex("#131314", 0.98f);
        public static readonly Color BgPanel = Hex("#1B1B1D", 0.98f);
        public static readonly Color BgRaised = Hex("#222225", 1f);
        public static readonly Color Surface3 = Hex("#29292C", 1f);
        public static readonly Color BgHover = Hex("#C7B48A", 0.08f);
        public static readonly Color BgActive = Hex("#C7B48A", 0.14f);
        public static readonly Color BgOverlay = Hex("#080905", 0.72f);
        public static readonly Color BgOverlayCalibrate = Hex("#080905", 0.08f);

        // Neutral hairline edges
        public static readonly Color EdgeFaint = new Color(1f, 1f, 1f, 0.05f);
        public static readonly Color Edge = new Color(1f, 1f, 1f, 0.09f);
        public static readonly Color EdgeStrong = new Color(1f, 1f, 1f, 0.20f);
        public static readonly Color EdgeAccent = Hex("#C7B48A", 0.42f);

        // Foregrounds
        public static readonly Color Fg = Hex("#E8E7E4", 1f);
        public static readonly Color FgMuted = Hex("#9B9A96", 1f);
        public static readonly Color FgFaint = Hex("#706F6B", 1f);
        public static readonly Color FgOnAccent = Hex("#131314", 1f);

        // Tactical Tan accent
        public static readonly Color Accent = Hex("#C7B48A", 1f);
        public static readonly Color AccentStrong = Hex("#D8C9A4", 1f);
        public static readonly Color AccentDim = Hex("#8F8560", 1f);
        public static readonly Color Tan700 = Hex("#453F2D", 0.95f);

        // Status
        public static readonly Color Success = Hex("#9AD27A", 1f);
        public static readonly Color Warning = Hex("#CC9A3E", 1f);
        public static readonly Color Danger = Hex("#D27A7A", 1f);
        public static readonly Color DangerStrong = Hex("#C43C31", 1f);
        public static readonly Color DangerHover = Hex("#F04438", 1f);
        public static readonly Color DangerPressed = Hex("#A8231A", 1f);
        public static readonly Color FgOnDanger = Color.white;

        private static Sprite? _laserSprite;

        /// <summary>
        /// Assinatura visual do Launcher TRL (TrlLaserDivider): linha laser vermelha
        /// com gradiente horizontal 00FF0000 -> 8CFF0000 -> FFFF0000 -> 8CFF0000 -> 00FF0000.
        /// </summary>
        public static GameObject CreateLaserDivider(Transform parent, float height = 2f)
        {
            var go = new GameObject("TrlLaserDivider", typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;

            var img = go.AddComponent<Image>();
            img.sprite = GetOrCreateLaserSprite();
            img.type = Image.Type.Simple;
            img.color = Color.white;
            img.raycastTarget = false;
            return go;
        }

        private static Sprite GetOrCreateLaserSprite()
        {
            if (_laserSprite != null)
                return _laserSprite;

            const int width = 256;
            var tex = new Texture2D(width, 1, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int x = 0; x < width; x++)
            {
                float t = x / (float)(width - 1);
                float alpha;
                if (t < 0.22f)
                    alpha = Mathf.Lerp(0f, 0.55f, t / 0.22f);
                else if (t < 0.5f)
                    alpha = Mathf.Lerp(0.55f, 1f, (t - 0.22f) / 0.28f);
                else if (t < 0.78f)
                    alpha = Mathf.Lerp(1f, 0.55f, (t - 0.5f) / 0.28f);
                else
                    alpha = Mathf.Lerp(0.55f, 0f, (t - 0.78f) / 0.22f);

                tex.SetPixel(x, 0, new Color(1f, 0f, 0f, alpha));
            }

            tex.Apply();
            _laserSprite = Sprite.Create(tex, new Rect(0, 0, width, 1), new Vector2(0.5f, 0.5f));
            return _laserSprite;
        }

        public static Color Hex(string hex, float alpha)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var c))
            {
                c.a = alpha;
                return c;
            }

            return new Color(1f, 1f, 1f, alpha);
        }
    }
}
