using Core.Entities;

namespace Core.Specifications;

public class RawMaterialWithSupplierSpecification : BaseSpecification<RawMaterial>
{
    public RawMaterialWithSupplierSpecification()
    {
        Includes.Add(r => r.Supplier!);
        OrderByAscending = r => r.ArticleNumber;
    }
}