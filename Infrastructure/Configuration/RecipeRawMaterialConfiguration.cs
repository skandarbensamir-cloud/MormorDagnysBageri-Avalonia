using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;
public class RecipeRawMaterialConfiguration: IEntityTypeConfiguration<RecipeRawMaterial>
    {
        public void Configure(EntityTypeBuilder<RecipeRawMaterial> builder)
        {
            builder.ToTable("RecipeRawMaterials");
            builder.HasKey(r => new { r.RecipeId, r.RawMaterialId});

        }
    }
