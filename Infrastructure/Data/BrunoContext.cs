using Core.Entities;
using Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class BrunoContext : DbContext
{
    public DbSet<Customers> Customers { get; set; }
    public DbSet<Vehicles> Vehicles { get; set; }

    // Avalonia has no DI container, so the context configures itself.
    // This is where the connection string lives: a SQLite file next to the app.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=bilregister.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomersConfiguration());
        // TODO (Yan): modelBuilder.ApplyConfiguration(new VehiclesConfiguration());
    }
}
