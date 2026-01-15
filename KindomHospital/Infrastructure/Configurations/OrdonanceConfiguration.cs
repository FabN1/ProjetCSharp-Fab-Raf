using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KindomHospital.Infrastructure.Configurations;

public class OrdonanceConfiguration : IEntityTypeConfiguration<Ordonance>
{
    public void Configure(EntityTypeBuilder<Ordonance> builder)
    {
        builder.HasKey(o => o.id);

        builder.Property(o => o.date)
               .IsRequired();

        builder.Property(o => o.notes)
               .HasMaxLength(255);

        builder.HasOne(o => o.doctor)
               .WithMany()
               .HasForeignKey(o => o.doctorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.patient)
               .WithMany()
               .HasForeignKey(o => o.patientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.consultation)
               .WithMany(c => c.ordonances)
               .HasForeignKey(o => o.consultationId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(o => o.ordonanceLignes)
               .WithOne(l => l.ordonance)
               .HasForeignKey(l => l.ordonanceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
