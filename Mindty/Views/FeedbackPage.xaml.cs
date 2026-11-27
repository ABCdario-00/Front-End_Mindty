namespace Mindty.Views;

using Mindty.ViewModels;

public partial class FeedbackPage : ContentPage
{
    public FeedbackPage()
    {
        InitializeComponent();
        BindingContext = new FeedbackViewModel();
    }
}
