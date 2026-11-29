using MotoRegister.Application.Common;
using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Interfaces;

public interface IVariantRepository
{
    Task<PagedResult<Variant>> GetAllAsync(VariantQuery query);
    Task<Variant?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int modelId, int year, string? name);
    void Add(Variant variant);
    void Remove(Variant variant);
    Task SaveChangesAsync();
}