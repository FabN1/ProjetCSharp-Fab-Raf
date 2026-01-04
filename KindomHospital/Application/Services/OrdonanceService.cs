using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class OrdonanceService
{
    private readonly HospitalDbContext _context;

    public OrdonanceService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrdonanceDto>> GetAll()
    {
        var ordonances = await _context.Ordonances
            .Include(o => o.doctor)
            .Include(o => o.patient)
            .ToListAsync();

        return ordonances.Select(OrdonanceMapper.ToDto).ToList();
    }

    public async Task<OrdonanceDto?> GetById(int id)
    {
        var o = await _context.Ordonances
            .Include(o => o.doctor)
            .Include(o => o.patient)
            .FirstOrDefaultAsync(o => o.id == id);

        return o == null ? null : OrdonanceMapper.ToDto(o);
    }

    public async Task<OrdonanceDto> Create(Ordonance ordonance)
    {
        if (!await _context.Doctors.AnyAsync(d => d.id == ordonance.doctorId))
            throw new InvalidOperationException($"DoctorId {ordonance.doctorId} invalide");

        if (!await _context.Patients.AnyAsync(p => p.id == ordonance.patientId))
            throw new InvalidOperationException($"PatientId {ordonance.patientId} invalide");

        if (ordonance.ordonanceLignes == null || !ordonance.ordonanceLignes.Any())
        {
            throw new InvalidOperationException("Ordonnance sans lignes");
        }

        if (ordonance.consultationId.HasValue)
        {
            var consultation = await _context.Consultations
                .FirstOrDefaultAsync(c => c.id == ordonance.consultationId.Value);

            if (consultation == null)
                throw new InvalidOperationException("ConsultationId invalide");

            if (consultation.doctorId != ordonance.doctorId)
                throw new InvalidOperationException(
                    "Incohérence : le médecin de l'ordonnance est différent de celui de la consultation.");

            if (consultation.patientId != ordonance.patientId)
                throw new InvalidOperationException(
                    "Incohérence : le patient de l'ordonnance est différent de celui de la consultation.");
        }

        _context.Ordonances.Add(ordonance);
        await _context.SaveChangesAsync();
        return OrdonanceMapper.ToDto(ordonance);
    }

    public async Task<bool> Update(int id, Ordonance ordonance)
    {
        if (id != ordonance.id) return false;

        _context.Entry(ordonance).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Ordonances.Any(o => o.id == id))
                return false;
            throw;
        }

        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var ordonnance = await _context.Ordonances
        .Include(o => o.ordonanceLignes)
        .FirstOrDefaultAsync(o => o.id == id);

        if (ordonnance == null)
            return false;

        _context.OrdonanceLignes.RemoveRange(ordonnance.ordonanceLignes);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AttachConsultation(int id, int consultationId)
    {
        var o = await _context.Ordonances.FindAsync(id);
        if (o == null) return false;

        o.consultationId = consultationId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DetachConsultation(int id)
    {
        var o = await _context.Ordonances.FindAsync(id);
        if (o == null) return false;

        o.consultationId = null;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<OrdonanceLigne>> GetLignes(int ordonanceId)
    {
        return await _context.OrdonanceLignes
            .Where(l => l.ordonanceId == ordonanceId)
            .ToListAsync();
    }

    public async Task AddLignes(int ordonanceId, List<OrdonanceLigne> lignes)
    {
        foreach (var l in lignes)
            l.ordonanceId = ordonanceId;

        _context.OrdonanceLignes.AddRange(lignes);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateLigne(int ligneId, OrdonanceLigne ligne)
    {
        var existing = await _context.OrdonanceLignes.FindAsync(ligneId);
        if (existing == null) return false;

        existing.medicamentId = ligne.medicamentId;
        existing.dosage = ligne.dosage;
        existing.frequency = ligne.frequency;
        existing.duration = ligne.duration;
        existing.quantity = ligne.quantity;

        _context.OrdonanceLignes.Update(existing);
        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<bool> DeleteLigne(int ligneId)
    {
        var ligne = await _context.OrdonanceLignes.FindAsync(ligneId);
        if (ligne == null) return false;

        _context.OrdonanceLignes.Remove(ligne);
        await _context.SaveChangesAsync();
        return true;
    }
}
