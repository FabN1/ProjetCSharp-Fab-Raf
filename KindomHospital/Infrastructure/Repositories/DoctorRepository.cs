using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly HospitalDbContext _context;

    public DoctorRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Doctor>> GetAll()
        => _context.Doctors
            .Include(d => d.Specialty)
            .ToListAsync();

    public Task<Doctor?> GetById(int id)
        => _context.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.id == id);

    public async Task Add(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        await _context.SaveChangesAsync();
    }

    public Task<bool> Exists(int id)
        => _context.Doctors.AnyAsync(d => d.id == id);

    public Task<bool> SpecialtyExists(int specialtyId)
        => _context.Specialties.AnyAsync(s => s.id == specialtyId);

    public Task<List<Consultation>> GetConsultations(int doctorId, DateTime? from, DateTime? to)
    {
        var query = _context.Consultations
            .Where(c => c.doctorId == doctorId);

        if (from.HasValue) query = query.Where(c => c.Date >= from);
        if (to.HasValue) query = query.Where(c => c.Date <= to);

        return query.ToListAsync();
    }

    public Task<List<Patient>> GetPatients(int doctorId)
        => _context.Consultations
            .Where(c => c.doctorId == doctorId)
            .Select(c => c.patient)
            .Distinct()
            .ToListAsync();

    public Task<List<Ordonance>> GetOrdonnances(int doctorId, DateOnly? from, DateOnly? to)
    {
        var query = _context.Ordonances
            .Where(o => o.doctorId == doctorId);

        if (from.HasValue) query = query.Where(o => o.date >= from);
        if (to.HasValue) query = query.Where(o => o.date <= to);

        return query.ToListAsync();
    }
}
