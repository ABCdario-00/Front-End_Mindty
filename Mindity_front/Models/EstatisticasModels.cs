using System.Globalization;

namespace Mindity_front.Models;

public class EstatisticasAcompanhadoResponse
{
    public DateOnly InicioSemana { get; set; }
    public DateOnly FimSemana { get; set; }

    public EstatisticasPermissoes Permissoes { get; set; } =
        new();

    public EstatisticaRespiracaoResponse? Respiracao { get; set; }

    public EstatisticaSimplesResponse? Emergencia { get; set; }

    public EstatisticaSimplesResponse? Notas { get; set; }
}

public class EstatisticasPermissoes
{
    public bool PermitirEstatisticaRespiracao { get; set; }

    public bool PermitirEstatisticaBotao { get; set; }

    public bool PermitirEstatisticaNotas { get; set; }
}

public class EstatisticaRespiracaoResponse
{
    public int TotalSemana { get; set; }

    public int TempoTotalSegundos { get; set; }

    public List<EstatisticaRespiracaoDia> PorDia { get; set; } =
        new();
}

public class EstatisticaRespiracaoDia
{
    public DateOnly Data { get; set; }

    public int Quantidade { get; set; }

    public int TempoTotalSegundos { get; set; }

    public string DataExibicao =>
        Data.ToString(
            "ddd, dd/MM",
            new CultureInfo("pt-BR"));

    public string TempoExibicao =>
        FormatarTempo(
            TempoTotalSegundos);

    private static string FormatarTempo(
        int segundos)
    {
        if (segundos < 60)
            return $"{segundos}s";

        var minutos =
            segundos / 60;

        var resto =
            segundos % 60;

        if (resto == 0)
            return $"{minutos} min";

        return $"{minutos} min {resto}s";
    }
}

public class EstatisticaSimplesResponse
{
    public int TotalSemana { get; set; }

    public List<EstatisticaSimplesDia> PorDia { get; set; } =
        new();
}

public class EstatisticaSimplesDia
{
    public DateOnly Data { get; set; }

    public int Quantidade { get; set; }

    public string DataExibicao =>
        Data.ToString(
            "ddd, dd/MM",
            new CultureInfo("pt-BR"));
}