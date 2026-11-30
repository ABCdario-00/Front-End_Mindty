using CommunityToolkit.Maui.Storage;
using Mindty.ViewModels;

namespace Mindty.Views;

public partial class EstatisticasPage : ContentPage
{
    private readonly EstatisticasViewModel _viewModel = new();
    private bool _preparando;
    private bool _abrindoConfiguracoes;

    public EstatisticasPage()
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
            if (_viewModel.AcompanhadoSelecionado != null)
                await _viewModel.CarregarEstatisticasAsync();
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
            await _viewModel.CarregarEstatisticasAsync();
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

    private async void BaixarRelatorio_Clicked(
    object? sender,
    EventArgs e)
    {
        if (_viewModel.IsCarregando ||
            !_viewModel.TemSelecao ||
            _viewModel.AcompanhadoSelecionado == null)
            return;

        try
        {
            var pdf = await App.Api.BaixarRelatorioEstatisticasAsync(
                _viewModel.AcompanhadoSelecionado.Id);

            using var arquivo = new MemoryStream(pdf);

            var resultado = await FileSaver.Default.SaveAsync(
                $"Relatorio_Mindty_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                arquivo);

            if (resultado.IsSuccessful)
            {
                await DisplayAlertAsync(
                    "Relatório",
                    "O relatório foi salvo com sucesso!",
                    "OK");
            }
            else if (resultado.Exception != null)
            {
                await DisplayAlertAsync(
                    "Erro",
                    resultado.Exception.Message,
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Erro ao gerar relatório",
                ex.Message,
                "OK");
        }
    }
}