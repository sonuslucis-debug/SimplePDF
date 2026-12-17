using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimplePdfReader
{
    internal enum AppTheme
    {
        Light,
        Dark
    }

    // Colour tokens taken from the Flat Blue house style:
    // House Style Docs/Flat Blue/house-style-light.css and house-style-dark.css.
    // Translucent tokens (header hover, accent soft, etc.) are pre-composited
    // over the relevant surface because GDI+ controls paint onto opaque parents.
    internal sealed class ThemePalette
    {
        public Color Bg { get; init; }
        public Color Surface { get; init; }
        public Color SurfaceAlt { get; init; }
        public Color SurfaceRaised { get; init; }
        public Color SurfaceSunken { get; init; }

        public Color Border { get; init; }
        public Color BorderSoft { get; init; }
        public Color BorderFaint { get; init; }

        public Color Accent { get; init; }
        public Color AccentHover { get; init; }
        public Color AccentBright { get; init; }
        public Color AccentSoft { get; init; }
        public Color AccentLine { get; init; }

        public Color Primary { get; init; }
        public Color PrimaryHover { get; init; }
        public Color PrimaryActive { get; init; }
        public Color PrimaryLine { get; init; }

        public Color Text { get; init; }
        public Color TextMuted { get; init; }
        public Color TextDim { get; init; }
        public Color OnAccent { get; init; }

        public Color Header { get; init; }
        public Color HeaderBorder { get; init; }
        public Color HeaderInk { get; init; }
        public Color HeaderInkDim { get; init; }
        public Color BrandSuffix { get; init; }
        public Color HeaderLine { get; init; }
        public Color HeaderHover { get; init; }
        public Color HeaderActive { get; init; }
    }

    internal static class ThemeManager
    {
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Light;

        public static ThemePalette Current => Get(CurrentTheme);

        public static ThemePalette Light { get; } = CreateLight();

        public static ThemePalette Dark { get; } = CreateDark();

        public static ThemePalette Get(AppTheme theme)
        {
            return theme == AppTheme.Dark ? Dark : Light;
        }

        public static void SetTheme(AppTheme theme)
        {
            CurrentTheme = theme;
        }

        public static string CssName(AppTheme theme)
        {
            return theme == AppTheme.Dark ? "dark" : "light";
        }

        // Composites "amount" of foreground over an opaque background.
        internal static Color Mix(Color foreground, Color background, double amount)
        {
            amount = Math.Max(0.0, Math.Min(1.0, amount));
            return Color.FromArgb(
                (int)Math.Round(foreground.R * amount + background.R * (1.0 - amount)),
                (int)Math.Round(foreground.G * amount + background.G * (1.0 - amount)),
                (int)Math.Round(foreground.B * amount + background.B * (1.0 - amount)));
        }

        private static ThemePalette CreateLight()
        {
            Color header = Color.FromArgb(0x0e, 0x3a, 0x5b);
            Color white = Color.White;

            return new ThemePalette
            {
                Bg = Color.FromArgb(0xee, 0xf2, 0xf6),
                Surface = Color.FromArgb(0xff, 0xff, 0xff),
                SurfaceAlt = Color.FromArgb(0xf5, 0xf8, 0xfa),
                SurfaceRaised = Color.FromArgb(0xff, 0xff, 0xff),
                SurfaceSunken = Color.FromArgb(0xe6, 0xeb, 0xf0),

                Border = Color.FromArgb(0xc5, 0xd2, 0xdd),
                BorderSoft = Color.FromArgb(0xd8, 0xe0, 0xe8),
                BorderFaint = Color.FromArgb(0xe6, 0xeb, 0xf0),

                Accent = Color.FromArgb(0x2e, 0x6d, 0xa4),
                AccentHover = Color.FromArgb(0x24, 0x5a, 0x88),
                AccentBright = Color.FromArgb(0x2e, 0x6d, 0xa4),
                AccentSoft = Color.FromArgb(0xe8, 0xf1, 0xf9),
                AccentLine = Color.FromArgb(0xa8, 0xc4, 0xdc),

                Primary = Color.FromArgb(0x0e, 0x3a, 0x5b),
                PrimaryHover = Color.FromArgb(0x2e, 0x6d, 0xa4),
                PrimaryActive = Color.FromArgb(0x0a, 0x2c, 0x46),
                PrimaryLine = Color.FromArgb(0x0e, 0x3a, 0x5b),

                Text = Color.FromArgb(0x2b, 0x2b, 0x2b),
                TextMuted = Color.FromArgb(0x5f, 0x72, 0x84),
                TextDim = Color.FromArgb(0x8a, 0x9a, 0xa8),
                OnAccent = white,

                Header = header,
                HeaderBorder = Color.FromArgb(0x0a, 0x2c, 0x46),
                HeaderInk = white,
                HeaderInkDim = Color.FromArgb(0xb9, 0xd3, 0xe6),
                BrandSuffix = Color.FromArgb(0x9f, 0xc2, 0xdc),
                HeaderLine = Mix(white, header, 0.34),
                HeaderHover = Mix(white, header, 0.08),
                HeaderActive = Mix(white, header, 0.16)
            };
        }

        private static ThemePalette CreateDark()
        {
            Color header = Color.FromArgb(0x0e, 0x3a, 0x5b);
            Color surface = Color.FromArgb(0x0e, 0x22, 0x33);
            Color accentBright = Color.FromArgb(0x4a, 0x9a, 0xd4);
            Color headerInk = Color.FromArgb(0xcf, 0xe2, 0xf2);

            return new ThemePalette
            {
                Bg = Color.FromArgb(0x08, 0x13, 0x1d),
                Surface = surface,
                SurfaceAlt = Color.FromArgb(0x10, 0x2a, 0x3e),
                SurfaceRaised = Color.FromArgb(0x14, 0x36, 0x4f),
                SurfaceSunken = Color.FromArgb(0x0c, 0x1e, 0x2d),

                Border = Color.FromArgb(0x24, 0x4d, 0x68),
                BorderSoft = Color.FromArgb(0x1c, 0x40, 0x58),
                BorderFaint = Color.FromArgb(0x16, 0x34, 0x49),

                Accent = Color.FromArgb(0x2e, 0x6d, 0xa4),
                AccentHover = Color.FromArgb(0x3a, 0x7f, 0xbb),
                AccentBright = accentBright,
                AccentSoft = Mix(accentBright, surface, 0.14),
                AccentLine = Mix(accentBright, surface, 0.55),

                Primary = Color.FromArgb(0x2e, 0x6d, 0xa4),
                PrimaryHover = Color.FromArgb(0x3a, 0x7f, 0xbb),
                PrimaryActive = Color.FromArgb(0x2e, 0x6d, 0xa4),
                PrimaryLine = Mix(accentBright, Color.FromArgb(0x2e, 0x6d, 0xa4), 0.55),

                Text = Color.FromArgb(0xe8, 0xee, 0xf4),
                TextMuted = Color.FromArgb(0x8f, 0xa6, 0xb8),
                TextDim = Color.FromArgb(0x5f, 0x7b, 0x91),
                OnAccent = Color.White,

                Header = header,
                HeaderBorder = Color.FromArgb(0x24, 0x4d, 0x68),
                HeaderInk = headerInk,
                HeaderInkDim = Color.FromArgb(0x9f, 0xc2, 0xdc),
                BrandSuffix = accentBright,
                HeaderLine = Mix(headerInk, header, 0.30),
                HeaderHover = Mix(headerInk, header, 0.07),
                HeaderActive = Mix(headerInk, header, 0.15)
            };
        }
    }

    internal static class WindowChrome
    {
        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attribute,
            ref int value,
            int size);

        public static void ApplyTitleBarTheme(Form form, bool dark)
        {
            try
            {
                if (!form.IsHandleCreated)
                {
                    return;
                }

                int value = dark ? 1 : 0;
                int result = DwmSetWindowAttribute(
                    form.Handle,
                    DwmwaUseImmersiveDarkMode,
                    ref value,
                    sizeof(int));

                if (result != 0)
                {
                    // Windows 10 builds before 20H1 used attribute 19.
                    DwmSetWindowAttribute(
                        form.Handle,
                        DwmwaUseImmersiveDarkModeBefore20H1,
                        ref value,
                        sizeof(int));
                }
            }
            catch
            {
                // Older Windows builds may not support a dark title bar.
            }
        }
    }
}
