using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Application.DTOs;
using KindomHospital.Domain.Entities;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/ordonnances")]
[ApiController]
public class OrdonancesController : ControllerBase
{
    private readonly OrdonanceService _service;

    public OrdonancesController(OrdonanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdonanceDto>>> GetOrdonances()
    {
        var ordonances = await _service.GetAll();
        return Ok(ordonances);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdonanceDto>> GetOrdonance(int id)
    {
        var ordonance = await _service.GetById(id);
        if (ordonance == null) return NotFound();
        return Ok(ordonance);
    }

    [HttpPost]
    public async Task<ActionResult<OrdonanceDto>> PostOrdonance(Ordonance ordonance)
    {
        try
        {
            var created = await _service.Create(ordonance);
            return CreatedAtAction(nameof(GetOrdonance), new { id = created.id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrdonance(int id, Ordonance ordonance)
    {
        if (!await _service.Update(id, ordonance))
            return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrdonance(int id)
    {
        if (!await _service.Delete(id))
            return NotFound();
        return NoContent();
    }

    [HttpPut("{id}/consultation/{consultationId}")]
    public async Task<IActionResult> AttachConsultation(int id, int consultationId)
    {
        return await _service.AttachConsultation(id, consultationId)
            ? NoContent()
            : NotFound();
    }


    [HttpDelete("{id}/consultation")]
    public async Task<IActionResult> DetachConsultation(int id)
    {
        return await _service.DetachConsultation(id)
            ? NoContent()
            : NotFound();
    }


    [HttpGet("{id}/lignes")]
    public async Task<IActionResult> GetLignes(int id)
    {
        return Ok(await _service.GetLignes(id));
    }

    [HttpPost("{id}/lignes")]
    public async Task<IActionResult> AddLignes(int id, List<OrdonanceLigne> lignes)
    {
        await _service.AddLignes(id, lignes);
        return Ok(lignes);
    }

    [HttpGet("{id}/lignes/{ligneId}")]
    public async Task<IActionResult> GetLigne(int ligneId)
    {
        var ligne = await _service.GetLignes(ligneId);
        return ligne == null ? NotFound() : Ok(ligne);
    }

    [HttpPut("{id}/lignes/{ligneId}")]
    public async Task<IActionResult> UpdateLigne(int ligneId, OrdonanceLigne ligne)
    {
        return await _service.UpdateLigne(ligneId, ligne)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{id}/lignes/{ligneId}")]
    public async Task<IActionResult> DeleteLigne(int ligneId)
    {
        return await _service.DeleteLigne(ligneId)
            ? NoContent()
            : NotFound();
    }

}
