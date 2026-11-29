using Microsoft.EntityFrameworkCore;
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

    public async Task<IReadOnlyList<Variant>> GetAllAsync(VariantQuery query)
    {
        IQueryable<Variant> variants = _context.Variants
            .AsNoTracking()
            .Include(v => v.Model)
                .ThenInclude(m => m.Manufacturer);

        if (query.ManufacturerId is not null)
        {
            variants = variants.Where(v => v.Model.ManufacturerId == query.ManufacturerId);
        }

        return await variants
            .OrderBy(v => v.Model.Manufacturer.Name)
            .ThenBy(v => v.Model.Name)
            .ThenBy(v => v.Year)
            .ToListAsync();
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
}