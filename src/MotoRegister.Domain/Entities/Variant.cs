using MotoRegister.Domain.ValueObjects;

namespace MotoRegister.Domain.Entities;

public class Variant
{
    public int Id { get; set; }
    public int Year { get; set; }
    public string? Name { get; set; }

    public int ModelId { get; set; }
    public Model Model { get; set; } = null!;

    public EngineSpec Engine { get; set; } = new();
    public TransmissionSpec Transmission { get; set; } = new();
    public ChassisSpec Chassis { get; set; } = new();
    public DimensionSpec Dimensions { get; set; } = new();
}