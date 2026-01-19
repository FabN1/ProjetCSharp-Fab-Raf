using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using Microsoft.EntityFrameworkCore;
using KindomHospital.Domain.Interfaces;
using KindomHospital.Infrastructure.Repositories;

namespace KindomHospital.Application.Services;

public class OrdonanceService
{
    private readonly IOrdonanceRepository _repository;
    private readonly IConsultationsRepository _consultationRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;

    public OrdonanceService(IOrdonanceRepository repository, IConsultationsRepository consultationRepository, IDoctorRepository doctorRepository, IPatientRepository patientRepository)
    {
        _repository = repository;
        _consultationRepository = consultationRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
    }

    public async Task<List<OrdonanceDto>> GetAll()
    => (await _repository.GetAll())
        .Select(OrdonanceMapper.ToDto)
        .ToList();

    public async Task<OrdonanceDto?> GetById(int id)
    {
        var o = await _repository.GetById(id);
        return o == null ? null : OrdonanceMapper.ToDto(o);
    }


    public async Task<OrdonanceDto> Create(OrdonanceDto dto)
    {
        var ordonance = OrdonanceMapper.ToEntity(dto);

        if (!await _doctorRepository.Exists(ordonance.doctorId))
            throw new InvalidOperationException($"DoctorId {ordonance.doctorId} invalide");

        if (!await _patientRepository.Exists(ordonance.patientId))
            throw new InvalidOperationException($"PatientId {ordonance.patientId} invalide");

        if (ordonance.ordonanceLignes == null || !ordonance.ordonanceLignes.Any())
            throw new InvalidOperationException("Ordonnance sans lignes");

        if (ordonance.consultationId.HasValue)
        {
            var consultation = await _consultationRepository.GetById(ordonance.consultationId.Value);
            if (consultation == null)
                throw new InvalidOperationException("ConsultationId invalide");

            if (consultation.doctorId != ordonance.doctorId)
                throw new InvalidOperationException("Médecin incohérent");

            if (consultation.patientId != ordonance.patientId)
                throw new InvalidOperationException("Patient incohérent");
        }

        await _repository.Add(ordonance);
        return OrdonanceMapper.ToDto(ordonance);
    }


    public async Task<bool> Update(int id, OrdonanceDto dto)
    {
        if (id != dto.id) return false;

        var existing = await _repository.GetById(id);
        if (existing == null) return false;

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

        await _repository.Update(existing);
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        return await _repository.Delete(id);
    }

    //à corriger ( utiliser repository )
    public async Task<IEnumerable<OrdonanceDto>> GetFiltered(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to)
    {
        var ordonances = await _repository.GetFiltered(
            doctorId, patientId, from, to);

        return ordonances.Select(OrdonanceMapper.ToDto);
    }

    public Task<bool> AttachConsultation(int id, int consultationId)
        => _repository.AttachConsultation(id, consultationId);

    public Task<bool> DetachConsultation(int id)
        => _repository.DetachConsultation(id);


    public async Task<List<OrdonanceLigneDto>> GetLignes(int ordonanceId)
        => (await _repository.GetLignes(ordonanceId))
            .Select(OrdonanceMapper.ToDto)
            .ToList();

    public async Task<OrdonanceLigneDto?> GetLigne(int ligneId)
    {
        var ligne = await _repository.GetLignes(0);
        var found = ligne.FirstOrDefault(l => l.id == ligneId);
        return found == null ? null : OrdonanceMapper.ToDto(found);
    }

    public Task AddLignes(int ordonanceId, List<OrdonanceLigneDto> lignesDto)
    {
        var lignes = lignesDto.Select(OrdonanceMapper.ToEntity).ToList();
        return _repository.AddLignes(ordonanceId, lignes);
    }

    public Task<bool> UpdateLigne(int ligneId, OrdonanceLigneDto dto)
        => _repository.UpdateLigne(ligneId, OrdonanceMapper.ToEntity(dto));

    public Task<bool> DeleteLigne(int ligneId)
        => _repository.DeleteLigne(ligneId);
}
