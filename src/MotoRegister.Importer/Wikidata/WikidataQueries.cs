namespace MotoRegister.Importer.Wikidata;

public static class WikidataQueries
{
    public const string Manufacturers = """
        PREFIX wd: <http://www.wikidata.org/entity/>
        PREFIX wdt: <http://www.wikidata.org/prop/direct/>
        PREFIX rdfs: <http://www.w3.org/2000/01/rdf-schema#>

        SELECT ?manufacturer
               (SAMPLE(?label) AS ?name)
               (SAMPLE(?countryLabel) AS ?country)
               (MIN(?year) AS ?founded)
        WHERE {
          ?manufacturer wdt:P31 wd:Q15081030 ;
                        rdfs:label ?label .
          FILTER(LANG(?label) = "en")

          FILTER NOT EXISTS { ?manufacturer wdt:P31 wd:Q23866334 }

          OPTIONAL {
            ?manufacturer wdt:P17 ?countryItem .
            ?countryItem rdfs:label ?countryLabel .
            FILTER(LANG(?countryLabel) = "en")
          }

          OPTIONAL {
            ?manufacturer wdt:P571 ?inception .
            BIND(YEAR(?inception) AS ?year)
          }
        }
        GROUP BY ?manufacturer
        ORDER BY ?name
        """;
}
