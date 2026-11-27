
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Mindty.ViewModels;

public partial class FeedbackViewModel : ObservableObject
{
    public string[] TiposFeedback { get; } =
    {
        "Sugestão",
        "Problema",
        "Comentário"
    };

    [ObservableProperty]
    private int tipoSelecionado = -1;

    [ObservableProperty]
    private string mensagem = string.Empty;

    [RelayCommand]
    private async Task EnviarFeedbackAsync()
    {
        var pagina = Application.Current?
            .Windows
            .FirstOrDefault()?
            .Page;

        if (pagina == null)
            return;

        if (TipoSelecionado < 0 || TipoSelecionado >= TiposFeedback.Length)
        {
            await pagina.DisplayAlertAsync(
                "Feedback",
                "Selecione o tipo de feedback.",
                "OK");

            return;
        }

        if (string.IsNullOrWhiteSpace(Mensagem))
        {
            await pagina.DisplayAlertAsync(
                "Feedback",
                "Digite uma mensagem antes de enviar.",
                "OK");

            return;
        }

        try
        {
            await App.Api.EnviarFeedbackAsync(
                TipoSelecionado,
                Mensagem.Trim());

            await pagina.DisplayAlertAsync(
                "Feedback",
                "Feedback enviado com sucesso! Obrigado!",
                "OK");

            Mensagem = string.Empty;
            TipoSelecionado = -1;

            if (Shell.Current?.Navigation.ModalStack.Count > 0)
            {
                await Shell.Current.Navigation.PopModalAsync();
            }
        }
        catch (Exception ex)
        {
            await pagina.DisplayAlertAsync(
                "Erro",
                ex.Message,
                "OK");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current == null)
            return;

        if (Shell.Current.Navigation.ModalStack.Count > 0)
        {
            await Shell.Current.Navigation.PopModalAsync();
        }
    }
}
