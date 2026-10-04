using Mindity_front.Services;
using Mindity_front.Views;

namespace Mindity_front;

public partial class App : Application
{
    private readonly ApiService _apiService;

    public App(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        return new Window(
            new StartupPage(_apiService));
    }
}