using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder
            .HasMany(s => s.Ingredients)
            .WithOne(i => i.Supplier)
            .HasForeignKey(i => i.SupplierId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
    
}