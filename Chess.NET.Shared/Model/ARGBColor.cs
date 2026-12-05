using System.Globalization;

namespace Chess.NET.Shared.Model
{
    public class ARGBColor
    {
        public byte A { get; set; } = 255;
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        public ARGBColor()
        {

        }

        public ARGBColor(byte r, byte g, byte b) : this(255, r, g, b)
        {

        }

        public ARGBColor(byte a, byte r, byte g, byte b)
        {
            A = a;
            R = r;
            G = g;
            B = b;
        }

        public static ARGBColor FromHex(string hex)
        {
            ArgumentNullException.ThrowIfNull(hex);

            var value = hex.AsSpan().Trim().TrimStart('#');

            if (value.Length is not (6 or 8) || !uint.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var argb)) throw new FormatException($"Invalid hex color: '{hex}'");

            // RRGGBB has no alpha channel, so treat it as fully opaque
            if (value.Length == 6) argb |= 0xFF000000;

            return new ARGBColor((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);
        }

        public string ToHex() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";
    }
}
