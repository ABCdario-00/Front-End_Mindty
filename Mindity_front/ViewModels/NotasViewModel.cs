using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mindity_front.Models;
using System.Collections.ObjectModel;

namespace Mindity_front.ViewModels;

public partial class NotasViewModel : ObservableObject
{
    // ID fictício do usuário atual.
    // Futuramente será obtido pela API/autenticação.
    private const int MeuUsuarioId = 1;


    // =========================================================
    // LISTA DE NOTAS EXIBIDA NA TELA
    // =========================================================

    [ObservableProperty]
    private ObservableCollection<Nota> notas = new();


    // =========================================================
    // CONTROLE DAS ABAS
    // =========================================================

    [ObservableProperty]
    private bool exibindoMinhasNotas = true;

    [ObservableProperty]
    private bool exibindoAcompanhado = false;


    // =========================================================
    // ACOMPANHADOS
    // =========================================================

    [ObservableProperty]
    private ObservableCollection<Usuario> acompanhados = new();

    [ObservableProperty]
    private Usuario? acompanhadoSelecionado;


    // =========================================================
    // USUÁRIOS MOCK
    // =========================================================

    private readonly List<Usuario> usuarios = new()
    {
        new Usuario
        {
            Id = 1,
            Nome = "Meu usuário",
            CodigoConta = "USER001"
        },

        new Usuario
        {
            Id = 2,
            Nome = "Lucas Mendes",
            CodigoConta = "USER002"
        },

        new Usuario
        {
            Id = 3,
            Nome = "Ana Clara",
            CodigoConta = "USER003"
        }
    };


    // =========================================================
    // NOTAS MOCK
    // =========================================================

    private readonly List<Nota> todasAsNotas = new()
    {
        // Minhas notas

        new Nota
        {
            Id = 1,
            UsuarioId = 1,
            Titulo = "Dia de autocuidado",
            Conteudo = "Reservei um tempo para cuidar de mim.",
            DataCriacao = DateTime.Now.AddDays(-1),
            IsCompartilhada = false
        },

        new Nota
        {
            Id = 2,
            UsuarioId = 1,
            Titulo = "Gratidão do dia",
            Conteudo = "Sou grato pelas pequenas coisas de hoje.",
            DataCriacao = DateTime.Now.AddDays(-2),
            IsCompartilhada = true
        },


        // Notas do Lucas

        new Nota
        {
            Id = 3,
            UsuarioId = 2,
            Titulo = "Hoje foi difícil",
            Conteudo = "Tive um dia complicado, mas consegui continuar.",
            DataCriacao = DateTime.Now.AddDays(-1),
            IsCompartilhada = true
        },

        new Nota
        {
            Id = 4,
            UsuarioId = 2,
            Titulo = "Anotação pessoal",
            Conteudo = "Essa nota não deve ser visualizada.",
            DataCriacao = DateTime.Now.AddDays(-2),
            IsCompartilhada = false
        },


        // Notas da Ana

        new Nota
        {
            Id = 5,
            UsuarioId = 3,
            Titulo = "Minha semana",
            Conteudo = "Consegui manter minha rotina.",
            DataCriacao = DateTime.Now.AddDays(-3),
            IsCompartilhada = true
        },

        new Nota
        {
            Id = 6,
            UsuarioId = 3,
            Titulo = "Anotação pessoal",
            Conteudo = "Uma anotação privada.",
            DataCriacao = DateTime.Now.AddDays(-4),
            IsCompartilhada = false
        }
    };


    // =========================================================
    // VÍNCULOS MOCK
    // =========================================================

    private readonly List<VinculoMock> vinculos = new()
    {
        // Meu usuário (1) acompanha Lucas (2)
        // e possui permissão para visualizar notas.
        new VinculoMock
        {
            AcompanhanteId = 1,
            AcompanhadoId = 2,
            PermissaoNotas = true
        },

        // Meu usuário (1) acompanha Ana (3),
        // mas não possui permissão para visualizar notas.
        new VinculoMock
        {
            AcompanhanteId = 1,
            AcompanhadoId = 3,
            PermissaoNotas = false
        }
    };


