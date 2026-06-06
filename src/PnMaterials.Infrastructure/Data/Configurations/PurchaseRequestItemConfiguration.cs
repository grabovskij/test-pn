using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PnMaterials.Domain.Entities;

namespace PnMaterials.Infrastructure.Data.Configurations;

internal sealed class PurchaseRequestItemConfiguration : IEntityTypeConfiguration<PurchaseRequestItem>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestItem> builder)
    {
        builder.ToTable("PurchaseRequestItems");

        // Теневой суррогатный ключ (в доменной модели Id отсутствует)
        builder.Property<int>("Id")
            .ValueGeneratedOnAdd();
        builder.HasKey("Id");

        builder.Property(i => i.MaterialCode)
            .IsRequired()
            .HasMaxLength(8)
            .IsFixedLength();

        builder.Property(i => i.MaterialName)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(i => i.Unit)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(i => i.Quantity)
            .HasPrecision(18, 4);

        builder.Property(i => i.Note)
            .HasMaxLength(200);
    }
}
