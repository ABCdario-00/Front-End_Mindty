using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class ContatosPage : ContentPage
{
    private readonly ContatosViewModel _viewModel = new();
    private bool _abrindoConfiguracoes;

    public ContatosPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarAsync();
        await SosCircular.AtualizarEstadoAsync();
    }

    protected override void OnDisappearing()
    {
        SosCircular.CancelarGesto();
        base.OnDisappearing();
    }

    private async void Configuracoes_Clicked(object? sender, EventArgs e)
    {
        if (_abrindoConfiguracoes || Shell.Current == null)
            return;

        _abrindoConfiguracoes = true;
        try
        {
            await Shell.Current.Navigation.PushModalAsync(new ConfigPage());
        }
        finally
        {
            _abrindoConfiguracoes = false;
        }
    }

}