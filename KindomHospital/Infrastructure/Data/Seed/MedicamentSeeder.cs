using KindomHospital.Domain.Entities;
using System.Text;

namespace KindomHospital.Infrastructure.Data.Seed;

public static class MedicamentSeeder
{
    public static async Task Seed(HospitalDbContext context)
    {
        if (context.Medicaments.Any())
            return;

        var lines = File.ReadAllLines(
            "Infrastructure/Data/csv/medicaments.csv",
            Encoding.GetEncoding(1252)
        ).Skip(1);

        var medicaments = lines.Select(line =>
        {
            var cols = line.Split(',');

            return new Médicament
            {
                name = cols[1].Trim().Length > 100
                    ? cols[1].Trim()[..100]
                    : cols[1].Trim(),

                dosageForm = cols[2].Trim().Length > 30
                    ? cols[2].Trim()[..30]
                    : cols[2].Trim(),

                strength = cols[3].Trim().Length > 30
                    ? cols[3].Trim()[..30]
                    : cols[3].Trim(),

                atcCode = string.IsNullOrWhiteSpace(cols[4])
                    ? null
                    : cols[4].Trim().Length > 20
                        ? cols[4].Trim()[..20]
                        : cols[4].Trim()
            };
        });

        context.Medicaments.AddRange(medicaments);
        await context.SaveChangesAsync();
    }
}
