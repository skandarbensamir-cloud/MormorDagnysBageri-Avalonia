namespace Core.Entities;

public class Recipe : BaseEntity
{
    public int ProductId {get; set;}
    public Product Product {get; set;} = null!;
    public required string Instructions {get; set;}
    public List<RecipeRawMaterial> RecipeRawMaterials {get; set;} = [];

}