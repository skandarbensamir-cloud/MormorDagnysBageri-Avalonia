using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class RawMaterialMapping
{
    public static RawMaterialListDto MapTo(this RawMaterial rawMaterial)
    {
        return new RawMaterialListDto
        {
            Id = rawMaterial.Id,
            Name = rawMaterial.Name,
            ArticleNumber = rawMaterial.ArticleNumber,
            PricePerKg = rawMaterial.PricePerKg,
            SupplierName = rawMaterial.Supplier is null ? "Saknas" : rawMaterial.Supplier.Name


        };
    }
}
