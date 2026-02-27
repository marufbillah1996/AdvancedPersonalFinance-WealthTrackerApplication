using MauiApp.Services;
using MauiApp.ViewModels;
using MauiApp.Views;
using Microsoft.Extensions.Logging;

namespace MauiApp
{
    public static class MauiProgram
    {
        public static Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
        {
            var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<SecureStorageService>();

            // ViewModels
            builder.Services.AddTransient<AccountsViewModel>();
            builder.Services.AddTransient<TransactionsViewModel>();

            // Views
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<AccountsPage>();
            builder.Services.AddTransient<TransactionsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
