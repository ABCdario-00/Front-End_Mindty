using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Mindity_front.ViewModels;

public partial class NotasViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Nota> _minhasNotas;

    public NotasViewModel()
    {
        // Gerando datas retroativas simuladas para o teste
        _minhasNotas = new ObservableCollection<Nota>
        {
            new Nota
            {
                Id = 1,
                Titulo = "Dia de autocuidado",
                Conteudo = "Reservei um tempo só para cuidar de mim hoje. Respirei fundo e me desconectei um pouco das redes.",
                DataCriacao = DateTime.Now.AddDays(-1)
            },
            new Nota
            {
                Id = 2,
                Titulo = "Gratidão do dia",
                Conteudo = "Sou grato pelas pequenas coisas: um café quentinho, um sorriso e ter conseguido finalizar aquele trabalho.",
                DataCriacao = DateTime.Now.AddDays(-2)
            },
            new Nota
            {
                Id = 3,
                Titulo = "Pensamentos da noite",
                Conteudo = "Hoje foi um dia desafiador, mas aprendi a ser mais paciente comigo mesmo nos momentos de estresse.",
                DataCriacao = DateTime.Now.AddDays(-4)
            }
        };
    }

    [RelayCommand]
    private async Task CriarNovaNota()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Nova Nota", "Abrindo o editor de texto...", "OK");
        }
    }
}