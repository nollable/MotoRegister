using Microsoft.EntityFrameworkCore;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence;

public class MotoRegisterDbContext : DbContext
{
    public MotoRegisterDbContext(DbContextOptions<MotoRegisterDbContext> options)
        : base(options)
    {
    }
    // DbSet for Manufacturer entity
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    // dbset for Model and Variant entities
    public DbSet<Model> Models => Set<Model>();

    // DbSet for Variant entity
    public DbSet<Variant> Variants => Set<Variant>();

    // DbSet for EngineSpec entity
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MotoRegisterDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }
}