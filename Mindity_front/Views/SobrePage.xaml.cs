namespace Mindity_front.Views;

public partial class SobrePage : ContentPage
{
    public SobrePage()
    {
        InitializeComponent();
    }

    private async void Voltar_Clicked(
        object? sender,
        EventArgs e)
    {
        if (Shell.Current == null)
            return;

        if (Shell.Current.Navigation
            .ModalStack.Count > 0)
        {
            await Shell.Current.Navigation
                .PopModalAsync();
        }
    }
}