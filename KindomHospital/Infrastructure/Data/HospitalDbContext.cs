using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Data;

public class HospitalDbContext : DbContext
{
    public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
        : base(options) { }

    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<Ordonance> Ordonances => Set<Ordonance>();
    public DbSet<OrdonanceLigne> OrdonanceLignes => Set<OrdonanceLigne>();
    public DbSet<Médicament> Medicaments => Set<Médicament>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Specialty>(b =>
        {
            b.HasKey(s => s.id);
            b.Property(s => s.Name)
             .IsRequired()
             .HasMaxLength(30)
             .IsUnicode();
        });

        modelBuilder.Entity<Médicament>(b =>
        {
            b.HasKey(m => m.id);
            b.Property(m => m.name)
             .IsRequired()
             .HasMaxLength(100)
             .IsUnicode();
            b.Property(m => m.dosageForm)
             .IsRequired()
             .HasMaxLength(50)
             .IsUnicode();
            b.Property(m => m.strength)
             .HasMaxLength(50)
             .IsUnicode();
            b.Property(m => m.atcCode)
             .HasMaxLength(20)
             .IsUnicode(false);

            b.HasIndex(m => new { m.name, m.dosageForm, m.strength }).IsUnique();
        });

        modelBuilder.Entity<Consultation>(b =>
        {
            b.HasKey(c => c.id);
            b.HasIndex(c => new { c.doctorId, c.Date, c.hour }).IsUnique();

            b.Property(c => c.reason)
             .HasMaxLength(200)
             .IsUnicode();
        });
    }
}
