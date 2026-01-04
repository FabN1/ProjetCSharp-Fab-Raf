using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class SpecialtyMapper
{
    public static SpecialtyDto ToDto(Specialty specialty) => new SpecialtyDto
    {
        id = specialty.id,
        Name = specialty.Name
    };
}
