using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;

namespace KindomHospital.Application.Services;

public class MedicamentService
{
    private readonly IMedicamentRepository _repository;

    public MedicamentService(IMedicamentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MedicamentDto>> GetAll()
        => (await _repository.GetAll())
            .Select(MedicamentMapper.ToDto)
            .ToList();

    public async Task<MedicamentDto?> GetById(int id)
    {
        var medicament = await _repository.GetById(id);
        return medicament == null ? null : MedicamentMapper.ToDto(medicament);
    }

    public async Task<MedicamentDto> Create(MedicamentDto dto)
    {
        var medicament = MedicamentMapper.ToEntity(dto);
        if (await _repository.Exists(medicament))
            throw new InvalidOperationException("Médicament strictement dupliqué.");

        await _repository.Add(medicament);
        return MedicamentMapper.ToDto(medicament);
    }

    public Task<List<Ordonance>> GetOrdonnances(int id)
        => _repository.GetOrdonnances(id);
}
