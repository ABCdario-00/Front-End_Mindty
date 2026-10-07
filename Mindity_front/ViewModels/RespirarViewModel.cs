using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;

namespace Mindity_front.ViewModels;

public partial class RespirarViewModel : BaseViewModel
{
    [ObservableProperty]
    public partial string InstrucaoAtual { get; set; } =
        "Pronto para começar?";

    [ObservableProperty]
    public partial string TempoRestante { get; set; } =
        "🫁";

    [ObservableProperty]
    public partial string TempoSessao { get; set; } =
        string.Empty;

    [ObservableProperty]
    public partial string TextoBotao { get; set; } =
        "Iniciar";

    [ObservableProperty]
    public partial bool IsEmSessao { get; set; }

    [ObservableProperty]
    public partial bool IsNotEmSessao { get; set; } =
        true;

    [ObservableProperty]
    public partial TecnicaRespiracaoOpcao?
        TecnicaSelecionada
    { get; set; }

    [ObservableProperty]
    public partial DuracaoRespiracaoOpcao?
        DuracaoSelecionada
    { get; set; }

    public List<TecnicaRespiracaoOpcao>
        Tecnicas
    { get; } =
    [
        new()
        {
            Nome = "Suave",
            Descricao =
                "Um ritmo leve para começar com calma.",
            Resumo =
                "Inspire 3s • Expire 4s",
            Fases =
            [
                new()
                {
                    Instrucao = "Inspire...",
                    Segundos = 3
                },
                new()
                {
                    Instrucao = "Expire...",
                    Segundos = 4
                }
            ]
        },

        new()
        {
            Nome = "Equilibrada",
            Descricao =
                "Mantém inspiração e expiração no mesmo ritmo.",
            Resumo =
                "Inspire 4s • Expire 4s",
            Fases =
            [
                new()
                {
                    Instrucao = "Inspire...",
                    Segundos = 4
                },
                new()
                {
                    Instrucao = "Expire...",
                    Segundos = 4
                }
            ]
        },

        new()
        {
            Nome = "Relaxante",
            Descricao =
                "Usa uma expiração um pouco mais longa.",
            Resumo =
                "Inspire 4s • Expire 6s",
            Fases =
            [
                new()
                {
                    Instrucao = "Inspire...",
                    Segundos = 4
                },
                new()
                {
                    Instrucao = "Expire...",
                    Segundos = 6
                }
            ]
        },

        new()
        {
            Nome = "Quadrada",
            Descricao =
                "Alterna respiração e pequenas pausas em quatro etapas.",
            Resumo =
                "4s • 4s • 4s • 4s",
            Fases =
            [
                new()
                {
                    Instrucao = "Inspire...",
                    Segundos = 4
                },
                new()
                {
                    Instrucao = "Segure...",
                    Segundos = 4
                },
                new()
                {
                    Instrucao = "Expire...",
                    Segundos = 4
                },
                new()
                {
                    Instrucao = "Aguarde...",
                    Segundos = 4
                }
            ]
        }
    ];

    public List<DuracaoRespiracaoOpcao>
        Duracoes
    { get; } =
    [
        new()
        {
            Nome = "1 minuto",
            Minutos = 1
        },
        new()
        {
            Nome = "2 minutos",
            Minutos = 2
        },
        new()
        {
            Nome = "3 minutos",
            Minutos = 3
        },
        new()
        {
            Nome = "5 minutos",
            Minutos = 5
        }
    ];

    private CancellationTokenSource?
        _sessaoCancellationTokenSource;

    private DateTimeOffset?
        _inicioSessao;

    private bool
        _paradaManual;

    partial void OnTecnicaSelecionadaChanged(
        TecnicaRespiracaoOpcao? value)
    {
        if (value == null ||
            IsEmSessao)
            return;

        InstrucaoAtual =
            value.Nome;

        TempoRestante =
            "🫁";
    }

    [RelayCommand(
        AllowConcurrentExecutions = true)]
    private async Task AlternarSessaoAsync()
    {
        if (IsEmSessao)
        {
            PararSessao();
            return;
        }

        if (TecnicaSelecionada == null)
        {
            await MostrarAlertaAsync(
                "Respiração",
                "Escolha uma técnica antes de começar.");

            return;
        }

        if (DuracaoSelecionada == null)
        {
            await MostrarAlertaAsync(
                "Respiração",
                "Escolha a duração da sessão.");

            return;
        }

        await IniciarSessaoAsync();
    }

