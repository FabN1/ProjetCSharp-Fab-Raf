using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Doctor
{
    [Key]
    public int id { get; set; }
    [Required]
    public int SpecialtyId { get; set; }

    [ForeignKey(nameof(SpecialtyId))]
    public Specialty? Specialty { get; set; }

    [Required]
    [MaxLength(30)]
    public string lastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string firstName { get; set; } = string.Empty;

    public ICollection<Consultation> consultations { get; set; } = new List<Consultation>();
    public ICollection<Ordonance> ordonances { get; set; } = new List<Ordonance>();
}