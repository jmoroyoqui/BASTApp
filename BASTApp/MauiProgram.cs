using BASTApp.Data;
using BASTApp.Models;
using BASTApp.Services;
using BASTApp.Views;
using Microsoft.Extensions.Logging;
//using Windows.Gaming.Input;

namespace BASTApp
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

            builder.Services.AddSingleton<DataService>();
            builder.Services.AddSingleton<Category>();
            builder.Services.AddSingleton<Topic>();

            builder.Services.AddSingleton<AppShell>();

            builder.Services.AddSingleton<TopicService>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<BASTApp.Views.MainPage>();
            builder.Services.AddTransient<ManageTopicsPage>();
            builder.Services.AddTransient<AddEditTopicPage>();
            builder.Services.AddTransient<GameSetupPage>();
            //builder.Services.AddTransient<GamePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
