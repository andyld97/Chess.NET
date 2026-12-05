using Chess.NET.Shared.Model;

namespace Chess.NET.Android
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

        public static ImageSource GetImage(Shared.Model.Theme theme, PieceType type, Shared.Model.Color color)
        {
            return ImageSource.FromFile($"{theme}_{color.ToString().ToLower()}_{type.ToString().ToLower()}.png");
        }

        public static Microsoft.Maui.Graphics.Color ToColor(this ARGBColor color)
        {
            return Microsoft.Maui.Graphics.Color.FromArgb(color.ToHex());
        }
    }

    public static class DialogHelper
    {
        private static Page? CurrentPage => Application.Current?.Windows.FirstOrDefault()?.Page;

        public static Task ShowErrorAsync(string message, string title) => MainThread.InvokeOnMainThreadAsync(() => CurrentPage?.DisplayAlertAsync(title, message, "OK") ?? Task.CompletedTask);
    }
}