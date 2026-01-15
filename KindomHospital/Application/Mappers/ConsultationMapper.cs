using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class ConsultationMapper
{
    public static ConsultationDto ToDto(Consultation c) => new ConsultationDto
    {
        id = c.id,
        doctorId = c.doctorId,
        patientId = c.patientId,
        Date = c.Date,
        hour = c.hour,
        reason = c.reason
    };

    public static Consultation ToEntity(ConsultationDto dto) => new Consultation
    {
        id = dto.id,
        doctorId = dto.doctorId,
        patientId = dto.patientId,
        Date = dto.Date,
        hour = dto.hour,
        reason = dto.reason
    };
}
