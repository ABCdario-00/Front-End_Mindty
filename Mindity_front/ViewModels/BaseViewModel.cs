using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [RelayCommand]
    protected async Task AbrirConfiguracoesAsync()
    {
        if (Application.Current?.Windows.Count > 0 &&
            Application.Current.Windows[0].Page is Page page)
        {
            await page.Navigation.PushModalAsync(new Views.ConfigPage());
        }
    }

    [RelayCommand]
    protected async Task AcionarEmergenciaAsync()
    {
        if (Application.Current?.Windows.Count > 0 &&
            Application.Current.Windows[0].Page is Page page)
        {
            await page.DisplayAlertAsync(
                "Emergência",
                "Acionando contato de emergência...",
                "OK"
            );
        }
    }
}