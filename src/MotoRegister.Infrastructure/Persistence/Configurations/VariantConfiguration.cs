using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Configurations;

public class VariantConfiguration : IEntityTypeConfiguration<Variant>
{
    public void Configure(EntityTypeBuilder<Variant> builder)
    {
        builder.Property(v => v.Name)
            .HasMaxLength(100);

        builder.HasIndex(v => new { v.ModelId, v.Year, v.Name })
            .IsUnique()
            .AreNullsDistinct(false);

        builder.HasOne(v => v.Model)
            .WithMany(m => m.Variants)
            .HasForeignKey(v => v.ModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ComplexProperty(v => v.Engine, engine =>
        {
            engine.Property(e => e.FuelSystem).HasMaxLength(100);
            engine.Property(e => e.Description).HasMaxLength(500);
        });

        builder.ComplexProperty(v => v.Transmission, transmission =>
        {
            transmission.Property(t => t.Clutch).HasMaxLength(100);
        });

        builder.ComplexProperty(v => v.Chassis, chassis =>
        {
            chassis.Property(c => c.Frame).HasMaxLength(100);
            chassis.Property(c => c.FrontSuspension).HasMaxLength(100);
            chassis.Property(c => c.RearSuspension).HasMaxLength(100);
            chassis.Property(c => c.FrontBrakes).HasMaxLength(100);
            chassis.Property(c => c.RearBrakes).HasMaxLength(100);
            chassis.Property(c => c.FrontTyre).HasMaxLength(50);
            chassis.Property(c => c.RearTyre).HasMaxLength(50);
        });

        builder.ComplexProperty(v => v.Dimensions);
    }
}