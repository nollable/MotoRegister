namespace MotoRegister.Importer.Wikidata;

public record SparqlResponse(SparqlResults Results);

public record SparqlResults(List<Dictionary<string, SparqlValue>> Bindings);

public record SparqlValue(string Type, string Value);
