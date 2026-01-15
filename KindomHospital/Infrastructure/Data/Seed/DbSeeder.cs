using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Data.Seed;

public static class DbSeeder
{
    public static async Task Seed(HospitalDbContext context)
    {
        await context.Database.MigrateAsync();

        await ClearDatabase(context);

        await SpecialtySeeder.Seed(context);
        await MedicamentSeeder.Seed(context);
        await DemoDataSeeder.SeedDoctors(context);
        await DemoDataSeeder.SeedPatients(context);
        await DemoDataSeeder.SeedConsultations(context);
        await DemoDataSeeder.SeedOrdonnances(context);
    }

    private static async Task ClearDatabase(HospitalDbContext context)
    {
        context.OrdonanceLignes.RemoveRange(context.OrdonanceLignes);
        context.Ordonances.RemoveRange(context.Ordonances);
        context.Consultations.RemoveRange(context.Consultations);
        context.Doctors.RemoveRange(context.Doctors);
        context.Patients.RemoveRange(context.Patients);
        context.Medicaments.RemoveRange(context.Medicaments);
        context.Specialties.RemoveRange(context.Specialties);

        await context.SaveChangesAsync();

        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Specialties', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Doctors', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Patients', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Consultations', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Ordonances', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('OrdonanceLignes', RESEED, 0);");
        await context.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT ('Medicaments', RESEED, 0);");
    }
}
