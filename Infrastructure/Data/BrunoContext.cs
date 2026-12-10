using Microsoft.EntityFrameworkCore;
using Core.Entities;

namespace Infrastructure.Data;

public class BrunoContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Customers> Customers { get; set; }
    public DbSet<Vehicles> Vehicles { get; set; }

    
}
