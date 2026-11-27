using Mindty.ViewModels;

namespace Mindty.Views;

public partial class VinculosPage : ContentPage
{
    private readonly VinculosViewModel _viewModel;

    public VinculosPage()
    {
        InitializeComponent();

        _viewModel = new VinculosViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CarregarAsync();
    }
}