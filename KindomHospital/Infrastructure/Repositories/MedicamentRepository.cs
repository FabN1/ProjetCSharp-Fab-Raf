using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class MedicamentRepository : IMedicamentRepository
{
    private readonly HospitalDbContext _context;

    public MedicamentRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Médicament>> GetAll()
        => _context.Medicaments.ToListAsync();

    public Task<Médicament?> GetById(int id)
        => _context.Medicaments.FindAsync(id).AsTask();

    public async Task Add(Médicament medicament)
    {
        _context.Medicaments.Add(medicament);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> Exists(Médicament m)
        => await _context.Medicaments.AnyAsync(x =>
            x.name.ToLower() == m.name.ToLower() &&
            x.dosageForm.ToLower() == m.dosageForm.ToLower() &&
            x.strength.ToLower() == m.strength.ToLower() &&
            x.atcCode == m.atcCode);

    public async Task<List<Ordonance>> GetOrdonnances(int medicamentId)
        => await _context.OrdonanceLignes
            .Where(l => l.medicamentId == medicamentId)
            .Select(l => l.ordonance)
            .Distinct()
            .ToListAsync();
}
