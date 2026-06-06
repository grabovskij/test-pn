using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PnMaterials.Domain.Entities;

namespace PnMaterials.Infrastructure.Data.Configurations;

internal sealed class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests");

        builder.HasKey(r => r.Number);

        builder.Property(r => r.Number)
            .HasMaxLength(10)
            .IsFixedLength();

        builder.Property(r => r.CreatedAt);

        builder.Property(r => r.DeliveryDate);

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasMany(r => r.Items)
            .WithOne()
            .HasForeignKey("PurchaseRequestNumber")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(PurchaseRequest.Items))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
