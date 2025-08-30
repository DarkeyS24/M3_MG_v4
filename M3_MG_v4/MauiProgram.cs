using Microsoft.Extensions.Logging;

namespace M3_MG_v4
{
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
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddTransient<HttpClient>(http =>
            {
                return new HttpClient() { BaseAddress = new Uri("https://9cds31tl-7018.brs.devtunnels.ms/api/") };
            });
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<CuidadorPage>();
            builder.Services.AddSingleton<IdosoPage>();
            builder.Services.AddSingleton<RegisterPage>();
            builder.Services.AddSingleton<ListPage>();

            return builder.Build();
        }
    }
}
