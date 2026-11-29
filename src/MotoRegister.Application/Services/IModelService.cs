using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Queries;

namespace MotoRegister.Application.Services;

public interface IModelService
{
    Task<PagedResult<ModelDto>> GetAllAsync(ModelQuery query);
    Task<ModelDto?> GetByIdAsync(int id);
    Task<ModelDto> CreateAsync(CreateModelDto dto);
    Task<bool> DeleteAsync(int id);
}