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

    public static Médicament ToEntity(MedicamentDto dto) => new Médicament
    {
        id = dto.id,
        name = dto.name,
        dosageForm = dto.dosageForm,
        strength = dto.strength,
        atcCode = dto.atcCode
    };
}
