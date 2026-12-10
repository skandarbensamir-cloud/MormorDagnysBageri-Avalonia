using Core.Entities;
using Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class BakeryDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Supplier> Suppliers {get; set;}
    public DbSet<RawMaterial> RawMaterials {get; set;}
    public DbSet<PostalCode> PostalCodes {get; set;}
    public DbSet<City> Cities {get; set;}
    public DbSet<Address> Addresses {get; set;}
    public DbSet<Product> Products {get; set;}
    public DbSet<Recipe> Recipes {get; set;}
    public DbSet<RecipeRawMaterial> RecipeRawMaterials {get; set;}
    public DbSet<Purchase> Purchases {get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SupplierConfiguration());
        modelBuilder.ApplyConfiguration(new RecipeRawMaterialConfiguration());
    }

}
