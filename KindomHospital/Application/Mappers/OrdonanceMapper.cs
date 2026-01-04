using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;

namespace KindomHospital.Application.Mappers;

public static class OrdonanceMapper
{
    public static OrdonanceDto ToDto(Ordonance o) => new OrdonanceDto
    {
        id = o.id,
        doctorId = o.doctorId,
        patientId = o.patientId,
        consultationId = o.consultationId,
        date = o.date,
        notes = o.notes
    };
}
