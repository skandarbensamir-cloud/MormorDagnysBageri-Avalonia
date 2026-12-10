namespace Core.Entities;

public class Purchase : BaseEntity
{
    public int RawMaterialId {get; set;}
    public RawMaterial RawMaterial {get; set;} = null!;
    public decimal AmountKg {get; set;}
    public DateOnly PurchaseDate {get; set;}
}