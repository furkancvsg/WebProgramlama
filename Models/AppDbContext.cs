using Microsoft.EntityFrameworkCore;

namespace WebProgramlama.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Veri tabanındaki tablolarımız kanka
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
}