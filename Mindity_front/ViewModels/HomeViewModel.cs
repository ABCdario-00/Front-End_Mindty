using CommunityToolkit.Mvvm.ComponentModel;
using Mindity_front.Models;
using Mindity_front.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using System.Diagnostics;

namespace Mindity_front.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    [ObservableProperty]
    private string textoSOS = "! SOS";

    [ObservableProperty]
    private bool sosEmAndamento;

    [ObservableProperty]
    private bool temEmergenciaAtiva;

    private int? _emergenciaAtivaId;
    private bool _confirmandoEncerramento;

    public async Task CarregarEstadoSOSAsync()
    {
        if (SosEmAndamento || ConexaoApiHandler.SemRede)
            return;

        try
        {
            var emergencia = await App.Api.GetMinhaEmergenciaAtivaAsync();

            if (emergencia != null && emergencia.Ativa)
            {
                _emergenciaAtivaId = emergencia.Id;
                TemEmergenciaAtiva = true;
            }
            else
            {
                _emergenciaAtivaId = null;
                TemEmergenciaAtiva = false;
            }
        }
        catch (Exception ex)
        {
            // Uma consulta que falhou não prova que o SOS foi encerrado.
            Debug.WriteLine($"Erro ao verificar SOS ativo: {ex.Message}");
        }
        finally
        {
            RestaurarTextoSOS();
        }
    }

    public void MostrarTextoSegurando()
    {
        if (SosEmAndamento)
            return;

        TextoSOS = TemEmergenciaAtiva ? "Encerrar..." : "Segure...";
    }

    public void RestaurarTextoSOS()
    {
        if (SosEmAndamento)
            return;

        TextoSOS = TemEmergenciaAtiva ? "SOS ATIVO" : "! SOS";
    }

    public async Task ProcessarSOSAsync()
    {
        if (SosEmAndamento || _confirmandoEncerramento)
            return;

        if (TemEmergenciaAtiva)
            await EncerrarSOSAsync();
        else
            await AcionarSOSAsync();
    }

    public async Task AcionarSOSAsync()
    {
        if (SosEmAndamento || TemEmergenciaAtiva)
            return;

        SosEmAndamento = true;
        TextoSOS = "Enviando...";

        try
        {
            ConexaoApiHandler.VerificarRede();

            decimal? latitude = null;
            decimal? longitude = null;

            try
            {
                var permissao = await Permissions
                    .CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (permissao != PermissionStatus.Granted)
                {
                    permissao = await Permissions
                        .RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (permissao == PermissionStatus.Granted)
                {
                    var requisicao = new GeolocationRequest(
                        GeolocationAccuracy.High, TimeSpan.FromSeconds(10));

                    var localizacao = await Geolocation.Default
                        .GetLocationAsync(requisicao);

                    if (localizacao != null)
                    {
                        latitude = (decimal)localizacao.Latitude;
                        longitude = (decimal)localizacao.Longitude;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Não foi possível obter localização: {ex.Message}");
            }

            var emergencia = await App.Api.AcionarEmergenciaAsync(
                new AcionarEmergenciaRequest
                {
                    Latitude = latitude,
                    Longitude = longitude
                });

            if (emergencia == null || emergencia.Id <= 0)
            {
                throw new InvalidOperationException(
                    "Não foi possível confirmar o identificador do SOS. " +
                    "Confira o estado da emergência antes de tentar novamente.");
            }

            _emergenciaAtivaId = emergencia.Id;
            TemEmergenciaAtiva = true;

            var mensagem = latitude.HasValue
                ? "O servidor confirmou seu pedido de ajuda com a localização."
                : "O servidor confirmou seu pedido de ajuda, sem localização.";

            await MostrarMensagemAsync("SOS enviado", mensagem);
        }
        catch (ConexaoIndisponivelException ex)
        {
            await MostrarMensagemAsync("SOS sem confirmação", ex.Message);
        }
        catch (Exception ex)
        {
            await MostrarMensagemAsync(
                "Não foi possível confirmar o SOS", ex.Message);
        }
        finally
        {
            SosEmAndamento = false;
            RestaurarTextoSOS();
        }
    }

    public async Task EncerrarSOSAsync()
    {
        if (SosEmAndamento || _confirmandoEncerramento)
            return;

        _confirmandoEncerramento = true;
        try
        {
            ConexaoApiHandler.VerificarRede();

            if (!TemEmergenciaAtiva || !_emergenciaAtivaId.HasValue)
            {
                await CarregarEstadoSOSAsync();

                if (!TemEmergenciaAtiva || !_emergenciaAtivaId.HasValue)
                    return;
            }

            var pagina = ObterPaginaAtual();
            if (pagina == null)
                return;

            var confirmar = await pagina.DisplayAlertAsync(
                "Finalizar emergência",
                "Deseja encerrar o SOS ativo?",
                "Finalizar", "Cancelar");

            if (!confirmar)
                return;

            SosEmAndamento = true;
            TextoSOS = "Encerrando...";

            await App.Api.EncerrarEmergenciaAsync(_emergenciaAtivaId.Value);

            _emergenciaAtivaId = null;
            TemEmergenciaAtiva = false;

            await MostrarMensagemAsync(
                "Emergência finalizada", "O SOS foi encerrado.");
        }
        catch (Exception ex)
        {
            await MostrarMensagemAsync(
                "Não foi possível confirmar o encerramento", ex.Message);
        }
        finally
        {
            _confirmandoEncerramento = false;
            SosEmAndamento = false;
            RestaurarTextoSOS();
        }
    }

    private static Page? ObterPaginaAtual()
    {
        var raiz = Application.Current?.Windows.FirstOrDefault()?.Page;
        return raiz?.Navigation.ModalStack.LastOrDefault() ?? raiz;
    }

    private static async Task MostrarMensagemAsync(
        string titulo, string mensagem)
    {
        try
        {
            var pagina = ObterPaginaAtual();
            if (pagina != null)
                await pagina.DisplayAlertAsync(titulo, mensagem, "OK");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/AlertaSOS] {ex.Message}");
        }
    }
}