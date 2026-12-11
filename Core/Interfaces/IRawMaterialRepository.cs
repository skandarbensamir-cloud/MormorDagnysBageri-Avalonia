using Core.Entities;

namespace Core.Interfaces;
    
public interface IRawMaterialRepository
{
  Task<IReadOnlyList<RawMaterial>> ListWithSupplierAsync();
}
