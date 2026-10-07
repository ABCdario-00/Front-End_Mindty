using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using System.Diagnostics;
using System.Globalization;

namespace Mindity_front.ViewModels;

public partial class EmergenciaViewModel : BaseViewModel
{
    [ObservableProperty]
    private int emergenciaId;
    [ObservableProperty]
    private string nomeUsuario = "Carregando...";
    [ObservableProperty]
    private string status = "";
    [ObservableProperty]
    private string horario = "";
    [ObservableProperty]
    private string localizacao = "Localização não disponível.";
    [ObservableProperty]
    private string ultimaAtualizacao = "";
    [ObservableProperty]
    private bool temLocalizacao;
    [ObservableProperty]
    private bool emergenciaAtiva;
    [ObservableProperty]
    private bool isCarregando;
    [ObservableProperty]
    private string mensagemAtualizacao = "";

    private decimal? _latitude;
    private decimal? _longitude;
    private CancellationTokenSource? _monitoramento;
    private readonly SemaphoreSlim _consulta = new(1, 1);

    public void IniciarMonitoramento(int id)
    {
        if (_monitoramento != null)
            return;

        EmergenciaId = id;
        var cts = new CancellationTokenSource();
        _monitoramento = cts;
        _ = MonitorarAsync(id, cts);
    }

    public void PararMonitoramento()
    {
        var cts = _monitoramento;
        _monitoramento = null;
        cts?.Cancel();
    }

    private async Task MonitorarAsync(int id, CancellationTokenSource cts)
    {
        try
        {
            while (!cts.IsCancellationRequested)
            {
                var carregou = await CarregarAsync(id, cts.Token);
                if (carregou && !EmergenciaAtiva)
                    break;

                await Task.Delay(TimeSpan.FromSeconds(15), cts.Token);
            }

            // Mantém o token disponível para o botão de atualização manual
            // até a tela sair ou o aplicativo ir para segundo plano.
            await Task.Delay(Timeout.Infinite, cts.Token);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erro no monitoramento da emergência: {ex}");
        }
        finally
        {
            if (ReferenceEquals(_monitoramento, cts))
                _monitoramento = null;
            cts.Dispose();
        }
    }

    public async Task<bool> CarregarAsync(
        int id, CancellationToken cancellationToken = default)
    {
        await _consulta.WaitAsync(cancellationToken);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            IsCarregando = true;

            var emergencia = await App.Api.GetEmergenciaAsync(id);

            // Uma consulta já enviada pode terminar depois de sair da tela.
            // Nesse caso, não aplicamos sua resposta.
            cancellationToken.ThrowIfCancellationRequested();
            if (emergencia == null)
            {
                MensagemAtualizacao = "Emergência não encontrada.";
                return false;
            }

            EmergenciaId = id;
            NomeUsuario = emergencia.Usuario?.Nome ?? "Usuário";
            EmergenciaAtiva = emergencia.Ativa;
            Status = emergencia.Ativa
                ? "Emergência ativa"
                : "Emergência encerrada";
            Horario = emergencia.DataAcionamento.ToLocalTime()
                .ToString("dd/MM/yyyy 'às' HH:mm");

            _latitude = emergencia.LatitudeAtual;
            _longitude = emergencia.LongitudeAtual;
            TemLocalizacao = _latitude.HasValue && _longitude.HasValue;

            if (_latitude is decimal latitude && _longitude is decimal longitude)
            {
                Localizacao =
                    latitude.ToString("0.000000", CultureInfo.InvariantCulture) +
                    ", " +
                    longitude.ToString("0.000000", CultureInfo.InvariantCulture);
            }
            else
            {
                Localizacao = "Localização não disponível.";
            }

            UltimaAtualizacao = emergencia.DataUltimaLocalizacao.HasValue
                ? "Localização recebida em: " +
                    emergencia.DataUltimaLocalizacao.Value.ToLocalTime()
                        .ToString("dd/MM/yyyy HH:mm:ss")
                : "";

            MensagemAtualizacao =
                $"Dados consultados às {DateTime.Now:HH:mm:ss}.";
            return true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Debug.WriteLine($"Erro ao carregar emergência: {ex}");
            MensagemAtualizacao =
                "Não foi possível atualizar. Os dados podem estar desatualizados. " +
                "Tentaremos novamente; você também pode tocar em ↻.";
            return false;
        }
        finally
        {
            IsCarregando = false;
            _consulta.Release();
        }
    }

    [RelayCommand]
    private async Task AtualizarAsync()
    {
        var cts = _monitoramento;
        if (EmergenciaId <= 0 || IsCarregando || cts == null)
            return;

        try
        {
            await CarregarAsync(EmergenciaId, cts.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    [RelayCommand]
    private async Task AbrirMapsAsync()
    {
        if (!_latitude.HasValue || !_longitude.HasValue)
        {
            await MostrarErroAsync("Não há localização disponível.");
            return;
        }

        try
        {
            var latitude = _latitude.Value.ToString(CultureInfo.InvariantCulture);
            var longitude = _longitude.Value.ToString(CultureInfo.InvariantCulture);
            var url =
                $"https://www.google.com/maps/search/?api=1&query={latitude},{longitude}";
            await Launcher.Default.OpenAsync(url);
        }
        catch (Exception ex)
        {
            await MostrarErroAsync($"Não foi possível abrir o mapa: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current?.Navigation is not { } navigation)
            return;

        if (navigation.ModalStack.LastOrDefault() is Views.EmergenciaPage)
            await navigation.PopModalAsync();
        else
            await navigation.PopAsync();
    }

    private static async Task MostrarErroAsync(string mensagem)
    {
        var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (pagina != null)
            await pagina.DisplayAlertAsync("Emergência", mensagem, "OK");
    }
}