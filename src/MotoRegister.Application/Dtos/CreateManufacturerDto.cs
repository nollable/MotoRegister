namespace MotoRegister.Application.Dtos;

public record CreateManufacturerDto(string Name, string? Country, int? FoundedYear);