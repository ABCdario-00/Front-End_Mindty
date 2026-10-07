using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using System.Diagnostics;

namespace Mindity_front.Services;

public sealed class EmergenciaLocalizacaoService
{
    private readonly ApiService _api;
    private readonly SemaphoreSlim _execucao = new(1, 1);
    private CancellationTokenSource? _monitoramento;
    private bool _emPrimeiroPlano;

    public EmergenciaLocalizacaoService(ApiService api)
    {
        _api = api;
    }

    public void Iniciar()
    {
        _emPrimeiroPlano = true;
        IniciarCiclo();
    }

    public void Parar()
    {
        _emPrimeiroPlano = false;
        CancelarCiclo();
    }

    public void Reavaliar()
    {
        CancelarCiclo();
        if (_emPrimeiroPlano)
            IniciarCiclo();
    }

    private void IniciarCiclo()
    {
        if (_monitoramento != null)
            return;

        var cts = new CancellationTokenSource();
        _monitoramento = cts;
        _ = MonitorarAsync(cts);
    }

    private void CancelarCiclo()
    {
        var cts = _monitoramento;
        _monitoramento = null;
        cts?.Cancel();
    }

    private async Task MonitorarAsync(CancellationTokenSource cts)
    {
        var falhasIniciais = 0;
        var encontrouEmergencia = false;

        try
        {
            while (!cts.IsCancellationRequested)
            {
                try
                {
                    var ativa = await AtualizarUmaVezAsync(cts.Token);

                    // Sem emergência: termina o ciclo, sem consultar a cada 15s.
                    if (!ativa)
                        return;

                    encontrouEmergencia = true;
                    falhasIniciais = 0;
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Monitoramento SOS: {ex.Message}");

                    // Não insiste indefinidamente ao abrir o app sem conexão.
                    if (!encontrouEmergencia && ++falhasIniciais >= 3)
                        return;
                }

                await Task.Delay(TimeSpan.FromSeconds(15), cts.Token);
            }
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(_monitoramento, cts))
                _monitoramento = null;
            cts.Dispose();
        }
    }

    private async Task<bool> AtualizarUmaVezAsync(CancellationToken token)
    {
        await _execucao.WaitAsync(token);
        try
        {
            token.ThrowIfCancellationRequested();
            if (!await _api.TemSessaoAsync())
                return false;

            token.ThrowIfCancellationRequested();
            var emergencia = await _api.GetMinhaEmergenciaAtivaAsync();
            token.ThrowIfCancellationRequested();

            if (emergencia == null || !emergencia.Ativa)
                return false;

            try
            {
                var permissao =
                    await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                token.ThrowIfCancellationRequested();

                if (permissao != PermissionStatus.Granted)
                    return true;

                var requisicao = new GeolocationRequest(
                    GeolocationAccuracy.High, TimeSpan.FromSeconds(10));

                var localizacao = await Geolocation.Default
                    .GetLocationAsync(requisicao, token);
                token.ThrowIfCancellationRequested();

                if (localizacao == null ||
                    DateTimeOffset.UtcNow - localizacao.Timestamp >
                        TimeSpan.FromMinutes(1))
                    return true;

                await _api.AtualizarLocalizacaoEmergenciaAsync(
                    emergencia.Id,
                    (decimal)localizacao.Latitude,
                    (decimal)localizacao.Longitude);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                // O SOS existe mesmo quando não conseguimos obter/enviar GPS.
                Debug.WriteLine($"Localização SOS: {ex.Message}");
            }

            return true;
        }
        finally
        {
            _execucao.Release();
        }
    }
}