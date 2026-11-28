using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRegister.Domain.Entities;

namespace MotoRegister.Infrastructure.Persistence.Configurations;

public class ModelConfiguration : IEntityTypeConfiguration<Model>
{
    public void Configure(EntityTypeBuilder<Model> builder)
    {
        builder.Property(m => m.Name)
            .HasColumnType("citext")
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Models_Name_Length", "char_length(\"Name\") <= 100"));

        builder.HasIndex(m => new { m.ManufacturerId, m.Name })
            .IsUnique();
    }
}