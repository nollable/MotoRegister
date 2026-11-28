namespace MotoRegister.Domain.ValueObjects;

public class ChassisSpec
{
    public string? Frame { get; set; }
    public string? FrontSuspension { get; set; }
    public string? RearSuspension { get; set; }
    public int? FrontTravelMm { get; set; }
    public int? RearTravelMm { get; set; }
    public string? FrontBrakes { get; set; }
    public string? RearBrakes { get; set; }
    public bool? Abs { get; set; }
    public string? FrontTyre { get; set; }
    public string? RearTyre { get; set; }
    public decimal? RakeDeg { get; set; }
    public int? TrailMm { get; set; }
}