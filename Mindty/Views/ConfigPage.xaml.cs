using Mindty.ViewModels;

namespace Mindty.Views;

public partial class ConfigPage : ContentPage
{
    public ConfigPage()
    {
        InitializeComponent();
        BindingContext = new ConfigViewModel();
    }
}