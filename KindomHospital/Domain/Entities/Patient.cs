using System.ComponentModel.DataAnnotations;

namespace KindomHospital.Domain.Entities;

public class Patient
{
    [Key]
    public int id { get; set; }
    [Required]
    [MaxLength(30)]
    public string firstName { get; set; } = string.Empty;
    [Required]
    [MaxLength(30)]
    public string lastName { get; set; } = string.Empty;
    [Required]

    public DateOnly birthDate { get; set; }


    public ICollection<Consultation> consultations { get; set; } = new List<Consultation>();
    public ICollection<Ordonance> ordonances { get; set; } = new List<Ordonance>();


}