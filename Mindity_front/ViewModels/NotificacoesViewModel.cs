using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using Mindity_front.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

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

    public ObservableCollection<Notificacao> Notificacoes { get; } = new();
    private bool _fechando;

    public async Task CarregarAsync()
    {
        if (IsCarregando || _fechando)
            return;

        try
        {
            IsCarregando = true;
            var notificacoes = await App.Api.GetNotificacoesAsync()
                ?? new List<Notificacao>();

            if (_fechando)
                return;

            Notificacoes.Clear();
            foreach (var notificacao in notificacoes)
                Notificacoes.Add(notificacao);

            AtualizarEstado();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/Notificacoes/Carregar] {ex}");
            if (!_fechando)
                await MostrarErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task AbrirNotificacaoAsync(Notificacao notificacao)
    {
        if (notificacao == null || _fechando)
            return;

        try
        {
            if (!notificacao.Lida)
            {
                await App.Api.MarcarNotificacaoLidaAsync(notificacao.Id);
                notificacao.Lida = true;
                AtualizarEstado();
            }

            if (_fechando)
                return;

            if (notificacao.Tipo == "SolicitacaoVinculo")
            {
                if (Shell.Current != null)
                {
                    var pagina = new Views.VinculosPage();
                    await Shell.Current.Navigation.PushModalAsync(pagina);
                }
                return;
            }

            if (notificacao.Tipo == "Emergencia")
            {
                if (notificacao.EmergenciaId is > 0)
                {
                    await NotificacaoNavigationService.AbrirEmergenciaAsync(
                        notificacao.EmergenciaId.Value);
                }
                else
                {
                    await MostrarMensagemAsync("Emergência",
                        "Esta notificação não possui um chamado associado.");
                }
                return;
            }

            await MostrarMensagemAsync(
                notificacao.Titulo, notificacao.Mensagem ?? string.Empty);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/Notificacoes/Abrir] {ex}");
            if (!_fechando)
                await MostrarErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task ExcluirAsync(Notificacao notificacao)
    {
        if (notificacao == null || _fechando)
            return;

        try
        {
            var pagina = ObterPaginaAtual();
            if (pagina == null)
                return;

            var confirmar = await pagina.DisplayAlertAsync(
                "Excluir notificação",
                "Deseja remover esta notificação da Caixa de entrada?",
                "Excluir", "Cancelar");

            if (!confirmar || _fechando)
                return;

            await App.Api.ExcluirNotificacaoAsync(notificacao.Id);
            Notificacoes.Remove(notificacao);
            AtualizarEstado();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task MarcarTodasLidasAsync()
    {
        if (!TemNaoLidas || _fechando)
            return;

        try
        {
            await App.Api.MarcarTodasNotificacoesLidasAsync();
            foreach (var notificacao in Notificacoes)
                notificacao.Lida = true;
            AtualizarEstado();
        }
        catch (Exception ex)
        {
            await MostrarErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (_fechando || Shell.Current == null)
            return;

        var navigation = Shell.Current.Navigation;

        // Não fecha outra página que tenha sido aberta por cima.
        if (navigation.ModalStack.LastOrDefault() is not Views.NotificacoesPage)
            return;

        _fechando = true;
        try
        {
            await navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/Notificacoes/Fechar] {ex}");
            _fechando = false;
            await MostrarErroAsync(
                "Não foi possível fechar a Caixa de entrada. Tente novamente.");
        }
    }

    private void AtualizarEstado()
    {
        QuantidadeNaoLidas = Notificacoes.Count(n => !n.Lida);
        TemNaoLidas = QuantidadeNaoLidas > 0;
        TemNotificacoes = Notificacoes.Count > 0;
        SemNotificacoes = !TemNotificacoes;
    }

    private static Page? ObterPaginaAtual()
    {
        var raiz = Application.Current?.Windows.FirstOrDefault()?.Page;
        return raiz?.Navigation.ModalStack.LastOrDefault() ?? raiz;
    }

    private static async Task MostrarMensagemAsync(string titulo, string mensagem)
    {
        try
        {
            var pagina = ObterPaginaAtual();
            if (pagina != null)
                await pagina.DisplayAlertAsync(titulo, mensagem, "OK");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mindity/Notificacoes/Alerta] {ex}");
        }
    }

    private static Task MostrarErroAsync(string mensagem)
    {
        return MostrarMensagemAsync("Caixa de entrada", mensagem);
    }
}