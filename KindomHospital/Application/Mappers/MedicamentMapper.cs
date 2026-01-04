using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class MedicamentMapper
{
    public static MedicamentDto ToDto(Médicament m) => new MedicamentDto
    {
        id = m.id,
        name = m.name,
        dosageForm = m.dosageForm,
        strength = m.strength,
        atcCode = m.atcCode
    };
}
