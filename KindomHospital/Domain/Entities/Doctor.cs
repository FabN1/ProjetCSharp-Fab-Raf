using System.Numerics;

namespace KindomHospital.Domain.Entities;

public class Doctor
{
    public int id { get; set; }

    public string name { get; set; }

    public ICollection<Consultation> consultations { get; set; } = new List<Consultation>();
    public ICollection<Ordonance> ordonances { get; set; } = new List<Ordonance>();
}