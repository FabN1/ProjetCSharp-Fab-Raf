using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class PatientMapper
{
    public static PatientDto ToDto(Patient patient) => new PatientDto
    {
        id = patient.id,
        FirstName = patient.firstName,
        LastName = patient.lastName,
        BirthDate = patient.birthDate
    };
}
