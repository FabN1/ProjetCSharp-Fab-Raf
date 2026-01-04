namespace KindomHospital.Application.DTOs;

public class PatientDto
{
    public int id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
}
