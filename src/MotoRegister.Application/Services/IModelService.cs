using MotoRegister.Application.Dtos;

namespace MotoRegister.Application.Services;

public interface IModelService
{
    Task<IReadOnlyList<ModelDto>> GetAllAsync();
    Task<ModelDto?> GetByIdAsync(int id);
    Task<ModelDto> CreateAsync(CreateModelDto dto);
    Task<bool> DeleteAsync(int id);
}