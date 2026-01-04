using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Application.DTOs;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/specialties")]
[ApiController]
public class SpecialtiesController : ControllerBase
{
    private readonly SpecialtyService _service;

    public SpecialtiesController(SpecialtyService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SpecialtyDto>>> GetSpecialties()
    {
        var specialties = await _service.GetAll();
        return Ok(specialties);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SpecialtyDto>> GetSpecialty(int id)
    {
        var specialty = await _service.GetByIdAsync(id);
        if (specialty == null) return NotFound();
        return Ok(specialty);
    }

    [HttpGet("{id}/doctors")]
    public async Task<IActionResult> GetDoctorsBySpecialty(int id)
    {
        var doctors = await _service.GetDoctorsBySpecialty(id);
        return Ok(doctors);
    }
}
