namespace KindomHospital.Application.DTOs;

public class MedicamentDto
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public string dosageForm { get; set; } = string.Empty;
    public string strength { get; set; } = string.Empty;
    public string atcCode { get; set; } = string.Empty;
}
