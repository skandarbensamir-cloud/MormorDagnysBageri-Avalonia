using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RawMaterialRepository(BakeryDbContext context) : IRawMaterialRepository
{
    public async Task<IReadOnlyList<RawMaterial>> ListWithSupplierAsync()
    {
        return await context.RawMaterials
        .AsNoTracking()
        .Include(r => r.Supplier)
        .OrderBy(r => r.ArticleNumber)
        .ToListAsync();
    }
}