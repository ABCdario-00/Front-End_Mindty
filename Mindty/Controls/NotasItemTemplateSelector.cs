using Mindty.ViewModels;

namespace Mindty.Controls;

public class NotasItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? NotaTemplate { get; set; }
    public DataTemplate? PastaTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(
        object item,
        BindableObject container)
    {
        if (item is NotasListaItem listaItem)
        {
            if (listaItem.EhNota)
                return NotaTemplate!;

            return PastaTemplate!;
        }

        return NotaTemplate!;
    }
}