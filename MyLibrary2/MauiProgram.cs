using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MyLibrary2.Views;
using MyLibrary2.ViewModels;
using MyLibrary2.Repositories;
using MyLibrary2.Services;
using MauiIcons.Fluent;

namespace MyLibrary2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseFluentMauiIcons()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Repositório e Serviços (Singleton — uma única instância do banco e da API)
            builder.Services.AddSingleton<LocalDatabaseRepository>();
            builder.Services.AddSingleton<OpenLibraryApiService>();
            builder.Services.AddSingleton<LibraryService>();

            // ViewModels e Views
            builder.Services.AddTransient<LibraryViewModel>();
            builder.Services.AddTransient<LibraryPage>();
            
            builder.Services.AddTransient<BrowseViewModel>();
            builder.Services.AddTransient<BrowsePage>();

            builder.Services.AddTransient<BookDetailsViewModel>();
            builder.Services.AddTransient<BookDetailsPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
