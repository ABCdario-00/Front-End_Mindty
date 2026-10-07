using System.Diagnostics;
using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class NotificacoesPage : ContentPage
{
    private readonly NotificacoesViewModel _viewModel;

    public NotificacoesPage()
    {
        InitializeComponent();

        _viewModel = new NotificacoesViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.CarregarAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[Mindity/NotificacoesPage] {ex}");
        }
    }
}