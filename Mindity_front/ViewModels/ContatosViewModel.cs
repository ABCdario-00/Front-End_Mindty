using CommunityToolkit.Mvvm.ComponentModel;
using Mindity_front.Models;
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
}