using Microsoft.Maui.ApplicationModel.Communication;

namespace Mindity_front.Views;

public partial class FeedbackPage : ContentPage
{
    public FeedbackPage()
    {
        InitializeComponent();
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void Enviar_Clicked(object sender, EventArgs e)
    {
        var mensagem = new EmailMessage
        {
            Subject = "Feedback - Mindity",
            Body = FeedbackEditor.Text ?? string.Empty,
            To = new List<string>
            {
                "SEU_EMAIL_AQUI"
            }
        };

        await Email.Default.ComposeAsync(mensagem);
    }
}