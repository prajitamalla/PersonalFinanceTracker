using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using PersonalFinanceTracker.Converters;
using PersonalFinanceTracker.Database;
using PersonalFinanceTracker.Pages;

namespace PersonalFinanceTracker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register Services
            builder.Services.AddSingleton<TransactionDatabaseHelper>();

            // Register Pages
            builder.Services.AddTransient<TransactionListPage>();

            // Register Converters
            builder.Services.AddSingleton<AmountColorConverter>();
            builder.Services.AddSingleton<TransactionIconConverter>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}