using System.Net.Http.Json;
using System.Text.Json;

namespace MotoRegister.Importer.Wikidata;

public class WikidataClient
{
    private const string Endpoint = "https://query-next.wikidata.org/sparql";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public WikidataClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<WikidataManufacturer>> GetManufacturersAsync()
    {
        var rows = await RunQueryAsync(WikidataQueries.Manufacturers);

        return rows
            .Select(row => new WikidataManufacturer(
                WikidataId: ToWikidataId(row["manufacturer"].Value),
                Name: row["name"].Value,
                Country: GetOptional(row, "country"),
                FoundedYear: int.TryParse(GetOptional(row, "founded"), out var year) ? year : null))
            .ToList();
    }

    public async Task<IReadOnlyList<WikidataModel>> GetModelsAsync()
    {
        var rows = await RunQueryAsync(WikidataQueries.Models);

        return rows
            .Select(row => new WikidataModel(
                WikidataId: ToWikidataId(row["model"].Value),
                Name: row["name"].Value,
                ManufacturerWikidataId: ToWikidataId(row["maker"].Value),
                StartYear: int.TryParse(GetOptional(row, "start"), out var start) ? start : null,
                EndYear: int.TryParse(GetOptional(row, "end"), out var end) ? end : null))
            .ToList();
    }

    private async Task<List<Dictionary<string, SparqlValue>>> RunQueryAsync(string query)
    {
        var url = $"{Endpoint}?query={Uri.EscapeDataString(query)}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.ParseAdd("application/sparql-results+json");

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SparqlResponse>(JsonOptions)
            ?? throw new InvalidOperationException("Tomt svar från Wikidata.");

        return result.Results.Bindings;
    }

    private static string? GetOptional(Dictionary<string, SparqlValue> row, string key)
    {
        return row.TryGetValue(key, out var value) ? value.Value : null;
    }

    private static string ToWikidataId(string uri)
    {
        return uri[(uri.LastIndexOf('/') + 1)..];
    }
}
