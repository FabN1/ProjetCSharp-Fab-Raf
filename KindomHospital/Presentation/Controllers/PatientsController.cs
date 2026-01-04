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
    public async Task<ActionResult<Patient>> PostPatient(Patient patient)
    {
        var created = await _service.Create(patient);
        return CreatedAtAction(nameof(GetPatient), new { id = created.id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutPatient(int id, Patient patient)
    {
        if (id != patient.id) return BadRequest();

        var updated = await _service.Update(patient);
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
    public async Task<IActionResult> GetPatientConsultations(int id)
    {
        var consultations = await _service.GetConsultations(id);
        return Ok(consultations);
    }

    [HttpGet("{id}/ordonnances")]
    public async Task<IActionResult> GetPatientOrdonnances(int id)
    {
        var ordonnances = await _service.GetOrdonnances(id);
        return Ok(ordonnances);
    }
}
