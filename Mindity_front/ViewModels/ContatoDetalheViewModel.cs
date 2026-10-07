using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;

namespace Mindity_front.ViewModels;

[QueryProperty(
    nameof(ContatoAtual),
    "ContatoSelecionado")]
public partial class ContatoDetalheViewModel
    : BaseViewModel
{
    [ObservableProperty]
    private Contato? contatoAtual;

    [RelayCommand]
    private async Task SalvarAsync()
    {
        if (ContatoAtual == null ||
            Shell.Current == null)
            return;

        try
        {
            await App.Api.AtualizarContatoAsync(
                ContatoAtual.Id,
                new AtualizarContatoRequest
                {
                    Apelido =
                        ContatoAtual.Apelido,

                    IsEmergencia =
                        ContatoAtual.IsEmergencia
                });

            await Shell.Current.DisplayAlertAsync(
                "Contato",
                "Contato salvo com sucesso.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Contato",
                ex.Message,
                "OK");
        }
    }

    [RelayCommand]
    private async Task ExcluirAsync()
    {
        if (ContatoAtual == null ||
            Shell.Current == null)
            return;

        var confirmar =
            await Shell.Current.DisplayAlertAsync(
                "Remover contato",
                $"Deseja remover {ContatoAtual.NomeExibicao} dos seus contatos?",
                "Remover",
                "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api.RemoverContatoAsync(
                ContatoAtual.Id);

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Contato",
                ex.Message,
                "OK");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
            await Shell.Current.GoToAsync("..");
    }
}