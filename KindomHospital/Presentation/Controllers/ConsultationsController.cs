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
        [FromQuery] int? doctorId,
        [FromQuery] int? patientId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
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
    public async Task<ActionResult<ConsultationDto>> PostConsultation(ConsultationDto dto)
    {
        try
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetConsultation), new { id = created.id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutConsultation(int id, ConsultationDto dto)
    {
        if (!await _service.Update(id, dto))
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
    public async Task<ActionResult<IEnumerable<OrdonanceDto>>> GetOrdonnances(int id)
    {
        var ordonnances = await _service.GetOrdonnances(id);
        return Ok(ordonnances);
    }

    [HttpPost("{id}/ordonnances")]
    public async Task<ActionResult<OrdonanceDto>> CreateOrdonnance(int id, OrdonanceDto dto)
    {
        var created = await _service.CreateOrdonnance(id, dto);
        return CreatedAtAction(nameof(GetOrdonnances), new { id }, created);
    }
}
