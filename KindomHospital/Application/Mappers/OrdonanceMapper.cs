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
        notes = o.notes,
        lignes = o.ordonanceLignes?
        .Select(ToDto)
        .ToList() ?? new()
    };

    public static Ordonance ToEntity(OrdonanceDto dto) => new Ordonance
    {
        id = dto.id,
        doctorId = dto.doctorId,
        patientId = dto.patientId,
        consultationId = dto.consultationId,
        date = dto.date,
        notes = dto.notes,
        ordonanceLignes = dto.lignes?
        .Select(ToEntity)
        .ToList()
    };

    public static OrdonanceLigneDto ToDto(OrdonanceLigne l) => new OrdonanceLigneDto
    {
        id = l.id,
        ordonanceId = l.ordonanceId,
        medicamentId = l.medicamentId,
        dosage = l.dosage,
        frequency = l.frequency,
        duration = l.duration,
        instructions = l.instructions,
        quantity = l.quantity
    };

    public static OrdonanceLigne ToEntity(OrdonanceLigneDto dto) => new OrdonanceLigne
    {
        id = dto.id,
        ordonanceId = dto.ordonanceId,
        medicamentId = dto.medicamentId,
        dosage = dto.dosage,
        frequency = dto.frequency,
        duration = dto.duration,
        instructions = dto.instructions,
        quantity = dto.quantity
    };
}
