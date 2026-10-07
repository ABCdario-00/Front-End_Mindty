using Android.App;
using Android.Content;
using Firebase.Messaging;

namespace Mindity_front.Platforms.Android;

[Service(Exported = false)]
[IntentFilter(new[]
{
    "com.google.firebase.MESSAGING_EVENT"
})]
public class MindityFirebaseMessagingService
    : FirebaseMessagingService
{
    private const string ChannelId = "mindity_geral";
    private const string ChannelName = "Mindity";

    public override void OnRegistered(
    string installationId)
    {
        base.OnRegistered(
            installationId);

        System.Diagnostics.Debug.WriteLine(
            $"FCM OnRegistered: {installationId}");

        _ = AtualizarInstallationIdAsync(
            installationId);
    }

    private static async Task
        AtualizarInstallationIdAsync(
            string installationId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(
                installationId))
                return;

            await App.Api
                .RegistrarFirebaseInstallationAsync(
                    installationId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erro ao atualizar FID: {ex}");
        }
    }

    public override void OnMessageReceived(
        RemoteMessage message)
    {
        base.OnMessageReceived(message);

        var titulo =
            ObterValor(
                message,
                "titulo",
                "Mindity");

        var texto =
            ObterValor(
                message,
                "mensagem",
                "Você recebeu uma nova notificação.");

        MostrarNotificacao(
            titulo,
            texto);
    }

    private static string ObterValor(
        RemoteMessage message,
        string chave,
        string padrao)
    {
        if (message.Data != null &&
            message.Data.TryGetValue(
                chave,
                out var valor) &&
            !string.IsNullOrWhiteSpace(valor))
        {
            return valor;
        }

        return padrao;
    }

    private void MostrarNotificacao(
        string titulo,
        string mensagem)
    {
        var manager =
            GetSystemService(
                NotificationService)
            as NotificationManager;

        if (manager == null)
            return;

        CriarCanalSeNecessario(
            manager);

        var intent =
            PackageManager?
                .GetLaunchIntentForPackage(
                    PackageName);

        PendingIntent? pendingIntent =
            null;

        if (intent != null)
        {
            intent.AddFlags(
                ActivityFlags.ClearTop |
                ActivityFlags.SingleTop);

            pendingIntent =
                PendingIntent.GetActivity(
                    this,
                    0,
                    intent,
                    PendingIntentFlags.UpdateCurrent |
                    PendingIntentFlags.Immutable);
        }

        Notification.Builder builder;

        if (OperatingSystem
            .IsAndroidVersionAtLeast(26))
        {
            builder =
                new Notification.Builder(
                    this,
                    ChannelId);
        }
        else
        {
            builder =
                new Notification.Builder(
                    this);

#pragma warning disable CA1422
            builder.SetDefaults(
                NotificationDefaults.All);
#pragma warning restore CA1422
        }

        builder
            .SetContentTitle(titulo)
            .SetContentText(mensagem)
            .SetSmallIcon(
                global::Android.Resource.Drawable
                    .IcDialogInfo)
            .SetAutoCancel(true);

        if (pendingIntent != null)
        {
            builder.SetContentIntent(
                pendingIntent);
        }

        manager.Notify(
            Random.Shared.Next(
                1000,
                999999),
            builder.Build());
    }

    private void CriarCanalSeNecessario(
        NotificationManager manager)
    {
        if (!OperatingSystem
            .IsAndroidVersionAtLeast(26))
        {
            return;
        }

        var canal =
            new NotificationChannel(
                ChannelId,
                ChannelName,
                NotificationImportance.High)
            {
                Description =
                    "Notificações do Mindity"
            };

        canal.EnableVibration(true);

        manager.CreateNotificationChannel(
            canal);
    }
}