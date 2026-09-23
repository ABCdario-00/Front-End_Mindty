using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    [RelayCommand]
    private async Task BotaoSOSAsync()
    {
        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is Page page)
        {
            await page.DisplayAlertAsync("SOS", "Ligando para o Contato de Emergência...", "OK");
        }
    }

    [RelayCommand]
    private async Task AbrirConfiguracoesAsync()
    {
        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is Page page)
        {
            await page.Navigation.PushModalAsync(new Views.ConfigPage());
        }
    }
}