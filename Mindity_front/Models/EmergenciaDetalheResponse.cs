namespace Mindity_front.Models;

public class EmergenciaDetalheResponse
{
    public int Id { get; set; }
    public DateTime DataAcionamento { get; set; }
    public DateTime DataExpiracao { get; set; }
    public DateTime? DataEncerramento { get; set; }

    public decimal? LatitudeAtual { get; set; }
    public decimal? LongitudeAtual { get; set; }
    public DateTime? DataUltimaLocalizacao { get; set; }

    public bool Ativa { get; set; }

    public EmergenciaUsuarioResponse? Usuario { get; set; }
}

public class EmergenciaUsuarioResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
}