using Mindity_front.Services;
using Mindity_front.Views;

namespace Mindity_front;

public partial class App : Application
{
    public static ApiService Api { get; private set; } = null!;
    private readonly EmergenciaLocalizacaoService _localizacaoSOS;

    public App(ApiService apiService)
    {
        InitializeComponent();
        Api = apiService;
        _localizacaoSOS = new EmergenciaLocalizacaoService(apiService);
    }

    public static void ReavaliarMonitoramentoSOS()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Application.Current is App app)
                app._localizacaoSOS.Reavaliar();
        });
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var janela = new Window(new StartupPage(Api));
        janela.Activated += Janela_Activated;
        janela.Stopped += Janela_Stopped;
        janela.Destroying += Janela_Destroying;
        return janela;
    }

    private void Janela_Activated(object? sender, EventArgs e)
    {
        _localizacaoSOS.Iniciar();
    }

    private void Janela_Stopped(object? sender, EventArgs e)
    {
        _localizacaoSOS.Parar();
    }

    private void Janela_Destroying(object? sender, EventArgs e)
    {
        _localizacaoSOS.Parar();
        if (sender is Window janela)
        {
            janela.Activated -= Janela_Activated;
            janela.Stopped -= Janela_Stopped;
            janela.Destroying -= Janela_Destroying;
        }
    }
}