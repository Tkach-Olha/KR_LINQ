using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KR_LINQ.Models;

[Table("doctors")]
public class Doctor
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("specialty")]
    public string Specialty { get; set; } = null!;

    public List<Appointment> Appointments { get; set; } = new();
}

[Table("patients")]
public class Patient
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("birth_year")]
    public short BirthYear { get; set; }

    public List<Appointment> Appointments { get; set; } = new();
}

[Table("appointments")]
public class Appointment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("doctor_id")]
    public int DoctorId { get; set; }

    [Column("patient_id")]
    public int PatientId { get; set; }

    [Column("appointment_date")]
    public DateTime AppointmentDate { get; set; }

    [Column("cost")]
    public decimal? Cost { get; set; }

    [ForeignKey("DoctorId")]
    public Doctor Doctor { get; set; } = null!;

    [ForeignKey("PatientId")]
    public Patient Patient { get; set; } = null!;
}