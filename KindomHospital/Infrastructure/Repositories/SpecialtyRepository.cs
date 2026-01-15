using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Infrastructure.Repositories;

public class SpecialtyRepository : ISpecialtyRepository
{
    private readonly HospitalDbContext _context;

    public SpecialtyRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<Specialty>> GetAll()
        => await _context.Specialties.ToListAsync();

    public async Task<Specialty?> GetById(int id)
        => await _context.Specialties.FindAsync(id);

    public async Task<List<Doctor>> GetDoctors(int specialtyId)
        => await _context.Doctors
            .Where(d => d.SpecialtyId == specialtyId)
            .ToListAsync();
}
