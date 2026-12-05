using Chess.NET.Shared.Model;
using Color = Microsoft.Maui.Graphics.Color;

namespace Chess.NET.Android.Controls.Dialogs;

public partial class SettingsDialog : ContentPage
{
    public delegate void onRefresh();
    public event onRefresh OnRefresh;

    private readonly BoxView[] squares = new BoxView[16];
    private readonly BoxView highlightSquare = new();
    private Border selectedSwatch = null!;

    private readonly Image kingImage = new();
    private readonly Image knightImage = new();

    private Shared.Model.Theme SelectedTheme
    {
        get
        {
            var theme = ThemePicker.SelectedItem as string;

            if (theme == Shared.Resources.strTheme_Default) 
                return Shared.Model.Theme.Default;

            if (theme == Shared.Resources.strTheme_Comic)
                return Shared.Model.Theme.Comic;

            return Shared.Model.Theme.Sahne;
        }
    }

    private Shared.Model.Background SelectedBackground
    {
        get
        {
            var background = CmbBackground.SelectedItem as string;

            if (background == Shared.Resources.strBackground_None) return Shared.Model.Background.None;
            if (background == Shared.Resources.strBackground_Abstract) return Shared.Model.Background.Abstract;
            if (background == Shared.Resources.strBackground_Abstract_Purple) return Shared.Model.Background.AbstractPurple;

            return Shared.Model.Background.Sand;
        }
    }

    public SettingsDialog()
    {
        InitializeComponent();
        Loaded += SettingsDialog_Loaded;

        ThemePicker.ItemsSource = new List<string> { Shared.Resources.strTheme_Sahne, Shared.Resources.strTheme_Default, Shared.Resources.strTheme_Comic };

        if (Settings.Instance.Theme == Chess.NET.Shared.Model.Theme.Default)
            ThemePicker.SelectedItem = Shared.Resources.strTheme_Default;
        else if (Settings.Instance.Theme == Chess.NET.Shared.Model.Theme.Comic)
            ThemePicker.SelectedItem = Shared.Resources.strTheme_Comic;
        else if (Settings.Instance.Theme == Chess.NET.Shared.Model.Theme.Sahne)
            ThemePicker.SelectedItem = Shared.Resources.strTheme_Sahne;

        CmbBackground.ItemsSource = new List<string> { Shared.Resources.strBackground_None, Shared.Resources.strBackground_Sand, Shared.Resources.strBackground_Abstract, Shared.Resources.strBackground_Abstract_Purple };

        if (Settings.Instance.Background == Shared.Model.Background.None)
            CmbBackground.SelectedItem = Shared.Resources.strBackground_None;
        else if (Settings.Instance.Background == Shared.Model.Background.Abstract)
            CmbBackground.SelectedItem = Shared.Resources.strBackground_Abstract;
        else if (Settings.Instance.Background == Shared.Model.Background.AbstractPurple)
            CmbBackground.SelectedItem = Shared.Resources.strBackground_Abstract_Purple;
        else
            CmbBackground.SelectedItem = Shared.Resources.strBackground_Sand;

        SwatchLight.BackgroundColor = Settings.Instance.LightSquaresColor.ToColor();
        SwatchDark.BackgroundColor = Settings.Instance.DarkSquaresColor.ToColor();
        SwatchHighlight.BackgroundColor = Settings.Instance.HighlightColor.ToColor();
        SwatchBackground.BackgroundColor = Settings.Instance.BackgroundColor.ToColor();

        CreatePreviewBoard();
        SelectSwatch(SwatchLight);
        UpdateBackground();
        UpdatePieces();

        ThemePicker.SelectedIndexChanged += (_, _) => UpdatePieces();
        CmbBackground.SelectedIndexChanged += (_, _) => UpdateBackground();
    }

    private void CreatePreviewBoard()
    {
        for (var i = 0; i < squares.Length; i++)
        {
            squares[i] = new BoxView();
            PreviewBoard.Add(squares[i], i % 4, i / 4);
        }

        // The knight at (2, 0) gives check to the king at (1, 2)
        PreviewBoard.Add(highlightSquare, 1, 2);
        PreviewBoard.Add(kingImage, 1, 2);
        PreviewBoard.Add(knightImage, 2, 0);
    }

    private void UpdatePreview()
    {
        for (var i = 0; i < squares.Length; i++) squares[i].Color = (i / 4 + i % 4) % 2 == 0 ? SwatchLight.BackgroundColor : SwatchDark.BackgroundColor;

        highlightSquare.Color = SwatchHighlight.BackgroundColor;
        PreviewArea.BackgroundColor = SelectedBackground == Shared.Model.Background.None ? SwatchBackground.BackgroundColor : Colors.Transparent;
    }

