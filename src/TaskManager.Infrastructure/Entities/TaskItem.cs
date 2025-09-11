namespace TaskManager.Infrastructure.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TaskManager.Core.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Assignee { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public Guid? ParentId { get; set; }

    public TaskItem? Parent { get; set; }

    public ICollection<TaskItem>? Subtasks { get; set; }

    public ICollection<TaskRelationship>? RelatedTasks { get; set; }
}

public class TaskEntityConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> entity)
    {
        entity.ToTable("task_item");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Title)
            .HasColumnName("title")
            .HasColumnType("varchar(250)");

        entity.Property(x => x.Author)
            .HasColumnName("author")
            .HasColumnType("varchar(100)");

        entity.Property(x => x.Assignee)
            .HasColumnName("assignee")
            .HasColumnType("varchar(100)");

        entity.Property(x => x.Status)
            .HasColumnName("status");

        entity.Property(x => x.Priority)
            .HasColumnName("priority");

        entity.HasOne(x => x.Parent)
            .WithMany(x => x.Subtasks)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
