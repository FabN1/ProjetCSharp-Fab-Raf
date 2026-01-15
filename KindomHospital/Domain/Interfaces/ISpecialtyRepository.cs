using KindomHospital.Domain.Entities;

namespace KindomHospital.Domain.Interfaces;

public interface ISpecialtyRepository
{
    Task<List<Specialty>> GetAll();
    Task<Specialty?> GetById(int id);
    Task<List<Doctor>> GetDoctors(int specialtyId);
}
