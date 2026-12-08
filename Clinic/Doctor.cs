using System.ComponentModel.DataAnnotations;

namespace LINQtest.Clinic;

public class doctors
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public string specialty { get; set; } = "";
}