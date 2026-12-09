using Core.Entities;

namespace Core.Entities;

public class Address : BaseEntity
{
    public required string AddressLine {get; set;}
    public int PostalCodeId {get; set;}
    public PostalCode PostalCode {get; set;} = null!;
    public List<Supplier> Suppliers {get; set;} = [];
}