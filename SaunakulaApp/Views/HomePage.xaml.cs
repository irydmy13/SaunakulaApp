using SaunakulaApp.Models;
using SaunakulaApp.Services;

namespace SaunakulaApp.Views;

public partial class HomePage : ContentPage
{
    private readonly IHousesService _service;
    private List<House> _all = new();

    public HomePage(IHousesService service)
    {
        InitializeComponent();
        _service = service;

        SearchEntry.TextChanged += SearchEntry_TextChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _all = await _service.GetHousesAsync();
        HousesView.ItemsSource = _all;
    }

    private void SearchEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var q = (e.NewTextValue ?? "").Trim().ToLower();

        if (string.IsNullOrWhiteSpace(q))
        {
            HousesView.ItemsSource = _all;
            return;
        }

        var filtered = _all.Where(h =>
            h.Title.ToLower().Contains(q) ||
            h.Subtitle.ToLower().Contains(q)
        ).ToList();

        HousesView.ItemsSource = filtered;
    }

    private async void HousesView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var selected = e.CurrentSelection[0] as House;
        ((CollectionView)sender!).SelectedItem = null;

        if (selected == null) return;

        // Переходим на детали и передаём Id
        await Shell.Current.GoToAsync($"{nameof(HouseDetailsPage)}?id={selected.Id}");
    }
}
