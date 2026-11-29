using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Queries;

namespace MotoRegister.Application.Services;

public interface IVariantService
{
    Task<PagedResult<VariantDto>> GetAllAsync(VariantQuery query);
    Task<VariantDto?> GetByIdAsync(int id);
    Task<VariantDto> CreateAsync(CreateVariantDto dto);
    Task<bool> DeleteAsync(int id);
}
