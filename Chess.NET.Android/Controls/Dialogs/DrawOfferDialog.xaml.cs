using Chess.NET.Shared.Model;
using Color = Chess.NET.Shared.Model.Color;

namespace Chess.NET.Android.Controls.Dialogs;

public partial class DrawOfferDialog : ContentPage
{
    private readonly TaskCompletionSource<bool> _result = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _isClosing;

    public DrawOfferDialog(string playerName)
    {
        InitializeComponent();

        ImgKingWhite.Source = Helper.GetImage(Settings.Instance.Theme, PieceType.King, Color.White);
        ImgKingBlack.Source = Helper.GetImage(Settings.Instance.Theme, PieceType.King, Color.Black);
        TextPlayer.Text = playerName;
    }

    public Task<bool> WaitForResultAsync() => _result.Task;

    public bool IgnoreFutureOffers => CheckBoxIgnoreFutureOffers.IsChecked;

    private void IgnoreFutureOffersLabel_Tapped(object? sender, TappedEventArgs e)
    {
        CheckBoxIgnoreFutureOffers.IsChecked = !CheckBoxIgnoreFutureOffers.IsChecked;
    }

    protected override bool OnBackButtonPressed()
    {
        _ = CompleteAsync(false);
        return true;
    }

    private async void ButtonAccept_Clicked(object sender, EventArgs e)
    {
        await CompleteAsync(true);
    }

    private async void ButtonDecline_Clicked(object sender, EventArgs e)
    {
        await CompleteAsync(false);
    }

    private async void DialogHeader_CloseRequested(object sender, EventArgs e)
    {
        await CompleteAsync(false);
    }

    private async Task CompleteAsync(bool accepted)
    {
        if (Interlocked.Exchange(ref _isClosing, 1) != 0)
            return;

        await Navigation.PopModalAsync();
        _result.TrySetResult(accepted);
    }
}
