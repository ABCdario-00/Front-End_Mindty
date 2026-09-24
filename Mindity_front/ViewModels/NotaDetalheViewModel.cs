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
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        // Aqui, futuramente, entrará a chamada HTTP para a API do seu colega
        // ex: await _apiService.AtualizarNotaAsync(NotaAtual);

        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Sucesso", "Nota salva com sucesso!", "OK");
            await Shell.Current.GoToAsync(".."); // Volta para a lista
        }
    }
}