    private void UpdateBackground()
    {
        var isSingleColor = SelectedBackground == Shared.Model.Background.None;

        BackgroundColorArea.IsVisible = isSingleColor;
        if (!isSingleColor && selectedSwatch == SwatchBackground) 
            SelectSwatch(SwatchLight);

        // Adjust these file names to match the images in Resources/Images
        PreviewImage.Source = SelectedBackground switch
        {
            Shared.Model.Background.Sand => "sand.png",
            Shared.Model.Background.Abstract => "abstract.png",
            Shared.Model.Background.AbstractPurple => "abstractpurple.png",
            _ => null
        };

        UpdatePreview();
    }

    private void Dialog_SizeChanged(object? sender, EventArgs e)
    {
        if (Height <= 0 || DialogContent.Height <= 0) return;

        // Leaves room for the border padding, stroke and some space around the dialog
        DialogScroll.HeightRequest = Math.Min(DialogContent.Height, Height - 80);
    }

    private void SelectSwatch(Border swatch)
    {
        selectedSwatch = swatch;

        foreach (var item in new[] { SwatchLight, SwatchDark, SwatchHighlight, SwatchBackground }) item.StrokeThickness = item == swatch ? 4 : 1;

        Editor.SetColor(swatch.BackgroundColor);
    }

    private void ShowTab(bool showColors)
    {
        TabGeneral.IsVisible = !showColors;
        TabColors.IsVisible = showColors;
        ButtonTabGeneral.Opacity = showColors ? 0.5 : 1;
        ButtonTabColors.Opacity = showColors ? 1 : 0.5;
    }

    private void ButtonTabGeneral_Clicked(object? sender, EventArgs e) => ShowTab(false);

    private void ButtonTabColors_Clicked(object? sender, EventArgs e) => ShowTab(true);

    private void Swatch_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is Border swatch) SelectSwatch(swatch);
    }

    private void Editor_ColorChanged(object? sender, Color color)
    {
        selectedSwatch.BackgroundColor = color;
        UpdatePreview();
    }

    private void SettingsDialog_Loaded(object? sender, EventArgs e)
    {
        TextPlayer1.Text = Preferences.Get("Player1", Chess.NET.Android.Properties.Resources.strPlayer1);
        TextPlayer2.Text = Preferences.Get("Player2", Chess.NET.Android.Properties.Resources.strPlayer2);
        ChkShowSquareLabels.IsChecked = Settings.Instance.ShowSquareLabels;
        ChkAutoPromote.IsChecked = Settings.Instance.AutoPromoteToQueen;
        ChkPlaySounds.IsChecked = Settings.Instance.PlaySounds;
    }

    private async void ButtonOK_Clicked(object sender, EventArgs e)
    {
        Preferences.Set("Player1", TextPlayer1.Text);
        Preferences.Set("Player2", TextPlayer2.Text);

        Preferences.Set("Theme", SelectedTheme.ToString());

        Preferences.Set("Background", SelectedBackground.ToString());
        Preferences.Set("ShowSquareLabels", ChkShowSquareLabels.IsChecked);
        Preferences.Set("AutoPromoteToQueen", ChkAutoPromote.IsChecked);
        Preferences.Set("PlaySounds", ChkPlaySounds.IsChecked);

        Settings.Instance.LightSquaresColor = ARGBColor.FromHex(SwatchLight.BackgroundColor.ToArgbHex());
        Settings.Instance.DarkSquaresColor = ARGBColor.FromHex(SwatchDark.BackgroundColor.ToArgbHex());
        Settings.Instance.HighlightColor = ARGBColor.FromHex(SwatchHighlight.BackgroundColor.ToArgbHex());
        Settings.Instance.BackgroundColor = ARGBColor.FromHex(SwatchBackground.BackgroundColor.ToArgbHex());

        OnRefresh?.Invoke();

        await Navigation.PopModalAsync();
    }

    private async void DialogHeader_CloseRequested(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private void UpdatePieces()
    {
        kingImage.Margin = new Thickness(3);
        knightImage.Margin = new Thickness(3);

        kingImage.Source = Helper.GetImage(SelectedTheme, Shared.Model.PieceType.King, Shared.Model.Color.White);
        knightImage.Source = Helper.GetImage(SelectedTheme, Shared.Model.PieceType.Knight, Shared.Model.Color.Black);
    }

    private void ButtonResetColors_Clicked(object? sender, EventArgs e)
    {
        SwatchLight.BackgroundColor = Settings.Instance.DefaultLightSquaresColor.ToColor();
        SwatchDark.BackgroundColor = Settings.Instance.DefaultDarkSquaresColor.ToColor();
        SwatchHighlight.BackgroundColor = Settings.Instance.DefaultHighlightColor.ToColor();
        SwatchBackground.BackgroundColor = Settings.Instance.DefaultBackgroundColor.ToColor();

        SelectSwatch(selectedSwatch);
        UpdatePreview();
    }
}