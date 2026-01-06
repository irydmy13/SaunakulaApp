using SaunakulaApp.Models;
using SaunakulaApp.Services;

namespace SaunakulaApp.Views;

[QueryProperty(nameof(HouseId), "id")]
public partial class HouseDetailsPage : ContentPage
{
    private readonly IHousesService _service;
    private House? _house;

    public string HouseId { get; set; } = "";

    public HouseDetailsPage(IHousesService service)
    {
        InitializeComponent();
        _service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (string.IsNullOrWhiteSpace(HouseId))
            return;

        _house = await _service.GetByIdAsync(HouseId);
        if (_house == null) return;

        Title = _house.Title;
        MainImage.Source = _house.Image;
        TitleLabel.Text = _house.Title;
        SubtitleLabel.Text = _house.Subtitle;

        InfoLabel.Text =
            $"Max guests: {_house.MaxGuests}\n" +
            $"Size: {_house.Size}\n" +
            $"{_house.PriceNote}";

        AmenitiesView.ItemsSource = _house.Amenities;
    }

    private async void Book_Clicked(object sender, EventArgs e)
    {
        if (_house == null) return;
        await Shell.Current.GoToAsync($"{nameof(RequestPage)}?id={_house.Id}");
    }
}
