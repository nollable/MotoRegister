using MotoRegister.Importer.Wikidata;

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
    "MotoRegisterImporter/1.0 (https://github.com/nollable/MotoRegister)");

var wikidata = new WikidataClient(httpClient);

Console.WriteLine("Hämtar tillverkare från Wikidata...");
var manufacturers = await wikidata.GetManufacturersAsync();

Console.WriteLine($"Hittade {manufacturers.Count} tillverkare.");
Console.WriteLine();

foreach (var m in manufacturers.Take(10))
{
    Console.WriteLine($"{m.WikidataId,-12} {m.Name,-35} {m.Country ?? "-",-20} {m.FoundedYear?.ToString() ?? "-"}");
}
