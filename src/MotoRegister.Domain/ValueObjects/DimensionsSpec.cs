namespace MotoRegister.Domain.ValueObjects;

public class DimensionSpec
{
    public int? WheelbaseMm { get; set; }
    public int? SeatHeightMm { get; set; }
    public int? DryWeightKg { get; set; }
    public int? WetWeightKg { get; set; }
    public decimal? FuelCapacityL { get; set; }
}