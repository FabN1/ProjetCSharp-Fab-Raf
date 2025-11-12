using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Consultation
{
    [Key]
    public int id { get; set; }
    [Required]
    public int doctorId { get; set; }
    [ForeignKey(nameof(doctorId))]
    public Doctor doctor { get; set; } = null!;
    [Required]
    public int patientId { get; set; }
    [ForeignKey(nameof(patientId))]
    public Patient patient { get; set; } = null!;
    [Required]
    public DateTime Date { get; set; }
    [Required]
    public TimeOnly hour { get; set; }
    [MaxLength(100)]
    public string? reason { get; set; } = string.Empty;

    public ICollection<Ordonance> ordonances { get; set; } = new List<Ordonance>();
}