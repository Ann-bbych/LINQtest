using System.ComponentModel.DataAnnotations;

namespace LINQtest.Clinic;

public class patients
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public short birth_year { get; set; }
}