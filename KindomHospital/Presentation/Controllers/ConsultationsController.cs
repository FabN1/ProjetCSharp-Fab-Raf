using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Application.DTOs;
using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using KindomHospital.Infrastructure.Data;

[Route("api/consultations")]
[ApiController]
public class ConsultationsController : ControllerBase
{
    private readonly ConsultationService _service;

    public ConsultationsController(ConsultationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetConsultations(
        int? doctorId,
        int? patientId,
        DateTime? from,
        DateTime? to)
    {
        var result = await _service.GetFiltered(
            doctorId, patientId, from, to);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConsultationDto>> GetConsultation(int id)
    {
        var consultation = await _service.GetById(id);
        if (consultation == null) return NotFound();
        return Ok(consultation);
    }

    [HttpPost]
    public async Task<ActionResult<ConsultationDto>> PostConsultation(Consultation consultation)
    {
        try
        {
            var created = await _service.Create(consultation);
            return CreatedAtAction(nameof(GetConsultation), new { id = created.id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutConsultation(int id, Consultation consultation)
    {
        if (!await _service.Update(id, consultation))
            return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConsultation(int id)
    {
        if (!await _service.Delete(id))
            return NotFound();
        return NoContent();
    }

    [HttpGet("{id}/ordonnances")]
    public async Task<IActionResult> GetOrdonnances(int id)
    {
        var ordonnances = await _service.GetOrdonnances(id);
        return Ok(ordonnances);
    }

    [HttpPost("{id}/ordonnances")]
    public async Task<IActionResult> CreateOrdonnance(int id, Ordonance ordonnance)
    {
        var created = await _service.CreateOrdonnance(id, ordonnance);
        return CreatedAtAction(nameof(GetOrdonnances), new { id }, created);
    }
}
