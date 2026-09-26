using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class ContatoDetalhePage : ContentPage
{
    public ContatoDetalhePage()
    {
        InitializeComponent();
        BindingContext = new ContatoDetalheViewModel();
    }
}