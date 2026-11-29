using Microsoft.EntityFrameworkCore;
using MotoRegister.Application.Common;
using MotoRegister.Application.Interfaces;
using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Repositories;

public class VariantRepository : IVariantRepository
{
    private readonly MotoRegisterDbContext _context;

    public VariantRepository(MotoRegisterDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Variant>> GetAllAsync(VariantQuery query)
    {
        IQueryable<Variant> variants = _context.Variants
            .AsNoTracking()
            .Include(v => v.Model)
                .ThenInclude(m => m.Manufacturer);

        if (query.ManufacturerId is not null)
        {
            variants = variants.Where(v => v.Model.ManufacturerId == query.ManufacturerId);
        }
        
        if (query.ModelId is not null)
        {
            variants = variants.Where(v => v.ModelId == query.ModelId);
        }

        if (query.YearFrom is not null)
        {
            variants = variants.Where(v => v.Year >= query.YearFrom);
        }

        if (query.YearTo is not null)
        {
            variants = variants.Where(v => v.Year <= query.YearTo);
        }

        if (query.MinCc is not null)
        {
            variants = variants.Where(v => v.Engine.DisplacementCc >= query.MinCc);
        }

        if (query.MaxCc is not null)
        {
            variants = variants.Where(v => v.Engine.DisplacementCc <= query.MaxCc);
        }

        if (query.Category is not null)
        {
            variants = variants.Where(v => v.Model.Category == query.Category);
        }

        if (query.Layout is not null)
        {
            variants = variants.Where(v => v.Engine.Layout == query.Layout);
        }

        if (query.Fuel is not null)
        {
            variants = variants.Where(v => v.Engine.Fuel == query.Fuel);
        }

        // Apply case-insensitive search using ILIKE for PostgreSQL
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{EscapeLikePattern(query.Search.Trim())}%";

            variants = variants.Where(v =>
                EF.Functions.ILike(v.Model.Manufacturer.Name, pattern) ||
                EF.Functions.ILike(v.Model.Name, pattern) ||
                (v.Name != null && EF.Functions.ILike(v.Name, pattern)));
        }

        var totalCount = await variants.CountAsync();

        IOrderedQueryable<Variant> ordered = query.SortBy switch
        {
            VariantSortBy.Year => query.Descending
                ? variants.OrderByDescending(v => v.Year)
                : variants.OrderBy(v => v.Year),

            VariantSortBy.Power => query.Descending
                ? variants.OrderBy(v => v.Engine.PowerKw == null).ThenByDescending(v => v.Engine.PowerKw)
                : variants.OrderBy(v => v.Engine.PowerKw == null).ThenBy(v => v.Engine.PowerKw),

            VariantSortBy.Displacement => query.Descending
                ? variants.OrderBy(v => v.Engine.DisplacementCc == null).ThenByDescending(v => v.Engine.DisplacementCc)
                : variants.OrderBy(v => v.Engine.DisplacementCc == null).ThenBy(v => v.Engine.DisplacementCc),

            _ => variants
                .OrderBy(v => v.Model.Manufacturer.Name)
                .ThenBy(v => v.Model.Name)
                .ThenBy(v => v.Year)
        };

        var items = await ordered
            .ThenBy(v => v.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Variant>(items, query.Page, query.PageSize, totalCount);
    }

    public Task<Variant?> GetByIdAsync(int id)
    {
        return _context.Variants
            .Include(v => v.Model)
            .ThenInclude(m => m.Manufacturer)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public Task<bool> ExistsAsync(int modelId, int year, string? name)
    {
        return _context.Variants.AnyAsync(v =>
            v.ModelId == modelId && v.Year == year && v.Name == name);
    }

    public void Add(Variant variant)
    {
        _context.Variants.Add(variant);
    }

    public void Remove(Variant variant)
    {
        _context.Variants.Remove(variant);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }


    // Helper method to escape special characters for ILIKE queries
    private static string EscapeLikePattern(string input)
    {
        return input
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}