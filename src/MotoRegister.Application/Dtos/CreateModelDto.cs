using System.ComponentModel.DataAnnotations;

namespace MotoRegister.Application.Dtos;

public record CreateModelDto(
    [Required, StringLength(100)] string Name,
    [Range(1, int.MaxValue)] int ManufacturerId,
    [Range(1885, 2100)] int? ProductionYearStart, // Ungefär när första motorcyklarna började produceras    
    [Range(1885, 2100)] int? ProductionYearEnd) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ProductionYearStart is not null
            && ProductionYearEnd is not null
            && ProductionYearEnd < ProductionYearStart)
        {
            yield return new ValidationResult(
                "Slutår kan inte vara före startår.",
                new[] { nameof(ProductionYearEnd) });
        }
    }
}