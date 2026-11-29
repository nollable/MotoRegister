using Microsoft.EntityFrameworkCore;
using MotoRegister.Application.Interfaces;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Repositories;

public class ModelRepository : IModelRepository
{
    private readonly MotoRegisterDbContext _context;

    public ModelRepository(MotoRegisterDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Model>> GetAllAsync()
    {
        return await _context.Models
            .AsNoTracking()
            .Include(m => m.Manufacturer)
            .OrderBy(m => m.Manufacturer.Name)
            .ThenBy(m => m.Name)
            .ToListAsync();
    }

    public Task<Model?> GetByIdAsync(int id)
    {
        return _context.Models
            .Include(m => m.Manufacturer)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public Task<bool> ExistsAsync(int manufacturerId, string name)
    {
        return _context.Models.AnyAsync(m => m.ManufacturerId == manufacturerId && m.Name == name);
    }

    public Task<bool> HasVariantsAsync(int id)
    {
        return _context.Variants.AnyAsync(v => v.ModelId == id);
    }

    public void Add(Model model)
    {
        _context.Models.Add(model);
    }

    public void Remove(Model model)
    {
        _context.Models.Remove(model);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}