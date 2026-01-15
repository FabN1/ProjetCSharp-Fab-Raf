using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KindomHospital.Infrastructure.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.id);

        builder.Property(p => p.firstName)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.lastName)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.birthDate)
            .IsRequired();

        builder.HasMany(p => p.consultations)
               .WithOne(c => c.patient)
               .HasForeignKey(c => c.patientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.ordonances)
               .WithOne(o => o.patient)
               .HasForeignKey(o => o.patientId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
