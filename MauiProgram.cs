using Microsoft.Extensions.Logging;
using ShoppingListApp.Services;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp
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
            builder.Services.AddSingleton<FileStorage>();
            builder.Services.AddSingleton<ShoppingViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<RecipesPage>();
            return builder.Build();
        }
    }
}
