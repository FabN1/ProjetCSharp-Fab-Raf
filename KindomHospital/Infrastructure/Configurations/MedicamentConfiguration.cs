using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MedicamentConfiguration : IEntityTypeConfiguration<Médicament>
{
    public void Configure(EntityTypeBuilder<Médicament> builder)
    {
        builder.HasKey(m => m.id);

        builder.Property(m => m.name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.dosageForm)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(m => m.strength)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(m => m.atcCode)
            .HasMaxLength(20);

        builder.HasIndex(m => m.name)
            .IsUnique();
    }
}
