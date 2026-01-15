using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface IConsultationsRepository
{
    Task<List<Consultation>> GetAll();
    Task<Consultation?> GetById(int id);
    Task Add(Consultation consultation);
    Task Update(Consultation consultation);
    Task<bool> Exists(int id);

    Task<bool> Delete(int id);

    Task<List<Consultation>> GetFiltered(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to);

    Task<List<Ordonance>> GetOrdonnances(int consultationId);
    Task<Ordonance> CreateOrdonnance(int consultationId, Ordonance ordonnance);
}
