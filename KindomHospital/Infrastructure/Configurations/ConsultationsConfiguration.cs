using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KindomHospital.Infrastructure.Configurations;

public class ConsultationsConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.HasKey(c => c.id);

        builder.Property(c => c.Date)
               .IsRequired();

        builder.Property(c => c.hour)
               .IsRequired();

        builder.Property(c => c.reason)
               .HasMaxLength(100);

        builder.HasOne(c => c.doctor)
               .WithMany(d => d.consultations)
               .HasForeignKey(c => c.doctorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.patient)
               .WithMany(p => p.consultations)
               .HasForeignKey(c => c.patientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ordonances)
               .WithOne(o => o.consultation)
               .HasForeignKey(o => o.consultationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
