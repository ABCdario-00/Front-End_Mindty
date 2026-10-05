using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Mindity_front.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    [RelayCommand]
    private async Task AbrirContaAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation
                .PushModalAsync(
                    new Views.ContaPage());
        }
    }

    [RelayCommand]
    private async Task AbrirVinculosAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation
                .PushModalAsync(
                    new Views.VinculosPage());
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation
                .PopModalAsync();
        }
    }
}