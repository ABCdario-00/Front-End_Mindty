using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindty.Models;

namespace Mindty.ViewModels;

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

    private List<Pasta> _pastas = new();

    public bool PodeEditar =>
        !SomenteLeitura;

    public bool PodeExcluir =>
        !SomenteLeitura &&
        NotaAtual != null &&
        NotaAtual.Id > 0;

    public string NomePastaSelecionada
    {
        get
        {
            if (NotaAtual?.PastaId == null)
                return "Sem pasta";

            return _pastas.FirstOrDefault(
                p => p.Id == NotaAtual.PastaId)?.Nome
                ?? "Sem pasta";
        }
    }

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

    partial void OnNotaAtualChanged(Nota? value)
    {
        OnPropertyChanged(nameof(PodeExcluir));
        OnPropertyChanged(nameof(TituloPagina));
        OnPropertyChanged(nameof(NomePastaSelecionada));

        if (value != null)
            _ = CarregarPastasAsync();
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
            OnPropertyChanged(nameof(NomePastaSelecionada));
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

    [RelayCommand]
    private async Task MoverParaPastaAsync()
    {
        if (NotaAtual == null ||
            SomenteLeitura ||
            Shell.Current == null)
            return;

        try
        {
            _pastas = await App.Api.ObterPastasAsync()
                ?? new List<Pasta>();

            var pastas = _pastas;

            var opcoes = new List<string>
        {
            "Sem pasta"
        };

            opcoes.AddRange(
                pastas.Select(p => p.Nome));

            var escolha = await Shell.Current.DisplayActionSheetAsync(
                "Mover nota para",
                "Cancelar",
                null,
                opcoes.ToArray());

            if (string.IsNullOrWhiteSpace(escolha) ||
                escolha == "Cancelar")
                return;

            if (escolha == "Sem pasta")
            {
                NotaAtual.PastaId = null;
            }
            else
            {
                var indice = opcoes.IndexOf(escolha);

                if (indice > 0)
                    NotaAtual.PastaId = pastas[indice - 1].Id;
            }
            OnPropertyChanged(nameof(NomePastaSelecionada));

            OnPropertyChanged(nameof(NotaAtual));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Pastas",
                ex.Message,
                "OK");
        }
    }

    private async Task CarregarPastasAsync()
    {
        try
        {
            _pastas = await App.Api.ObterPastasAsync()
                ?? new List<Pasta>();

            OnPropertyChanged(nameof(NomePastaSelecionada));
        }
        catch
        {

        }
    }

}