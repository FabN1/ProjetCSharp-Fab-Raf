using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Ordonance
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
    public int? consultationId { get; set; }
    [ForeignKey(nameof(consultationId))]
    public Consultation consultation { get; set; } = null!;
    [Required]
    public DateOnly date { get; set; }
    [MaxLength(255)]
    public string notes { get; set; } = string.Empty;
    public ICollection<OrdonanceLigne> ordonanceLignes { get; set; } = new List<OrdonanceLigne>();
}