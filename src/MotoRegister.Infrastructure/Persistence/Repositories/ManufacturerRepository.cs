using Microsoft.EntityFrameworkCore;
using MotoRegister.Application.Interfaces;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Repositories;

public class ManufacturerRepository : IManufacturerRepository
{
    private readonly MotoRegisterDbContext _context;

    public ManufacturerRepository(MotoRegisterDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Manufacturer>> GetAllAsync()
    {
        return await _context.Manufacturers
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

    public Task<bool> HasModelsAsync(int id)
    {
        return _context.Models.AnyAsync(m => m.ManufacturerId == id);
    }
}