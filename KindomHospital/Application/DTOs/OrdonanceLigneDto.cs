namespace KindomHospital.Application.DTOs;

public class OrdonanceLigneDto
{
    public int id { get; set; }
    public int ordonanceId { get; set; }
    public int medicamentId { get; set; }
    public string dosage { get; set; } = string.Empty;
    public string frequency { get; set; } = string.Empty;
    public string duration { get; set; } = string.Empty;
    public string? instructions { get; set; }
    public int quantity { get; set; }
}
