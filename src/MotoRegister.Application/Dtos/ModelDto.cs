using MotoRegister.Domain.Entities;

namespace MotoRegister.Application.Dtos;

public record ModelDto(int Id, string Name, int ManufacturerId, string? ManufacturerName, int? ProductionYearStart, int? ProductionYearEnd);