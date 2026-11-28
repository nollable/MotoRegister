using MotoRegister.Application.Dtos;
using MotoRegister.Application.Exceptions;
using MotoRegister.Application.Interfaces;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Services;

public class ManufacturerService : IManufacturerService
{
    private readonly IManufacturerRepository _repository;

    public ManufacturerService(IManufacturerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ManufacturerDto>> GetAllAsync()
    {
        var manufacturers = await _repository.GetAllAsync();
        return manufacturers.Select(ToDto).ToList();
    }

    public async Task<ManufacturerDto?> GetByIdAsync(int id)
    {
        var manufacturer = await _repository.GetByIdAsync(id);
        return manufacturer is null ? null : ToDto(manufacturer);
    }

    public async Task<ManufacturerDto> CreateAsync(CreateManufacturerDto dto)
    {
        var name = dto.Name.Trim();

        if (await _repository.ExistsByNameAsync(name))
        {
            throw new ConflictException($"Tillverkaren '{name}' finns redan.");
        }

        var manufacturer = new Manufacturer
        {
            Name = name,
            Country = dto.Country?.Trim(),
            FoundedYear = dto.FoundedYear
        };

        _repository.Add(manufacturer);
        await _repository.SaveChangesAsync();

        return ToDto(manufacturer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var manufacturer = await _repository.GetByIdAsync(id);
        if (manufacturer is null)
        {
            return false;
        }

        // Check if the manufacturer has any associated models before deleting
        if (await _repository.HasModelsAsync(id))
        {
            throw new ConflictException(
                $"Tillverkaren '{manufacturer.Name}' har modeller och kan inte raderas. Radera modellerna först.");
        }


        _repository.Remove(manufacturer);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static ManufacturerDto ToDto(Manufacturer manufacturer)
    {
        return new ManufacturerDto(
            manufacturer.Id,
            manufacturer.Name,
            manufacturer.Country,
            manufacturer.FoundedYear);
    }
}