namespace Chess.NET.Android.Controls;

public partial class ColorEditor : ContentView
{
    private bool isLoading;

    public event EventHandler<Color>? ColorChanged;

    public ColorEditor()
    {
        InitializeComponent();
    }

    public void SetColor(Color color)
    {
        var max = Math.Max(color.Red, Math.Max(color.Green, color.Blue));
        var min = Math.Min(color.Red, Math.Min(color.Green, color.Blue));

        isLoading = true;
        HueSlider.Value = color.GetHue();
        SaturationSlider.Value = max == 0 ? 0 : (max - min) / max;
        BrightnessSlider.Value = max;
        AlphaSlider.Value = color.Alpha;
        isLoading = false;

        UpdateTracks();
    }

    private Color CreateColor(double saturation, double brightness, double alpha) => Color.FromHsva((float)HueSlider.Value, (float)saturation, (float)brightness, (float)alpha);

    private static LinearGradientBrush CreateGradient(Color from, Color to) => new(new GradientStopCollection { new(from, 0), new(to, 1) }, new Point(0, 0), new Point(1, 0));

    private void UpdateTracks()
    {
        SaturationTrack.Background = CreateGradient(CreateColor(0, BrightnessSlider.Value, 1), CreateColor(1, BrightnessSlider.Value, 1));
        BrightnessTrack.Background = CreateGradient(Colors.Black, CreateColor(SaturationSlider.Value, 1, 1));
        AlphaTrack.Background = CreateGradient(CreateColor(SaturationSlider.Value, BrightnessSlider.Value, 0), CreateColor(SaturationSlider.Value, BrightnessSlider.Value, 1));
    }

    private void Slider_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (isLoading) return;

        UpdateTracks();
        ColorChanged?.Invoke(this, CreateColor(SaturationSlider.Value, BrightnessSlider.Value, AlphaSlider.Value));
    }
}