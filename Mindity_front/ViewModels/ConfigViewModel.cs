using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsModoCuidadorAtivo { get; set; }

    public ConfigViewModel()
    {
        IsModoCuidadorAtivo = false;
    }

    partial void OnIsModoCuidadorAtivoChanged(bool value)
    {
        // Pattern Matching: Atribui a variável "page" e já valida se não é nula
        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is Page page)
        {
            if (value)
                _ = page.DisplayAlertAsync("Modo Cuidador Ativo", "Novas abas liberadas.", "OK");
            else
                _ = page.DisplayAlertAsync("Modo Paciente", "A interface retornou ao modo padrão.", "OK");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is Page page)
        {
            await page.Navigation.PopModalAsync();
        }
    }
}