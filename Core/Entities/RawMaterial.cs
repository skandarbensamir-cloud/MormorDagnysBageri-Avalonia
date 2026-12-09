namespace Core.Entities;

public class RawMaterial : BaseEntity
{
    public required string ArticleNumber{get; set;}
    public required string Name {get; set;}
    public decimal PriicePerKg{get; set;}
    public int? SupplierId {get; set;}
    public Supplier? Supplier {get; set;}
}