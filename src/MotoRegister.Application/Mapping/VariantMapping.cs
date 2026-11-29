using MotoRegister.Application.Dtos;
using MotoRegister.Domain.Entities;
using MotoRegister.Domain.ValueObjects;

namespace MotoRegister.Application.Mapping;

public static class VariantMapping
{
    public static VariantDto ToDto(this Variant variant) =>
        new(
            variant.Id,
            variant.Year,
            variant.Name,
            variant.ModelId,
            variant.Model.Name,
            variant.Model.Manufacturer.Name,
            variant.Engine.PowerHp,
            variant.Engine.ToDto(),
            variant.Transmission.ToDto(),
            variant.Chassis.ToDto(),
            variant.Dimensions.ToDto());

    public static EngineSpecDto ToDto(this EngineSpec e) =>
        new(
            e.Layout,
            e.CylinderAngleDeg,
            e.Cylinders,
            e.Stroke,
            e.DisplacementCc,
            e.BoreMm,
            e.StrokeMm,
            e.CompressionRatio,
            e.Cooling,
            e.Aspiration,
            e.Fuel,
            e.FuelSystem,
            e.Description,
            e.PowerKw,
            e.PowerRpm,
            e.TorqueNm,
            e.TorqueRpm);

    public static TransmissionSpecDto ToDto(this TransmissionSpec t) =>
        new(t.Gears, t.Clutch, t.FinalDrive);

    public static ChassisSpecDto ToDto(this ChassisSpec c) =>
        new(
            c.Frame,
            c.FrontSuspension,
            c.RearSuspension,
            c.FrontTravelMm,
            c.RearTravelMm,
            c.FrontBrakes,
            c.RearBrakes,
            c.Abs,
            c.FrontTyre,
            c.RearTyre,
            c.RakeDeg,
            c.TrailMm);

    public static DimensionSpecDto ToDto(this DimensionSpec d) =>
        new(d.WheelbaseMm, d.SeatHeightMm, d.DryWeightKg, d.WetWeightKg, d.FuelCapacityL);

    public static EngineSpec ToEntity(this EngineSpecDto? dto)
    {
        if (dto is null) return new();
        return new EngineSpec
        {
            Layout = dto.Layout,
            CylinderAngleDeg = dto.CylinderAngleDeg,
            Cylinders = dto.Cylinders,
            Stroke = dto.Stroke,
            DisplacementCc = dto.DisplacementCc,
            BoreMm = dto.BoreMm,
            StrokeMm = dto.StrokeMm,
            CompressionRatio = dto.CompressionRatio,
            Cooling = dto.Cooling,
            Aspiration = dto.Aspiration,
            Fuel = dto.Fuel,
            FuelSystem = dto.FuelSystem?.Trim(),
            Description = dto.Description?.Trim(),
            PowerKw = dto.PowerKw,
            PowerRpm = dto.PowerRpm,
            TorqueNm = dto.TorqueNm,
            TorqueRpm = dto.TorqueRpm
        };
    }

    public static TransmissionSpec ToEntity(this TransmissionSpecDto? dto)
    {
        if (dto is null) return new();
        return new TransmissionSpec
        {
            Gears = dto.Gears,
            Clutch = dto.Clutch?.Trim(),
            FinalDrive = dto.FinalDrive
        };
    }

    public static ChassisSpec ToEntity(this ChassisSpecDto? dto)
    {
        if (dto is null) return new();
        return new ChassisSpec
        {
            Frame = dto.Frame?.Trim(),
            FrontSuspension = dto.FrontSuspension?.Trim(),
            RearSuspension = dto.RearSuspension?.Trim(),
            FrontTravelMm = dto.FrontTravelMm,
            RearTravelMm = dto.RearTravelMm,
            FrontBrakes = dto.FrontBrakes?.Trim(),
            RearBrakes = dto.RearBrakes?.Trim(),
            Abs = dto.Abs,
            FrontTyre = dto.FrontTyre?.Trim(),
            RearTyre = dto.RearTyre?.Trim(),
            RakeDeg = dto.RakeDeg,
            TrailMm = dto.TrailMm
        };
    }

    public static DimensionSpec ToEntity(this DimensionSpecDto? dto)
    {
        if (dto is null) return new();
        return new DimensionSpec
        {
            WheelbaseMm = dto.WheelbaseMm,
            SeatHeightMm = dto.SeatHeightMm,
            DryWeightKg = dto.DryWeightKg,
            WetWeightKg = dto.WetWeightKg,
            FuelCapacityL = dto.FuelCapacityL
        };
    }
}
