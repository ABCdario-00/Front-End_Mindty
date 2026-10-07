namespace Mindity_front.Models;

public class FaseRespiracao
{
    public string Instrucao { get; set; } = string.Empty;
    public int Segundos { get; set; }
}

public class TecnicaRespiracaoOpcao
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Resumo { get; set; } = string.Empty;

    public List<FaseRespiracao> Fases { get; set; } = new();
}

public class DuracaoRespiracaoOpcao
{
    public string Nome { get; set; } = string.Empty;
    public int Minutos { get; set; }
}