using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class NotasPage : ContentPage
{
    private readonly NotasViewModel _viewModel;

    public NotasPage()
    {
        InitializeComponent();

        _viewModel = new NotasViewModel();

        BindingContext = _viewModel;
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
            .CarregarNotasDoAcompanhadoAsync();
    }
}