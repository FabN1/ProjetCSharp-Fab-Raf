using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KindomHospital.Application.Services;

public class SpecialtyService
{
    private readonly HospitalDbContext _context;

    public SpecialtyService(HospitalDbContext context)
    {
        _context = context;
    }

    public async Task<List<SpecialtyDto>> GetAll()
    {
        var specialties = await _context.Specialties.ToListAsync();
        return specialties.Select(SpecialtyMapper.ToDto).ToList();
    }

    public async Task<SpecialtyDto?> GetByIdAsync(int id)
    {
        var specialty = await _context.Specialties.FindAsync(id);
        return specialty == null ? null : SpecialtyMapper.ToDto(specialty);
    }

    public async Task<List<DoctorDto>> GetDoctorsBySpecialty(int specialtyId)
    {
        var doctors = await _context.Doctors
            .Include(d => d.Specialty)
            .Where(d => d.SpecialtyId == specialtyId)
            .ToListAsync();

        return doctors.Select(DoctorMapper.ToDto).ToList();
    }
}
