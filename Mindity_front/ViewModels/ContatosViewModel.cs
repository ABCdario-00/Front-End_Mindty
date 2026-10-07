using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class ContatosViewModel : BaseViewModel
{
    [ObservableProperty]
    private Contato? contatoEmergencia;

    [ObservableProperty]
    private bool temContatoEmergencia;

    [ObservableProperty]
    private bool semContatoEmergencia = true;

    [ObservableProperty]
    private bool isCarregando;

    public ObservableCollection<Contato>
        OutrosContatos
    { get; } = new();

    public async Task CarregarAsync()
    {
        if (IsCarregando)
            return;

        try
        {
            IsCarregando = true;

            var contatos =
                await App.Api.GetContatosAsync()
                ?? new List<Contato>();

            ContatoEmergencia =
                contatos.FirstOrDefault(c =>
                    c.IsEmergencia);

            TemContatoEmergencia =
                ContatoEmergencia != null;

            SemContatoEmergencia =
                !TemContatoEmergencia;

            OutrosContatos.Clear();

            foreach (var contato in contatos
                .Where(c => !c.IsEmergencia))
            {
                OutrosContatos.Add(contato);
            }
        }
        catch (Exception ex)
        {
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Contatos",
                    ex.Message,
                    "OK");
            }
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task AbrirContatoAsync(
        Contato contatoClicado)
    {
        if (contatoClicado == null ||
            Shell.Current == null)
            return;

        var parametros =
            new Dictionary<string, object>
            {
                {
                    "ContatoSelecionado",
                    contatoClicado
                }
            };

        await Shell.Current.GoToAsync(
            nameof(Views.ContatoDetalhePage),
            parametros);
    }

    [RelayCommand]
    private async Task AdicionarContatoAsync()
    {
        if (Shell.Current == null)
            return;

        var codigo =
            await Shell.Current.DisplayPromptAsync(
                "Adicionar contato",
                "Digite o código de compartilhamento da pessoa.",
                "Adicionar",
                "Cancelar",
                "MND-XXXX");

        if (string.IsNullOrWhiteSpace(codigo))
            return;

        var emergencia =
            await Shell.Current.DisplayAlertAsync(
                "Contato de emergência",
                "Deseja definir esta pessoa como seu contato de emergência?",
                "Sim",
                "Não");

        try
        {
            await App.Api.AdicionarContatoAsync(
                new AdicionarContatoRequest
                {
                    CodCompartilhamento =
                        codigo.Trim(),

                    IsEmergencia =
                        emergencia
                });

            await Shell.Current.DisplayAlertAsync(
                "Contatos",
                "Contato adicionado com sucesso.",
                "OK");

            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Contatos",
                ex.Message,
                "OK");
        }
    }
}