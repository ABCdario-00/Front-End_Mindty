using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class ConfigPage : ContentPage
{
    public ConfigPage()
    {
        InitializeComponent();

        BindingContext =
            new ConfigViewModel();
    }
}