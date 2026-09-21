using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class ContatosPage : ContentPage
{
    public ContatosPage()
    {
        InitializeComponent();
        BindingContext = new ContatosViewModel();
    }
}