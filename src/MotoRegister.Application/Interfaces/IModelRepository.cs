using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Interfaces;

public interface IModelRepository
{
    Task<IReadOnlyList<Model>> GetAllAsync();
    Task<Model?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int manufacturerId, string name);
    Task<bool> HasVariantsAsync(int id);
    void Add(Model model);
    void Remove(Model model);
    Task SaveChangesAsync();
}
