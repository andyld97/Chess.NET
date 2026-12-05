using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Chess.NET.Controls
{
    /// <summary>
    /// Interaktionslogik für ColorPicker.xaml
    /// </summary>
    public partial class ColorPicker : UserControl
    {
        public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(nameof(SelectedColor), typeof(Color), typeof(ColorPicker), new FrameworkPropertyMetadata(Colors.Red, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorChanged));
        public static readonly RoutedEvent ColorChangedEvent = EventManager.RegisterRoutedEvent(nameof(ColorChanged), RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color>), typeof(ColorPicker));

        private double hue;
        private double saturation = 1;
        private double brightness = 1;
        private byte alpha = 255;
        private bool isUpdating;

        public ColorPicker()
        {
            InitializeComponent();
            UpdateVisuals();
        }

        public event RoutedPropertyChangedEventHandler<Color> ColorChanged
        {
            add => AddHandler(ColorChangedEvent, value);
            remove => RemoveHandler(ColorChangedEvent, value);
        }

        public Color SelectedColor
        {
            get => (Color)GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }

        private static void OnSelectedColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (ColorPicker)d;
            if (!picker.isUpdating) picker.ReadColor((Color)e.NewValue);

            picker.RaiseEvent(new RoutedPropertyChangedEventArgs<Color>((Color)e.OldValue, (Color)e.NewValue, ColorChangedEvent));
        }

        private void ReadColor(Color color)
        {
            double r = color.R / 255d, g = color.G / 255d, b = color.B / 255d;
            var max = Math.Max(r, Math.Max(g, b));
            var delta = max - Math.Min(r, Math.Min(g, b));

            if (delta > 0)
            {
                var sector = max == r ? (g - b) / delta : max == g ? (b - r) / delta + 2 : (r - g) / delta + 4;
                hue = (sector * 60 + 360) % 360;
            }

            saturation = max == 0 ? 0 : delta / max;
            brightness = max;
            alpha = color.A;

            isUpdating = true;
            HueSlider.Value = hue;
            AlphaSlider.Value = alpha;
            isUpdating = false;

            UpdateVisuals();
        }

        private void WriteColor()
        {
            var color = FromHsv(hue, saturation, brightness);
            color.A = alpha;

            isUpdating = true;
            SetCurrentValue(SelectedColorProperty, color);
            isUpdating = false;

            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            var color = FromHsv(hue, saturation, brightness);

            Preview.Fill = new SolidColorBrush(SelectedColor);
            HueLayer.Fill = new SolidColorBrush(FromHsv(hue, 1, 1));
            AlphaSlider.Background = new LinearGradientBrush(Color.FromArgb(0, color.R, color.G, color.B), color, 0);
            Canvas.SetLeft(Marker, saturation * Area.ActualWidth - Marker.Width / 2);
            Canvas.SetTop(Marker, (1 - brightness) * Area.ActualHeight - Marker.Height / 2);
        }

        private static Color FromHsv(double h, double s, double v)
        {
            byte Channel(double n)
            {
                var k = (n + h / 60) % 6;
                return (byte)Math.Round(255 * (v - v * s * Math.Max(0, Math.Min(Math.Min(k, 4 - k), 1))));
            }

            return Color.FromRgb(Channel(5), Channel(3), Channel(1));
        }

        private void Pick(Point position)
        {
            saturation = Math.Clamp(position.X / Area.ActualWidth, 0, 1);
            brightness = 1 - Math.Clamp(position.Y / Area.ActualHeight, 0, 1);
            WriteColor();
        }

        private void Area_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateVisuals();

        private void Area_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Area.CaptureMouse();
            Pick(e.GetPosition(Area));
        }

        private void Area_MouseMove(object sender, MouseEventArgs e)
        {
            if (Area.IsMouseCaptured) 
                Pick(e.GetPosition(Area));
        }

        private void Area_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => Area.ReleaseMouseCapture();

        private void HueSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (isUpdating) return;

            hue = e.NewValue;
            WriteColor();
        }

        private void AlphaSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (isUpdating) return;

            alpha = (byte)Math.Round(e.NewValue);
            WriteColor();
        }
    }
}
