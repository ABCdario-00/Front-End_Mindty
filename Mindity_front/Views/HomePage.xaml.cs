using Mindity_front.ViewModels;
using Microsoft.Maui.Devices;

namespace Mindity_front.Views;

public partial class HomePage : ContentPage
{
    private CancellationTokenSource? _sosHoldCts;
    private bool _sosDisparado;

    public HomePage()
    {
        InitializeComponent();
        BindingContext = new HomeViewModel();
    }

    private async void SOS_Pressed(
        object? sender,
        EventArgs e)
    {
        if (BindingContext is not HomeViewModel viewModel)
            return;

        if (viewModel.SosEmAndamento)
            return;

        _sosHoldCts?.Cancel();
        _sosHoldCts = new CancellationTokenSource();

        _sosDisparado = false;
        viewModel.TextoSOS = "Segure...";

        try
        {
            await Task.Delay(
                TimeSpan.FromSeconds(2),
                _sosHoldCts.Token);

            if (_sosHoldCts.IsCancellationRequested)
                return;

            _sosDisparado = true;

            try
            {
                Vibration.Default.Vibrate(
                    TimeSpan.FromMilliseconds(500));
            }
            catch
            {
                // Vibração não deve impedir o SOS.
            }

            await viewModel.AcionarSOSAsync();
        }
        catch (OperationCanceledException)
        {
            viewModel.TextoSOS = "! SOS";
        }
    }

    private void SOS_Released(
        object? sender,
        EventArgs e)
    {
        if (BindingContext is not HomeViewModel viewModel)
            return;

        if (!_sosDisparado)
        {
            _sosHoldCts?.Cancel();
            viewModel.TextoSOS = "! SOS";
        }

        _sosDisparado = false;
    }
}