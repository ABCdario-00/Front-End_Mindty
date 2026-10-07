using CommunityToolkit.Mvvm.ComponentModel;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class EstatisticasViewModel : ObservableObject
{
    [ObservableProperty]
    public partial UsuarioVinculoResumo?
        AcompanhadoSelecionado
    { get; set; }

    [ObservableProperty]
    public partial bool IsCarregando { get; set; }

    [ObservableProperty]
    public partial bool TemSelecao { get; set; }

    [ObservableProperty]
    public partial bool SemSelecao { get; set; } = true;

    [ObservableProperty]
    public partial bool PodeVerRespiracao { get; set; }

    [ObservableProperty]
    public partial bool NaoPodeVerRespiracao { get; set; } = true;

    [ObservableProperty]
    public partial bool PodeVerEmergencia { get; set; }

    [ObservableProperty]
    public partial bool NaoPodeVerEmergencia { get; set; } = true;

    [ObservableProperty]
    public partial bool PodeVerNotas { get; set; }

    [ObservableProperty]
    public partial bool NaoPodeVerNotas { get; set; } = true;

    [ObservableProperty]
    public partial int SessoesRespiracao { get; set; }

    [ObservableProperty]
    public partial string TempoRespiracao { get; set; } = "0 min";

    [ObservableProperty]
    public partial int AcionamentosEmergencia { get; set; }

    [ObservableProperty]
    public partial int NotasCompartilhadas { get; set; }

    [ObservableProperty]
    public partial string PeriodoTexto { get; set; } = string.Empty;

    public ObservableCollection<UsuarioVinculoResumo>
        Acompanhados
    { get; } = new();

    public ObservableCollection<EstatisticaRespiracaoDia>
        RespiracaoPorDia
    { get; } = new();

    public ObservableCollection<EstatisticaSimplesDia>
        EmergenciaPorDia
    { get; } = new();

    public ObservableCollection<EstatisticaSimplesDia>
        NotasPorDia
    { get; } = new();

    public async Task CarregarAsync()
    {
        if (IsCarregando)
            return;

        try
        {
            IsCarregando = true;

            var idSelecionado =
                AcompanhadoSelecionado?.Id;

            var vinculos =
                await App.Api.GetAcompanhandoAsync()
                ?? new List<VinculoAceitoResponse>();

            Acompanhados.Clear();

            foreach (var vinculo in vinculos)
            {
                Acompanhados.Add(
                    vinculo.Usuario);
            }

            if (idSelecionado != null)
            {
                AcompanhadoSelecionado =
                    Acompanhados.FirstOrDefault(
                        usuario =>
                            usuario.Id ==
                            idSelecionado.Value);
            }
            else
            {
                AcompanhadoSelecionado = null;
            }

            if (AcompanhadoSelecionado == null)
                LimparEstatisticas();
        }
        catch (Exception ex)
        {
            LimparEstatisticas();

            await MostrarErroAsync(
                ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    public async Task CarregarEstatisticasAsync()
    {
        if (AcompanhadoSelecionado == null)
        {
            LimparEstatisticas();
            return;
        }

        try
        {
            IsCarregando = true;

            var resultado =
                await App.Api
                    .GetEstatisticasAcompanhadoAsync(
                        AcompanhadoSelecionado.Id);

            if (resultado == null)
            {
                LimparEstatisticas();
                return;
            }

            TemSelecao = true;
            SemSelecao = false;

            PeriodoTexto =
                $"{resultado.InicioSemana:dd/MM} até " +
                $"{resultado.FimSemana:dd/MM}";

            PodeVerRespiracao =
                resultado.Respiracao != null;

            NaoPodeVerRespiracao =
                !PodeVerRespiracao;

            PodeVerEmergencia =
                resultado.Emergencia != null;

            NaoPodeVerEmergencia =
                !PodeVerEmergencia;

            PodeVerNotas =
                resultado.Notas != null;

            NaoPodeVerNotas =
                !PodeVerNotas;

            SessoesRespiracao =
                resultado.Respiracao?
                    .TotalSemana
                ?? 0;

            TempoRespiracao =
                FormatarTempo(
                    resultado.Respiracao?
                        .TempoTotalSegundos
                    ?? 0);

            AcionamentosEmergencia =
                resultado.Emergencia?
                    .TotalSemana
                ?? 0;

            NotasCompartilhadas =
                resultado.Notas?
                    .TotalSemana
                ?? 0;

            AtualizarColecao(
                RespiracaoPorDia,
                resultado.Respiracao?
                    .PorDia
                ?? []);

            AtualizarColecao(
                EmergenciaPorDia,
                resultado.Emergencia?
                    .PorDia
                ?? []);

            AtualizarColecao(
                NotasPorDia,
                resultado.Notas?
                    .PorDia
                ?? []);
        }
        catch (Exception ex)
        {
            LimparEstatisticas();

            await MostrarErroAsync(
                ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    private void LimparEstatisticas()
    {
        TemSelecao = false;
        SemSelecao = true;

        PeriodoTexto = string.Empty;

        PodeVerRespiracao = false;
        NaoPodeVerRespiracao = true;

        PodeVerEmergencia = false;
        NaoPodeVerEmergencia = true;

        PodeVerNotas = false;
        NaoPodeVerNotas = true;

        SessoesRespiracao = 0;
        TempoRespiracao = "0 min";

        AcionamentosEmergencia = 0;

        NotasCompartilhadas = 0;

        RespiracaoPorDia.Clear();
        EmergenciaPorDia.Clear();
        NotasPorDia.Clear();
    }

    private static void AtualizarColecao<T>(
        ObservableCollection<T> destino,
        IEnumerable<T> origem)
    {
        destino.Clear();

        foreach (var item in origem)
            destino.Add(item);
    }

    private static string FormatarTempo(
        int segundos)
    {
        if (segundos <= 0)
            return "0 min";

        if (segundos < 60)
            return $"{segundos}s";

        var minutos =
            segundos / 60;

        var resto =
            segundos % 60;

        if (minutos < 60)
        {
            if (resto == 0)
                return $"{minutos} min";

            return $"{minutos} min {resto}s";
        }

        var horas =
            minutos / 60;

        var minutosRestantes =
            minutos % 60;

        if (minutosRestantes == 0)
            return $"{horas}h";

        return $"{horas}h {minutosRestantes}min";
    }

    private static async Task MostrarErroAsync(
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
            "Estatísticas",
            mensagem,
            "OK");
    }
}