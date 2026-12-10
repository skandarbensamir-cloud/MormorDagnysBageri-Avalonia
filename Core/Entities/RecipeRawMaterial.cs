namespace Core.Entities;

public class RecipeRawMaterial
{
    public decimal AmountKg {get; set;}
    public int RawMaterialId {get; set;}
    public RawMaterial RawMaterial {get; set;} = null!;
    public int RecipeId {get; set;}
    public Recipe Recipe {get; set;} = null!;

}