using EcomEx.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcomEx.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(
                id => id.Value,
                value => new ProductId(value));

        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.Sku).IsRequired();
        builder.HasIndex(p => p.Sku).IsUnique();

        builder.Property(p => p.CategoryId)
            .HasConversion(
                id => id.Value,
                value => new CategoryId(value));

        // Shadow Properties
        builder.Property<DateTime>("CreatedDate").IsRequired();
        builder.Property<DateTime?>("LastModifiedDate");
        builder.Property<bool>("IsDeleted");
        builder.Property<DateTime?>("DeletedDate");

        builder.HasQueryFilter(p => !EF.Property<bool>(p, "IsDeleted"));
    }
}