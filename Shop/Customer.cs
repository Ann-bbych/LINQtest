using System.ComponentModel.DataAnnotations;

namespace LINQtest.Shop;

public class customers
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public string city { get; set; } = "";
}