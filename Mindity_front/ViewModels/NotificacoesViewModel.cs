using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class NotificacoesViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsCarregando { get; set; }

    [ObservableProperty]
    public partial bool TemNotificacoes { get; set; }

    [ObservableProperty]
    public partial bool SemNotificacoes { get; set; } = true;

    [ObservableProperty]
    public partial int QuantidadeNaoLidas { get; set; }

    [ObservableProperty]
    public partial bool TemNaoLidas { get; set; }

    public ObservableCollection<Notificacao>
        Notificacoes
    { get; } = new();

    public async Task CarregarAsync()
    {
        if (IsCarregando)
            return;

        try
        {
            IsCarregando = true;

            var notificacoes =
                await App.Api.GetNotificacoesAsync()
                ?? new List<Notificacao>();

            Notificacoes.Clear();

            foreach (var notificacao in notificacoes)
                Notificacoes.Add(notificacao);

            AtualizarEstado();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task AbrirNotificacaoAsync(
        Notificacao notificacao)
    {
        if (notificacao == null)
            return;

        try
        {
            if (!notificacao.Lida)
            {
                await App.Api
                    .MarcarNotificacaoLidaAsync(
                        notificacao.Id);

                notificacao.Lida = true;
                AtualizarEstado();
            }

            if (notificacao.Tipo ==
                "SolicitacaoVinculo")
            {
                await AbrirVinculosAsync();
                return;
            }

            if (notificacao.Tipo ==
                "Emergencia")
            {
                await MostrarMensagemAsync(
                    "Emergência",
                    notificacao.Mensagem
                    ?? "Alerta de emergência recebido.");

                await CarregarAsync();
                return;
            }

            await MostrarMensagemAsync(
                notificacao.Titulo,
                notificacao.Mensagem
                ?? string.Empty);

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task ExcluirAsync(
        Notificacao notificacao)
    {
        if (notificacao == null)
            return;

        var pagina =
            ObterPaginaAtual();

        if (pagina == null)
            return;

        var confirmar =
            await pagina.DisplayAlertAsync(
                "Excluir notificação",
                "Deseja remover esta notificação da Caixa de entrada?",
                "Excluir",
                "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api
                .ExcluirNotificacaoAsync(
                    notificacao.Id);

            Notificacoes.Remove(
                notificacao);

            AtualizarEstado();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(
                ex.Message);
        }
    }

    [RelayCommand]
    private async Task MarcarTodasLidasAsync()
    {
        if (!TemNaoLidas)
            return;

        try
        {
            await App.Api
                .MarcarTodasNotificacoesLidasAsync();

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(
                ex.Message);
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current == null)
            return;

        if (Shell.Current.Navigation
            .ModalStack.Count > 0)
        {
            await Shell.Current.Navigation
                .PopModalAsync();

            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private void AtualizarEstado()
    {
        QuantidadeNaoLidas =
            Notificacoes.Count(
                n => !n.Lida);

        TemNaoLidas =
            QuantidadeNaoLidas > 0;

        TemNotificacoes =
            Notificacoes.Count > 0;

        SemNotificacoes =
            !TemNotificacoes;
    }

    private static async Task AbrirVinculosAsync()
    {
        if (Shell.Current == null)
            return;

        await Shell.Current.Navigation
            .PushModalAsync(
                new Views.VinculosPage());
    }

    private static Page? ObterPaginaAtual()
    {
        return Application.Current?
            .Windows
            .FirstOrDefault()?
            .Page;
    }

    private static async Task MostrarMensagemAsync(
        string titulo,
        string mensagem)
    {
        var pagina =
            ObterPaginaAtual();

        if (pagina == null)
            return;

        await pagina.DisplayAlertAsync(
            titulo,
            mensagem,
            "OK");
    }

    private static Task MostrarErroAsync(
        string mensagem)
    {
        return MostrarMensagemAsync(
            "Caixa de entrada",
            mensagem);
    }
}