using System.ComponentModel.DataAnnotations;
using MotoRegister.Domain.Enums;

namespace MotoRegister.Application.Queries;

public class ModelQuery
{
    public int? ManufacturerId { get; set; }
    public MotorcycleCategory? Category { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