    private async Task IniciarSessaoAsync()
    {
        if (TecnicaSelecionada == null ||
            DuracaoSelecionada == null)
            return;

        _sessaoCancellationTokenSource?
            .Dispose();

        _sessaoCancellationTokenSource =
            new CancellationTokenSource();

        var token =
            _sessaoCancellationTokenSource
                .Token;

        _inicioSessao =
            DateTimeOffset.Now;

        _paradaManual =
            false;

        IsEmSessao =
            true;

        IsNotEmSessao =
            false;

        TextoBotao =
            "Parar";

        var fimPlanejado =
            DateTimeOffset.Now
                .AddMinutes(
                    DuracaoSelecionada
                        .Minutos);

        try
        {
            while (
                !token.IsCancellationRequested &&
                DateTimeOffset.Now <
                    fimPlanejado)
            {
                foreach (
                    var fase
                    in TecnicaSelecionada.Fases)
                {
                    var concluiu =
                        await ExecutarFaseAsync(
                            fase,
                            fimPlanejado,
                            token);

                    if (!concluiu)
                        break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Parada manual normal.
        }

        var fimReal =
            DateTimeOffset.Now;

        var inicioReal =
            _inicioSessao;

        IsEmSessao =
            false;

        IsNotEmSessao =
            true;

        TextoBotao =
            "Iniciar";

        TempoRestante =
            "🫁";

        TempoSessao =
            string.Empty;

        if (inicioReal != null)
        {
            await RegistrarSessaoAsync(
                inicioReal.Value,
                fimReal);
        }

        if (_paradaManual)
        {
            InstrucaoAtual =
                "Sessão encerrada.";

            await MostrarAlertaAsync(
                "Respiração",
                "Sessão encerrada.");
        }
        else
        {
            InstrucaoAtual =
                "Sessão finalizada. Muito bem!";

            await MostrarAlertaAsync(
                "Respiração",
                "Sessão finalizada.");
        }
    }

    private async Task<bool>
        ExecutarFaseAsync(
            FaseRespiracao fase,
            DateTimeOffset fimPlanejado,
            CancellationToken token)
    {
        InstrucaoAtual =
            fase.Instrucao;

        for (
            var segundo = fase.Segundos;
            segundo > 0;
            segundo--)
        {
            token.ThrowIfCancellationRequested();

            if (DateTimeOffset.Now >=
                fimPlanejado)
            {
                return false;
            }

            TempoRestante =
                segundo.ToString();

            AtualizarTempoSessao(
                fimPlanejado);

            await Task.Delay(
                1000,
                token);
        }

        return true;
    }

    private void AtualizarTempoSessao(
        DateTimeOffset fimPlanejado)
    {
        var restante =
            fimPlanejado -
            DateTimeOffset.Now;

        if (restante <
            TimeSpan.Zero)
        {
            restante =
                TimeSpan.Zero;
        }

        TempoSessao =
            $"{(int)restante.TotalMinutes:00}:" +
            $"{restante.Seconds:00} restantes";
    }

    private void PararSessao()
    {
        if (!IsEmSessao)
            return;

        _paradaManual =
            true;

        _sessaoCancellationTokenSource?
            .Cancel();
    }

    private async Task RegistrarSessaoAsync(
        DateTimeOffset inicio,
        DateTimeOffset fim)
    {
        if (TecnicaSelecionada == null)
            return;

        var duracao =
            fim - inicio;

        // Evita registrar um toque acidental
        // de praticamente zero segundos.
        if (duracao.TotalSeconds < 2)
            return;

        try
        {
            await App.Api
                .RegistrarRespiracaoAsync(
                    new RegistrarRespiracaoRequest
                    {
                        Tecnica =
                            TecnicaSelecionada.Nome,

                        Inicio =
                            inicio,

                        Fim =
                            fim
                    });
        }
        catch
        {
            // Futuramente:
            // salvar localmente como pendente
            // e sincronizar quando a conexão voltar.
        }
    }

    private static async Task MostrarAlertaAsync(
        string titulo,
        string mensagem)
    {
        var pagina =
            Application.Current?
                .Windows
                .FirstOrDefault()?
                .Page;

        if (pagina == null)
            return;

        await pagina.DisplayAlertAsync(
            titulo,
            mensagem,
            "OK");
    }
}