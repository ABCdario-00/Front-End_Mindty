using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class VinculosPage : ContentPage
{
    public VinculosPage()
    {
        InitializeComponent();
        BindingContext = new VinculosViewModel();
    }
}