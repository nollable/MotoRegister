using Microsoft.EntityFrameworkCore;
using MotoRegister.Domain.Entities;
using MotoRegister.Importer.Wikidata;
using MotoRegister.Infrastructure.Persistence;

namespace MotoRegister.Importer.Import;

public class ManufacturerImporter
{
    private const int MaxNameLength = 100;

    private readonly MotoRegisterDbContext _context;
    private readonly WikidataClient _wikidata;

    public ManufacturerImporter(MotoRegisterDbContext context, WikidataClient wikidata)
    {
        _context = context;
        _wikidata = wikidata;
    }

    public async Task<ImportResult> ImportAsync()
    {
        var fromWikidata = await _wikidata.GetManufacturersAsync();

        var existing = await _context.Manufacturers.ToListAsync();

        var byWikidataId = existing
            .Where(m => m.WikidataId != null)
            .ToDictionary(m => m.WikidataId!);

        var withoutWikidataId = existing
            .Where(m => m.WikidataId == null)
            .GroupBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var usedNames = new HashSet<string>(existing.Select(m => m.Name), StringComparer.OrdinalIgnoreCase);

        int created = 0, linked = 0, updated = 0, unchanged = 0;

        foreach (var item in fromWikidata)
        {
            if (byWikidataId.TryGetValue(item.WikidataId, out var known))
            {
                if (UpdateFacts(known, item))
                {
                    updated++;
                }
                else
                {
                    unchanged++;
                }

                continue;
            }

            var name = Truncate(item.Name.Trim(), MaxNameLength);

            if (withoutWikidataId.Remove(name, out var manual))
            {
                manual.WikidataId = item.WikidataId;
                UpdateFacts(manual, item);
                byWikidataId[item.WikidataId] = manual;
                linked++;
                continue;
            }

            var uniqueName = MakeUniqueName(item, usedNames);

            var manufacturer = new Manufacturer
            {
                Name = uniqueName,
                Country = item.Country,
                FoundedYear = item.FoundedYear,
                WikidataId = item.WikidataId
            };

            _context.Manufacturers.Add(manufacturer);
            usedNames.Add(uniqueName);
            byWikidataId[item.WikidataId] = manufacturer;
            created++;
        }

        await _context.SaveChangesAsync();

        return new ImportResult(created, linked, updated, unchanged);
    }

    private static bool UpdateFacts(Manufacturer manufacturer, WikidataManufacturer item)
    {
        var changed = false;

        if (item.Country is not null && manufacturer.Country != item.Country)
        {
            manufacturer.Country = Truncate(item.Country, MaxNameLength);
            changed = true;
        }

        if (item.FoundedYear is not null && manufacturer.FoundedYear != item.FoundedYear)
        {
            manufacturer.FoundedYear = item.FoundedYear;
            changed = true;
        }

        return changed;
    }

    private static string MakeUniqueName(WikidataManufacturer item, HashSet<string> usedNames)
    {
        var baseName = item.Name.Trim();

        var candidates = new List<string> { baseName };

        if (item.Country is not null)
        {
            candidates.Add(WithSuffix(baseName, item.Country));
        }

        candidates.Add(WithSuffix(baseName, item.WikidataId));

        foreach (var candidate in candidates)
        {
            if (!usedNames.Contains(candidate))
            {
                return candidate;
            }
        }

        return WithSuffix(baseName, item.WikidataId);
    }

    private static string WithSuffix(string baseName, string suffix)
    {
        var end = $" ({suffix})";
        return Truncate(baseName, MaxNameLength - end.Length) + end;
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
