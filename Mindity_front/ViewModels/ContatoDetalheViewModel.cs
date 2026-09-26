using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

[QueryProperty(nameof(ContatoAtual), "ContatoSelecionado")]
public partial class ContatoDetalheViewModel : ObservableObject
{
    [ObservableProperty]
    public partial Contato? ContatoAtual { get; set; }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Sucesso", "Contato salvo com sucesso!", "OK");
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}