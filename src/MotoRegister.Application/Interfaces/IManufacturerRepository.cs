using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Interfaces;

public interface IManufacturerRepository
{
    Task<IReadOnlyList<Manufacturer>> GetAllAsync();
    Task<Manufacturer?> GetByIdAsync(int id);
    Task<bool> ExistsByNameAsync(string name);
    void Add(Manufacturer manufacturer);
    void Remove(Manufacturer manufacturer);
    Task SaveChangesAsync();

    Task<bool> HasModelsAsync(int id);
}