using Microsoft.EntityFrameworkCore;
using PnMaterials.Domain.Entities;

namespace PnMaterials.Infrastructure.Data;

public sealed class PnMaterialsDbContext : DbContext
{
    public DbSet<MaterialGroup> MaterialGroups => Set<MaterialGroup>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<PurchaseRequestItem> PurchaseRequestItems => Set<PurchaseRequestItem>();

    public PnMaterialsDbContext(DbContextOptions<PnMaterialsDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // SQL Server sequences for code/number generation
        modelBuilder.HasSequence<long>("MaterialCodeSequence")
            .StartsAt(10_000_000)
            .IncrementsBy(1);

        modelBuilder.HasSequence<long>("RequestNumberSequence")
            .StartsAt(5_000_000_000)
            .IncrementsBy(1);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PnMaterialsDbContext).Assembly);
    }
}
