using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class RespirarPage : ContentPage
{
    public RespirarPage()
    {
        InitializeComponent();

        BindingContext =
            new RespirarViewModel();
    }
}