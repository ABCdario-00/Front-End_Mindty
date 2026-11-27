using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindty.Models;
using System.Collections.ObjectModel;

namespace Mindty.ViewModels;

public partial class NotasViewModel : ObservableObject
{
    [ObservableProperty]
    private bool exibindoMinhasNotas = true;

    [ObservableProperty]
    private bool exibindoAcompanhado;

    [ObservableProperty]
    private bool isCarregando;

    private readonly PastasViewModel _pastasViewModel;

    [ObservableProperty]
    private UsuarioVinculoResumo? acompanhadoSelecionado;

    public ObservableCollection<Nota> Notas { get; } = new();

    public ObservableCollection<Nota> NotasSemPasta { get; } = new();

    public ObservableCollection<PastaNotasViewModel> PastasComNotas { get; } = new();
    public ObservableCollection<NotasListaItem> ItensExibidos { get; } = new();

    public ObservableCollection<UsuarioVinculoResumo>
        Acompanhados
    { get; } = new();

    public NotasViewModel()
    {
        _pastasViewModel = new PastasViewModel(App.Api);
    }

    public async Task CarregarAsync()
    {
        if (IsCarregando)
            return;

        try
        {
            IsCarregando = true;

            await CarregarAcompanhadosAsync();

            if (ExibindoMinhasNotas)
                await CarregarMinhasNotasAsync();
            else
                await CarregarNotasDoAcompanhadoAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    private async Task CarregarAcompanhadosAsync()
    {
        var vinculos = await App.Api.GetAcompanhandoAsync()
            ?? new List<VinculoAceitoResponse>();

        var idSelecionado = AcompanhadoSelecionado?.Id;

        Acompanhados.Clear();

        foreach (var vinculo in vinculos)
            Acompanhados.Add(vinculo.Usuario);

        AcompanhadoSelecionado = idSelecionado.HasValue
            ? Acompanhados.FirstOrDefault(
                u => u.Id == idSelecionado.Value)
            : null;

        if (Acompanhados.Count == 0)
        {
            ExibindoMinhasNotas = true;
            ExibindoAcompanhado = false;
        }
    }

    private async Task CarregarMinhasNotasAsync()
    {
        var notas = await App.Api.GetMinhasNotasAsync()
            ?? new List<Nota>();

        var pastas = await App.Api.ObterPastasAsync()
            ?? new List<Pasta>();

        Notas.Clear();
        ItensExibidos.Clear();

        foreach (var pasta in pastas)
        {
            var notasDaPasta = notas.Where(
                n => n.PastaId == pasta.Id);

            var pastaViewModel = new PastaNotasViewModel(
                pasta,
                notasDaPasta);

            ItensExibidos.Add(
                new NotasListaItem(pastaViewModel));
        }

        foreach (var nota in notas)
            Notas.Add(nota);

        foreach (var nota in notas.Where(n => n.PastaId == null))
        {
            ItensExibidos.Add(
                new NotasListaItem(nota));
        }

    }

    public async Task CarregarNotasDoAcompanhadoAsync()
    {
        if (!ExibindoAcompanhado)
            return;

        if (AcompanhadoSelecionado == null)
        {
            Notas.Clear();
            ItensExibidos.Clear();
            return;
        }

        try
        {
            IsCarregando = true;

            var notas =
                await App.Api.GetNotasCompartilhadasAsync(
                    AcompanhadoSelecionado.Id)
                ?? new List<Nota>();

            AtualizarNotas(notas);

            ItensExibidos.Clear();

            foreach (var nota in notas)
            {
                ItensExibidos.Add(
                    new NotasListaItem(nota));
            }
        }
        catch (Exception ex)
        {
            Notas.Clear();
            await ExibirErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task MostrarMinhasNotasAsync()
    {
        ExibindoMinhasNotas = true;
        ExibindoAcompanhado = false;

        try
        {
            IsCarregando = true;
            await CarregarMinhasNotasAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
        finally
        {
            IsCarregando = false;
        }
    }

    [RelayCommand]
    private async Task MostrarNotasDoAcompanhadoAsync()
    {
        ExibindoMinhasNotas = false;
        ExibindoAcompanhado = true;

        await CarregarNotasDoAcompanhadoAsync();
    }

    [RelayCommand]
    private async Task AbrirNotaAsync(Nota notaClicada)
    {
        if (notaClicada == null ||
            Shell.Current == null)
            return;

        var parametros = new Dictionary<string, object>
        {
            { "NotaSelecionada", notaClicada },
            { "SomenteLeitura", ExibindoAcompanhado }
        };

        await Shell.Current.GoToAsync(
            nameof(Views.NotaDetalhePage),
            parametros);
    }

    [RelayCommand]
    private async Task CriarNovaNotaAsync()
    {
        if (Shell.Current == null)
            return;

        var agora = DateTime.Now;

        var novaNota = new Nota
        {
            Titulo = string.Empty,
            Conteudo = string.Empty,

            DataCriacao = DateOnly.FromDateTime(agora),
            HoraCriacao = TimeOnly.FromDateTime(agora),

            DataModificacao = DateOnly.FromDateTime(agora),
            HoraModificacao = TimeOnly.FromDateTime(agora),

            IsCompartilhada = false
        };

        var parametros = new Dictionary<string, object>
        {
            { "NotaSelecionada", novaNota },
            { "SomenteLeitura", false }
        };

        await Shell.Current.GoToAsync(
            nameof(Views.NotaDetalhePage),
            parametros);
    }

    private void AtualizarNotas(IEnumerable<Nota> notas)
    {
        Notas.Clear();

        foreach (var nota in notas)
            Notas.Add(nota);
    }

    private static async Task ExibirErroAsync(string mensagem)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Notas",
                mensagem,
                "OK");
        }
    }

    [RelayCommand]
    private async Task CriarPastaAsync()
    {
        if (Shell.Current == null || !ExibindoMinhasNotas)
            return;

        var nome = await Shell.Current.DisplayPromptAsync(
            "Nova pasta",
            "Digite o nome da pasta:",
            accept: "Criar",
            cancel: "Cancelar",
            maxLength: 40);

        if (string.IsNullOrWhiteSpace(nome))
            return;

        try
        {
            _pastasViewModel.NomePasta = nome.Trim();

            await _pastasViewModel.CriarPastaAsync();

            await CarregarMinhasNotasAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task RenomearPastaAsync(
        PastaNotasViewModel pastaItem)
    {
        if (pastaItem == null || Shell.Current == null)
            return;

        var nome = await Shell.Current.DisplayPromptAsync(
            "Renomear pasta",
            "Digite o novo nome:",
            accept: "Salvar",
            cancel: "Cancelar",
            maxLength: 40,
            initialValue: pastaItem.Pasta.Nome);

        if (string.IsNullOrWhiteSpace(nome))
            return;

        try
        {
            await _pastasViewModel.RenomearPastaAsync(
                pastaItem.Pasta,
                nome);

            await CarregarMinhasNotasAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }

    [RelayCommand]
    private async Task ExcluirPastaAsync(
        PastaNotasViewModel pastaItem)
    {
        if (pastaItem == null || Shell.Current == null)
            return;

        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Excluir pasta",
            $"Deseja realmente excluir a pasta \"{pastaItem.Pasta.Nome}\"?",
            "Excluir",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await _pastasViewModel.ExcluirPastaAsync(
                pastaItem.Pasta);

            await CarregarMinhasNotasAsync();
        }
        catch (Exception ex)
        {
            await ExibirErroAsync(ex.Message);
        }
    }
}