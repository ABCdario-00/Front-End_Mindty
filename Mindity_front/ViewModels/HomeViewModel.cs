using CommunityToolkit.Mvvm.ComponentModel;
using Mindity_front.Models;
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

    public async Task AcionarSOSAsync()
    {
        if (SosEmAndamento)
            return;

        SosEmAndamento = true;
        TextoSOS = "Enviando...";

        decimal? latitude = null;
        decimal? longitude = null;

        try
        {
            // Tenta obter a localização.
            // Se falhar, o SOS continua normalmente.
            try
            {
                var permissao =
                    await Permissions
                        .CheckStatusAsync<
                            Permissions.LocationWhenInUse>();

                if (permissao !=
                    PermissionStatus.Granted)
                {
                    permissao =
                        await Permissions
                            .RequestAsync<
                                Permissions.LocationWhenInUse>();
                }

                if (permissao ==
                    PermissionStatus.Granted)
                {
                    var requisicao =
                        new GeolocationRequest(
                            GeolocationAccuracy.High,
                            TimeSpan.FromSeconds(10));

                    var localizacao =
                        await Geolocation.Default
                            .GetLocationAsync(
                                requisicao);

                    if (localizacao != null)
                    {
                        latitude =
                            (decimal)localizacao.Latitude;

                        longitude =
                            (decimal)localizacao.Longitude;

                        Debug.WriteLine(
                            $"SOS localização: {latitude}, {longitude}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Não foi possível obter localização: {ex.Message}");
            }

            await App.Api
                .AcionarEmergenciaAsync(
                    new AcionarEmergenciaRequest
                    {
                        Latitude = latitude,
                        Longitude = longitude
                    });

            var pagina =
                Application.Current?
                    .Windows
                    .FirstOrDefault()?
                    .Page;

            if (pagina != null)
            {
                var mensagem =
                    latitude.HasValue
                        ? "Seu contato de emergência foi avisado e sua localização foi enviada."
                        : "Seu contato de emergência foi avisado. Não foi possível incluir sua localização.";

                await pagina.DisplayAlertAsync(
                    "SOS enviado",
                    mensagem,
                    "OK");
            }
        }
        catch (Exception ex)
        {
            var pagina =
                Application.Current?
                    .Windows
                    .FirstOrDefault()?
                    .Page;

            if (pagina != null)
            {
                await pagina.DisplayAlertAsync(
                    "Não foi possível enviar o SOS",
                    ex.Message,
                    "OK");
            }
        }
        finally
        {
            SosEmAndamento = false;
            TextoSOS = "! SOS";
        }
    }
}