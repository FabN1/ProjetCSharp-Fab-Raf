using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;
using KindomHospital.Domain.Interfaces;

namespace KindomHospital.Application.Services;

public class ConsultationService
{
    private readonly IConsultationsRepository _repository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;

    public ConsultationService(IConsultationsRepository repository, IDoctorRepository doctorRepository, IPatientRepository patientRepository)
    {
        _repository = repository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
    }

    public async Task<List<ConsultationDto>> GetAll()
    {
        var consultations = await _repository.GetAll();
        return consultations.Select(ConsultationMapper.ToDto).ToList();
    }

    public async Task<ConsultationDto?> GetById(int id)
    {
        var consultation = await _repository.GetById(id);
        return consultation == null ? null : ConsultationMapper.ToDto(consultation);
    }

    public async Task<ConsultationDto> Create(ConsultationDto dto)
    {
        if (!await _repository.Exists(dto.doctorId))
            throw new InvalidOperationException($"DoctorId {dto.doctorId} invalide");

        if (!await _repository.Exists(dto.patientId))
            throw new InvalidOperationException($"PatientId {dto.patientId} invalide");

        var consultation = ConsultationMapper.ToEntity(dto);

        var overlapping = (await _repository.GetFiltered(dto.doctorId, null, dto.Date, dto.Date))
                          .Any(c => c.hour == dto.hour);
        if (overlapping)
            throw new InvalidOperationException("Double-booking : ce médecin a déjà une consultation à cette date et heure.");

        await _repository.Add(consultation);
        return ConsultationMapper.ToDto(consultation);
    }

    public async Task<bool> Update(int id, ConsultationDto dto)
    {
        var consultation = ConsultationMapper.ToEntity(dto);
        if (id != consultation.id)
            return false;

        if (!await _repository.Exists(id))
            return false;

        await _repository.Update(consultation);
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        if (!await _repository.Exists(id))
            return false;

        var consultation = await _repository.GetById(id);
        if (consultation == null) return false;

        await _repository.Delete(id);
        return true;
    }

    public async Task<IEnumerable<ConsultationDto>> GetFiltered(int? doctorId, int? patientId,  DateTime? from, DateTime? to)
    {
        var consultations = await _repository.GetFiltered(doctorId, patientId, from, to);
        return consultations.Select(ConsultationMapper.ToDto);
    }

    public async Task<IEnumerable<OrdonanceDto>> GetOrdonnances(int consultationId)
    {
        var ordonnances = await _repository.GetOrdonnances(consultationId);
        return ordonnances.Select(OrdonanceMapper.ToDto);
    }
    public async Task<Ordonance> CreateOrdonnance(int consultationId, OrdonanceDto dto)
    {
        var ordonance = OrdonanceMapper.ToEntity(dto);
        var created = await _repository.CreateOrdonnance(consultationId, ordonance);
        return created;
    }
}
