using CRNProductManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRNProductManagement.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(x => x.CreatedBy)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.ModifiedBy)
               .HasMaxLength(100);
    }
}