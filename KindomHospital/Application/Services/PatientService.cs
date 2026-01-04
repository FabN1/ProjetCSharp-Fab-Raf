using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class PatientService
{
    private readonly HospitalDbContext _context;

    public PatientService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> GetAll()
    {
        var patients = await _context.Patients.ToListAsync();
        return patients.Select(PatientMapper.ToDto).ToList();
    }

    public async Task<PatientDto?> GetById(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        return patient == null ? null : PatientMapper.ToDto(patient);
    }

    public async Task<Patient> Create(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> Update(Patient patient)
    {
        if (!_context.Patients.Any(p => p.id == patient.id)) return false;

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

        if (patient == null)
            return false;

        if (patient.consultations.Any() || patient.ordonances.Any())
            throw new InvalidOperationException("Suppression interdite : le patient possède un historique.");

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ConsultationDto>> GetConsultations(int patientId)
    {
        var consultations = await _context.Consultations
            .Include(c => c.doctor)
            .Include(c => c.patient)
            .Where(c => c.patientId == patientId)
            .ToListAsync();

        return consultations.Select(ConsultationMapper.ToDto).ToList();
    }

    public async Task<List<OrdonanceDto>> GetOrdonnances(int patientId)
    {
        var ordonnances = await _context.Ordonances
            .Include(o => o.doctor)
            .Include(o => o.patient)
            .Where(o => o.patientId == patientId)
            .ToListAsync();

        return ordonnances.Select(OrdonanceMapper.ToDto).ToList();
    }

}
