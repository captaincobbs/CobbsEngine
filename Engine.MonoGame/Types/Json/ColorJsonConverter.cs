using Microsoft.Xna.Framework;

using System;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.MonoGame.Types.Json
{
    public sealed class ColorJsonConverter : JsonConverter<Color>
    {
        // Attach with SettingsManager.SerializerOptions.RegisterConverter(new ColorJsonConverter());
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string hex = reader.GetString() ?? throw new JsonException("Color cannot be null.");

            if (hex.StartsWith('#'))
            {
                hex = hex[1..];
            }

            // Expand shorthand
            if (hex.Length is 3 or 4)
            {
                hex = string.Concat(hex.Select(c => $"{c}{c}"));
            }

            if (hex.Length is not (6 or 8) || !uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint rgba))
            {
                throw new JsonException($"Invalid color value: '{hex}'. Expected RGB, RGBA, RRGGBB, or RRGGBBAA");
            }

            byte r, g, b, a;

            if (hex.Length == 6)
            {
                r = (byte)(rgba >> 16);
                g = (byte)(rgba >> 8);
                b = (byte)rgba;
                a = 255;
            }
            else
            {
                r = (byte)(rgba >> 24);
                g = (byte)(rgba >> 16);
                b = (byte)(rgba >> 8);
                a = (byte)rgba;
            }

            return new Color(r, g, b, a);
        }

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
        {

            writer.WriteStringValue(value.A == 255
            ? $"#{value.R:X2}{value.G:X2}{value.B:X2}"
            : $"#{value.R:X2}{value.G:X2}{value.B:X2}{value.A:X2}");
        }
    }
}
