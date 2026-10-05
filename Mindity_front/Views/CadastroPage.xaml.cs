using Mindity_front.Models;
using Mindity_front.Services;

namespace Mindity_front.Views;

public partial class CadastroPage : ContentPage
{
    private readonly ApiService _apiService;

    public CadastroPage(ApiService apiService)
    {
        InitializeComponent();

        _apiService = apiService;

        GeneroPicker.ItemsSource = new[]
        {
            "Masculino",
            "Feminino",
            "Outro"
        };
    }

    private async void Cadastrar_Clicked(
        object sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NomeEntry.Text))
        {
            await DisplayAlertAsync(
                "Cadastro",
                "Informe seu nome.",
                "OK");

            return;
        }

        if (GeneroPicker.SelectedItem is not string genero)
        {
            await DisplayAlertAsync(
                "Cadastro",
                "Selecione uma opção.",
                "OK");

            return;
        }

        CadastrarButton.IsEnabled = false;

        try
        {
            await _apiService.CadastroAsync(
                new CadastroRequest
                {
                    Nome = NomeEntry.Text.Trim(),
                    Genero = genero
                });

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
                "Cadastro",
                ex.Message,
                "OK");
        }
        finally
        {
            CadastrarButton.IsEnabled = true;
        }
    }

    private async void Login_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new LoginPage(_apiService));
    }
}