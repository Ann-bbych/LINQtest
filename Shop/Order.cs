using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LINQtest.Shop;

public class orders
{
    [Key]
    public int id { get; set; }
    public int customer_id { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime order_date { get; set; }
}