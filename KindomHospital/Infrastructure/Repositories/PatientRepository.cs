using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly HospitalDbContext _context;

    public PatientRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Patient>> GetAll() => await _context.Patients.ToListAsync();

    public async Task<Patient?> GetById(int id) => await _context.Patients.FindAsync(id);

    public async Task Add(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> Update(Patient patient)
    {
        if (!await _context.Patients.AnyAsync(p => p.id == patient.id)) return false;

        _context.Entry(patient).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var patient = await _context.Patients
            .Include(p => p.consultations)
            .Include(p => p.ordonances)
            .FirstOrDefaultAsync(p => p.id == id);

        if (patient == null) return false;
        if (patient.consultations.Any() || patient.ordonances.Any())
            throw new InvalidOperationException("Suppression interdite : le patient possède un historique.");

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Consultation>> GetConsultations(int patientId)
    {
        return await _context.Consultations
            .Include(c => c.doctor)
            .Where(c => c.patientId == patientId)
            .ToListAsync();
    }

    public async Task<List<Ordonance>> GetOrdonnances(int patientId)
    {
        return await _context.Ordonances
            .Include(o => o.doctor)
            .Where(o => o.patientId == patientId)
            .ToListAsync();
    }

    public Task<bool> Exists(int id)
        => _context.Patients.AnyAsync(p => p.id == id);
}