using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class ContatosViewModel : ObservableObject
{
    // A anotação [ObservableProperty] gera o código automático para atualizar a tela
    [ObservableProperty]
    private Contato _contatoEmergencia;

    [ObservableProperty]
    private ObservableCollection<Contato> _outrosContatos;

    public ContatosViewModel()
    {
        // Simulando dados vindos do banco (Mocks)
        _contatoEmergencia = new Contato
        {
            NomeExibicao = "Juliana Silva",
            Relacao = "Mãe",
            IsEmergencia = true
        };

        _outrosContatos = new ObservableCollection<Contato>
        {
            new Contato { NomeExibicao = "Pedro Augusto", Relacao = "Irmão", IsEmergencia = false },
            new Contato { NomeExibicao = "Roberto Almeida", Relacao = "Pai", IsEmergencia = false }
        };
    }

    [RelayCommand]
    private async Task AdicionarContatoAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Novo Contato", "Abrindo tela para adicionar contato...", "OK");
        }
    }
}