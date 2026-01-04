using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class DoctorService
{
    private readonly HospitalDbContext _context;

    public DoctorService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoctorDto>> GetAll()
    {
        var doctors = await _context.Doctors
            .Include(d => d.Specialty)
            .ToListAsync();

        return doctors.Select(DoctorMapper.ToDto).ToList();
    }

    public async Task<DoctorDto?> GetById(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.id == id);

        return doctor == null ? null : DoctorMapper.ToDto(doctor);
    }

    public async Task<Doctor> Create(Doctor doctor)
    {
        if (!_context.Specialties.Any(s => s.id == doctor.SpecialtyId))
            throw new ArgumentException("SpecialtyId invalide");

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task<bool> Update(Doctor doctor)
    {
        if (!_context.Doctors.Any(d => d.id == doctor.id)) return false;

        _context.Entry(doctor).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null) return false;

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string?> GetSpecialty(int doctorId)
    {
        return await _context.Doctors
            .Where(d => d.id == doctorId)
            .Select(d => d.Specialty.Name)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Consultation>> GetConsultations(
    int doctorId, DateTime? from, DateTime? to)
    {
        var query = _context.Consultations
            .Where(c => c.doctorId == doctorId);

        if (from.HasValue) query = query.Where(c => c.Date >= from);
        if (to.HasValue) query = query.Where(c => c.Date <= to);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Patient>> GetPatients(int doctorId)
    {
        return await _context.Consultations
            .Where(c => c.doctorId == doctorId)
            .Select(c => c.patient)
            .Distinct()
            .ToListAsync();
    }

    public async Task<bool> ChangeSpecialty(int doctorId, int specialtyId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return false;

        doctor.SpecialtyId = specialtyId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Ordonance>> GetOrdonnances(
    int doctorId,
    DateOnly? from,
    DateOnly? to)
    {
        var query = _context.Ordonances
            .Where(o => o.doctorId == doctorId);

        if (from.HasValue)
            query = query.Where(o => o.date >= from);

        if (to.HasValue)
            query = query.Where(o => o.date <= to);

        return await query.ToListAsync();
    }
}
