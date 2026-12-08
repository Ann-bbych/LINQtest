using System.ComponentModel.DataAnnotations;

namespace LINQtest.University;

public class courses
{
    [Key]
    public int id { get; set; }
    public string title { get; set; } = "";
    public short credits { get; set; }
    public string teacher { get; set; } = "";
}