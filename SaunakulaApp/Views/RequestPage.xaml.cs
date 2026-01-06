using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using SaunakulaApp.Models;
using SaunakulaApp.Services;

namespace SaunakulaApp.Views;

[QueryProperty(nameof(HouseId), "id")]
public partial class RequestPage : ContentPage
{
    private readonly IHousesService _service;
    private List<House> _houses = new();

    public string HouseId { get; set; } = "";

    public RequestPage(IHousesService service)
    {
        InitializeComponent();
        _service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _houses = await _service.GetHousesAsync();
        HousePicker.ItemsSource = _houses;

        // если пришли со страницы деталей — выберем дом автоматически
        if (!string.IsNullOrWhiteSpace(HouseId))
        {
            var selected = _houses.FirstOrDefault(h => h.Id == HouseId);
            if (selected != null)
                HousePicker.SelectedItem = selected;
        }
    }

    private async void SendEmail_Clicked(object sender, EventArgs e)
    {
        var selectedHouse = HousePicker.SelectedItem as House;
        if (selectedHouse == null)
        {
            await DisplayAlert("Viga", "Palun vali puhkemaja.", "OK");
            return;
        }

        var fullName = NameEntry.Text?.Trim() ?? "";
        var email = EmailEntry.Text?.Trim() ?? "";
        var phone = PhoneEntry.Text?.Trim() ?? "";
        var date = DatePicker.Date.ToString("yyyy-MM-dd");
        var people = PeopleEntry.Text?.Trim() ?? "";
        var notes = NotesEditor.Text?.Trim() ?? "";

        var subject = $"Saunaküla päring: {selectedHouse.Title} ({date})";
        var body =
$@"Nimi: {fullName}
E-post: {email}
Telefon: {phone}
Kuupäev: {date}
Puhkemaja: {selectedHouse.Title}
Inimeste arv: {people}
Lisainfo: {notes}";

        try
        {
            var message = new EmailMessage(subject, body, "sauna@saunamaailm.ee");
            await Email.Default.ComposeAsync(message);
        }
        catch
        {
            await DisplayAlert("Viga", "Emaili rakendust ei õnnestunud avada.", "OK");
        }
    }

    private async void Call_Clicked(object sender, EventArgs e)
    {
        try
        {
            PhoneDialer.Default.Open("+3725500075");
        }
        catch
        {
            await DisplayAlert("Viga", "Helistamine ei ole saadaval selles seadmes.", "OK");
        }
    }
}
