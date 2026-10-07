using Mindity_front.ViewModels;
using Microsoft.Maui.Devices;
using System.Diagnostics;

namespace Mindity_front.Views;

public partial class HomePage : ContentPage
{
    private CancellationTokenSource? _sosHoldCts;
    private Window? _janela;
    private bool _visivel;
    private bool _navegando;
    private int _versaoCarregamento;

    public HomePage()
    {
        InitializeComponent();
        BindingContext = new HomeViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _visivel = true;
        ConectarJanela();

        var versao = ++_versaoCarregamento;
        await Task.WhenAll(
            CarregarNomeAsync(versao),
            CarregarSOSAsync());
    }

    protected override void OnDisappearing()
    {
        _visivel = false;
        _versaoCarregamento++;
        CancelarGestoSOS();
        DesconectarJanela();
        base.OnDisappearing();
    }

    private async Task CarregarNomeAsync(int versao)
    {
        SaudacaoLabel.Text = "Olá.";
        try
        {
            var usuario = await App.Api.GetUsuarioAtualAsync();
            if (!_visivel || versao != _versaoCarregamento)
                return;

            var nome = usuario?.Nome?.Trim();
            if (!string.IsNullOrWhiteSpace(nome))
            {
                var primeiroNome = nome.Split(
                    ' ', StringSplitOptions.RemoveEmptyEntries)[0];
                SaudacaoLabel.Text = $"Olá, {primeiroNome}.";
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Não foi possível carregar o nome: {ex.Message}");
        }
    }

    private async Task CarregarSOSAsync()
    {
        if (BindingContext is HomeViewModel viewModel)
            await viewModel.CarregarEstadoSOSAsync();
    }

    private async void Respirar_Tapped(object? sender, TappedEventArgs e)
    {
        await AbrirAbaAsync("//principal/respirar/RespirarPage");
    }

    private async void Contatos_Tapped(object? sender, TappedEventArgs e)
    {
        await AbrirAbaAsync("//principal/contatos/ContatosPage");
    }

    private async void Notas_Tapped(object? sender, TappedEventArgs e)
    {
        await AbrirAbaAsync("//principal/notas/NotasPage");
    }

    private async Task AbrirAbaAsync(string rota)
    {
        if (_navegando || Shell.Current == null)
            return;

        _navegando = true;
        try
        {
            await Shell.Current.GoToAsync(rota);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Navegação", $"Não foi possível abrir a tela: {ex.Message}", "OK");
        }
        finally
        {
            _navegando = false;
        }
    }

    private async void SOS_Pressed(object? sender, EventArgs e)
    {
        if (BindingContext is not HomeViewModel viewModel ||
            viewModel.SosEmAndamento)
            return;

        CancelarGestoSOS();
        var cts = new CancellationTokenSource();
        _sosHoldCts = cts;
        viewModel.MostrarTextoSegurando();

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cts.Token);
            cts.Token.ThrowIfCancellationRequested();
            if (!_visivel)
                return;

            // O gesto foi concluído; soltar o botão não cancela a operação.
            if (ReferenceEquals(_sosHoldCts, cts))
                _sosHoldCts = null;

            try
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(300));
            }
            catch
            {
                // A ausência de vibração não impede o SOS.
            }

            await viewModel.ProcessarSOSAsync();
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("SOS", ex.Message, "OK");
        }
        finally
        {
            if (ReferenceEquals(_sosHoldCts, cts))
                _sosHoldCts = null;
            cts.Dispose();

            if (_sosHoldCts == null)
                viewModel.RestaurarTextoSOS();
        }
    }

    private void SOS_Released(object? sender, EventArgs e)
    {
        CancelarGestoSOS();
    }

    private void CancelarGestoSOS()
    {
        var cts = _sosHoldCts;
        _sosHoldCts = null;
        cts?.Cancel();

        if (BindingContext is HomeViewModel viewModel)
            viewModel.RestaurarTextoSOS();
    }

    private async void VerEmergencia_Clicked(object? sender, EventArgs e)
    {
        if (_navegando)
            return;

        _navegando = true;
        try
        {
            var emergencia = await App.Api.GetMinhaEmergenciaAtivaAsync();
            if (emergencia == null)
            {
                await CarregarSOSAsync();
                await DisplayAlertAsync(
                    "Emergência", "Você não possui uma emergência ativa.", "OK");
                return;
            }

            await Services.NotificacaoNavigationService
                .AbrirEmergenciaAsync(emergencia.Id);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Emergência", ex.Message, "OK");
        }
        finally
        {
            _navegando = false;
        }
    }

    private void ConectarJanela()
    {
        DesconectarJanela();
        _janela = Window ?? Application.Current?.Windows.FirstOrDefault();
        if (_janela == null)
            return;

        _janela.Stopped += Janela_Stopped;
        _janela.Resumed += Janela_Resumed;
    }

    private void DesconectarJanela()
    {
        if (_janela == null)
            return;

        _janela.Stopped -= Janela_Stopped;
        _janela.Resumed -= Janela_Resumed;
        _janela = null;
    }

    private void Janela_Stopped(object? sender, EventArgs e)
    {
        CancelarGestoSOS();
    }

    private async void Janela_Resumed(object? sender, EventArgs e)
    {
        if (_visivel)
            await CarregarSOSAsync();
    }
}