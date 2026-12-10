using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;
public class SupplierConfiguration: IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");

            builder.Property(s => s.Name)
            .HasMaxLength(80)
            .IsRequired();

            builder.HasIndex(s => s.Name).IsUnique();

            builder.HasMany(s => s.RawMaterials)
            .WithOne(r => r.Supplier)
            .HasForeignKey(r => r.SupplierId)
            // Enligt kravet: så tas en leverantör bort sätts råvarans leverantör till NULL 
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(s => s.Addresses)
            .WithMany(a => a.Suppliers)
            .UsingEntity("supplieraddresses",
            r => r.HasOne(typeof(Address)).WithMany().HasForeignKey("address_id").OnDelete(DeleteBehavior.Restrict),
            r => r.HasOne(typeof(Supplier)).WithMany().HasForeignKey("supplier_id").OnDelete(DeleteBehavior.Cascade));

        }
    }
