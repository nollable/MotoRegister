namespace MotoRegister.Importer.Import;

public static class ModelNameCleaner
{
    private static readonly string[] CompanySuffixes =
    {
        " Motorcycle Company",
        " Motor Corporation",
        " Motor Company",
        " Motorcycles Ltd",
        " Motorcycles",
        " Motorrad",
        " Motors",
        " Motor"
    };

    public static string Clean(string modelName, string manufacturerName)
    {
        var model = modelName.Trim();

        foreach (var prefix in GetPrefixes(manufacturerName))
        {
            if (model.StartsWith(prefix + " ", StringComparison.OrdinalIgnoreCase))
            {
                var rest = model[(prefix.Length + 1)..].Trim();
                if (rest.Length > 0)
                {
                    return rest;
                }
            }
        }

        return model;
    }

    private static IEnumerable<string> GetPrefixes(string manufacturerName)
    {
        var name = manufacturerName.Trim();

        var parenthesis = name.LastIndexOf(" (", StringComparison.Ordinal);
        if (parenthesis > 0 && name.EndsWith(')'))
        {
            name = name[..parenthesis];
        }

        yield return name;

        foreach (var suffix in CompanySuffixes)
        {
            if (name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) && name.Length > suffix.Length)
            {
                yield return name[..^suffix.Length];
            }
        }
    }
}
