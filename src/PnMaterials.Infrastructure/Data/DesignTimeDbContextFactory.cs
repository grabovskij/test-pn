using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PnMaterials.Infrastructure.Data;

/// <summary>
/// Фабрика для создания DbContext в design-time (dotnet ef migrations).
/// Используется только инструментами EF Core, не влияет на runtime.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PnMaterialsDbContext>
{
    public PnMaterialsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PnMaterialsDbContext>()
            .UseSqlServer("Server=.;Database=PnMaterials;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new PnMaterialsDbContext(options);
    }
}
