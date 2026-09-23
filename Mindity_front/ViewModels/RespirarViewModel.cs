using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class RespirarViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string InstrucaoAtual { get; set; } = "Pronto para começar?";

    [ObservableProperty]
    public partial string TempoRestante { get; set; } = "🫁";

    [ObservableProperty]
    public partial string TextoBotao { get; set; } = "Iniciar";

    [ObservableProperty]
    public partial bool IsEmSessao { get; set; } = false;

    [ObservableProperty]
    public partial bool IsNotEmSessao { get; set; } = true;

    private bool _cancelarSessao = false;

    [RelayCommand]
    private async Task AlternarSessaoAsync()
    {
        if (IsEmSessao)
        {
            _cancelarSessao = true;
            return;
        }

        IsEmSessao = true;
        IsNotEmSessao = false;
        _cancelarSessao = false;
        TextoBotao = "Parar";

        await IniciarCicloRespiracaoAsync();
    }

    private async Task IniciarCicloRespiracaoAsync()
    {
        while (!_cancelarSessao)
        {
            InstrucaoAtual = "Inspire...";
            for (int i = 5; i > 0; i--)
            {
                if (_cancelarSessao) break;
                TempoRestante = i.ToString();
                await Task.Delay(1000);
            }

            if (_cancelarSessao) break;

            InstrucaoAtual = "Expire...";
            for (int i = 3; i > 0; i--)
            {
                if (_cancelarSessao) break;
                TempoRestante = i.ToString();
                await Task.Delay(1000);
            }
        }

        IsEmSessao = false;
        IsNotEmSessao = true;
        InstrucaoAtual = "Sessão finalizada. Muito bem!";
        TempoRestante = "🫁";
        TextoBotao = "Iniciar";

        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page != null)
        {
            await Application.Current.Windows[0].Page.DisplayAlertAsync("Respiração", "Sessão finalizada.", "OK");
        }
    }
}