namespace Mindity_front.Models;

public class Nota
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public DateOnly DataCriacao { get; set; }

    public TimeOnly HoraCriacao { get; set; }

    public DateOnly DataModificacao { get; set; }

    public TimeOnly HoraModificacao { get; set; }

    public string Conteudo { get; set; } = string.Empty;

    public bool IsCompartilhada { get; set; }

    public int UsuarioId { get; set; }

    public string DataExibicao =>
        DataCriacao.ToString("dd/MM/yyyy");

    public string HoraExibicao =>
        HoraCriacao.ToString("HH:mm");

    public int? PastaId { get; set; }
}