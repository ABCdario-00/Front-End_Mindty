using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class NotasViewModel : ObservableObject
{
    [ObservableProperty]
    private bool exibindoMinhasNotas = true;

    [ObservableProperty]
    private bool exibindoAcompanhado;

    [ObservableProperty]
    private bool isCarregando;

    [ObservableProperty]
    private UsuarioVinculoResumo? acompanhadoSelecionado;

    public ObservableCollection<Nota> Notas { get; } =
        new();

    public ObservableCollection<UsuarioVinculoResumo>
        Acompanhados
    { get; } = new();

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
        var vinculos =
            await App.Api.GetAcompanhandoAsync()
            ?? new List<VinculoAceitoResponse>();

        var idSelecionado =
            AcompanhadoSelecionado?.Id;

        Acompanhados.Clear();

        foreach (var vinculo in vinculos)
            Acompanhados.Add(vinculo.Usuario);

        if (idSelecionado != null)
        {
            AcompanhadoSelecionado =
                Acompanhados.FirstOrDefault(u =>
                    u.Id == idSelecionado);
        }

        if (AcompanhadoSelecionado == null &&
            Acompanhados.Count > 0)
        {
            AcompanhadoSelecionado =
                Acompanhados[0];
        }
    }

    private async Task CarregarMinhasNotasAsync()
    {
        var notas =
            await App.Api.GetMinhasNotasAsync()
            ?? new List<Nota>();

        AtualizarNotas(notas);
    }

    public async Task CarregarNotasDoAcompanhadoAsync()
    {
        if (!ExibindoAcompanhado)
            return;

        if (AcompanhadoSelecionado == null)
        {
            Notas.Clear();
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
    private async Task AbrirNotaAsync(
        Nota notaClicada)
    {
        if (notaClicada == null ||
            Shell.Current == null)
            return;

        var parametros =
            new Dictionary<string, object>
            {
                {
                    "NotaSelecionada",
                    notaClicada
                },
                {
                    "SomenteLeitura",
                    ExibindoAcompanhado
                }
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

            DataCriacao =
                DateOnly.FromDateTime(agora),

            HoraCriacao =
                TimeOnly.FromDateTime(agora),

            DataModificacao =
                DateOnly.FromDateTime(agora),

            HoraModificacao =
                TimeOnly.FromDateTime(agora),

            IsCompartilhada = false
        };

        var parametros =
            new Dictionary<string, object>
            {
                {
                    "NotaSelecionada",
                    novaNota
                },
                {
                    "SomenteLeitura",
                    false
                }
            };

        await Shell.Current.GoToAsync(
            nameof(Views.NotaDetalhePage),
            parametros);
    }

    private void AtualizarNotas(
        IEnumerable<Nota> notas)
    {
        Notas.Clear();

        foreach (var nota in notas)
            Notas.Add(nota);
    }

    private static async Task ExibirErroAsync(
        string mensagem)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Notas",
                mensagem,
                "OK");
        }
    }
}