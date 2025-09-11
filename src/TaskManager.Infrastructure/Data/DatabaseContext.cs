namespace TaskManager.Infrastructure.Data;

using System.Reflection;

using Microsoft.EntityFrameworkCore;

using TaskManager.Infrastructure.Entities;

public class DatabaseContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<TaskRelationship> TaskRelationships { get; set; }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
