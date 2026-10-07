using Microsoft.Maui.ApplicationModel;

namespace Mindity_front.Services;

public static class PermissoesService
{
    private static bool _verificadoNestaExecucao;

    public static async Task SolicitarPermissoesIniciaisAsync()
    {
        if (_verificadoNestaExecucao)
            return;

        _verificadoNestaExecucao = true;

        try
        {
            await SolicitarNotificacoesAsync();
            await SolicitarLocalizacaoAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao solicitar permissões: {ex}");
        }
    }

    private static async Task SolicitarNotificacoesAsync()
    {
#if ANDROID
        var status =
            await Permissions.CheckStatusAsync<
                Permissions.PostNotifications>();

        if (status != PermissionStatus.Granted)
        {
            await Permissions.RequestAsync<
                Permissions.PostNotifications>();
        }
#endif
    }

    private static async Task SolicitarLocalizacaoAsync()
    {
        var status =
            await Permissions.CheckStatusAsync<
                Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            await Permissions.RequestAsync<
                Permissions.LocationWhenInUse>();
        }
    }
}