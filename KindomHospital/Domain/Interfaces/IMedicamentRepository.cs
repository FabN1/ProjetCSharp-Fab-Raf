using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface IMedicamentRepository
{
    Task<List<Médicament>> GetAll();
    Task<Médicament?> GetById(int id);
    Task Add(Médicament medicament);
    Task<List<Ordonance>> GetOrdonnances(int medicamentId);
    Task<bool> Exists(Médicament medicament);
}
