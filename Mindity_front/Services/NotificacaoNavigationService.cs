using Mindity_front.Views;
using System.Diagnostics;

namespace Mindity_front.Services;

public static class NotificacaoNavigationService
{
    private static readonly Queue<(string Tipo, int? EmergenciaId)> Pendentes = new();
    private static bool _processando;
    private static AppShell? _shellPronto;

    public static void Receber(string? tipo, string? emergenciaId)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            return;

        int? id = int.TryParse(emergenciaId, out var valor) && valor > 0
            ? valor : null;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            Pendentes.Enqueue((tipo, id));
            await ProcessarPendentesAsync();
        });
    }

    public static Task PrepararAsync(AppShell shell)
    {
        _shellPronto = shell;
        return ProcessarPendentesAsync();
    }

    private static async Task ProcessarPendentesAsync()
    {
        if (_processando || _shellPronto == null ||
            Application.Current?.Windows.FirstOrDefault()?.Page != _shellPronto)
            return;

        _processando = true;
        try
        {
            while (Pendentes.Count > 0 &&
                Application.Current?.Windows.FirstOrDefault()?.Page == _shellPronto)
            {
                var destino = Pendentes.Dequeue();
                if (string.Equals(destino.Tipo, "emergencia",
                    StringComparison.OrdinalIgnoreCase) &&
                    destino.EmergenciaId is > 0)
                {
                    await AbrirEmergenciaAsync(destino.EmergenciaId.Value);
                }
                else if (string.Equals(destino.Tipo, "solicitacaoVinculo",
                    StringComparison.OrdinalIgnoreCase))
                {
                    await _shellPronto.Navigation.PushModalAsync(new VinculosPage());
                }
                else
                {
                    await _shellPronto.Navigation.PushModalAsync(new NotificacoesPage());
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erro ao abrir notificação: {ex}");
            if (_shellPronto != null)
            {
                await _shellPronto.DisplayAlertAsync("Notificação",
                    "Não foi possível abrir a notificação. Tente pela Caixa de entrada.",
                    "OK");
            }
        }
        finally
        {
            _processando = false;
        }
    }

    public static async Task AbrirEmergenciaAsync(int id)
    {
        if (id <= 0 || Shell.Current == null)
            return;

        var navigation = Shell.Current.Navigation;
        if (navigation.ModalStack.LastOrDefault() is EmergenciaPage atual &&
            atual.EmergenciaId == id)
            return;

        await navigation.PushModalAsync(new EmergenciaPage(id));
    }
}