using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

// O namespace agora usa ponto e vírgula. Isso economiza recuos e é o padrão moderno.
namespace Mindity_front.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    public HomeViewModel()
    {
    }

    [RelayCommand]
    private async Task AcionarEmergenciaAsync()
    {
        // Padrão moderno do .NET 10 usando o Shell ativo
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("SOS Enviado", "O seu contato de emergência foi notificado.", "OK");
        }
    }

    [RelayCommand]
    private async Task AbrirConfiguracoesAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Configurações", "Abrindo o menu de configurações...", "OK");
        }
    }
}