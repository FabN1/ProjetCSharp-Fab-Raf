using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class ConsultationsRepository : IConsultationsRepository
{
    private readonly HospitalDbContext _context;

    public ConsultationsRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Consultation>> GetAll()
        => _context.Consultations
                   .Include(c => c.doctor)
                   .Include(c => c.patient)
                   .ToListAsync();

    public Task<Consultation?> GetById(int id)
        => _context.Consultations
                   .Include(c => c.doctor)
                   .Include(c => c.patient)
                   .FirstOrDefaultAsync(c => c.id == id);

    public async Task Add(Consultation consultation)
    {
        _context.Consultations.Add(consultation);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Consultation consultation)
    {
        _context.Consultations.Update(consultation);
        await _context.SaveChangesAsync();
    }

    public Task<bool> Exists(int id)
        => _context.Consultations.AnyAsync(c => c.id == id);


    public async Task<bool> Delete(int id)
    {
        var consultation = await _context.Consultations.FindAsync(id);
        if (consultation == null)
            return false;
        _context.Consultations.Remove(consultation);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<List<Consultation>> GetFiltered(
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

        return query.ToListAsync();
    }


    public Task<List<Ordonance>> GetOrdonnances(int consultationId)
        => _context.Ordonances
                   .Where(o => o.consultationId == consultationId)
                   .ToListAsync();

    public async Task<Ordonance> CreateOrdonnance(int consultationId, Ordonance ordonnance)
    {
        ordonnance.consultationId = consultationId;
        _context.Ordonances.Add(ordonnance);
        await _context.SaveChangesAsync();
        return ordonnance;
    }
}