    // =========================================================
    // CONSTRUTOR
    // =========================================================

    public NotasViewModel()
    {
        CarregarAcompanhados();

        CarregarMinhasNotas();
    }


    // =========================================================
    // CARREGAR ACOMPANHADOS
    // =========================================================

    private void CarregarAcompanhados()
    {
        var idsDosAcompanhados = vinculos
            .Where(v => v.AcompanhanteId == MeuUsuarioId)
            .Select(v => v.AcompanhadoId)
            .ToList();

        var lista = usuarios
            .Where(u => idsDosAcompanhados.Contains(u.Id))
            .ToList();

        Acompanhados = new ObservableCollection<Usuario>(lista);
    }


    // =========================================================
    // ABA "MINHAS NOTAS"
    // =========================================================

    [RelayCommand]
    private void MostrarMinhasNotas()
    {
        ExibindoMinhasNotas = true;
        ExibindoAcompanhado = false;

        CarregarMinhasNotas();
    }


    private void CarregarMinhasNotas()
    {
        var minhasNotas = todasAsNotas
            .Where(nota => nota.UsuarioId == MeuUsuarioId)
            .OrderByDescending(nota => nota.DataCriacao)
            .ToList();

        Notas = new ObservableCollection<Nota>(minhasNotas);
    }


    // =========================================================
    // ABA "DO ACOMPANHADO"
    // =========================================================

    [RelayCommand]
    private void MostrarNotasDoAcompanhado()
    {
        ExibindoMinhasNotas = false;
        ExibindoAcompanhado = true;

        CarregarNotasDoAcompanhado();
    }


    private void CarregarNotasDoAcompanhado()
    {
        Notas.Clear();

        if (AcompanhadoSelecionado == null)
            return;

        int acompanhadoId = AcompanhadoSelecionado.Id;

        // Procura o vínculo entre o usuário atual
        // e o usuário selecionado.
        var vinculo = vinculos.FirstOrDefault(v =>
            v.AcompanhanteId == MeuUsuarioId &&
            v.AcompanhadoId == acompanhadoId);

        // Não existe vínculo ou não existe permissão.
        if (vinculo == null || !vinculo.PermissaoNotas)
            return;

        // Busca as notas pertencentes ao acompanhado.
        var notasDoAcompanhado = todasAsNotas
            .Where(nota => nota.UsuarioId == acompanhadoId)
            .OrderByDescending(nota => nota.DataCriacao)
            .ToList();

        foreach (var nota in notasDoAcompanhado)
        {
            Notas.Add(nota);
        }
    }


    // =========================================================
    // ALTERAÇÃO DO ACOMPANHADO SELECIONADO
    // =========================================================

    partial void OnAcompanhadoSelecionadoChanged(Usuario? value)
    {
        if (!ExibindoMinhasNotas)
        {
            CarregarNotasDoAcompanhado();
        }
    }


    // =========================================================
    // ABRIR NOTA
    // =========================================================

    [RelayCommand]
    private async Task AbrirNotaAsync(Nota notaClicada)
    {
        if (notaClicada == null)
            return;

        var parametros = new Dictionary<string, object>
        {
            { "NotaSelecionada", notaClicada }
        };

        await Shell.Current.GoToAsync(
            nameof(Views.NotaDetalhePage),
            parametros
        );
    }


    // =========================================================
    // CRIAR NOVA NOTA
    // =========================================================

    [RelayCommand]
    private async Task CriarNovaNotaAsync()
    {
        // Placeholder até a tela de criação ser implementada.

        await Task.CompletedTask;
    }


    // =========================================================
    // MOCK DO RELACIONAMENTO "ACOMPANHA"
    // =========================================================

    private class VinculoMock
    {
        public int AcompanhanteId { get; set; }

        public int AcompanhadoId { get; set; }

        public bool PermissaoNotas { get; set; }
    }
}