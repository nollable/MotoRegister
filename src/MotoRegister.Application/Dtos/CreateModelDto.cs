namespace MotoRegister.Application.Dtos;

public record CreateModelDto(string Name, int ManufacturerId, int? ProductionYearStart, int? ProductionYearEnd);