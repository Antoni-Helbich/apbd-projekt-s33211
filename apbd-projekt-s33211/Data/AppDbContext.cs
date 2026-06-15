using apbd_projekt_s33211.Entities;

namespace apbd_projekt_s33211.Data;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    protected AppDbContext(){}

    public AppDbContext(DbContextOptions options) : base(options)
    {}

    public DbSet<User> Users { get; set; }
    
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}