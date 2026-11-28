using MotoRegister.Domain.Enums;

namespace MotoRegister.Domain.ValueObjects;

public class TransmissionSpec
{
    public int? Gears { get; set; }
    public string? Clutch { get; set; }
    public FinalDriveType? FinalDrive { get; set; }
}