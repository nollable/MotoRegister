using MotoRegister.Application.Dtos;

namespace MotoRegister.Application.Services;

public interface IVariantService
{
    Task<IReadOnlyList<VariantDto>> GetAllAsync();
    Task<VariantDto?> GetByIdAsync(int id);
    Task<VariantDto> CreateAsync(CreateVariantDto dto);
    Task<bool> DeleteAsync(int id);
}
