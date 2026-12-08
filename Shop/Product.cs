using System.ComponentModel.DataAnnotations;

namespace LINQtest.Shop;

public class products
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = "";
    public string category { get; set; } = "";
    public decimal price { get; set; }
}