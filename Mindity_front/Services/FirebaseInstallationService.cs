using Microsoft.Maui.ApplicationModel;

#if ANDROID
using Firebase.Installations;
using Firebase.Messaging;
#endif

namespace Mindity_front.Services;

public static class FirebaseInstallationService
{
    public static async Task<bool>
    RegistrarDispositivoAsync()
    {
#if ANDROID
    try
    {
        await RegistrarNoFcmAsync();

        var fid =
            await ObterInstallationIdAsync();

        if (string.IsNullOrWhiteSpace(fid))
            return false;

        System.Diagnostics.Debug.WriteLine(
            $"FCM REGISTRADO - FID: {fid}");

        await App.Api
            .RegistrarFirebaseInstallationAsync(
                fid);

        return true;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine(
            $"Erro ao registrar Firebase: {ex}");

        return false;
    }
#else
        return false;
#endif
    }

#if ANDROID

    private static Task RegistrarNoFcmAsync()
    {
        var tcs =
            new TaskCompletionSource<bool>(
                TaskCreationOptions
                    .RunContinuationsAsynchronously);

        var firebaseTask =
            FirebaseMessaging
                .Instance
                .Register();

        firebaseTask.AddOnCompleteListener(
            new FirebaseRegisterListener(tcs));

        return tcs.Task;
    }

    private static Task<string>
        ObterInstallationIdAsync()
    {
        var tcs =
            new TaskCompletionSource<string>(
                TaskCreationOptions
                    .RunContinuationsAsynchronously);

        var firebaseTask =
            FirebaseInstallations
                .Instance
                .GetId();

        firebaseTask.AddOnCompleteListener(
            new InstallationIdListener(tcs));

        return tcs.Task;
    }

    private sealed class FirebaseRegisterListener
        : Java.Lang.Object,
          Android.Gms.Tasks.IOnCompleteListener
    {
        private readonly
            TaskCompletionSource<bool> _tcs;

        public FirebaseRegisterListener(
            TaskCompletionSource<bool> tcs)
        {
            _tcs = tcs;
        }

        public void OnComplete(
            Android.Gms.Tasks.Task task)
        {
            if (task.IsSuccessful)
            {
                _tcs.TrySetResult(true);
                return;
            }

            var mensagem =
                task.Exception?.Message
                ?? "Não foi possível registrar o dispositivo no FCM.";

            _tcs.TrySetException(
                new InvalidOperationException(
                    mensagem));
        }
    }

    private sealed class InstallationIdListener
        : Java.Lang.Object,
          Android.Gms.Tasks.IOnCompleteListener
    {
        private readonly
            TaskCompletionSource<string> _tcs;

        public InstallationIdListener(
            TaskCompletionSource<string> tcs)
        {
            _tcs = tcs;
        }

        public void OnComplete(
            Android.Gms.Tasks.Task task)
        {
            if (task.IsSuccessful)
            {
                var resultado =
                    task.Result?
                        .ToString();

                if (!string.IsNullOrWhiteSpace(
                    resultado))
                {
                    _tcs.TrySetResult(
                        resultado);

                    return;
                }
            }

            var mensagem =
                task.Exception?.Message
                ?? "Não foi possível obter o Firebase Installation ID.";

            _tcs.TrySetException(
                new InvalidOperationException(
                    mensagem));
        }
    }

#endif
}