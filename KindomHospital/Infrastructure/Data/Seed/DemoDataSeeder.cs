using KindomHospital.Domain.Entities;

namespace KindomHospital.Infrastructure.Data.Seed;

public static class DemoDataSeeder
{
    public static async Task SeedDoctors(HospitalDbContext context)
    {
        var cardio = context.Specialties.First(s => s.Name == "Cardiologie");
        var dermato = context.Specialties.First(s => s.Name == "Dermatologie");

        var doctors = new List<Doctor>
        {
            new() { firstName = "Jean", lastName = "Dupont", SpecialtyId = cardio.id },
            new() { firstName = "Alice", lastName = "Martin", SpecialtyId = dermato.id },
            new() { firstName = "Paul", lastName = "Bernard", SpecialtyId = cardio.id },
            new() { firstName = "Emma", lastName = "Leroy", SpecialtyId = dermato.id },
            new() { firstName = "Luc", lastName = "Petit", SpecialtyId = cardio.id },
            new() { firstName = "Nina", lastName = "Moreau", SpecialtyId = dermato.id }
        };

        context.Doctors.AddRange(doctors);
        await context.SaveChangesAsync();
    }

    public static async Task SeedPatients(HospitalDbContext context)
    {
        var patients = new List<Patient>
        {
            new() { firstName = "Fabian", lastName = "Bullizi", birthDate = new DateOnly(2003,3,13) },
            new() { firstName = "Andi", lastName = "Bullizi", birthDate = new DateOnly(2005,6,30) },
            new() { firstName = "Rafël", lastName = "Ramos", birthDate = new DateOnly(2005,2,2) },
            new() { firstName = "Julie", lastName = "Noel", birthDate = new DateOnly(2000,11,18) },
            new() { firstName = "Sophie", lastName = "Roux", birthDate = new DateOnly(1988,7,30) }
        };

        context.Patients.AddRange(patients);
        await context.SaveChangesAsync();
    }

    public static async Task SeedConsultations(HospitalDbContext context)
    {
        var doctors = context.Doctors.ToList();
        var patients = context.Patients.ToList();

        var consultations = new List<Consultation>
        {
        new() { doctorId = doctors[0].id, patientId = patients[0].id, Date = new DateTime(2026,1,2), hour = new TimeOnly(9,0), reason="Contrôle" },
        new() { doctorId = doctors[0].id, patientId = patients[1].id, Date = new DateTime(2026,1,2), hour = new TimeOnly(11,0), reason="Suivi" },

        new() { doctorId = doctors[1].id, patientId = patients[2].id, Date = new DateTime(2026,2,10), hour = new TimeOnly(10,0), reason="Consultation" },
        new() { doctorId = doctors[2].id, patientId = patients[3].id, Date = new DateTime(2026,3,15), hour = new TimeOnly(14,0), reason="Bilan" },
        new() { doctorId = doctors[3].id, patientId = patients[4].id, Date = new DateTime(2026,4,20), hour = new TimeOnly(16,0), reason="Suivi" },

        new() { doctorId = doctors[1].id, patientId = patients[0].id, Date = new DateTime(2026,5,10), hour = new TimeOnly(9,0), reason="Contrôle" },
        new() { doctorId = doctors[2].id, patientId = patients[1].id, Date = new DateTime(2026,6,5), hour = new TimeOnly(10,0), reason="Suivi" },
        new() { doctorId = doctors[3].id, patientId = patients[2].id, Date = new DateTime(2026,7,12), hour = new TimeOnly(11,0), reason="Consultation" },
        new() { doctorId = doctors[4].id, patientId = patients[3].id, Date = new DateTime(2026,8,20), hour = new TimeOnly(13,0), reason="Bilan" },
        new() { doctorId = doctors[5].id, patientId = patients[4].id, Date = new DateTime(2026,9,25), hour = new TimeOnly(15,0), reason="Suivi" }
        };

        context.Consultations.AddRange(consultations);
        await context.SaveChangesAsync();
    }

    public static async Task SeedOrdonnances(HospitalDbContext context)
    {
        var patients = context.Patients.ToList();
        var doctors = context.Doctors.ToList();
        var meds = context.Medicaments.ToList();
        var consultations = context.Consultations.ToList();

        var ordonnances = new List<Ordonance>
        {
            new() { doctorId = doctors[0].id, patientId = patients[0].id, consultationId = consultations[0].id, date = DateOnly.FromDateTime(consultations[0].Date), ordonanceLignes = meds.Take(3).Select(m => new OrdonanceLigne { medicamentId = m.id, dosage = "1 comprimé", frequency = "3 fois/jour", duration = "7 jours", quantity = 1 }).ToList() },
            new() { doctorId = doctors[1].id, patientId = patients[1].id, consultationId = consultations[1].id, date = DateOnly.FromDateTime(consultations[1].Date), ordonanceLignes = meds.Take(2).Select(m => new OrdonanceLigne { medicamentId = m.id, dosage="1", frequency="1/jour", duration="5 jours", quantity=1 }).ToList() },
            new() { doctorId = doctors[0].id, patientId = patients[0].id, consultationId = consultations[2].id, date = DateOnly.FromDateTime(consultations[2].Date), ordonanceLignes = meds.Take(1).Select(m => new OrdonanceLigne { medicamentId = m.id, dosage="2", frequency="2/jour", duration="3 jours", quantity=2 }).ToList() },
            new() { doctorId = doctors[2].id, patientId = patients[2].id, consultationId = consultations[3].id, date = DateOnly.FromDateTime(consultations[3].Date), ordonanceLignes = meds.Take(1).Select(m => new OrdonanceLigne { medicamentId = m.id, dosage="1", frequency="1/jour", duration="4 jours", quantity=1 }).ToList() },
            new() { doctorId = doctors[1].id, patientId = patients[3].id, consultationId = consultations[4].id, date = DateOnly.FromDateTime(consultations[4].Date), ordonanceLignes = meds.Take(2).Select(m => new OrdonanceLigne { medicamentId = m.id, dosage="1", frequency="2/jour", duration="7 jours", quantity=1 }).ToList() }
        };

        context.Ordonances.AddRange(ordonnances);
        await context.SaveChangesAsync();
    }
}
