namespace Mindity_front.Models;

public class Contato
{
    public int Id { get; set; }

    public int UsuarioContatoId { get; set; }

    public string Nome { get; set; } =
        string.Empty;

    public string CodCompartilhamento { get; set; } =
        string.Empty;

    public string? FotoPerfil { get; set; }

    public string? Apelido { get; set; }

    public bool IsEmergencia { get; set; }

    public string NomeExibicao =>
        string.IsNullOrWhiteSpace(Apelido)
            ? Nome
            : Apelido;
}