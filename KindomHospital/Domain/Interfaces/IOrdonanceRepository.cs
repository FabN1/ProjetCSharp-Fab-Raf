using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface IOrdonanceRepository
{
    Task<List<Ordonance>> GetAll();
    Task<Ordonance?> GetById(int id);
    Task Add(Ordonance ordonance);
    Task Update(Ordonance ordonance);
    Task<bool> Exists(int id);
    Task<bool> Delete(int id);
    Task<List<Ordonance>> GetFiltered(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to);

    Task<bool> AttachConsultation(int id, int consultationId);
    Task<bool> DetachConsultation(int id);

    Task<List<OrdonanceLigne>> GetLignes(int ordonanceId);
    Task AddLignes(int ordonanceId, List<OrdonanceLigne> lignes);
    Task<bool> UpdateLigne(int ligneId, OrdonanceLigne ligne);
    Task<bool> DeleteLigne(int ligneId);
}
