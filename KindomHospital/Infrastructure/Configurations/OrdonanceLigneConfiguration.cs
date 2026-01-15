using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KindomHospital.Infrastructure.Configurations;

public class OrdonanceLigneConfiguration : IEntityTypeConfiguration<OrdonanceLigne>
{
    public void Configure(EntityTypeBuilder<OrdonanceLigne> builder)
    {
        builder.HasKey(l => l.id);

        builder.Property(l => l.dosage)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(l => l.frequency)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(l => l.duration)
               .IsRequired()
               .HasMaxLength(30);

        builder.Property(l => l.instructions)
               .HasMaxLength(255);

        builder.Property(l => l.quantity)
               .IsRequired();

        builder.HasOne(l => l.ordonance)
               .WithMany(o => o.ordonanceLignes)
               .HasForeignKey(l => l.ordonanceId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.médicament)
               .WithMany()
               .HasForeignKey(l => l.medicamentId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
