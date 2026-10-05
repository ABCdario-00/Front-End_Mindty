using Mindity_front.Services;
using Mindity_front.Views;

namespace Mindity_front;

public partial class App : Application
{
    public static ApiService Api { get; private set; } = null!;

    public App(ApiService apiService)
    {
        InitializeComponent();

        Api = apiService;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        return new Window(
            new StartupPage(Api));
    }
}