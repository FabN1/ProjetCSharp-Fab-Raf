using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;

namespace KindomHospital.Application.Services;

public class PatientService
{
    private readonly IPatientRepository _repository;

    public PatientService(IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PatientDto>> GetAll() =>
        (await _repository.GetAll()).Select(PatientMapper.ToDto).ToList();

    public async Task<PatientDto?> GetById(int id)
    {
        var patient = await _repository.GetById(id);
        return patient == null ? null : PatientMapper.ToDto(patient);
    }

    public async Task<PatientDto> Create(PatientDto dto)
    {
        var patient = PatientMapper.ToEntity(dto);
        await _repository.Add(patient);
        return PatientMapper.ToDto(patient);
    }

    public async Task<bool> Update(PatientDto dto)
    {
        var patient = PatientMapper.ToEntity(dto);
        return await _repository.Update(patient);
    }


    public async Task<bool> Delete(int id) => await _repository.Delete(id);

    public async Task<List<ConsultationDto>> GetConsultations(int patientId)
    {
        var consultations = await _repository.GetConsultations(patientId);
        return consultations.Select(ConsultationMapper.ToDto).ToList();
    }

    public async Task<List<OrdonanceDto>> GetOrdonnances(int patientId)
    {
        var ordonnances = await _repository.GetOrdonnances(patientId);
        return ordonnances.Select(OrdonanceMapper.ToDto).ToList();
    }
}
