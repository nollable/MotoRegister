using System.ComponentModel.DataAnnotations;
using MotoRegister.Domain.Enums;

namespace MotoRegister.Application.Queries;

public class VariantQuery
{
    public int? ManufacturerId { get; set; }
    public int? ModelId { get; set; }

    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    public int? MinCc { get; set; }
    public int? MaxCc { get; set; }

    public MotorcycleCategory? Category { get; set; }
    public EngineLayout? Layout { get; set; }
    public FuelType? Fuel { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }
}