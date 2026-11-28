using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Configurations;

public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.Property(m => m.Name)
            .HasColumnType("citext")
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Manufacturers_Name_Length", "char_length(\"Name\") <= 100"));

        builder.HasIndex(m => m.Name)
            .IsUnique();

        builder.Property(m => m.Country)
            .HasMaxLength(100);

        builder.HasMany(m => m.Models)
            .WithOne(model => model.Manufacturer)
            .HasForeignKey(model => model.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}