using Chess.NET.Shared.Model;

namespace Chess.NET.Android
{
    // This is just a temporary workaround until we have a settings dialog!
    public static class Settings
    {
        public static class Instance
        {
            public static string Player1Elo = "500";

            public static string Player2Elo = "500";

            public static string Player1Name => Preferences.Get("Player1", "Player 1");

            public static string Player2Name => Preferences.Get("Player2", "Player 2");

            public static int LastSelectedGameMode => Preferences.Get("LastSelectedGameMode", 0);

            public static int LastSelectedTimeControl => Preferences.Get("LastSelectedTimeControl", 3);

            public static bool AutoPromoteToQueen => Preferences.Get("AutoPromoteToQueen", false);

            public static bool ShowSquareLabels => Preferences.Get("ShowSquareLabels", true);

            public static Theme Theme => Enum.Parse<Theme>(Preferences.Get("Theme", Theme.Sahne.ToString()));

            public static Shared.Model.Background Background => Enum.Parse<Shared.Model.Background>(Preferences.Get("Background", Shared.Model.Background.Abstract.ToString()));

            public static bool PlaySounds => Preferences.Get("PlaySounds", true);

            #region Color Settings

            public static ARGBColor DefaultBackgroundColor => new(62, 50, 44);
            public static ARGBColor DefaultLightSquaresColor => new(102, 255, 255, 255);
            public static ARGBColor DefaultDarkSquaresColor => new(102, 82, 144, 208);
            public static ARGBColor DefaultHighlightColor => new(84, 235, 235, 140);

            public static ARGBColor BackgroundColor
            {
                get => GetColor(nameof(BackgroundColor), DefaultBackgroundColor);
                set => SetColor(nameof(BackgroundColor), value);
            }

            public static ARGBColor LightSquaresColor
            {
                get => GetColor(nameof(LightSquaresColor), DefaultLightSquaresColor);
                set => SetColor(nameof(LightSquaresColor), value);
            }

            public static ARGBColor DarkSquaresColor
            {
                get => GetColor(nameof(DarkSquaresColor), DefaultDarkSquaresColor);
                set => SetColor(nameof(DarkSquaresColor), value);
            }

            public static ARGBColor HighlightColor
            {
                get => GetColor(nameof(HighlightColor), DefaultHighlightColor);
                set => SetColor(nameof(HighlightColor), value);
            }

            #endregion


            private static ARGBColor GetColor(string key, ARGBColor defaultColor) => ARGBColor.FromHex(Preferences.Default.Get(key, defaultColor.ToHex()));

            private static void SetColor(string key, ARGBColor color) => Preferences.Default.Set(key, color.ToHex());
        }
    }
}
