using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class ContatosViewModel : BaseViewModel
{
    [ObservableProperty]
    public partial Contato? ContatoEmergencia { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<Contato>? OutrosContatos { get; set; }

    public ContatosViewModel()
    {
        ContatoEmergencia = new Contato
        {
            NomeExibicao = "Mãe",
            NomeOriginal = "Juliana Silva de Souza",
            CodigoAmizade = "MND-782A",
            IsEmergencia = true
        };

        OutrosContatos = new ObservableCollection<Contato>
        {
            new Contato
            {
                NomeExibicao = "Pedro Augusto",
                NomeOriginal = "Pedro Augusto Almeida",
                CodigoAmizade = "MND-123B",
                IsEmergencia = false
            },

            new Contato
            {
                NomeExibicao = "Pai",
                NomeOriginal = "Roberto Carlos Almeida",
                CodigoAmizade = "MND-999Z",
                IsEmergencia = false
            }
        };
    }

    [RelayCommand]
    private async Task AbrirContatoAsync(Contato contatoClicado)
    {
        if (contatoClicado == null)
            return;

        var parametros = new Dictionary<string, object>
        {
            { "ContatoSelecionado", contatoClicado }
        };

        await Shell.Current.GoToAsync(
            nameof(Views.ContatoDetalhePage),
            parametros
        );
    }

    [RelayCommand]
    private async Task AdicionarContatoAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Adicionar",
                "Abrindo tela de novo contato...",
                "OK"
            );
        }
    }
}