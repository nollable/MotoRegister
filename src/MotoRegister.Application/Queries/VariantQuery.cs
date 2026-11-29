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

    public VariantSortBy? SortBy { get; set; }
    public bool Descending { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}