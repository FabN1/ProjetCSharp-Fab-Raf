
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Médicament
{
    [Key]
    public int id { get; set; }
    [Required]
    [MaxLength(100)]
    public string name { get; set; } = string.Empty;
    [Required]
    [MaxLength(30)]
    public string dosageForm { get; set; } = string.Empty;
    [Required]
    [MaxLength(30)]
    public string strength { get; set; } = string.Empty;
    [Required]
    [MaxLength(20)]
    public string atcCode { get; set; } = string.Empty;

    public ICollection<OrdonanceLigne> OrdonanceLignes { get; set; } = new List<OrdonanceLigne>();
}
