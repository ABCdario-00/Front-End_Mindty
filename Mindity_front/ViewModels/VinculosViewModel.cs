using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace Mindity_front.ViewModels;

public partial class VinculosViewModel : ObservableObject
{
    // Seu próprio código para os outros adicionarem
    [ObservableProperty]
    public partial string MeuCodigo { get; set; } = "MND-4X9P";

    [ObservableProperty]
    public partial string? CodigoBusca { get; set; }

    [ObservableProperty]
    public partial bool IsUsuarioEncontrado { get; set; }

    [ObservableProperty]
    public partial string? UsuarioEncontradoNome { get; set; }

    [ObservableProperty]
    public partial string? RelacaoDefinida { get; set; }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.Navigation.PopModalAsync(); // Volta para a tela de Config
        }
    }

    [RelayCommand]
    private async Task CopiarCodigoAsync()
    {
        await Clipboard.Default.SetTextAsync(MeuCodigo);
        if (Shell.Current != null)
            await Shell.Current.DisplayAlertAsync("Copiado", "Seu código de convite foi copiado!", "OK");
    }

    // Banco de dados falso para testar a funcionalidade
    private readonly List<(string Codigo, string Nome)> _bancoUsuariosMock = new()
    {
        ("MND-1234", "Kevin"),
        ("MND-9A2X", "Ana Clara"),
        ("MND-55BB", "Juliana Silva")
    };

    [RelayCommand]
    private async Task BuscarCodigoAsync()
    {
        if (string.IsNullOrWhiteSpace(CodigoBusca)) return;

        IsUsuarioEncontrado = false;
        UsuarioEncontradoNome = string.Empty;

        // Procura no banco falso ignorando maiúsculas/minúsculas
        var usuario = _bancoUsuariosMock.FirstOrDefault(u => u.Codigo.Equals(CodigoBusca.Trim(), System.StringComparison.OrdinalIgnoreCase));

        if (usuario != default)
        {
            UsuarioEncontradoNome = $"{usuario.Nome} ({usuario.Codigo})";
            IsUsuarioEncontrado = true;
        }
        else
        {
            if (Shell.Current != null)
                await Shell.Current.DisplayAlertAsync("Não Encontrado", "Nenhum usuário possui este código.", "OK");
        }
    }

    [RelayCommand]
    private async Task EnviarConviteAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Convite Enviado", $"Convite enviado para {UsuarioEncontradoNome} como '{RelacaoDefinida}'.", "OK");

            CodigoBusca = string.Empty;
            UsuarioEncontradoNome = string.Empty;
            RelacaoDefinida = string.Empty;
            IsUsuarioEncontrado = false;
        }
    }
}