using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;

namespace Mindity_front.ViewModels;

[QueryProperty(
    nameof(NotaAtual),
    "NotaSelecionada")]
[QueryProperty(
    nameof(SomenteLeitura),
    "SomenteLeitura")]
public partial class NotaDetalheViewModel : ObservableObject
{
    [ObservableProperty]
    private Nota? notaAtual;

    [ObservableProperty]
    private bool somenteLeitura;

    public bool PodeEditar =>
        !SomenteLeitura;

    public bool PodeExcluir =>
        !SomenteLeitura &&
        NotaAtual != null &&
        NotaAtual.Id > 0;

    public string TituloPagina
    {
        get
        {
            if (NotaAtual?.Id == 0)
                return "Nova Nota";

            return SomenteLeitura
                ? "Visualizar Nota"
                : "Editar Nota";
        }
    }

    partial void OnNotaAtualChanged(
        Nota? value)
    {
        OnPropertyChanged(
            nameof(PodeExcluir));

        OnPropertyChanged(
            nameof(TituloPagina));
    }

    partial void OnSomenteLeituraChanged(
        bool value)
    {
        OnPropertyChanged(
            nameof(PodeEditar));

        OnPropertyChanged(
            nameof(PodeExcluir));

        OnPropertyChanged(
            nameof(TituloPagina));
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        if (NotaAtual == null ||
            SomenteLeitura ||
            Shell.Current == null)
            return;

        if (string.IsNullOrWhiteSpace(
            NotaAtual.Titulo))
        {
            await Shell.Current.DisplayAlertAsync(
                "Nota",
                "Informe um título para a nota.",
                "OK");

            return;
        }

        NotaAtual.Titulo =
            NotaAtual.Titulo.Trim();

        if (NotaAtual.Titulo.Length > 40)
        {
            await Shell.Current.DisplayAlertAsync(
                "Nota",
                "O título deve ter no máximo 40 caracteres.",
                "OK");

            return;
        }

        try
        {
            if (NotaAtual.Id == 0)
            {
                await App.Api.CriarNotaAsync(
                    NotaAtual);
            }
            else
            {
                await App.Api.AtualizarNotaAsync(
                    NotaAtual.Id,
                    NotaAtual);
            }

            await Shell.Current.DisplayAlertAsync(
                "Nota",
                "Nota salva com sucesso.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Nota",
                ex.Message,
                "OK");
        }
    }

    [RelayCommand]
    private async Task ExcluirAsync()
    {
        if (NotaAtual == null ||
            NotaAtual.Id <= 0 ||
            SomenteLeitura ||
            Shell.Current == null)
            return;

        var confirmar =
            await Shell.Current.DisplayAlertAsync(
                "Excluir nota",
                "Deseja excluir esta nota definitivamente?",
                "Excluir",
                "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await App.Api.RemoverNotaAsync(
                NotaAtual.Id);

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Nota",
                ex.Message,
                "OK");
        }
    }

    [RelayCommand]
    private async Task VoltarAsync()
    {
        if (Shell.Current != null)
            await Shell.Current.GoToAsync("..");
    }
}