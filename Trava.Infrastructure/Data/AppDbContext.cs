using Microsoft.EntityFrameworkCore;
using Trava.Domain.Entities;

namespace Trava.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    //public DbSet<Product> Products => Set<Product>();
    public DbSet<Travel> Travel => Set<Travel>();
    public DbSet<ItinerarySection> ItinerarySection => Set<ItinerarySection>();
    public DbSet<ItineraryActivity> ItineraryActivity => Set<ItineraryActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all configurations automatically
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);

        // Apply the global filter to the MyEntity type
        modelBuilder.Entity<Travel>().HasQueryFilter(e => !e.IsDeleted);
    }
}
