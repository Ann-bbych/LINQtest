using System.ComponentModel.DataAnnotations;

namespace LINQtest.Library;

public class loans
{
    [Key]
    public int id { get; set; }
    public int book_id { get; set; }
    public string reader { get; set; } = "";
    public DateOnly loan_date { get; set; }
    public DateOnly? return_date { get; set; }
}