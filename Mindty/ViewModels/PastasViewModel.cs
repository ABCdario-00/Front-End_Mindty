using Mindty.Models;
using Mindty.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Mindty.ViewModels
{
    public class PastasViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;

        public ObservableCollection<Pasta> Pastas { get; set; } = new();

        private string nomePasta = string.Empty;

        public string NomePasta
        {
            get => nomePasta;
            set
            {
                nomePasta = value;
                OnPropertyChanged();
            }
        }

        public PastasViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task CarregarPastasAsync()
        {
            var pastas = await _apiService.ObterPastasAsync();

            Pastas.Clear();

            if (pastas == null)
                return;

            foreach (var pasta in pastas)
                Pastas.Add(pasta);
        }

        public async Task CriarPastaAsync()
        {
            if (string.IsNullOrWhiteSpace(NomePasta))
                return;

            var pasta = new Pasta
            {
                Nome = NomePasta.Trim()
            };

            await _apiService.CriarPastaAsync(pasta);

            NomePasta = string.Empty;

            await CarregarPastasAsync();
        }

        public async Task RenomearPastaAsync(Pasta pasta, string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
                return;

            pasta.Nome = novoNome.Trim();

            await _apiService.RenomearPastaAsync(pasta.Id, pasta);

            await CarregarPastasAsync();
        }

        public async Task ExcluirPastaAsync(Pasta pasta)
        {
            await _apiService.ExcluirPastaAsync(pasta.Id);

            Pastas.Remove(pasta);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? nome = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nome));
        }
    }
}
