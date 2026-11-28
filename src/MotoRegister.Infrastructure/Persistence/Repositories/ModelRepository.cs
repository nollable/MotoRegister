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
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public Task<Manufacturer?> GetByIdAsync(int id)
    {
        return _context.Manufacturers.FirstOrDefaultAsync(m => m.Id == id);
    }

    public Task<bool> ExistsByNameAsync(string name)
    {
        return _context.Manufacturers.AnyAsync(m => m.Name == name);
    }

    public void Add(Manufacturer manufacturer)
    {
        _context.Manufacturers.Add(manufacturer);
    }

    public void Remove(Manufacturer manufacturer)
    {
        _context.Manufacturers.Remove(manufacturer);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}