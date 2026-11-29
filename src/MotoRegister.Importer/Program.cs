using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MotoRegister.Importer.Import;
using MotoRegister.Importer.Wikidata;
using MotoRegister.Infrastructure;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

var connectionString = builder.Configuration.GetConnectionString("MotoRegister")
    ?? throw new InvalidOperationException("Connection string 'MotoRegister' saknas.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddSingleton(_ =>
{
    var httpClient = new HttpClient();
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "MotoRegisterImporter/1.0 (https://github.com/nollable/MotoRegister)");
    return httpClient;
});

builder.Services.AddTransient<WikidataClient>();
builder.Services.AddScoped<ManufacturerImporter>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var importer = scope.ServiceProvider.GetRequiredService<ManufacturerImporter>();

Console.WriteLine("Importerar tillverkare från Wikidata...");
var result = await importer.ImportAsync();

Console.WriteLine($"Nya:          {result.Created}");
Console.WriteLine($"Kopplade:     {result.Linked}");
Console.WriteLine($"Uppdaterade:  {result.Updated}");
Console.WriteLine($"Oförändrade:  {result.Unchanged}");
