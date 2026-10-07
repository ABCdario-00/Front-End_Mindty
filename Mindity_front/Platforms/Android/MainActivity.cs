using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Mindity_front.Services;

namespace Mindity_front;

[Activity(Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize |
        ConfigChanges.Orientation |
        ConfigChanges.UiMode |
        ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        AbrirNotificacao(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        AbrirNotificacao(intent);
    }

    private static void AbrirNotificacao(Intent? intent)
    {
        var tipo = intent?.GetStringExtra("tipo");
        if (string.IsNullOrWhiteSpace(tipo))
            return;

        var emergenciaId = intent?.GetStringExtra("emergenciaId");
        intent?.RemoveExtra("tipo");
        intent?.RemoveExtra("emergenciaId");
        NotificacaoNavigationService.Receber(tipo, emergenciaId);
    }
}