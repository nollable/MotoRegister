using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Interfaces;

public interface IVariantRepository
{
    Task<IReadOnlyList<Variant>> GetAllAsync(VariantQuery query);
    Task<Variant?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int modelId, int year, string? name);
    void Add(Variant variant);
    void Remove(Variant variant);
    Task SaveChangesAsync();
}