using Microsoft.EntityFrameworkCore;

namespace LINQtest.Clinic;

public class ClinicContext : DbContext
{
    public DbSet<doctors> doctors { get; set; }
    public DbSet<patients> patients { get; set; }
    public DbSet<appointments> appointments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(DbConnection.GetConnection("Clinic"));
    }
}