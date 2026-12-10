using Microsoft.EntityFrameworkCore;
using WpfApp2.Models.Configurations;
using WpfApp2.Models.Domains;

namespace WpfApp2.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Rating> Ratings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            "Server=192.168.64.1,1433;Database=wpfDb;User Id=sa;Password=Promenada1!!;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new StudentConfiguration());
        modelBuilder.ApplyConfiguration(new RatingConfiguration());
        modelBuilder.ApplyConfiguration(new GroupConfiguration());
    }
}