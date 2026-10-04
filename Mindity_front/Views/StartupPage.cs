using Mindity_front.Services;

namespace Mindity_front.Views;

public class StartupPage : ContentPage
{
    private readonly ApiService _apiService;
    private bool _inicializado;

    public StartupPage(ApiService apiService)
    {
        _apiService = apiService;

        BackgroundColor = Color.FromArgb("#F4F7F6");

        Content = new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Spacing = 16,
            Children =
            {
                new ActivityIndicator
                {
                    IsRunning = true,
                    Color = Color.FromArgb("#85A98F")
                },

                new Label
                {
                    Text = "Mindity",
                    FontSize = 24,
                    TextColor = Color.FromArgb("#183642")
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_inicializado)
            return;

        _inicializado = true;

        var possuiSessao =
            await _apiService.TemSessaoAsync();

        var window =
            Application.Current?.Windows.FirstOrDefault();

        if (window == null)
            return;

        window.Page = possuiSessao
            ? new AppShell()
            : new NavigationPage(
                new CadastroPage(_apiService));
    }
}