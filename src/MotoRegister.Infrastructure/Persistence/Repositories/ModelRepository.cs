using Microsoft.EntityFrameworkCore;
using MotoRegister.Application.Common;
using MotoRegister.Application.Interfaces;
using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Repositories;

public class ModelRepository : IModelRepository
{
    private readonly MotoRegisterDbContext _context;

    public ModelRepository(MotoRegisterDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Model>> GetAllAsync(ModelQuery query)
    {
        IQueryable<Model> models = _context.Models
            .AsNoTracking()
            .Include(m => m.Manufacturer);

        if (query.ManufacturerId is not null)
        {
            models = models.Where(m => m.ManufacturerId == query.ManufacturerId);
        }

        if (query.Category is not null)
        {
            models = models.Where(m => m.Category == query.Category);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = LikePattern.Contains(query.Search);

            models = models.Where(m =>
                EF.Functions.ILike(m.Name, pattern) ||
                EF.Functions.ILike(m.Manufacturer.Name, pattern));
        }

        var totalCount = await models.CountAsync();

        var items = await models
            .OrderBy(m => m.Manufacturer.Name)
            .ThenBy(m => m.Name)
            .ThenBy(m => m.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Model>(items, query.Page, query.PageSize, totalCount);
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