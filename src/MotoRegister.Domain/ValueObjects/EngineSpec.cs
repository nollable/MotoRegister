using MotoRegister.Domain.Enums;

namespace MotoRegister.Domain.ValueObjects;

public class EngineSpec
{
    public EngineLayout? Layout { get; set; }
    public int? CylinderAngleDeg { get; set; }
    public int? Cylinders { get; set; }
    public StrokeType? Stroke { get; set; }
    public int? DisplacementCc { get; set; }
    public decimal? BoreMm { get; set; }
    public decimal? StrokeMm { get; set; }
    public decimal? CompressionRatio { get; set; }
    public CoolingType? Cooling { get; set; }
    public AspirationType? Aspiration { get; set; }
    public FuelType? Fuel { get; set; }
    public string? FuelSystem { get; set; }
    public string? Description { get; set; }

    public decimal? PowerKw { get; set; }
    public int? PowerRpm { get; set; }
    public decimal? TorqueNm { get; set; }
    public int? TorqueRpm { get; set; }

    public decimal? PowerHp => PowerKw is null ? null : Math.Round(PowerKw.Value * 1.341m, 1);
}