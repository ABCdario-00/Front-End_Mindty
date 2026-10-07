using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class NotaDetalhePage : ContentPage
{
    public NotaDetalhePage()
    {
        InitializeComponent();

        BindingContext =
            new NotaDetalheViewModel();
    }
}