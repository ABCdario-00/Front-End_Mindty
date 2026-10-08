using Microsoft.Extensions.Logging;
using Mindity_front.Services;

namespace Mindity_front;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
#if ANDROID
        const string apiUrl = "https://apimindty-b6dph6gufsa9aqej.brazilsouth-01.azurewebsites.net/";
#else
        const string apiUrl = "https://apimindty-b6dph6gufsa9aqej.brazilsouth-01.azurewebsites.net/";
#endif
#else
        const string apiUrl =
            "https://apimindty-b6dph6gufsa9aqej.brazilsouth-01.azurewebsites.net/";
#endif

        builder.Services.AddSingleton(new HttpClient(new ConexaoApiHandler())
        {
            BaseAddress = new Uri(apiUrl),

            // O ConexaoApiHandler controla o prazo de cada requisição.
            Timeout = System.Threading.Timeout.InfiniteTimeSpan
        });
        builder.Services.AddSingleton<ApiService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}