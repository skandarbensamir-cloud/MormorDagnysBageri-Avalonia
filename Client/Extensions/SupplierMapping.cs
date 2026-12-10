using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier supplier)
    {
        return new SupplierListDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
        
    };
    }
}
