using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LINQtest.Clinic;

public class appointments
{
    [Key]
    public int id { get; set; }
    public int doctor_id { get; set; }
    public int patient_id { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime appointment_date { get; set; }

    public decimal? cost { get; set; }
}