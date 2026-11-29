namespace MotoRegister.Application.Dtos;

public record VariantDto(
    int Id,
    int Year,
    string? Name,
    int ModelId,
    string ModelName,
    string ManufacturerName,
    decimal? PowerHp,
    EngineSpecDto Engine,
    TransmissionSpecDto Transmission,
    ChassisSpecDto Chassis,
    DimensionSpecDto Dimensions);