using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class EstatisticasPage : ContentPage
{
    private readonly EstatisticasViewModel _viewModel;

    public EstatisticasPage()
    {
        InitializeComponent();

        _viewModel =
            new EstatisticasViewModel();

        BindingContext =
            _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CarregarAsync();
    }

    private async void AcompanhadoPicker_SelectedIndexChanged(
        object? sender,
        EventArgs e)
    {
        await _viewModel
            .CarregarEstatisticasAsync();
    }
}