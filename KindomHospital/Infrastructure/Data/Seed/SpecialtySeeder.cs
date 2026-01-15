using KindomHospital.Domain.Entities;
using System.Text;

namespace KindomHospital.Infrastructure.Data.Seed;

public static class SpecialtySeeder
{
    public static async Task Seed(HospitalDbContext context)
    {
        if (context.Specialties.Any())
            return;

        var lines = File.ReadAllLines(
            "Infrastructure/Data/csv/specialties.csv",
            Encoding.GetEncoding(1252)
        ).Skip(1);

        var specialties = lines.Select(l =>
        {
            var cols = l.Split(',');
            return new Specialty
            {
                Name = cols[1].Trim().Length > 30
                    ? cols[1].Trim()[..30]
                    : cols[1].Trim()
            };
        });
        context.Specialties.AddRange(specialties);
        await context.SaveChangesAsync();
    }
}
