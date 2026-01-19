using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface IPatientRepository
{
    Task<List<Patient>> GetAll();
    Task<Patient?> GetById(int id);
    Task Add(Patient patient);
    Task<bool> Update(Patient patient);
    Task<bool> Delete(int id);
    Task<bool> Exists(int id);
    Task<List<Consultation>> GetConsultations(int patientId);
    Task<List<Ordonance>> GetOrdonnances(int patientId);
}

