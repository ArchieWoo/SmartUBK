using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace SmartUBK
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

            // Register services and pages for DI
            builder.Services.AddSingleton<Services.IConfigService, Services.ConfigService>();
            builder.Services.AddSingleton<Services.IGitService, Services.GiteeService>();
            builder.Services.AddSingleton<Services.ICsvService, Services.CsvService>();
            builder.Services.AddSingleton<Services.IJsonService, Services.JsonService>();
            builder.Services.AddSingleton<Services.IInitializationService, Services.InitializationService>();
            builder.Services.AddSingleton<Services.IDataService, Services.DataService>();

            // ViewModels
            builder.Services.AddSingleton<ViewModels.StartupViewModel>();
            builder.Services.AddSingleton<ViewModels.MainViewModel>();
            builder.Services.AddTransient<ViewModels.UBKEditViewModel>();

            // Pages
            builder.Services.AddTransient<Pages.StartupPage>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<Pages.UBKEditPage>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
