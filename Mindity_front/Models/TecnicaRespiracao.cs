namespace Mindity_front.Models;

public class TecnicaRespiracao
{
    public int Id { get; set; }
    public TimeOnly HoraUso { get; set; }
    public DateOnly DataUso { get; set; }
    public int UsuarioId { get; set; }
}