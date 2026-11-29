using System.ComponentModel.DataAnnotations;

namespace MotoRegister.Application.Dtos;

public record CreateVariantDto(
    [Range(1, int.MaxValue)] int ModelId,
    [Range(1885, 2100)] int Year,
    [StringLength(100)] string? Name,
    EngineSpecDto? Engine,
    TransmissionSpecDto? Transmission,
    ChassisSpecDto? Chassis,
    DimensionSpecDto? Dimensions);