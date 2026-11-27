using Mindty.ViewModels;

namespace Mindty.Views;

public partial class NotaDetalhePage : ContentPage
{
    public NotaDetalhePage()
    {
        InitializeComponent();

        BindingContext =
            new NotaDetalheViewModel();
    }
}