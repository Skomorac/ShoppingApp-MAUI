using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using ShoppingApp.Services;
using ShoppingApp.ViewModels;
using ShoppingApp.Views;

namespace ShoppingApp
{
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
            builder.Services.AddSingleton<IApiService, ApiService>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<TasksViewModel>();
            builder.Services.AddTransient<TasksPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
