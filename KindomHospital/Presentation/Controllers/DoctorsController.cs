using Microsoft.AspNetCore.Mvc;
using KindomHospital.Application.Services;
using KindomHospital.Domain.Entities;
using KindomHospital.Application.DTOs;
using KindomHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/doctors")]
[ApiController]
public class DoctorsController : ControllerBase
{
    private readonly DoctorService _service;

    public DoctorsController(DoctorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetDoctors()
    {
        var doctors = await _service.GetAll();
        return Ok(doctors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DoctorDto>> GetById(int id)
    {
        var doctor = await _service.GetById(id);
        if (doctor == null)
        {
            return NotFound();
        }
        return Ok(doctor);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDto>> PostDoctor(DoctorDto dto)
    {
        var id = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutDoctor(int id, DoctorDto dto)
    {
        if (id != dto.id) return BadRequest();

        var updated = await _service.Update(dto);
        if (!updated) return NotFound();

        return NoContent();
    }

    [HttpGet("{id}/specialty")]
    public async Task<ActionResult<SpecialtyDto>> GetDoctorSpecialty(int id)
    {
        var specialty = await _service.GetSpecialty(id);
        return specialty == null ? NotFound() : Ok(specialty);
    }

    [HttpPut("{id}/specialty/{specialtyId}")]
    public async Task<IActionResult> ChangeDoctorSpecialty(int id, int specialtyId)
    {
        var ok = await _service.ChangeSpecialty(id, specialtyId);
        return ok ? NoContent() : NotFound();
    }

    [HttpGet("{id}/consultations")]
    public async Task<ActionResult<IEnumerable<ConsultationDto>>> GetDoctorConsultations(
    int id, DateTime? from, DateTime? to)
    {
        return Ok(await _service.GetConsultations(id, from, to));
    }

    [HttpGet("{id}/patients")]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetDoctorPatients(int id)
    {
        return Ok(await _service.GetPatients(id));
    }

    [HttpGet("{id}/ordonnances")]
    public async Task<ActionResult<IEnumerable<OrdonanceDto>>> GetDoctorOrdonnances(
        int id,
        DateOnly? from,
        DateOnly? to)
    {
        var ordonnances = await _service.GetOrdonnances(id, from, to);
        return Ok(ordonnances);
    }
}
