namespace SaunakulaApp.Models;

public class House
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string Image { get; set; } = "";       // имя картинки из Resources/Images
    public int MaxGuests { get; set; }
    public string Size { get; set; } = "";
    public string PriceNote { get; set; } = "";
    public List<string> Amenities { get; set; } = new();
}
