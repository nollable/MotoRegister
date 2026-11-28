using Microsoft.EntityFrameworkCore;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence;

public class MotoRegisterDbContext : DbContext
{
    public MotoRegisterDbContext(DbContextOptions<MotoRegisterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Model> Models => Set<Model>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MotoRegisterDbContext).Assembly);
    }


}