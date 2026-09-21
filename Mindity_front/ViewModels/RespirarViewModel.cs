using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class RespirarViewModel : ObservableObject
{
    [ObservableProperty]
    private string _instrucaoAtual = "Pronto para começar?";

    [ObservableProperty]
    private string _tempoRestante = "🫁"; // Começa com o emoji, vira número depois

    [ObservableProperty]
    private string _textoBotao = "Iniciar";

    // Estas duas variáveis controlam o "Modo Minimalista"
    [ObservableProperty]
    private bool _isEmSessao = false;

    [ObservableProperty]
    private bool _isNotEmSessao = true;

    private bool _cancelarSessao = false;

    public RespirarViewModel()
    {
    }

    [RelayCommand]
    private async Task AlternarSessaoAsync()
    {
        if (_isEmSessao)
        {
            // O usuário clicou em Parar
            _cancelarSessao = true;
            return;
        }

        // O usuário clicou em Iniciar (Ativa o modo minimalista)
        _isEmSessao = true;
        _isNotEmSessao = false;
        _cancelarSessao = false;
        _textoBotao = "Parar";

        await IniciarCicloRespiracaoAsync();
    }

    private async Task IniciarCicloRespiracaoAsync()
    {
        // Fica em loop até o usuário clicar em "Parar"
        while (!_cancelarSessao)
        {
            // Ciclo 1: Inspirar (5 segundos)
            _instrucaoAtual = "Inspire...";
            for (int i = 5; i > 0; i--)
            {
                if (_cancelarSessao) break;
                _tempoRestante = i.ToString();
                await Task.Delay(1000); // Espera 1 segundo
            }

            if (_cancelarSessao) break;

            // Ciclo 2: Expirar (3 segundos)
            _instrucaoAtual = "Expire...";
            for (int i = 3; i > 0; i--)
            {
                if (_cancelarSessao) break;
                _tempoRestante = i.ToString();
                await Task.Delay(1000);
            }
        }

        // Resetar a tela quando a sessão terminar
        _isEmSessao = false;
        _isNotEmSessao = true;
        _instrucaoAtual = "Sessão finalizada. Muito bem!";
        _tempoRestante = "🫁";
        _textoBotao = "Iniciar";

        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Respiração", "Sessão finalizada. Como você se sente?", "OK");
        }
    }
}