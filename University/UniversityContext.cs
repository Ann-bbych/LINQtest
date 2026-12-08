using Microsoft.EntityFrameworkCore;

namespace LINQtest.University;

public class UniversityContext : DbContext
{
    public DbSet<students> students { get; set; }
    public DbSet<courses> courses { get; set; }
    public DbSet<enrollments> enrollments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(DbConnection.GetConnection("University"));
    }
}