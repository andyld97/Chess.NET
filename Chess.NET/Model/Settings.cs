using Chess.NET.Shared.Model;
using System.Windows;

namespace Chess.NET.Model
{
    public class Settings
    {
        private static readonly string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Chess.NET", "Settings.xml");

        public static Settings Instance = Settings.Load();

        static Settings()
        {
            try
            {
                var parent = System.IO.Path.GetDirectoryName(path);
                if (!System.IO.Directory.Exists(parent))
                {
                    System.IO.Directory.CreateDirectory(parent!);
                }
            }
            catch
            {
                // ignore
            }
        }

        public string StockfishPath { get; set; } = "stockfish.exe";

        public string Player1Name { get; set; } = Properties.Resources.strPlayer1;

        public string Player1Elo { get; set; } = "500";

        public string Player2Name { get; set; } = Properties.Resources.strPlayer2;

        public string Player2Elo { get; set; } = "500";

        public int Difficulty { get; set; } = 0;

        public int LastSelectedGameMode { get; set; } = 0;

        public int LastSelectedTimeControl { get; set; } = 3;

        public bool IsOOBE { get; set; } = true;

        public bool AutoPromoteToQueen { get; set; } = false;

        public Theme Theme { get; set; } = Theme.Sahne;

        public Background Background { get; set; } = Background.Sand;

        public ARGBColor BackgroundColor { get; set; } = new ARGBColor(62, 50, 44);

        public ARGBColor LightSquaresColor { get; set; } = new ARGBColor(102, 255, 255, 255);

        public ARGBColor DarkSquaresColor { get; set; } = new ARGBColor(102, 82, 144, 208);

        public ARGBColor HighlightColor { get; set; } = new ARGBColor(84, 235, 235, 140);

        public bool PlaySounds { get; set; } = true;

        public bool ShowSquareLabels { get; set; } = true;

        public static Settings Load()
        {
            try
            {
                var result = Serialization.Read<Settings>(path, Serialization.Mode.XML);
                if (result != null)
                    return result;
            }
            catch (Exception e)
            {
                MessageBox.Show($"{Properties.Resources.strFailedToLoadSettings}{Environment.NewLine}{Environment.NewLine}{e.Message}", Shared.Resources.strError, MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return new Settings();
        }

        public void Save()
        {
            try
            {
                IsOOBE = false;
                Serialization.Save<Settings>(path, this, Serialization.Mode.XML);
            }
            catch (Exception e)
            {
                MessageBox.Show($"{Properties.Resources.strFailedToSaveSettings}{Environment.NewLine}{Environment.NewLine}{e.Message}", Shared.Resources.strError, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}