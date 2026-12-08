using Microsoft.EntityFrameworkCore;

namespace LINQtest.Library;

public class LibraryContext : DbContext
{
    public DbSet<authors> authors { get; set; }
    public DbSet<books> books { get; set; }
    public DbSet<loans> loans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(DbConnection.GetConnection("Library"));
    }
}