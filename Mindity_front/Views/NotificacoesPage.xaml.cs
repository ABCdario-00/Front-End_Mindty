namespace Mindity_front.Views;

public partial class NotificacoesPage : ContentPage
{
    public NotificacoesPage()
    {
        InitializeComponent();
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}