namespace Core.Entities;

public class Product : BaseEntity
{
    public required string ProductName {get; set;}
    public decimal Price {get; set;}
    public Recipe? Recipe {get; set;}
}