namespace Mindity_front.Models;

public class AdicionarContatoRequest
{
    public string CodCompartilhamento { get; set; } =
        string.Empty;

    public bool IsEmergencia { get; set; }
}

public class AtualizarContatoRequest
{
    public string? Apelido { get; set; }

    public bool IsEmergencia { get; set; }
}