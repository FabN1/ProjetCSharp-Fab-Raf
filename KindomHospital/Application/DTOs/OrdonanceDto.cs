namespace KindomHospital.Application.DTOs;

public class OrdonanceDto
{
    public int id { get; set; }
    public int doctorId { get; set; }
    public string doctorName { get; set; } = string.Empty;
    public int patientId { get; set; }
    public string patientName { get; set; } = string.Empty;
    public int? consultationId { get; set; }
    public DateOnly date { get; set; }
    public string notes { get; set; } = string.Empty;

    public List<OrdonanceLigneDto> lignes { get; set; } = new();
}
