using System.Drawing;

namespace Engine.Core.Utilities
{
    public static class ColorUtilities
    {
        public static Color ShiftBrightness(byte a, byte r, byte g, byte b, float amount)
        {
            double brightness = (r * 0.299) + (g * 0.587) + (b * 0.114);
            int target = brightness < 128 ? 255 : 0;

            int dr = (int)Math.Round(r + (target - r) * amount);
            int dg = (int)Math.Round(g + (target - g) * amount);
            int db = (int)Math.Round(b + (target - b) * amount);
            return Color.FromArgb(a, dr, dg, db);
        }

        public static bool IsNearWhite(byte a, byte r, byte g, byte b, float brightnessThreshold = 0.5f, byte transparencyThreshold = 128)
        {
            if (a < transparencyThreshold)
            {
                return false;
            }

            Color color = Color.FromArgb(a, r, g, b);
            return color.GetBrightness() >= brightnessThreshold;
        }

        public static string Colorize(this string text, byte r, byte g, byte b)
        {
            return $"\x1b[38;2;{r};{g};{b}m{text}\x1b[0m";
        }

        public static string Colorize(this string text, Color color) => Colorize(text, color.R, color.G, color.B);
    }
}
