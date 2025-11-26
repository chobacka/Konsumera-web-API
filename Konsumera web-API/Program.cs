using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;

HttpClient client = new HttpClient();

// GitHub kräver en User-Agent header
client.DefaultRequestHeaders.Add("User-Agent", "C# Console App");

try
{
    string url = "https://api.github.com/orgs/dotnet/repos";
    var json = await client.GetStringAsync(url);

    var options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    var repos = JsonSerializer.Deserialize<List<Repository>>(json, options);

    Console.WriteLine("=== .NET Foundation repositories ===\n");

    foreach (var repo in repos)
    {
        Console.WriteLine($"Name: {repo.Name}");
        Console.WriteLine($"Description: {repo.Description}");
        Console.WriteLine($"URL: {repo.HtmlUrl}");
        Console.WriteLine($"Homepage: {repo.Homepage}");
        Console.WriteLine($"Watchers: {repo.Watchers}");
        Console.WriteLine($"Last Push: {repo.PushedAt}");
        Console.WriteLine("--------------------------------------------");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}


Console.WriteLine("\n=== Montvale, New Jersey (VG) ===\n");

try
{
    string zipUrl = "https://api.zippopotam.us/us/07645";
    var zipJson = await client.GetStringAsync(zipUrl);

    var zipData = JsonSerializer.Deserialize<ZipResponse>(zipJson);

    var place = zipData.Places.First();

    Console.WriteLine($"Postnummer: {zipData.PostCode}");
    Console.WriteLine($"Plats: {place.PlaceName}");
    Console.WriteLine($"Latitud: {place.Latitude}");
    Console.WriteLine($"Longitud: {place.Longitude}");
}
catch (Exception ex)
{
    Console.WriteLine("VG Error: " + ex.Message);
}

Console.ReadLine();
