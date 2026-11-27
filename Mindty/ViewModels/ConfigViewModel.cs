using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Mindty.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    [RelayCommand]
    private async Task AbrirContaAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.ContaPage());
    }

    [RelayCommand]
    private async Task AbrirVinculosAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.VinculosPage());
    }

    [RelayCommand]
    private async Task AbrirCaixaEntradaAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.NotificacoesPage());
    }

    [RelayCommand]
    private async Task AbrirFeedbackAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.FeedbackPage());
    }

    [RelayCommand]
    private async Task AbrirSobreAppAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.SobrePage());
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current == null)
            return;

        if (Shell.Current.Navigation
            .ModalStack.Count > 0)
        {
            await Shell.Current.Navigation
                .PopModalAsync();
        }
    }

    [RelayCommand]
    private async Task TestarPushAsync()
    {
        var pagina =
            Application.Current?
                .Windows
                .FirstOrDefault()?
                .Page;

        if (pagina == null)
            return;

        try
        {
            await App.Api.TestarPushAsync();

            await pagina.DisplayAlertAsync(
                "Firebase",
                "A API aceitou o envio. Veja se a notificação apareceu no celular.",
                "OK");
        }
        catch (Exception ex)
        {
            await pagina.DisplayAlertAsync(
                "Firebase",
                ex.Message,
                "OK");
        }
    }
}