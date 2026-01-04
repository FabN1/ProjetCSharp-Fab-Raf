namespace KindomHospital.Application.DTOs;

public class ConsultationDto
{
    public int id { get; set; }
    public int doctorId { get; set; }
    public string doctorName { get; set; } = string.Empty;
    public int patientId { get; set; }
    public string patientName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeOnly hour { get; set; }
    public string? reason { get; set; }
}
