using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System;
using System.Collections.Generic;       // <-- Isso faz o Dictionary funcionar
using System.Collections.ObjectModel;   // <-- Isso faz o ObservableCollection funcionar
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class NotasViewModel : ObservableObject
{
    [ObservableProperty]
    public partial ObservableCollection<Nota>? MinhasNotas { get; set; }

    public NotasViewModel()
    {
        MinhasNotas = new ObservableCollection<Nota>
        {
            new Nota { Id = 1, Titulo = "Dia de autocuidado", Conteudo = "Reservei um tempo.", DataCriacao = DateTime.Now.AddDays(-1) },
            new Nota { Id = 2, Titulo = "Gratidão do dia", Conteudo = "Sou grato por hoje.", DataCriacao = DateTime.Now.AddDays(-2) }
        };
    }

    [RelayCommand]
    private async Task CriarNovaNotaAsync()
    {
        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is Page page)
        {
            await page.DisplayAlertAsync("Nova Nota", "Abrindo o editor...", "OK");
        }
    }

    [RelayCommand]
    private async Task AbrirNotaAsync(Nota notaClicada)
    {
        if (notaClicada == null) return;

        var parametros = new Dictionary<string, object>
        {
            { "NotaSelecionada", notaClicada }
        };

        await Shell.Current.GoToAsync(nameof(Views.NotaDetalhePage), parametros);
    }
}