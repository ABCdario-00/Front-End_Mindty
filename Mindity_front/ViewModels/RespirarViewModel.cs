using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using Mindity_front.Services;
using System.Diagnostics;

namespace Mindity_front.ViewModels;

public partial class RespirarViewModel : BaseViewModel
{
    [ObservableProperty]
    public partial string InstrucaoAtual { get; set; } =
        "Pronto para começar?";

    [ObservableProperty]
    public partial string TempoRestante { get; set; } = "🫁";

    [ObservableProperty]
    public partial string TempoSessao { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TextoBotao { get; set; } = "Iniciar";

    [ObservableProperty]
    public partial bool IsEmSessao { get; set; }

    [ObservableProperty]
    public partial bool IsNotEmSessao { get; set; } = true;

    [ObservableProperty]
    public partial TecnicaRespiracaoOpcao? TecnicaSelecionada { get; set; }

    [ObservableProperty]
    public partial DuracaoRespiracaoOpcao? DuracaoSelecionada { get; set; }

    public List<TecnicaRespiracaoOpcao> Tecnicas { get; } =
    [
        new()
        {
            Nome = "Suave",
            Descricao = "Um ritmo leve para começar com calma.",
            Resumo = "Inspire 3s • Expire 4s",
            Fases =
            [
                new() { Instrucao = "Inspire...", Segundos = 3 },
                new() { Instrucao = "Expire...", Segundos = 4 }
            ]
        },
        new()
        {
            Nome = "Equilibrada",
            Descricao = "Mantém inspiração e expiração no mesmo ritmo.",
            Resumo = "Inspire 4s • Expire 4s",
            Fases =
            [
                new() { Instrucao = "Inspire...", Segundos = 4 },
                new() { Instrucao = "Expire...", Segundos = 4 }
            ]
        },
        new()
        {
            Nome = "Relaxante",
            Descricao = "Usa uma expiração um pouco mais longa.",
            Resumo = "Inspire 4s • Expire 6s",
            Fases =
            [
                new() { Instrucao = "Inspire...", Segundos = 4 },
                new() { Instrucao = "Expire...", Segundos = 6 }
            ]
        },
        new()
        {
            Nome = "Quadrada",
            Descricao = "Alterna respiração e pequenas pausas em quatro etapas.",
            Resumo = "4s • 4s • 4s • 4s",
            Fases =
            [
                new() { Instrucao = "Inspire...", Segundos = 4 },
                new() { Instrucao = "Segure...", Segundos = 4 },
                new() { Instrucao = "Expire...", Segundos = 4 },
                new() { Instrucao = "Aguarde...", Segundos = 4 }
            ]
        }
    ];

    public List<DuracaoRespiracaoOpcao> Duracoes { get; } =
    [
        new() { Nome = "1 minuto", Minutos = 1 },
        new() { Nome = "2 minutos", Minutos = 2 },
        new() { Nome = "3 minutos", Minutos = 3 },
        new() { Nome = "5 minutos", Minutos = 5 }
    ];

    private CancellationTokenSource? _sessaoCancellationTokenSource;
    private bool _paradaManual;
    private bool _finalizando;

    partial void OnTecnicaSelecionadaChanged(TecnicaRespiracaoOpcao? value)
    {
        if (value == null || IsEmSessao || _finalizando)
            return;

        InstrucaoAtual = value.Nome;
        TempoRestante = "🫁";
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task AlternarSessaoAsync()
    {
        if (_finalizando)
            return;

        if (IsEmSessao)
        {
            _paradaManual = true;
            _sessaoCancellationTokenSource?.Cancel();
            return;
        }

        if (TecnicaSelecionada == null)
        {
            await MostrarAlertaAsync(
                "Respiração", "Escolha uma técnica antes de começar.");
            return;
        }

        if (DuracaoSelecionada == null)
        {
            await MostrarAlertaAsync(
                "Respiração", "Escolha a duração da sessão.");
            return;
        }

        await IniciarSessaoAsync();
    }

    private async Task IniciarSessaoAsync()
    {
        var tecnica = TecnicaSelecionada;
        var duracao = DuracaoSelecionada;

        if (tecnica == null || duracao == null)
            return;

        using var cts = new CancellationTokenSource();
        _sessaoCancellationTokenSource = cts;

        var inicio = DateTimeOffset.Now;
        var fimPlanejado = inicio.AddMinutes(duracao.Minutos);

        _paradaManual = false;
        IsEmSessao = true;
        IsNotEmSessao = false;
        TextoBotao = "Parar";

        try
        {
            try
            {
                while (!cts.IsCancellationRequested &&
                       DateTimeOffset.Now < fimPlanejado)
                {
                    foreach (var fase in tecnica.Fases)
                    {
                        if (!await ExecutarFaseAsync(
                            fase, fimPlanejado, cts.Token))
                            break;
                    }
                }
            }
            catch (OperationCanceledException)
                when (cts.IsCancellationRequested)
            {
                // Encerramento solicitado pelo usuário.
            }

            var fim = DateTimeOffset.Now;
            _finalizando = true;
            IsEmSessao = false;
            IsNotEmSessao = true;
            TempoRestante = "🫁";
            TempoSessao = string.Empty;
            TextoBotao = "Aguarde...";

            InstrucaoAtual = _paradaManual
                ? "Sessão encerrada."
                : "Sessão finalizada. Muito bem!";

            var avisoRegistro = await RegistrarSessaoAsync(
                tecnica.Nome, inicio, fim);

            var mensagem = _paradaManual
                ? "Sessão encerrada."
                : "Sessão finalizada.";

            if (!string.IsNullOrWhiteSpace(avisoRegistro))
                mensagem += "\n\n" + avisoRegistro;

            await MostrarAlertaAsync("Respiração", mensagem);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/Respiracao] {ex}");
            InstrucaoAtual = "Sessão interrompida.";
            await MostrarAlertaAsync(
                "Respiração",
                "Não foi possível concluir a sessão. Você pode tentar novamente.");
        }
        finally
        {
            if (ReferenceEquals(_sessaoCancellationTokenSource, cts))
                _sessaoCancellationTokenSource = null;

            _finalizando = false;
            IsEmSessao = false;
            IsNotEmSessao = true;
            TextoBotao = "Iniciar";
            TempoRestante = "🫁";
            TempoSessao = string.Empty;
        }
    }

    private async Task<bool> ExecutarFaseAsync(
        FaseRespiracao fase,
        DateTimeOffset fimPlanejado,
        CancellationToken token)
    {
        InstrucaoAtual = fase.Instrucao;

        for (var segundo = fase.Segundos; segundo > 0; segundo--)
        {
            token.ThrowIfCancellationRequested();

            if (DateTimeOffset.Now >= fimPlanejado)
                return false;

            TempoRestante = segundo.ToString();

            var restante = fimPlanejado - DateTimeOffset.Now;
            if (restante < TimeSpan.Zero)
                restante = TimeSpan.Zero;

            TempoSessao =
                $"{(int)restante.TotalMinutes:00}:{restante.Seconds:00} restantes";

            await Task.Delay(1000, token);
        }

        return true;
    }

    private static async Task<string> RegistrarSessaoAsync(
        string tecnica,
        DateTimeOffset inicio,
        DateTimeOffset fim)
    {
        if ((fim - inicio).TotalSeconds < 2)
            return "Sessões com menos de dois segundos não entram nas estatísticas.";

        if (ConexaoApiHandler.SemRede)
        {
            return "Você está offline. Esta sessão não foi salva nas estatísticas " +
                "e não será enviada depois.";
        }

        try
        {
            await App.Api.RegistrarRespiracaoAsync(
                new RegistrarRespiracaoRequest
                {
                    Tecnica = tecnica,
                    Inicio = inicio,
                    Fim = fim
                });

            return string.Empty;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/RegistroRespiracao] {ex.Message}");
            return "O exercício terminou, mas não foi possível confirmar o registro " +
                "nas estatísticas. Não haverá reenvio automático.";
        }
    }

    private static async Task MostrarAlertaAsync(
        string titulo, string mensagem)
    {
        try
        {
            var raiz = Application.Current?.Windows.FirstOrDefault()?.Page;
            var pagina = raiz?.Navigation.ModalStack.LastOrDefault() ?? raiz;

            if (pagina != null)
                await pagina.DisplayAlertAsync(titulo, mensagem, "OK");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/AlertaRespiracao] {ex.Message}");
        }
    }
}