namespace Mindity_front.Models;

public class EmergenciaResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int UsuarioDestinoId { get; set; }
    public DateTime DataAcionamento { get; set; }
    public DateTime DataExpiracao { get; set; }
    public DateTime? DataEncerramento { get; set; }
    public decimal? LatitudeAtual { get; set; }
    public decimal? LongitudeAtual { get; set; }
    public DateTime? DataUltimaLocalizacao { get; set; }
    public bool Ativa { get; set; }
}

public class AcionarEmergenciaResponse
{
    public int Id { get; set; }
    public DateTime DataAcionamento { get; set; }
    public DateTime DataExpiracao { get; set; }
    public decimal? LatitudeAtual { get; set; }
    public decimal? LongitudeAtual { get; set; }
    public int NotificacaoId { get; set; }
    public int PushesEnviados { get; set; }
}