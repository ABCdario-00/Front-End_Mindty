using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

[QueryProperty(nameof(NotaAtual), "NotaSelecionada")]
public partial class NotaDetalheViewModel : ObservableObject
{
    [ObservableProperty]
    public partial Nota? NotaAtual { get; set; }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}