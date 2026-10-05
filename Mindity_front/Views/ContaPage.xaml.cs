using Mindity_front.Models;

namespace Mindity_front.Views;

public partial class ContaPage : ContentPage
{
    public ContaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarDadosAsync();
    }

    private async Task CarregarDadosAsync()
    {
        try
        {
            var usuario = await App.Api.GetUsuarioAtualAsync();

            if (usuario != null)
            {
                NomeLabel.Text = usuario.Nome;
                CodigoLabel.Text =
                    $"Código: {usuario.CodCompartilhamento}";

                if (usuario.EmailVinculado)
                {
                    EmailStatusLabel.Text = "E-mail vinculado";
                    EmailLabel.Text = usuario.Email;
                    EmailLabel.IsVisible = true;

                    VincularEmailLayout.IsVisible = false;
                    GerenciarEmailLayout.IsVisible = true;
                }
                else
                {
                    EmailStatusLabel.Text =
                        "Nenhum e-mail vinculado";

                    EmailLabel.Text = string.Empty;
                    EmailLabel.IsVisible = false;

                    VincularEmailLayout.IsVisible = true;
                    GerenciarEmailLayout.IsVisible = false;
                }
            }

            var permissoes =
                await App.Api.GetPermissoesEstatisticasAsync();

            if (permissoes != null)
            {
                RespiracaoSwitch.IsToggled =
                    permissoes.PermitirEstatisticaRespiracao;

                BotaoSwitch.IsToggled =
                    permissoes.PermitirEstatisticaBotao;

                NotasSwitch.IsToggled =
                    permissoes.PermitirEstatisticaNotas;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Conta",
                ex.Message,
                "OK");
        }
    }

    private async void VincularEmail_Clicked(
        object sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(SenhaEntry.Text) ||
            string.IsNullOrWhiteSpace(ConfirmarSenhaEntry.Text))
        {
            await DisplayAlertAsync(
                "Conta",
                "Preencha todos os campos.",
                "OK");

            return;
        }

        if (SenhaEntry.Text != ConfirmarSenhaEntry.Text)
        {
            await DisplayAlertAsync(
                "Conta",
                "As senhas não coincidem.",
                "OK");

            return;
        }

        try
        {
            await App.Api.VincularEmailAsync(
                new VincularEmailRequest
                {
                    Email = EmailEntry.Text.Trim(),
                    Senha = SenhaEntry.Text,
                    ConfirmarSenha = ConfirmarSenhaEntry.Text
                });

            EmailEntry.Text = string.Empty;
            SenhaEntry.Text = string.Empty;
            ConfirmarSenhaEntry.Text = string.Empty;

            await DisplayAlertAsync(
                "Conta",
                "E-mail vinculado com sucesso.",
                "OK");

            await CarregarDadosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Conta",
                ex.Message,
                "OK");
        }
    }

    private async void DesvincularEmail_Clicked(
        object sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SenhaAtualEntry.Text))
        {
            await DisplayAlertAsync(
                "Conta",
                "Informe sua senha atual.",
                "OK");

            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Desvincular e-mail",
            "Sem um e-mail vinculado, você poderá perder o acesso à conta caso saia dela ou perca este dispositivo. Deseja continuar?",
            "Desvincular",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api.DesvincularEmailAsync(
                new DesvincularEmailRequest
                {
                    SenhaAtual = SenhaAtualEntry.Text
                });

            SenhaAtualEntry.Text = string.Empty;

            await DisplayAlertAsync(
                "Conta",
                "E-mail desvinculado com sucesso.",
                "OK");

            await CarregarDadosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Conta",
                ex.Message,
                "OK");
        }
    }

    private async void SalvarPermissoes_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await App.Api.AtualizarPermissoesEstatisticasAsync(
                new PermissoesEstatisticas
                {
                    PermitirEstatisticaRespiracao =
                        RespiracaoSwitch.IsToggled,

                    PermitirEstatisticaBotao =
                        BotaoSwitch.IsToggled,

                    PermitirEstatisticaNotas =
                        NotasSwitch.IsToggled
                });

            await DisplayAlertAsync(
                "Permissões",
                "Permissões atualizadas.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Permissões",
                ex.Message,
                "OK");
        }
    }

    private async void TrocarConta_Clicked(
        object sender,
        EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Trocar de conta",
            "Deseja sair desta conta e entrar em outra?",
            "Trocar",
            "Cancelar");

        if (!confirmar)
            return;

        await App.Api.LogoutAsync();

        var window =
            Application.Current?.Windows.FirstOrDefault();

        if (window != null)
        {
            window.Page = new NavigationPage(
                new LoginPage(App.Api));
        }
    }

    private async void Logout_Clicked(
        object sender,
        EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Sair da conta",
            "Deseja realmente sair desta conta?",
            "Sair",
            "Cancelar");

        if (!confirmar)
            return;

        await App.Api.LogoutAsync();

        var window =
            Application.Current?.Windows.FirstOrDefault();

        if (window != null)
        {
            window.Page = new NavigationPage(
                new CadastroPage(App.Api));
        }
    }

    private async void ExcluirConta_Clicked(
        object sender,
        EventArgs e)
    {
        await DisplayAlertAsync(
            "Excluir conta",
            "A exclusão definitiva da conta será implementada em uma próxima etapa.",
            "OK");
    }

    private void AlternarSenha_Clicked(
        object sender,
        EventArgs e)
    {
        SenhaEntry.IsPassword =
            !SenhaEntry.IsPassword;
    }

    private void AlternarConfirmarSenha_Clicked(
        object sender,
        EventArgs e)
    {
        ConfirmarSenhaEntry.IsPassword =
            !ConfirmarSenhaEntry.IsPassword;
    }

    private void AlternarSenhaAtual_Clicked(
        object sender,
        EventArgs e)
    {
        SenhaAtualEntry.IsPassword =
            !SenhaAtualEntry.IsPassword;
    }

    private async void Voltar_Clicked(
        object sender,
        EventArgs e)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation
                .PopModalAsync();
        }
    }
}