using SaunakulaApp.Services;
using SaunakulaApp.Views;
using CommunityToolkit.Maui;

namespace SaunakulaApp;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit();
        // Services
        builder.Services.AddSingleton<IHousesService, HousesService>();
        // Pages
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddTransient<HouseDetailsPage>();
        builder.Services.AddTransient<RequestPage>();
        return builder.Build();
    }
}