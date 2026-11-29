using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Exceptions;
using MotoRegister.Application.Interfaces;
using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Services;

public class ModelService : IModelService
{
    private readonly IModelRepository _modelRepository;
    private readonly IManufacturerRepository _manufacturerRepository;

    public ModelService(IModelRepository modelRepository, IManufacturerRepository manufacturerRepository)
    {
        _modelRepository = modelRepository;
        _manufacturerRepository = manufacturerRepository;
    }

    public async Task<PagedResult<ModelDto>> GetAllAsync(ModelQuery query)
    {
        var result = await _modelRepository.GetAllAsync(query);

        return new PagedResult<ModelDto>(
            result.Items.Select(ToDto).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<ModelDto?> GetByIdAsync(int id)
    {
        var model = await _modelRepository.GetByIdAsync(id);
        return model is null ? null : ToDto(model);
    }

    public async Task<ModelDto> CreateAsync(CreateModelDto dto)
    {
        var manufacturer = await _manufacturerRepository.GetByIdAsync(dto.ManufacturerId);
        if (manufacturer is null)
        {
            throw new NotFoundException($"Tillverkare med id {dto.ManufacturerId} finns inte.");
        }

        var name = dto.Name.Trim();

        if (await _modelRepository.ExistsAsync(dto.ManufacturerId, name))
        {
            throw new ConflictException($"Modellen '{name}' finns redan hos {manufacturer.Name}.");
        }

        var model = new Model
        {
            Name = name,
            ManufacturerId = dto.ManufacturerId,
            Manufacturer = manufacturer,
            ProductionYearStart = dto.ProductionYearStart,
            ProductionYearEnd = dto.ProductionYearEnd
        };

        _modelRepository.Add(model);
        await _modelRepository.SaveChangesAsync();

        return ToDto(model);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var model = await _modelRepository.GetByIdAsync(id);
        if (model is null)
        {
            return false;
        }

        if (await _modelRepository.HasVariantsAsync(id))
        {
            throw new ConflictException(
                $"Modellen '{model.Name}' har varianter och kan inte raderas. Radera varianterna först.");
        }

        _modelRepository.Remove(model);
        await _modelRepository.SaveChangesAsync();
        return true;
    }

    private static ModelDto ToDto(Model model)
    {
        return new ModelDto(
            model.Id,
            model.Name,
            model.ManufacturerId,
            model.Manufacturer.Name,
            model.ProductionYearStart,
            model.ProductionYearEnd);
    }
}