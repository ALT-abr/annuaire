using appWPF.Models;
using System.Net.Http;
using System.Text.Json;

namespace appWPF.Services;

public class ApiService
{
    private static readonly HttpClient HttpClient = new();

    public Task<bool> CheckConnectionAsync()
    {
        return Task.FromResult(true);
    }

    public async Task<Salarie?> GetRandomSalarieAsync(Service? service, Site? site)
    {
        var json = await HttpClient.GetStringAsync("https://randomuser.me/api/?nat=fr");
        using var document = JsonDocument.Parse(json);
        var user = document.RootElement.GetProperty("results")[0];

        return new Salarie
        {
            Nom = user.GetProperty("name").GetProperty("last").GetString() ?? string.Empty,
            Prenom = user.GetProperty("name").GetProperty("first").GetString() ?? string.Empty,
            Email = user.GetProperty("email").GetString() ?? string.Empty,
            Telephone = user.GetProperty("phone").GetString() ?? string.Empty,
            Fonction = "Employe",
            Service = service,
            Site = site
        };
    }
}
