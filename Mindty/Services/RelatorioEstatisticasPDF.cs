
using Mindty.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Mindty.Services;

public static class RelatorioEstatisticasPdf
{
    public static byte[] Gerar(EstatisticasViewModel vm)
    {
        if (vm.AcompanhadoSelecionado == null || !vm.TemSelecao)
            throw new InvalidOperationException(
                "Selecione uma pessoa antes de gerar o relatório.");

        QuestPDF.Settings.License = LicenseType.Community;

        var nome = vm.AcompanhadoSelecionado.Nome;
        var periodo = vm.PeriodoTexto;

        return Document.Create(documento =>
        {
            documento.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);
                pagina.Margin(40);
                pagina.PageColor(Colors.White);

                pagina.DefaultTextStyle(estilo =>
                    estilo.FontSize(10).FontColor("#263238"));

                pagina.Content().Column(coluna =>
                {
                    coluna.Spacing(12);

                    coluna.Item()
                        .Text("MINDTY")
                        .FontSize(12)
                        .Bold()
                        .FontColor("#005A3C");

                    coluna.Item()
                        .Text("Relatório de estatísticas")
                        .FontSize(22)
                        .Bold()
                        .FontColor("#183642");

                    coluna.Item()
                        .Text($"Pessoa acompanhada: {nome}")
                        .FontSize(12)
                        .SemiBold();

                    coluna.Item()
                        .Text($"Período: {periodo}");

                    coluna.Item()
                        .PaddingTop(8)
                        .LineHorizontal(1)
                        .LineColor("#D0D9D6");


                    if (vm.PodeVerRespiracao)
                    {
                        coluna.Item()
                            .Text("Exercícios de respiração")
                            .FontSize(15)
                            .Bold()
                            .FontColor("#005A3C");

                        coluna.Item()
                            .Text($"Total de sessões: {vm.SessoesRespiracao}");

                        coluna.Item()
                            .Text($"Tempo total: {vm.TempoRespiracao}");

                        if (vm.RespiracaoPorDia.Count == 0)
                        {
                            coluna.Item().Text("Nenhum registro no período.");
                        }
                        else
                        {
                            foreach (var dia in vm.RespiracaoPorDia)
                            {
                                coluna.Item().Text(
                                    $"{dia.DataExibicao}: {dia.Quantidade} sessão(ões) — {dia.TempoExibicao}");
                            }
                        }
                    }


                    if (vm.PodeVerEmergencia)
                    {
                        coluna.Item()
                            .PaddingTop(8)
                            .Text("Pedidos de ajuda")
                            .FontSize(15)
                            .Bold()
                            .FontColor("#005A3C");

                        coluna.Item()
                            .Text($"Total de acionamentos: {vm.AcionamentosEmergencia}");

                        if (vm.EmergenciaPorDia.Count == 0)
                        {
                            coluna.Item().Text("Nenhum registro no período.");
                        }
                        else
                        {
                            foreach (var dia in vm.EmergenciaPorDia)
                            {
                                coluna.Item().Text(
                                    $"{dia.DataExibicao}: {dia.Quantidade} acionamento(s)");
                            }
                        }
                    }


                    if (vm.PodeVerNotas)
                    {
                        coluna.Item()
                            .PaddingTop(8)
                            .Text("Notas compartilhadas")
                            .FontSize(15)
                            .Bold()
                            .FontColor("#005A3C");

                        coluna.Item()
                            .Text($"Total de notas: {vm.NotasCompartilhadas}");

                        if (vm.NotasPorDia.Count == 0)
                        {
                            coluna.Item().Text("Nenhum registro no período.");
                        }
                        else
                        {
                            foreach (var dia in vm.NotasPorDia)
                            {
                                coluna.Item().Text(
                                    $"{dia.DataExibicao}: {dia.Quantidade} nota(s)");
                            }
                        }
                    }

                    coluna.Item()
                        .PaddingTop(15)
                        .LineHorizontal(1)
                        .LineColor("#D0D9D6");

                    coluna.Item()
                        .Text($"Relatório gerado em {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(8)
                        .FontColor("#5A717A");
                });
            });
        }).GeneratePdf();
    }
}
