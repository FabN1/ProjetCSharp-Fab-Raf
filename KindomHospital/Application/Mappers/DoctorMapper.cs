using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class DoctorMapper
{
    public static DoctorDto ToDto(Doctor doctor) => new DoctorDto
    {
        id = doctor.id,
        FirstName = doctor.firstName,
        LastName = doctor.lastName,
        SpecialtyId = doctor.SpecialtyId
    };
}
