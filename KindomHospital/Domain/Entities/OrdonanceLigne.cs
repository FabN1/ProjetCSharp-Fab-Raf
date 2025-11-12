using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class OrdonanceLigne
{
    [Key]
    public int id { get; set; }
    [Required]
    public int ordonanceId { get; set; }
    [ForeignKey(nameof(ordonanceId))]
    public Ordonance ordonance { get; set; } = null!;
    [Required]
    public int medicamentId { get; set; }
    [ForeignKey(nameof(medicamentId))]
    public Médicament médicament { get; set; } = null!;
    [Required]
    [MaxLength(50)]
    public string dosage { get; set; } = string.Empty;
    [Required]
    [MaxLength(50)]
    public string frequency { get; set; } = string.Empty;
    [Required]
    [MaxLength(30)]
    public string duration { get; set; } = string.Empty;
    [MaxLength(255)]
    public string? instructions { get; set; } = string.Empty;
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public int quantity { get; set; }
}