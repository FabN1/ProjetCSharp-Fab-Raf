using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/patients")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly PatientService _service;


    public PatientsController(PatientService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients()
    {
        var patients = await _service.GetAll();
        return Ok(patients);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PatientDto>> GetPatient(int id)
    {
        var patient = await _service.GetById(id);
        if (patient == null) return NotFound();
        return Ok(patient);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> PostPatient(PatientDto dto)
    {
        var created = await _service.Create(dto);
        return CreatedAtAction(nameof(GetPatient), new { id = created.id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutPatient(int id, PatientDto dto)
    {
        if (id != dto.id) return BadRequest();

        var updated = await _service.Update(dto);
        if (!updated) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        try
        {
            var deleted = await _service.Delete(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/consultations")]
    public async Task<ActionResult<IEnumerable<ConsultationDto>>> GetPatientConsultations(int id)
    {
        var consultations = await _service.GetConsultations(id);
        return Ok(consultations);
    }

    [HttpGet("{id}/ordonnances")]
    public async Task<ActionResult<IEnumerable<OrdonanceDto>>> GetPatientOrdonnances(int id)
    {
        var ordonnances = await _service.GetOrdonnances(id);
        return Ok(ordonnances);
    }
}
