using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KindomHospital.Infrastructure.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.id);

        builder.Property(d => d.firstName)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(d => d.lastName)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(d => new { d.lastName, d.firstName });

        builder.HasOne(d => d.Specialty)
            .WithMany(s => s.doctors)
            .HasForeignKey(d => d.SpecialtyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
