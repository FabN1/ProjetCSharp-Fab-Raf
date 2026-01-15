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

    public async Task<OrdonanceDto> Create(OrdonanceDto dto)
    {
        var ordonance = OrdonanceMapper.ToEntity(dto);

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

    public async Task<bool> Update(int id, OrdonanceDto dto)
    {
        if (id != dto.id) return false;

        var existing = await _context.Ordonances
            .Include(o => o.ordonanceLignes)
            .FirstOrDefaultAsync(o => o.id == id);

        if (existing == null)
            return false;

        existing.doctorId = dto.doctorId;
        existing.patientId = dto.patientId;
        existing.consultationId = dto.consultationId;
        existing.date = dto.date;
        existing.notes = dto.notes;


        foreach (var ligneDto in dto.lignes)
        {
            var ligne = OrdonanceMapper.ToEntity(ligneDto);
            ligne.ordonanceId = id;
            existing.ordonanceLignes.Add(ligne);
        }

        await _context.SaveChangesAsync();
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

    public async Task<IEnumerable<OrdonanceDto>> GetFiltered(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to)
    {
        var query = _context.Ordonances
        .Include(o => o.doctor)
        .Include(o => o.patient)
        .Include(o => o.ordonanceLignes)
        .AsQueryable();

        if (doctorId.HasValue)
            query = query.Where(o => o.doctorId == doctorId);

        if (patientId.HasValue)
            query = query.Where(o => o.patientId == patientId);

        if (from.HasValue)
            query = query.Where(o => o.date >= DateOnly.FromDateTime(from.Value));

        if (to.HasValue)
            query = query.Where(o => o.date <= DateOnly.FromDateTime(to.Value));

        var ordonances = await query.ToListAsync();
        return ordonances.Select(OrdonanceMapper.ToDto);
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

    public async Task<List<OrdonanceLigneDto>> GetLignes(int ordonanceId)
    {
        var lignes = await _context.OrdonanceLignes
            .Where(l => l.ordonanceId == ordonanceId)
            .ToListAsync();

        return lignes.Select(OrdonanceMapper.ToDto).ToList();
    }

    public async Task<OrdonanceLigneDto?> GetLigne(int ligneId)
    {
        var ligne = await _context.OrdonanceLignes.FindAsync(ligneId);
        return ligne == null ? null : OrdonanceMapper.ToDto(ligne);
    }

    public async Task AddLignes(int ordonanceId, List<OrdonanceLigneDto> lignesDto)
    {
        var lignes = lignesDto.Select(OrdonanceMapper.ToEntity).ToList();
        foreach (var l in lignes)
            l.ordonanceId = ordonanceId;

        _context.OrdonanceLignes.AddRange(lignes);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateLigne(int ligneId, OrdonanceLigneDto dto)
    {
        var existing = await _context.OrdonanceLignes.FindAsync(ligneId);
        if (existing == null) return false;

        var ordonnanceExists = await _context.Ordonances
        .AnyAsync(o => o.id == dto.ordonanceId);

        if (!ordonnanceExists)
            throw new InvalidOperationException(
                $"OrdonnanceId {dto.ordonanceId} invalide");

        var ligne = OrdonanceMapper.ToEntity(dto);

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
