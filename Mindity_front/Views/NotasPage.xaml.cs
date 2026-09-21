using Mindity_front.ViewModels;

namespace Mindity_front.Views;

public partial class NotasPage : ContentPage
{
    public NotasPage()
    {
        InitializeComponent();
        BindingContext = new NotasViewModel();
    }
}