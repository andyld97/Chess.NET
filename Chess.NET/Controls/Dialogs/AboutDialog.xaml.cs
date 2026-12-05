using System.Reflection;
using System.Windows;
using System.Windows.Documents;

namespace Chess.NET.Controls.Dialogs
{
    /// <summary>
    /// Interaktionslogik für AboutDialog.xaml
    /// </summary>
    public partial class AboutDialog : Window
    {
        public AboutDialog()
        {
            InitializeComponent();
            TextService.Text = $"Powered by {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}";
            TextCopyright.Text = typeof(AboutDialog).Assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;
            TextVersion.Text = $"Version {typeof(AboutDialog).Assembly.GetName().Version!.ToString(3)}";
        }

        private void LnkHomepage_Click(object sender, RoutedEventArgs e)
        {
            Helper.OpenHyperlink(LnkHomepage.NavigateUri.ToString());
        }

        private void LnkLisydra_Click(object sender, RoutedEventArgs e)
        {
            Helper.OpenHyperlink(LnkLisydra.NavigateUri.ToString());
        }

        private void LnkGitHub_Click(object sender, RoutedEventArgs e)
        {
            Helper.OpenHyperlink(LnkGitHub.NavigateUri.ToString());
        }

        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            Helper.OpenHyperlink((sender as Hyperlink).NavigateUri.ToString());
        }
    }
}
