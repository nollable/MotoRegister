namespace MotoRegister.Domain.Entities;

public class Manufacturer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; } 
    public int? FoundedYear { get; set; } 
    public string? WikidataId { get; set; }

    public ICollection<Model> Models { get; set; } = new List<Model>();
}