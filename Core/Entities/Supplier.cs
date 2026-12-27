namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? ContactPerson { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    public List<Ingredient> Ingredients { get; set; } = [];
}