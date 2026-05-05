using appWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace appWPF.Data;

public class AppDbContext : DbContext
{
    public DbSet<Salarie> Salaries => Set<Salarie>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Site> Sites => Set<Site>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var databaseDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(databaseDirectory);
        var databasePath = Path.Combine(databaseDirectory, "annuaire.db");

        optionsBuilder.UseSqlite($"Data Source={databasePath}"); //pour utilise SQLite avec le .db comme base de données
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Salarie>()
            .HasOne(s => s.Service)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Salarie>()
            .HasOne(s => s.Site)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);
    }
}
