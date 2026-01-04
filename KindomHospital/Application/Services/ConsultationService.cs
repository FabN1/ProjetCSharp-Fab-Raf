using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class ConsultationService
{
    private readonly HospitalDbContext _context;

    public ConsultationService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<ConsultationDto>> GetAll()
    {
        var consultations = await _context.Consultations
            .Include(c => c.doctor)
            .Include(c => c.patient)
            .ToListAsync();
        return consultations.Select(ConsultationMapper.ToDto).ToList();
    }

    public async Task<ConsultationDto?> GetById(int id)
    {
        var c = await _context.Consultations
            .Include(c => c.doctor)
            .Include(c => c.patient)
            .FirstOrDefaultAsync(c => c.id == id);

        return c == null ? null : ConsultationMapper.ToDto(c);
    }

    public async Task<ConsultationDto> Create(Consultation consultation)
    {
        if (!await _context.Doctors.AnyAsync(d => d.id == consultation.doctorId))
            throw new InvalidOperationException($"DoctorId {consultation.doctorId} invalide");

        if (!await _context.Patients.AnyAsync(p => p.id == consultation.patientId))
            throw new InvalidOperationException($"PatientId {consultation.patientId} invalide");

        bool doubleBooking = await _context.Consultations
        .AnyAsync(c => c.doctorId == consultation.doctorId
                    && c.Date.Date == consultation.Date.Date
                    && c.hour == consultation.hour);

        if (doubleBooking)
            throw new InvalidOperationException("Double-booking : ce médecin a déjà une consultation à cette date et heure.");

        _context.Consultations.Add(consultation);
        await _context.SaveChangesAsync();
        return ConsultationMapper.ToDto(consultation);
    }

    public async Task<bool> Update(int id, Consultation consultation)
    {
        if (id != consultation.id) return false;

        _context.Entry(consultation).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Consultations.Any(c => c.id == id))
                return false;
            throw;
        }

        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var consultation = await _context.Consultations.FindAsync(id);
        if (consultation == null) return false;

        _context.Consultations.Remove(consultation);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ConsultationDto>> GetFiltered(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to)
    {
        var query = _context.Consultations
            .Include(c => c.doctor)
            .Include(c => c.patient)
            .AsQueryable();

        if (doctorId.HasValue)
            query = query.Where(c => c.doctorId == doctorId);

        if (patientId.HasValue)
            query = query.Where(c => c.patientId == patientId);

        if (from.HasValue)
            query = query.Where(c => c.Date >= from);

        if (to.HasValue)
            query = query.Where(c => c.Date <= to);

        var consultations = await query.ToListAsync();
        return consultations.Select(ConsultationMapper.ToDto);
    }

    public async Task<IEnumerable<Ordonance>> GetOrdonnances(int consultationId)
    {
        return await _context.Ordonances
            .Where(o => o.consultationId == consultationId)
            .ToListAsync();
    }

    public async Task<Ordonance> CreateOrdonnance(int consultationId, Ordonance ordonnance)
    {
        ordonnance.consultationId = consultationId;
        _context.Ordonances.Add(ordonnance);
        await _context.SaveChangesAsync();
        return ordonnance;
    }

}
