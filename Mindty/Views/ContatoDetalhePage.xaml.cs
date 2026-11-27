using Mindty.ViewModels;

namespace Mindty.Views;

public partial class ContatoDetalhePage : ContentPage
{
    public ContatoDetalhePage()
    {
        InitializeComponent();
        BindingContext = new ContatoDetalheViewModel();
    }
}