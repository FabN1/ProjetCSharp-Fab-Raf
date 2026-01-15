using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface IDoctorRepository
{
    Task<List<Doctor>> GetAll();
    Task<Doctor?> GetById(int id);
    Task Add(Doctor doctor);
    Task Update(Doctor doctor);
    Task<bool> Exists(int id);
    Task<bool> SpecialtyExists(int specialtyId);

    Task<List<Consultation>> GetConsultations(
        int doctorId, DateTime? from, DateTime? to);

    Task<List<Patient>> GetPatients(int doctorId);

    Task<List<Ordonance>> GetOrdonnances(
        int doctorId, DateOnly? from, DateOnly? to);
}
