using Mindty.Models;
using Mindty.Services;

namespace Mindty.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    private async void Entrar_Clicked(
        object sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(SenhaEntry.Text))
        {
            await DisplayAlertAsync(
                "Login",
                "Informe e-mail e senha.",
                "OK");

            return;
        }

        EntrarButton.IsEnabled = false;

        try
        {
            await _apiService.LoginAsync(
                new LoginRequest
                {
                    Email = EmailEntry.Text.Trim(),
                    Senha = SenhaEntry.Text
                });

            SenhaEntry.Text = string.Empty;

            var window =
                Application.Current?.Windows.FirstOrDefault();

            if (window != null)
                window.Page = new AppShell();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Conexão",
                $"Não foi possível conectar à API.\n\n{ex.Message}",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Login",
                ex.Message,
                "OK");
        }
        finally
        {
            EntrarButton.IsEnabled = true;
        }
    }

    private void AlternarSenha_Clicked(
        object sender,
        EventArgs e)
    {
        SenhaEntry.IsPassword =
            !SenhaEntry.IsPassword;
    }

    private async void CriarConta_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void EsqueciSenha_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Navigation.PushAsync(new RecuperarSenhaPage(_apiService));
    }
}