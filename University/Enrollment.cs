using System.ComponentModel.DataAnnotations;

namespace LINQtest.University;

public class enrollments
{
    [Key]
    public int id { get; set; }
    public int student_id { get; set; }
    public int course_id { get; set; }
    public short? grade { get; set; }
}