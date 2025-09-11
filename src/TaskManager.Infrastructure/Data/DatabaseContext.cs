namespace TaskManager.Infrastructure.Data;

using System.Reflection;

using Microsoft.EntityFrameworkCore;

using TaskManager.Core.Entities;

public class DatabaseContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) {}

    // Parameterless constructor for migrations
    public DatabaseContext() {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=task_manager;Username=postgres;Password=postgres");
        }
    }
}
