using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Application.DTOs;
using KindomHospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using KindomHospital.Infrastructure.Data;

[Route("api/medicaments")]
[ApiController]
public class MedicamentsController : ControllerBase
{
    private readonly MedicamentService _service;

    public MedicamentsController(MedicamentService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<MedicamentDto>>> GetMedicaments()
    {
        var medicaments = await _service.GetAll();
        return Ok(medicaments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MedicamentDto>> GetMedicament(int id)
    {
        var medicament = await _service.GetById(id);
        if (medicament == null) return NotFound();
        return Ok(medicament);
    }

    [HttpPost]
    public async Task<ActionResult<MedicamentDto>> PostMedicament(Médicament medicament)
    {
        try
        {
            var created = await _service.Create(medicament);
            return CreatedAtAction(nameof(GetMedicament), new { id = created.id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/ordonnances")]
    public async Task<IActionResult> GetOrdonnancesByMedicament(int id)
    {
        return Ok(await _service.GetOrdonnances(id));
    }
}
