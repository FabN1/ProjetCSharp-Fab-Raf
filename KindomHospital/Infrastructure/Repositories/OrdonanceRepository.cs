using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class OrdonanceRepository : IOrdonanceRepository
{
    private readonly HospitalDbContext _context;

    public OrdonanceRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Ordonance>> GetAll()
        => _context.Ordonances
                   .Include(o => o.doctor)
                   .Include(o => o.patient)
                   .ToListAsync();

    public Task<Ordonance?> GetById(int id)
        => _context.Ordonances
                   .Include(o => o.doctor)
                   .Include(o => o.patient)
                   .FirstOrDefaultAsync(o => o.id == id);

    public async Task Add(Ordonance ordonance)
    {
        _context.Ordonances.Add(ordonance);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Ordonance ordonance)
    {
        _context.Ordonances.Update(ordonance);
        await _context.SaveChangesAsync();
    }

    public Task<bool> Exists(int id)
        => _context.Ordonances.AnyAsync(o => o.id == id);

    public async Task<bool> Delete(int id)
    {
        var ordonnance = await _context.Ordonances
            .Include(o => o.ordonanceLignes)
            .FirstOrDefaultAsync(o => o.id == id);

        if (ordonnance == null)
            return false;

        _context.OrdonanceLignes.RemoveRange(ordonnance.ordonanceLignes);

        _context.Ordonances.Remove(ordonnance);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Ordonance>> GetFiltered(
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

        return await query.ToListAsync();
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

    public Task<List<OrdonanceLigne>> GetLignes(int ordonanceId)
        => _context.OrdonanceLignes
                   .Where(l => l.ordonanceId == ordonanceId)
                   .ToListAsync();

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
