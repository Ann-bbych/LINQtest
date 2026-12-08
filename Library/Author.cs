using System.ComponentModel.DataAnnotations;

namespace LINQtest.Library;

public class authors
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public string country { get; set; } = "";
}