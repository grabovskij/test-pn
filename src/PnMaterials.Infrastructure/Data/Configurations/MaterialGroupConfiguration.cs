using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PnMaterials.Domain.Entities;

namespace PnMaterials.Infrastructure.Data.Configurations;

internal sealed class MaterialGroupConfiguration : IEntityTypeConfiguration<MaterialGroup>
{
    public void Configure(EntityTypeBuilder<MaterialGroup> builder)
    {
        builder.ToTable("MaterialGroups");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(g => g.Description)
            .IsRequired()
            .HasMaxLength(200);
    }
}
