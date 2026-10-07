namespace Mindity_front.Models;

public class RegistrarRespiracaoRequest
{
    public string Tecnica { get; set; } =
        string.Empty;

    public DateTimeOffset Inicio { get; set; }

    public DateTimeOffset Fim { get; set; }
}