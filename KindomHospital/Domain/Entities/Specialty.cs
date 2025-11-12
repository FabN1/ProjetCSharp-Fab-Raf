using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Specialty
{
    [Key]
    public int id { get; set; }
    [Required]
    [MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Doctor> doctors { get; set; } = new List<Doctor>();

}