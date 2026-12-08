using System.ComponentModel.DataAnnotations;

namespace LINQtest.Shop;

public class order_items
{
    [Key]
    public int id { get; set; }
    public int order_id { get; set; }
    public int product_id { get; set; }
    public int qty { get; set; }
}