using System.ComponentModel.DataAnnotations;

namespace LINQtest.Library;

public class books
{
    [Key]
    public int id { get; set; }
    public string title { get; set; } = "";
    public int author_id { get; set; }
    public short year { get; set; }
    public decimal price { get; set; }
    public string genre { get; set; } = "";
}