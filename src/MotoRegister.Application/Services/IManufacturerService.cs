using MotoRegister.Application.Dtos;

namespace MotoRegister.Application.Services;

public interface IManufacturerService
{
    Task<IReadOnlyList<ManufacturerDto>> GetAllAsync();
    Task<ManufacturerDto?> GetByIdAsync(int id);
    Task<ManufacturerDto> CreateAsync(CreateManufacturerDto dto);
    Task<bool> DeleteAsync(int id);
}