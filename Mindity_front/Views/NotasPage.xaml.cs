using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class NotasPage : ContentPage
{
    private readonly NotasViewModel _viewModel = new();
    private bool _preparando;
    private bool _abrindoConfiguracoes;

    public NotasPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_preparando)
            return;

        _preparando = true;
        try
        {
            await _viewModel.CarregarAsync();
            await SosCircular.AtualizarEstadoAsync();
        }
        finally
        {
            _preparando = false;
        }
    }

    protected override void OnDisappearing()
    {
        SosCircular.CancelarGesto();
        base.OnDisappearing();
    }

    private async void AcompanhadoPicker_SelectedIndexChanged(
        object? sender, EventArgs e)
    {
        if (!_preparando && !_viewModel.IsCarregando)
            await _viewModel.CarregarNotasDoAcompanhadoAsync();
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