namespace Mindity_front.Models;

public class VincularEmailRequest
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string ConfirmarSenha { get; set; } = string.Empty;
}

public class DesvincularEmailRequest
{
    public string SenhaAtual { get; set; } = string.Empty;
}

public class PermissoesEstatisticas
{
    public bool PermitirEstatisticaRespiracao { get; set; }
    public bool PermitirEstatisticaBotao { get; set; }
    public bool PermitirEstatisticaNotas { get; set; }
}