using Mindty.ViewModels;

namespace Mindty.Views;

public partial class RespirarPage : ContentPage
{
    public RespirarPage()
    {
        InitializeComponent();
        BindingContext = new RespirarViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await SosCircular.AtualizarEstadoAsync();
    }

    protected override void OnDisappearing()
    {
        SosCircular.CancelarGesto();
        base.OnDisappearing();
    }
}