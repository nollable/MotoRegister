using System.ComponentModel.DataAnnotations;
using MotoRegister.Domain.Enums;

namespace MotoRegister.Application.Dtos;

public record EngineSpecDto(
    EngineLayout? Layout,
    [Range(0, 180)] int? CylinderAngleDeg,
    [Range(1, 16)] int? Cylinders,
    StrokeType? Stroke,
    [Range(1, 10000)] int? DisplacementCc,
    decimal? BoreMm,
    decimal? StrokeMm,
    decimal? CompressionRatio,
    CoolingType? Cooling,
    AspirationType? Aspiration,
    FuelType? Fuel,
    [StringLength(100)] string? FuelSystem,
    [StringLength(500)] string? Description,
    decimal? PowerKw,
    int? PowerRpm,
    decimal? TorqueNm,
    int? TorqueRpm);

public record TransmissionSpecDto(
    [Range(1, 12)] int? Gears,
    [StringLength(100)] string? Clutch,
    FinalDriveType? FinalDrive);

public record ChassisSpecDto(
    [StringLength(100)] string? Frame,
    [StringLength(100)] string? FrontSuspension,
    [StringLength(100)] string? RearSuspension,
    int? FrontTravelMm,
    int? RearTravelMm,
    [StringLength(100)] string? FrontBrakes,
    [StringLength(100)] string? RearBrakes,
    bool? Abs,
    [StringLength(50)] string? FrontTyre,
    [StringLength(50)] string? RearTyre,
    decimal? RakeDeg,
    int? TrailMm);

public record DimensionSpecDto(
    int? WheelbaseMm,
    int? SeatHeightMm,
    int? DryWeightKg,
    int? WetWeightKg,
    decimal? FuelCapacityL);