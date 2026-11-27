using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindty.Models;
using System.Collections.ObjectModel;

namespace Mindty.ViewModels;

public partial class PastaNotasViewModel : ObservableObject
{
    public Pasta Pasta { get; }

    public ObservableCollection<Nota> Notas { get; } = new();

    [ObservableProperty]
    private bool expandida;

    public PastaNotasViewModel(
        Pasta pasta,
        IEnumerable<Nota> notas)
    {
        Pasta = pasta;

        foreach (var nota in notas)
            Notas.Add(nota);
    }

    [RelayCommand]
    private void AlternarExpansao()
    {
        Expandida = !Expandida;
    }
}