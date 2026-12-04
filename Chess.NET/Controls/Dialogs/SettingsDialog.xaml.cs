using Chess.NET.Model;
using Chess.NET.Shared.Model;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Chess.NET.Controls.Dialogs
{
    /// <summary>
    /// Interaktionslogik für SettingsDialog.xaml
    /// </summary>
    public partial class SettingsDialog : Window
    {
        private bool isInitialized = false;

        public SettingsDialog()
        {
            InitializeComponent();

            TextPlayer1Name.Text = Settings.Instance.Player1Name;
            TextPlayer2Name.Text = Settings.Instance.Player2Name;
            TextPlayer1Elo.Text = Settings.Instance.Player1Elo;
            TextPlayer2Elo.Text = Settings.Instance.Player2Elo;
            TextStockfishPath.Text = Settings.Instance.StockfishPath;
            ChkAutoPromote.IsChecked = Settings.Instance.AutoPromoteToQueen;
            ChkPlaySounds.IsChecked = Settings.Instance.PlaySounds;
            CmbDifficuluty.SelectedIndex = Settings.Instance.Difficulty;
            CmbTheme.SelectedIndex = (int)Settings.Instance.Theme;
            CmbBackground.SelectedIndex = (int)Settings.Instance.Background;
            ChkSquareLables.IsChecked = Settings.Instance.ShowSquareLabels;

            // Colors
            ColorPickerBackgroundColor.SelectedColor = Settings.Instance.BackgroundColor.ToColor();
            ColorPickerLightSquares.SelectedColor = Settings.Instance.LightSquaresColor.ToColor();
            ColorPickerDarkSquares.SelectedColor = Settings.Instance.DarkSquaresColor.ToColor();
            ColorPickerHighlightSquares.SelectedColor = Settings.Instance.HighlightColor.ToColor();

            PanelBackgroundColor.Visibility = (Settings.Instance.Background == Shared.Model.Background.None ? Visibility.Visible : Visibility.Collapsed);

            isInitialized = true;
        }

        private void TextPlayer1Name_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Player1Name = TextPlayer1Name.Text;
            Settings.Instance.Save();
        }

        private void TextPlayer2Name_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Player2Name = TextPlayer2Name.Text;
            Settings.Instance.Save();
        }

        private void TextStockfishPath_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.StockfishPath = TextStockfishPath.Text;   
            Settings.Instance.Save();
        }

        private void TextPlayer1Elo_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Player1Elo = TextPlayer1Elo.Text;
            Settings.Instance.Save();
        }

        private void TextPlayer2Elo_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Player2Elo = TextPlayer2Elo.Text;
            Settings.Instance.Save();
        }

        private void ButtonOpenFileDialog_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Executable Files (*.exe)|*.exe";

            if (ofd.ShowDialog() == true) 
                TextStockfishPath.Text = ofd.FileName;  
        }

        private void ChkAutoPromote_Checked(object sender, RoutedEventArgs e)
        {
            Settings.Instance.AutoPromoteToQueen = ChkAutoPromote.IsChecked!.Value;
            Settings.Instance.Save();
        }

        private void ChkPlaySounds_Checked(object sender, RoutedEventArgs e)
        {
            Settings.Instance.PlaySounds = ChkPlaySounds.IsChecked!.Value;
            Settings.Instance.Save();
        }

        private void CmbDifficuluty_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Difficulty = CmbDifficuluty.SelectedIndex;
            Settings.Instance.Save();
        }

        private void ChkSquareLables_Checked(object sender, RoutedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.ShowSquareLabels = ChkSquareLables.IsChecked!.Value;
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void Link_Click(object sender, RoutedEventArgs e)
        {
            Helper.OpenHyperlink(Link.NavigateUri.ToString());
        }

        private void CmbTheme_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.Theme = (Theme)CmbTheme.SelectedIndex;
            Settings.Instance.Save();

            Helper.ClearBitmapCache();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void CmbBackground_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            var background = (Background)CmbBackground.SelectedIndex;

            PanelBackgroundColor.Visibility = (background == Shared.Model.Background.None ? Visibility.Visible : Visibility.Collapsed);

            Settings.Instance.Background = background;
            Settings.Instance.Save();

            Helper.ClearBitmapCache();
            MainWindow.W_INSTANCE.Refresh();
        }

        private async void ButtonDownloadStockfish_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            button.IsEnabled = false;

            try
            {
                var progress = new Progress<double>(p => button.Content = $"{p:P0}");
                string path = await StockfishDownloader.DownloadAsync(progress);

                TextStockfishPath.Text = path;
                Settings.Instance.StockfishPath = path;
                Settings.Instance.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stockfish", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                button.Content = "Download";
                button.IsEnabled = true;
            }
        }

        private void ColorPickerLightSquares_ColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color> e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.LightSquaresColor = e.NewValue.ToColor();
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void ColorPickerDarkSquares_ColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color> e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.DarkSquaresColor = e.NewValue.ToColor();
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void ColorPickerBackgroundColor_ColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color> e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.BackgroundColor = e.NewValue.ToColor();
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void ColorPickerHighlightSquares_ColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color> e)
        {
            if (!isInitialized)
                return;

            Settings.Instance.HighlightColor = e.NewValue.ToColor();
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();
        }

        private void ButtonResetColors_Click(object sender, RoutedEventArgs e)
        {
            var defaultSettings = new Settings();
            isInitialized = false;
            ColorPickerLightSquares.SelectedColor = defaultSettings.LightSquaresColor.ToColor();
            ColorPickerDarkSquares.SelectedColor = defaultSettings.DarkSquaresColor.ToColor();
            ColorPickerBackgroundColor.SelectedColor = defaultSettings.BackgroundColor.ToColor();
            ColorPickerHighlightSquares.SelectedColor = defaultSettings.HighlightColor.ToColor();

            Settings.Instance.LightSquaresColor = defaultSettings.LightSquaresColor;
            Settings.Instance.DarkSquaresColor = defaultSettings.DarkSquaresColor;
            Settings.Instance.BackgroundColor = defaultSettings.BackgroundColor;
            Settings.Instance.HighlightColor = defaultSettings.HighlightColor;
            Settings.Instance.Save();
            MainWindow.W_INSTANCE.Refresh();

            isInitialized = true;
        }
    }
}
