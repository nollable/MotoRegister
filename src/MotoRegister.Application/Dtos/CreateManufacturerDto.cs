using System.ComponentModel.DataAnnotations;

namespace MotoRegister.Application.Dtos;

public record CreateManufacturerDto(
    [Required, StringLength(100)] string Name,
    [StringLength(100)] string? Country,
    [Range(1800, 2100)] int? FoundedYear);