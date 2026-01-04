using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class MedicamentService
{
    private readonly HospitalDbContext _context;

    public MedicamentService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<MedicamentDto>> GetAll()
    {
        var medicaments = await _context.Medicaments.ToListAsync();
        return medicaments.Select(MedicamentMapper.ToDto).ToList();
    }

    public async Task<MedicamentDto?> GetById(int id)
    {
        var m = await _context.Medicaments.FindAsync(id);
        return m == null ? null : MedicamentMapper.ToDto(m);
    }

    public async Task<MedicamentDto> Create(Médicament medicament)
    {
        bool exists = await _context.Medicaments.AnyAsync(m =>
        m.name.ToLower() == medicament.name.Trim().ToLower() &&
        m.dosageForm.ToLower() == medicament.dosageForm.Trim().ToLower() &&
        m.strength.ToLower() == medicament.strength.Trim().ToLower() &&
        m.atcCode.ToLower() == medicament.atcCode.Trim().ToLower()
    );

        if (exists)
            throw new InvalidOperationException("Médicament strictement dupliqué.");

        _context.Medicaments.Add(medicament);
        await _context.SaveChangesAsync();
        return MedicamentMapper.ToDto(medicament);
    }

    public async Task<bool> Update(int id, Médicament medicament)
    {
        if (id != medicament.id) return false;

        _context.Entry(medicament).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Medicaments.Any(m => m.id == id))
                return false;
            throw;
        }

        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var medicament = await _context.Medicaments.FindAsync(id);
        if (medicament == null) return false;

        _context.Medicaments.Remove(medicament);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Ordonance>> GetOrdonnances(int medicamentId)
    {
        return await _context.OrdonanceLignes
            .Where(l => l.medicamentId == medicamentId)
            .Select(l => l.ordonance)
            .Distinct()
            .ToListAsync();
    }
}
