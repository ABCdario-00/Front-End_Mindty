
using Mindty.Services;

namespace Mindty.Views;

public partial class RecuperarSenhaPage : ContentPage
{
    private readonly ApiService _apiService;

    private string _email = string.Empty;
    private string _codigo = string.Empty;
    private Entry[] _camposCodigo = Array.Empty<Entry>();

    private IDispatcherTimer? _timerReenvio;

    private int _tempoRestante = 30;

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timerReenvio?.Stop();
    }

    public RecuperarSenhaPage(ApiService apiService)
    {
        InitializeComponent();
        _camposCodigo =
        [
            Codigo1,
            Codigo2,
            Codigo3,
            Codigo4,
            Codigo5,
            Codigo6
        ];
        _apiService = apiService;
    }

    private async void EnviarCodigo_Clicked(
        object sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlertAsync(
                "E-mail inválido",
                "Por favor, informe seu e-mail.",
                "OK");

            return;
        }

        var email = EmailEntry.Text.Trim();

        if (!System.Net.Mail.MailAddress.TryCreate(email, out var endereco) ||
            endereco.Address != email)
        {
            await DisplayAlertAsync(
                "E-mail inválido",
                "O e-mail informado não é válido. Verifique e tente novamente.",
                "OK");

            return;
        }

        _email = EmailEntry.Text.Trim();

        EnviarCodigoButton.IsEnabled = false;

        try
        {
            await _apiService.RecuperarSenhaAsync(_email);

            EmailLayout.IsVisible = false;
            CodigoLayout.IsVisible = true;

            TituloLabel.Text = "Confirmar código";
            DescricaoLabel.Text =
                "Informe o código de seis dígitos que enviamos para seu e-mail.";

            IniciarContagemReenvio();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Recuperar senha",
                ex.Message,
                "OK");
        }
        finally
        {
            EnviarCodigoButton.IsEnabled = true;
        }
    }

    private async void VerificarCodigo_Clicked(
        object sender,
        EventArgs e)
    {
        _codigo = string.Concat(
            _camposCodigo.Select(c => c.Text)
        );

        if (_codigo.Length != 6 ||
            !_codigo.All(char.IsDigit))
        {
            await DisplayAlertAsync(
                "Código",
                "Informe os seis números do código.",
                "OK");

            return;
        }

        VerificarCodigoButton.IsEnabled = false;

        try
        {
            await _apiService.VerificarCodigoAsync(
                _email,
                _codigo);

            _timerReenvio?.Stop();

            CodigoLayout.IsVisible = false;
            SenhaLayout.IsVisible = true;

            TituloLabel.Text = "Nova senha";
            DescricaoLabel.Text =
                "Agora você pode cadastrar uma nova senha para sua conta.";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Código",
                ex.Message,
                "OK");
        }
        finally
        {
            VerificarCodigoButton.IsEnabled = true;
        }
    }

    private async void RedefinirSenha_Clicked(
        object sender,
        EventArgs e)
    {
        var novaSenha = NovaSenhaEntry.Text;
        var confirmarSenha = ConfirmarSenhaEntry.Text;

        if (string.IsNullOrWhiteSpace(novaSenha) ||
            string.IsNullOrWhiteSpace(confirmarSenha))
        {
            await DisplayAlertAsync(
                "Nova senha",
                "Preencha os dois campos de senha.",
                "OK");

            return;
        }

        if (novaSenha.Length < 8)
        {
            await DisplayAlertAsync(
                "Nova senha",
                "A senha deve possuir pelo menos 8 caracteres.",
                "OK");

            return;
        }

        if (novaSenha != confirmarSenha)
        {
            await DisplayAlertAsync(
                "Nova senha",
                "As senhas não são iguais.",
                "OK");

            return;
        }

        RedefinirSenhaButton.IsEnabled = false;

        try
        {
            await _apiService.RedefinirSenhaAsync(
                _email,
                _codigo,
                novaSenha);

            await DisplayAlertAsync(
                "Senha alterada",
                "Sua senha foi redefinida com sucesso. Faça login com sua nova senha.",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Nova senha",
                ex.Message,
                "OK");
        }
        finally
        {
            RedefinirSenhaButton.IsEnabled = true;
        }
    }

    private void Codigo_TextChanged(
    object sender,
    TextChangedEventArgs e)
    {
        var campo = (Entry)sender;

        if (!string.IsNullOrEmpty(e.NewTextValue) &&
            !char.IsDigit(e.NewTextValue[^1]))
        {
            campo.Text = string.Empty;
            return;
        }

        int indice = Array.IndexOf(_camposCodigo, campo);

        if (!string.IsNullOrEmpty(campo.Text))
        {
            if (indice < _camposCodigo.Length - 1)
                _camposCodigo[indice + 1].Focus();
        }
        else if (!string.IsNullOrEmpty(e.OldTextValue))
        {
            if (indice > 0)
                _camposCodigo[indice - 1].Focus();
        }
    }

    private void IniciarContagemReenvio()
    {
        _timerReenvio?.Stop();

        _tempoRestante = 30;

        AtualizarTextoReenvio();

        _timerReenvio = Dispatcher.CreateTimer();
        _timerReenvio.Interval = TimeSpan.FromSeconds(1);

        _timerReenvio.Tick += (s, e) =>
        {
            _tempoRestante--;

            AtualizarTextoReenvio();

            if (_tempoRestante <= 0)
                _timerReenvio?.Stop();
        };

        _timerReenvio.Start();
    }

    private void AtualizarTextoReenvio()
    {
        if (_tempoRestante > 0)
        {
            ReenviarLabel.Text =
                $"Aguarde {_tempoRestante} segundos para reenviar.";

            ReenviarLabel.TextColor = Color.FromArgb("#AAB4B8");
        }
        else
        {
            ReenviarLabel.Text = "Não recebeu o código? Reenviar";
            ReenviarLabel.TextColor = Color.FromArgb("#5A717A");
        }
    }

    private async void ReenviarCodigo_Tapped(
    object sender,
    TappedEventArgs e)
    {
        if (_tempoRestante > 0)
            return;

        ReenviarLabel.IsEnabled = false;

        try
        {
            await _apiService.RecuperarSenhaAsync(_email);

            foreach (var campo in _camposCodigo)
                campo.Text = string.Empty;

            IniciarContagemReenvio();

            _camposCodigo[0].Focus();

            await DisplayAlertAsync(
                "Código enviado",
                "Um novo código foi enviado para seu e-mail.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Reenvio",
                ex.Message,
                "OK");
        }
        finally
        {
            ReenviarLabel.IsEnabled = true;
        }
    }
}
