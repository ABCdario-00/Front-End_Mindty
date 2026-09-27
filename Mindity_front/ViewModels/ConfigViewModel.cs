using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    [RelayCommand]
    private async Task AbrirVinculosAsync()
    {
        if (Shell.Current != null)
        {
            // Abre a tela de Vínculos como Modal, assim as abas de baixo continuam escondidas
            await Shell.Current.Navigation.PushModalAsync(new Views.VinculosPage());
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation.PopModalAsync();
        }
    }
}