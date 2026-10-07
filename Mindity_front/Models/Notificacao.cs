namespace Mindity_front.Models;

public class Notificacao
{
    public int Id { get; set; }

    public string Tipo { get; set; } =
        string.Empty;

    public string Titulo { get; set; } =
        string.Empty;

    public string? Mensagem { get; set; }

    public DateTime DataCriacao { get; set; }

    public bool Lida { get; set; }

    public DateTime? DataLeitura { get; set; }

    public int? AcompanhamentoId { get; set; }

    public int? EmergenciaId { get; set; }

    public string DataExibicao
    {
        get
        {
            var data =
                DataCriacao.ToLocalTime();

            if (data.Date ==
                DateTime.Now.Date)
            {
                return $"Hoje às {data:HH:mm}";
            }

            if (data.Date ==
                DateTime.Now.Date.AddDays(-1))
            {
                return $"Ontem às {data:HH:mm}";
            }

            return data.ToString(
                "dd/MM/yyyy 'às' HH:mm");
        }
    }

    public string Icone =>
    Tipo switch
    {
        "SolicitacaoVinculo" => "👥",
        "VinculoAceito" => "✅",
        "VinculoRecusado" => "❌",
        "Emergencia" => "🆘",
        _ => "🔔"
    };

    public bool NaoLida =>
    !Lida;
}