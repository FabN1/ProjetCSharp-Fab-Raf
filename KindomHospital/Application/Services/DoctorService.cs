using KindomHospital.Application.DTOs;
using KindomHospital.Application.Mappers;
using KindomHospital.Domain.Entities;
using KindomHospital.Domain.Interfaces;

namespace KindomHospital.Application.Services;

public class DoctorService
{
    private readonly IDoctorRepository _repository;

    public DoctorService(IDoctorRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DoctorDto>> GetAll()
    {
        var doctors = await _repository.GetAll();
        return doctors.Select(DoctorMapper.ToDto).ToList();
    }

    public async Task<DoctorDto?> GetById(int id)
    {
        var doctor = await _repository.GetById(id);
        return doctor == null ? null : DoctorMapper.ToDto(doctor);
    }

    public async Task<int> Create(DoctorDto dto)
    {
        var doctor = DoctorMapper.ToEntity(dto);

        if (!await _repository.SpecialtyExists(doctor.SpecialtyId))
            throw new ArgumentException("SpecialtyId invalide");

        await _repository.Add(doctor);

        return doctor.id;
    }

    public async Task<bool> Update(DoctorDto dto)
    {
        var doctor = DoctorMapper.ToEntity(dto);

        if (!await _repository.Exists(doctor.id))
            return false;

        await _repository.Update(doctor);
        return true;
    }

    public async Task<SpecialtyDto?> GetSpecialty(int doctorId)
    {
        var doctor = await _repository.GetById(doctorId);
        if (doctor == null || doctor.Specialty == null) return null;

        return new SpecialtyDto
        {
            id = doctor.Specialty.id,
            Name = doctor.Specialty.Name
        };
    }

    public async Task<IEnumerable<ConsultationDto>> GetConsultations(int doctorId, DateTime? from, DateTime? to)
    {
        var consultations = await _repository.GetConsultations(doctorId, from, to);
        return consultations.Select(ConsultationMapper.ToDto);
    }

    public async Task<IEnumerable<PatientDto>> GetPatients(int doctorId)
    {
        var patients = await _repository.GetPatients(doctorId);
        return patients.Select(PatientMapper.ToDto);
    }

    public async Task<IEnumerable<OrdonanceDto>> GetOrdonnances(int doctorId, DateOnly? from, DateOnly? to)
    {
        var ordonnances = await _repository.GetOrdonnances(doctorId, from, to);
        return ordonnances.Select(OrdonanceMapper.ToDto);
    }

    public async Task<bool> ChangeSpecialty(int doctorId, int specialtyId)
    {
        var doctor = await _repository.GetById(doctorId);
        if (doctor == null || !await _repository.SpecialtyExists(specialtyId)) return false;

        doctor.SpecialtyId = specialtyId;
        await _repository.Update(doctor);
        return true;
    }
}
