using Chess.NET.Model;
using Chess.NET.Shared.Model;
using System.ComponentModel;
using System.Windows;

namespace Chess.NET.Controls.Dialogs
{
    /// <summary>
    /// Interaktionslogik für DrawOfferDialog.xaml
    /// </summary>
    public partial class DrawOfferDialog : Window
    {
        public bool IgnoreFutureOffers => CheckBoxIgnoreFutureOffers.IsChecked == true;

        public DrawOfferDialog(string player)
        {
            InitializeComponent();

            ImgKingWhite.Source = PieceType.King.ToBitmap(Color.White, Settings.Instance.Theme);
            ImgKingBlack.Source = PieceType.King.ToBitmap(Color.Black, Settings.Instance.Theme);

            TextPlayer.Text = player;
        }

        private void ButtonYes_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void ButtonNo_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
