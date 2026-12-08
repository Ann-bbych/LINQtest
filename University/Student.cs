using System.ComponentModel.DataAnnotations;

namespace LINQtest.University;

public class students
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public string group_name { get; set; } = "";
}