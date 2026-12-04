using Chess.NET.Model;
using Chess.NET.Shared.Model;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Chess.NET
{
    public static class Helper
    {
        public static string GetPlayerName(int player)
        {
            if (player == 1)
            {
                if (!string.IsNullOrEmpty(Settings.Instance.Player1Name))
                    return Settings.Instance.Player1Name;

                return Properties.Resources.strPlayer1;
            }
            else if (player == 2)
            {
                if (!string.IsNullOrEmpty(Settings.Instance.Player2Name))
                    return Settings.Instance.Player2Name;

                return Properties.Resources.strPlayer2;
            }

            return Properties.Resources.strPlayer1;
        }

        public static void OpenHyperlink(string url)
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", $"\"{url}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Properties.Resources.strFailedToOpenHyperlink, url, ex.Message), Shared.Resources.strError, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static readonly Dictionary<PieceType, BitmapImage> bitmapCacheWhite = [];
        private static readonly Dictionary<PieceType, BitmapImage> bitmapCacheBlack = [];

        public static void ClearBitmapCache()
        {
            bitmapCacheWhite.Clear();
            bitmapCacheBlack.Clear();
        }

        public static BitmapImage ToBitmap(this PieceType pieceType, Color color, Theme theme)
        {
            if (color == Color.White && bitmapCacheWhite.TryGetValue(pieceType, out BitmapImage? value))
                return value;
            else if (color == Color.Black && bitmapCacheBlack.TryGetValue(pieceType, out BitmapImage? value1))
                return value1;

            string col = (color == Color.White ? "white" : "black");
            string key = $"Chess.NET.Shared.resources.icons.themes.{theme.ToString().ToLower()}.{col}.{pieceType}.png";

            BitmapImage bi = new BitmapImage { CacheOption = BitmapCacheOption.OnLoad };
            bi.BeginInit();
            bi.StreamSource = typeof(Chess.NET.Shared.Helper).Assembly.GetManifestResourceStream(key);
            bi.EndInit();
            bi.Freeze();

            // Add to cache
            if (color == Color.White)
                bitmapCacheWhite.Add(pieceType, bi);
            else
                bitmapCacheBlack.Add(pieceType, bi);

            return bi;
        }

        public static System.Windows.Media.Brush GetBackground(Background background)
        {
            if (background == Background.None)
            {
                var brown = new System.Windows.Media.SolidColorBrush(Settings.Instance.BackgroundColor.ToColor());
                brown.Freeze();
                return brown;
            }

            string appName = "Chess.NET";
#if STORE
    appName = "OpenChess";
#endif
            string backgroundUri = background switch
            {
                Background.Sand => $"pack://application:,,,/{appName};component/resources/backgrounds/sand.jpg",
                Background.Abstract => $"pack://application:,,,/{appName};component/resources/backgrounds/abstract.png",
                Background.AbstractPurple => $"pack://application:,,,/{appName};component/resources/backgrounds/abstract-purple.jpg",
                _ => throw new ArgumentOutOfRangeException(nameof(background), background, null)
            };

            var bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.UriSource = new Uri(backgroundUri);
            bi.EndInit();
            bi.Freeze();
            var brush = new System.Windows.Media.ImageBrush(bi) { Stretch = System.Windows.Media.Stretch.UniformToFill };
            brush.Freeze();
            return brush;
        }

        public static System.Windows.Media.Color ToColor(this ARGBColor rgb) => System.Windows.Media.Color.FromArgb(rgb.A, rgb.R, rgb.G, rgb.B);

        public static ARGBColor ToColor(this System.Windows.Media.Color color) => new ARGBColor(color.A, color.R, color.G, color.B); 
    }
}
