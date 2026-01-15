using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using KindomHospital.Domain.Interfaces;

namespace KindomHospital.Application.Services;

public class SpecialtyService
{
    private readonly ISpecialtyRepository _repository;

    public SpecialtyService(ISpecialtyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SpecialtyDto>> GetAll()
        => (await _repository.GetAll())
            .Select(SpecialtyMapper.ToDto)
            .ToList();

    public async Task<SpecialtyDto?> GetById(int id)
    {
        var specialty = await _repository.GetById(id);
        return specialty == null ? null : SpecialtyMapper.ToDto(specialty);
    }

    public async Task<List<DoctorDto>> GetDoctors(int specialtyId)
        => (await _repository.GetDoctors(specialtyId))
            .Select(DoctorMapper.ToDto)
            .ToList();
}
