using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class ContatosPage : ContentPage
{
    private readonly ContatosViewModel _viewModel;

    public ContatosPage()
    {
        InitializeComponent();

        _viewModel =
            new ContatosViewModel();

        BindingContext =
            _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CarregarAsync();
    }
}