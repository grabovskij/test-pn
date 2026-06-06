using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PnMaterials.Domain.Entities;

namespace PnMaterials.Infrastructure.Data.Configurations;

internal sealed class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials");

        builder.HasKey(m => m.Code);

        builder.Property(m => m.Code)
            .HasMaxLength(8)
            .IsFixedLength();

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(m => m.Description)
            .HasMaxLength(200);

        builder.Property(m => m.Unit)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasOne<MaterialGroup>()
            .WithMany()
            .HasForeignKey(m => m.GroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
