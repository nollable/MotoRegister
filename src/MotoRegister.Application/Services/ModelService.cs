using MotoRegister.Application.Dtos;
using MotoRegister.Application.Exceptions;
using MotoRegister.Application.Interfaces;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Services;

public class ModelService : IModelService
{
    private readonly IModelRepository _repository;

    public ModelService(IModelRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ModelDto>> GetAllAsync()
    {
        var models = await _repository.GetAllAsync();
        return models.Select(ToDto).ToList();
    }

    public async Task<ModelDto?> GetByIdAsync(int id)
    {
        var model = await _repository.GetByIdAsync(id);
        return model is null ? null : ToDto(model);
    }

    public async Task<ModelDto> CreateAsync(CreateModelDto dto)
    {
        var name = dto.Name.Trim();

        if (await _repository.ExistsByNameAsync(name))
        {
            throw new ConflictException($"Tillverkaren '{name}' finns redan.");
        }

        var model = new Model
        {
            Name = name,
            ProductionYearStart = dto.ProductionYearStart,
            ProductionYearEnd = dto.ProductionYearEnd
        };

        _repository.Add(model);
        await _repository.SaveChangesAsync();

        return ToDto(model);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var model = await _repository.GetByIdAsync(id);
        if (model is null)
        {
            return false;
        }

        _repository.Remove(model);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static ModelDto ToDto(Model model)
    {
        return new ModelDto(
            model.Id,
            model.Name,
            model.ProductionYearStart,
            model.ProductionYearEnd);
    }
}