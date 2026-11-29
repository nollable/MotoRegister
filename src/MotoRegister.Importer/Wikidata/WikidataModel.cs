namespace MotoRegister.Importer.Wikidata;

public record WikidataModel(
    string WikidataId,
    string Name,
    string ManufacturerWikidataId,
    int? StartYear,
    int? EndYear);
