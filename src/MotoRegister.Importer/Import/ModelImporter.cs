using Microsoft.EntityFrameworkCore;
using MotoRegister.Domain.Entities;
using MotoRegister.Importer.Wikidata;
using MotoRegister.Infrastructure.Persistence;

namespace MotoRegister.Importer.Import;

public class ModelImporter
{
    private const int MaxNameLength = 100;
    private const int MinYear = 1885;
    private const int MaxYear = 2100;

    private readonly MotoRegisterDbContext _context;
    private readonly WikidataClient _wikidata;

    public ModelImporter(MotoRegisterDbContext context, WikidataClient wikidata)
    {
        _context = context;
        _wikidata = wikidata;
    }

    public async Task<ImportResult> ImportAsync()
    {
        var fromWikidata = await _wikidata.GetModelsAsync();

        var manufacturers = await _context.Manufacturers
            .Where(m => m.WikidataId != null)
            .ToDictionaryAsync(m => m.WikidataId!);

        var existing = await _context.Models.ToListAsync();

        var byWikidataId = existing
            .Where(m => m.WikidataId != null)
            .ToDictionary(m => m.WikidataId!);

        var withoutWikidataId = existing
            .Where(m => m.WikidataId == null)
            .GroupBy(m => Key(m.ManufacturerId, m.Name), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var usedNames = new HashSet<string>(
            existing.Select(m => Key(m.ManufacturerId, m.Name)),
            StringComparer.OrdinalIgnoreCase);

        int created = 0, linked = 0, updated = 0, unchanged = 0, skipped = 0;

        foreach (var item in fromWikidata)
        {
            if (!manufacturers.TryGetValue(item.ManufacturerWikidataId, out var manufacturer))
            {
                skipped++;
                continue;
            }

            var (start, end) = CleanYears(item.StartYear, item.EndYear);

            if (byWikidataId.TryGetValue(item.WikidataId, out var known))
            {
                if (UpdateYears(known, start, end))
                {
                    updated++;
                }
                else
                {
                    unchanged++;
                }

                continue;
            }

            var name = Truncate(ModelNameCleaner.Clean(item.Name, manufacturer.Name), MaxNameLength);

            if (withoutWikidataId.Remove(Key(manufacturer.Id, name), out var manual))
            {
                manual.WikidataId = item.WikidataId;
                UpdateYears(manual, start, end);
                byWikidataId[item.WikidataId] = manual;
                linked++;
                continue;
            }

            if (usedNames.Contains(Key(manufacturer.Id, name)))
            {
                name = WithSuffix(name, item.WikidataId);
            }

            var model = new Model
            {
                Name = name,
                ManufacturerId = manufacturer.Id,
                ProductionYearStart = start,
                ProductionYearEnd = end,
                WikidataId = item.WikidataId
            };

            _context.Models.Add(model);
            usedNames.Add(Key(manufacturer.Id, name));
            byWikidataId[item.WikidataId] = model;
            created++;
        }

        await _context.SaveChangesAsync();

        return new ImportResult(created, linked, updated, unchanged, skipped);
    }

    private static (int? Start, int? End) CleanYears(int? start, int? end)
    {
        start = IsValidYear(start) ? start : null;
        end = IsValidYear(end) ? end : null;

        if (start is not null && end is not null && end < start)
        {
            end = null;
        }

        return (start, end);
    }

    private static bool IsValidYear(int? year)
    {
        return year is >= MinYear and <= MaxYear;
    }

    private static bool UpdateYears(Model model, int? start, int? end)
    {
        var changed = false;

        if (start is not null && model.ProductionYearStart != start)
        {
            model.ProductionYearStart = start;
            changed = true;
        }

        if (end is not null && model.ProductionYearEnd != end)
        {
            model.ProductionYearEnd = end;
            changed = true;
        }

        return changed;
    }

    private static string Key(int manufacturerId, string name)
    {
        return $"{manufacturerId}|{name}";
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
