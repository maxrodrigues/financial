using Financial.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Financial.Api.Data;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
    }
    
    public DbSet<Users> Users { get; set; }
    public DbSet<Account> Account { get; set; }
}