using SaunakulaApp.Models;

namespace SaunakulaApp.Services;

public interface IHousesService
{
    Task<List<House>> GetHousesAsync();
    Task<House?> GetByIdAsync(string id);
}

public class HousesService : IHousesService
{
    private readonly List<House> _houses = new()
    {
        new House
        {
            Id="spa",
            Title="SPA maja",
            Subtitle="Kolm eri sauna ja mõnus puhkus suurele seltskonnale",
            Image="spa.jpg",
            MaxGuests=20,
            Size="100 m²",
            PriceNote="Min 4h; 24h E–N 560€, R–L 701€ (näidis)",
            Amenities=new()
            {
                "Soome saun", "Aurusaun", "Infrapunasaun",
                "Kümblustünn", "Väike bassein",
                "Köök", "Karaoke", "WiFi"
            }
        },
        new House
        {
            Id="soome",
            Title="Soome maja",
            Subtitle="Hubane looduslikust puidust interjöör",
            Image="soome.jpg",
            MaxGuests=20,
            Size="—",
            PriceNote="Hind sõltub ajast (näidis)",
            Amenities=new() { "Saun", "Puhkeruum", "Dušš", "Köök" }
        },
        new House
        {
            Id="vene",
            Title="Vene maja",
            Subtitle="Tõeline vene saun elava tulega",
            Image="vene.jpg",
            MaxGuests=20,
            Size="—",
            PriceNote="Hind sõltub ajast (näidis)",
            Amenities=new() { "Vene saun", "Puhkeruum", "Dušš", "Köök" }
        },
        new House
        {
            Id="jahimees",
            Title="Jahimehe maja",
            Subtitle="Jahimehe stiil, trofeed ja mõnus atmosfäär",
            Image="jahimees.jpg",
            MaxGuests=20,
            Size="—",
            PriceNote="Hind sõltub ajast (näidis)",
            Amenities=new() { "Saun", "Puhkeruum", "Dušš", "Köök" }
        },
    };

    public Task<List<House>> GetHousesAsync()
        => Task.FromResult(_houses);

    public Task<House?> GetByIdAsync(string id)
        => Task.FromResult(_houses.FirstOrDefault(h => h.Id == id));
}
