namespace TaskManager.Infrastructure.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TaskRelationship
{
    public Guid TaskId { get; set; }
    public Guid RelatedToId { get; set; }
    public required string Relationship { get; set; }

    public TaskItem? Task { get; set; }

    public TaskItem? RelatedTo { get; set; }
}

public class TaskRelationshipEntityConfiguration : IEntityTypeConfiguration<TaskRelationship>
{
    public void Configure(EntityTypeBuilder<TaskRelationship> entity)
    {
        entity.ToTable("task_relationship");

        entity.HasKey(x => new { x.TaskId, x.RelatedToId });

        entity.Property(x => x.TaskId)
            .HasColumnName("task_id");

        entity.Property(x => x.RelatedToId)
            .HasColumnName("related_to_id");

        entity.Property(x => x.Relationship)
            .HasColumnName("relationship")
            .HasColumnType("varchar(100)");

        entity.HasOne(x => x.Task)
            .WithMany(x => x.RelatedTasks)
            .HasForeignKey(x => x.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(x => x.RelatedTo)
            .WithMany()
            .HasForeignKey(x => x.RelatedToId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
