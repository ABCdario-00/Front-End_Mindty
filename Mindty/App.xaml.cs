using Mindty.Services;
using Mindty.Views;

namespace Mindty;

public partial class App : Application
{
    public static ApiService Api { get; private set; } = null!;
    private readonly EmergenciaLocalizacaoService _localizacaoSOS;

    public App(ApiService apiService)
    {
        InitializeComponent();

        bool altoContraste = Preferences.Default.Get(
        "mindty_alto_contraste",
        false);

        AplicarModoAltoContraste(altoContraste);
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

    public static void AplicarModoAltoContraste(bool ativado)
    {
        if (Application.Current is not App app)
            return;

        Preferences.Default.Set(
            "mindty_alto_contraste",
            ativado);

        var cores = app.Resources;

        if (ativado)
        {
            cores["AppBackground"] = Color.FromArgb("#F4F7F6");
            cores["AppSurface"] = Color.FromArgb("#FFFFFF");
            cores["AppText"] = Color.FromArgb("#101820");
            cores["AppSecondaryText"] = Color.FromArgb("#263238");
            cores["AppBorder"] = Color.FromArgb("#202020");
            cores["AppPrimary"] = Color.FromArgb("#005A3C");
            cores["AppPrimaryText"] = Color.FromArgb("#FFFFFF");
            cores["AppDanger"] = Color.FromArgb("#A00000");
            cores["AppDangerSurface"] = Color.FromArgb("#FFE5E5");
            cores["AppSoftSurface"] = Color.FromArgb("#E5F0FF");
            cores["BotaoRespirar"] = Color.FromArgb("#56C275");
        }
        else
        {
            cores["AppBackground"] = Color.FromArgb("#F4F7F6");
            cores["AppSurface"] = Color.FromArgb("#FFFFFF");
            cores["AppText"] = Color.FromArgb("#183642");
            cores["AppSecondaryText"] = Color.FromArgb("#5A717A");
            cores["AppBorder"] = Color.FromArgb("#D0D9D6");
            cores["AppPrimary"] = Color.FromArgb("#85A98F");
            cores["AppPrimaryText"] = Color.FromArgb("#183642");
            cores["AppDanger"] = Color.FromArgb("#B44848");
            cores["AppDangerSurface"] = Color.FromArgb("#FBE9E6");
            cores["AppSoftSurface"] = Color.FromArgb("#E2F0EB");
            cores["BotaoRespirar"] = Color.FromArgb("#E1EFE5");
        }
    }
}