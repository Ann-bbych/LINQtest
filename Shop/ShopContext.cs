using Microsoft.EntityFrameworkCore;

namespace LINQtest.Shop;

public class ShopContext : DbContext
{
    public DbSet<customers> customers { get; set; }
    public DbSet<products> products { get; set; }
    public DbSet<orders> orders { get; set; }
    public DbSet<order_items> order_items { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(DbConnection.GetConnection("Shop"));
    }
}