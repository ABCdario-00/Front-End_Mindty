namespace Mindity_front.Models;

public class UsuarioVinculoResumo
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodCompartilhamento { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
}

public class SolicitarVinculoRequest
{
    public string CodCompartilhamento { get; set; } = string.Empty;
    public string PapelSolicitante { get; set; } = string.Empty;
}

public class SolicitacaoVinculoPendente
{
    public int Id { get; set; }
    public DateTime DataSolicitacao { get; set; }
    public string StatusSolicitacao { get; set; } = string.Empty;
    public UsuarioVinculoResumo Solicitante { get; set; } = new();
    public string PapelSolicitante { get; set; } = string.Empty;

    public string Descricao =>
        PapelSolicitante == "Acompanhante"
            ? $"{Solicitante.Nome} quer acompanhar você."
            : $"{Solicitante.Nome} quer que você seja acompanhante.";
}

public class SolicitacaoVinculoEnviada
{
    public int Id { get; set; }
    public DateTime DataSolicitacao { get; set; }
    public string StatusSolicitacao { get; set; } = string.Empty;
    public string PapelSolicitante { get; set; } = string.Empty;
    public UsuarioVinculoResumo Destinatario { get; set; } = new();

    public string Descricao =>
        PapelSolicitante == "Acompanhante"
            ? $"Você quer acompanhar {Destinatario.Nome}."
            : $"Você quer ser acompanhado por {Destinatario.Nome}.";
}

public class VinculoAceitoResponse
{
    public int VinculoId { get; set; }
    public UsuarioVinculoResumo Usuario { get; set; } = new();
}