using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class VinculosViewModel : ObservableObject
{
    [ObservableProperty]
    private string meuCodigo = string.Empty;

    [ObservableProperty]
    private string codigoBusca = string.Empty;

    [ObservableProperty]
    private string papelSelecionado = "Acompanhante";

    [ObservableProperty]
    private bool isCarregando;

    public IReadOnlyList<string> Papeis { get; } =
        new[]
        {
            "Acompanhante",
            "Acompanhado"
        };

    public ObservableCollection<SolicitacaoVinculoPendente>
        Pendentes
    { get; } = new();

    public ObservableCollection<SolicitacaoVinculoEnviada>
        Enviadas
    { get; } = new();

    public ObservableCollection<VinculoAceitoResponse>
        Acompanhando
    { get; } = new();

    public ObservableCollection<VinculoAceitoResponse>
        MeusAcompanhantes
    { get; } = new();

    public async Task CarregarAsync()
    {
        if (IsCarregando)
            return;

        try
        {
            IsCarregando = true;

            var usuarioTask =
                App.Api.GetUsuarioAtualAsync();

            var pendentesTask =
                App.Api.GetSolicitacoesPendentesAsync();

            var enviadasTask =
                App.Api.GetSolicitacoesEnviadasAsync();

            var acompanhandoTask =
                App.Api.GetAcompanhandoAsync();

            var acompanhantesTask =
                App.Api.GetSendoAcompanhadoAsync();

            await Task.WhenAll(
                usuarioTask,
                pendentesTask,
                enviadasTask,
                acompanhandoTask,
                acompanhantesTask);

            var usuario = await usuarioTask;

            MeuCodigo =
                usuario?.CodCompartilhamento
                ?? string.Empty;

            AtualizarColecao(
                Pendentes,
                await pendentesTask ?? new());

            AtualizarColecao(
                Enviadas,
                await enviadasTask ?? new());

            AtualizarColecao(
                Acompanhando,
                await acompanhandoTask ?? new());

            AtualizarColecao(
                MeusAcompanhantes,
                await acompanhantesTask ?? new());

            if (Shell.Current is AppShell appShell)
            {
                appShell.DefinirVisibilidadeEstatisticas(
                    Acompanhando.Count > 0);
            }
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task CopiarCodigoAsync()
    {
        if (string.IsNullOrWhiteSpace(MeuCodigo))
            return;

        await Clipboard.Default
            .SetTextAsync(MeuCodigo);

        await MostrarAsync(
            "Código",
            "Código copiado.",
            "OK");
    }

    [RelayCommand]
    private async Task EnviarSolicitacaoAsync()
    {
        if (string.IsNullOrWhiteSpace(CodigoBusca))
        {
            await MostrarAsync(
                "Vínculos",
                "Informe o código da outra pessoa.",
                "OK");

            return;
        }

        try
        {
            await App.Api.SolicitarVinculoAsync(
                new SolicitarVinculoRequest
                {
                    CodCompartilhamento =
                        CodigoBusca.Trim(),

                    PapelSolicitante =
                        PapelSelecionado
                });

            CodigoBusca = string.Empty;

            await MostrarAsync(
                "Vínculos",
                "Solicitação enviada com sucesso.",
                "OK");

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task AceitarAsync(
        SolicitacaoVinculoPendente solicitacao)
    {
        if (solicitacao == null)
            return;

        try
        {
            await App.Api.AceitarVinculoAsync(
                solicitacao.Id);

            await MostrarAsync(
                "Vínculos",
                "Solicitação aceita.",
                "OK");

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task RecusarAsync(
        SolicitacaoVinculoPendente solicitacao)
    {
        if (solicitacao == null)
            return;

        var confirmar =
            await ConfirmarAsync(
                "Recusar solicitação",
                $"Deseja recusar a solicitação de {solicitacao.Solicitante.Nome}?",
                "Recusar",
                "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api.RecusarVinculoAsync(
                solicitacao.Id);

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task RemoverAsync(
        VinculoAceitoResponse vinculo)
    {
        if (vinculo == null)
            return;

        var confirmar =
            await ConfirmarAsync(
                "Remover vínculo",
                $"Deseja remover o vínculo com {vinculo.Usuario.Nome}?",
                "Remover",
                "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api.RemoverVinculoAsync(
                vinculo.VinculoId);

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation
                .PopModalAsync();
        }
    }

    private static void AtualizarColecao<T>(
        ObservableCollection<T> colecao,
        IEnumerable<T> itens)
    {
        colecao.Clear();

        foreach (var item in itens)
            colecao.Add(item);
    }

    private static async Task MostrarAsync(
        string titulo,
        string mensagem,
        string botao)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync(
                titulo,
                mensagem,
                botao);
        }
    }

    private static async Task<bool> ConfirmarAsync(
        string titulo,
        string mensagem,
        string aceitar,
        string cancelar)
    {
        if (Shell.Current == null)
            return false;

        return await Shell.Current.DisplayAlertAsync(
            titulo,
            mensagem,
            aceitar,
            cancelar);
    }

    private static Task ExibirErroAsync(
        string mensagem)
    {
        return MostrarAsync(
            "Vínculos",
            mensagem,
            "OK");
    }
}