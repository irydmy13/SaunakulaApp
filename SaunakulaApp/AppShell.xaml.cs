using SaunakulaApp.Views;

namespace SaunakulaApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Регистрируем маршруты для навигации
        Routing.RegisterRoute(nameof(HouseDetailsPage), typeof(HouseDetailsPage));
        Routing.RegisterRoute(nameof(RequestPage), typeof(RequestPage));
    }
}
