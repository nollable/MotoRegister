using MotoRegister.Domain.Enums;

namespace MotoRegister.Domain.Entities;

public class Model
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public MotorcycleCategory? Category { get; set; }
    public int? ProductionYearStart { get; set; }
    public int? ProductionYearEnd { get; set; }
    public string? WikidataId { get; set; }

    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;

    public ICollection<Variant> Variants { get; set; } = new List<Variant>();
}