using Mindty.Models;

namespace Mindty.ViewModels;

public class NotasListaItem
{
    public Nota? Nota { get; }
    public PastaNotasViewModel? Pasta { get; }

    public bool EhNota => Nota != null;

    public NotasListaItem(Nota nota)
    {
        Nota = nota;
    }

    public NotasListaItem(PastaNotasViewModel pasta)
    {
        Pasta = pasta;
    }
}