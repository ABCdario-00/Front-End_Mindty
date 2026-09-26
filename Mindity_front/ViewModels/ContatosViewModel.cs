using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Mindity_front.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class ContatosViewModel : ObservableObject
{
    [ObservableProperty]
    public partial Contato? ContatoEmergencia { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<Contato>? OutrosContatos { get; set; }

    public ContatosViewModel()
    {
        ContatoEmergencia = new Contato
        {
            NomeExibicao = "Juliana Silva",
            Relacao = "Mãe",
            IsEmergencia = true
        };

        OutrosContatos = new ObservableCollection<Contato>
        {
            new Contato { NomeExibicao = "Pedro Augusto", Relacao = "Irmão", IsEmergencia = false },
            new Contato { NomeExibicao = "Roberto Almeida", Relacao = "Pai", IsEmergencia = false }
        };

    }

    [RelayCommand]
    private async Task AbrirContatoAsync(Contato contatoClicado)
    {
        if (contatoClicado == null) return;

        var parametros = new Dictionary<string, object>
        {
            { "ContatoSelecionado", contatoClicado }
        };

        await Shell.Current.GoToAsync(nameof(Views.ContatoDetalhePage), parametros);
    }

    [RelayCommand]
    private async Task AdicionarContatoAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Adicionar", "Abrindo tela de novo contato...", "OK");
        }
    }
}