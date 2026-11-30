using Microsoft.Extensions.Logging;
using Mindty.Services;
using CommunityToolkit.Maui;

namespace Mindty;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        const string apiUrl =
            "https://apimindty-b6dph6gufsa9aqej.brazilsouth-01.azurewebsites.net/";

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