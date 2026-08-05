using Microsoft.EntityFrameworkCore;

namespace ProjectEclipse.Persistence;

/// <summary>
/// Base <see cref="DbContext"/> for every service database.
/// Applies all <c>IEntityTypeConfiguration</c> found in the concrete context's assembly.
/// </summary>
public abstract class EclipseDbContext : DbContext
{
    protected EclipseDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
