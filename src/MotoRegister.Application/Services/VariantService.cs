using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Exceptions;
using MotoRegister.Application.Interfaces;
using MotoRegister.Application.Mapping;
using MotoRegister.Application.Queries;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Services;

public class VariantService : IVariantService
{
    private readonly IVariantRepository _variantRepository;
    private readonly IModelRepository _modelRepository;

    public VariantService(IVariantRepository variantRepository, IModelRepository modelRepository)
    {
        _variantRepository = variantRepository;
        _modelRepository = modelRepository;
    }

    public async Task<PagedResult<VariantDto>> GetAllAsync(VariantQuery query)
    {
        var result = await _variantRepository.GetAllAsync(query);

        return new PagedResult<VariantDto>(
            result.Items.Select(v => v.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<VariantDto?> GetByIdAsync(int id)
    {
        var variant = await _variantRepository.GetByIdAsync(id);
        return variant is null ? null : variant.ToDto();
    }

    public async Task<VariantDto> CreateAsync(CreateVariantDto dto)
    {
        var model = await _modelRepository.GetByIdAsync(dto.ModelId);
        if (model is null)
        {
            throw new NotFoundException($"Modell med id {dto.ModelId} finns inte.");
        }

        var name = string.IsNullOrWhiteSpace(dto.Name) ? null : dto.Name.Trim();

        if (await _variantRepository.ExistsAsync(dto.ModelId, dto.Year, name))
        {
            throw new ConflictException($"Varianten finns redan för modell {model.Name} år {dto.Year}.");
        }

        var variant = new Variant
        {
            ModelId = dto.ModelId,
            Model = model,
            Year = dto.Year,
            Name = name,
            Engine = dto.Engine.ToEntity(),
            Transmission = dto.Transmission.ToEntity(),
            Chassis = dto.Chassis.ToEntity(),
            Dimensions = dto.Dimensions.ToEntity()
        };

        _variantRepository.Add(variant);
        await _variantRepository.SaveChangesAsync();

        return variant.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var variant = await _variantRepository.GetByIdAsync(id);
        if (variant is null)
        {
            return false;
        }

        _variantRepository.Remove(variant);
        await _variantRepository.SaveChangesAsync();
        return true;
    }
}
