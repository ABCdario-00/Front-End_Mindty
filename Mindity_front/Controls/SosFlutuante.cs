using Mindity_front.ViewModels;
using Microsoft.Maui.Devices;
using System.ComponentModel;

namespace Mindity_front.Controls;

public sealed class SosFlutuante : ContentView
{
    private readonly HomeViewModel _viewModel = new();
    private readonly Button _botao;
    private CancellationTokenSource? _gesto;
    private Window? _janela;
    private bool _carregado;
    private bool _processando;

    public SosFlutuante()
    {
        WidthRequest = 72;
        HeightRequest = 72;

        _botao = new Button
        {
            Text = "SOS",
            FontFamily = "OpenSansSemibold",
            FontSize = 17,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#C34F50"),
            CornerRadius = 36,
            WidthRequest = 72,
            HeightRequest = 72,
            Padding = new Thickness(0),
            Shadow = new Shadow
            {
                Brush = new SolidColorBrush(Color.FromArgb("#774B49")),
                Offset = new Point(0, 4),
                Opacity = 0.18f,
                Radius = 8
            }
        };

        SemanticProperties.SetDescription(_botao, "SOS");
        SemanticProperties.SetHint(
            _botao, "Segure por dois segundos para pedir ajuda.");

        _botao.Pressed += AoPressionar;
        _botao.Released += AoSoltar;
        Content = _botao;

        Loaded += AoCarregar;
        Unloaded += AoDescarregar;
    }

    private async void AoCarregar(object? sender, EventArgs e)
    {
        if (_carregado)
            return;

        _carregado = true;
        _viewModel.PropertyChanged += AoMudarEstado;
        _janela = Window;

        if (_janela != null)
        {
            _janela.Stopped += AoPararJanela;
            _janela.Resumed += AoRetomarJanela;
        }

        AtualizarVisual();
        await _viewModel.CarregarEstadoSOSAsync();
    }

    private void AoDescarregar(object? sender, EventArgs e)
    {
        _carregado = false;
        CancelarGesto();
        _viewModel.PropertyChanged -= AoMudarEstado;

        if (_janela != null)
        {
            _janela.Stopped -= AoPararJanela;
            _janela.Resumed -= AoRetomarJanela;
            _janela = null;
        }
    }

    public async Task AtualizarEstadoAsync()
    {
        await _viewModel.CarregarEstadoSOSAsync();
        AtualizarVisual();
    }

    public void CancelarGesto()
    {
        var cts = _gesto;
        _gesto = null;
        cts?.Cancel();
        AtualizarVisual();
    }

    private async void AoPressionar(object? sender, EventArgs e)
    {
        if (_processando || _viewModel.SosEmAndamento)
            return;

        CancelarGesto();
        var cts = new CancellationTokenSource();
        _gesto = cts;
        _botao.Text = "…";

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cts.Token);
            cts.Token.ThrowIfCancellationRequested();
            if (!_carregado)
                return;

            if (ReferenceEquals(_gesto, cts))
                _gesto = null;

            _processando = true;
            AtualizarVisual();

            // Confere o estado novamente antes de decidir acionar ou encerrar.
            await _viewModel.CarregarEstadoSOSAsync();
            cts.Token.ThrowIfCancellationRequested();
            if (!_carregado)
                return;

            try
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(300));
            }
            catch
            {
                // A ausência de vibração não impede o SOS.
            }

            await _viewModel.ProcessarSOSAsync();
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (pagina != null)
                await pagina.DisplayAlertAsync("SOS", ex.Message, "OK");
        }
        finally
        {
            if (ReferenceEquals(_gesto, cts))
                _gesto = null;
            cts.Dispose();
            _processando = false;
            AtualizarVisual();
        }
    }

    private void AoSoltar(object? sender, EventArgs e)
    {
        CancelarGesto();
    }

    private void AoMudarEstado(object? sender, PropertyChangedEventArgs e)
    {
        AtualizarVisual();
    }

    private void AtualizarVisual()
    {
        var ocupado = _processando || _viewModel.SosEmAndamento;
        _botao.IsEnabled = !ocupado;
        _botao.Text = ocupado || _gesto != null
            ? "…"
            : _viewModel.TemEmergenciaAtiva ? "ATIVO" : "SOS";
        _botao.BackgroundColor = Color.FromArgb(
            _viewModel.TemEmergenciaAtiva ? "#963F45" : "#C34F50");

        SemanticProperties.SetHint(_botao,
            _viewModel.TemEmergenciaAtiva
                ? "Emergência ativa. Segure por dois segundos para encerrar."
                : "Segure por dois segundos para pedir ajuda.");
    }

    private void AoPararJanela(object? sender, EventArgs e)
    {
        CancelarGesto();
    }

    private async void AoRetomarJanela(object? sender, EventArgs e)
    {
        if (_carregado)
            await AtualizarEstadoAsync();
    }
}