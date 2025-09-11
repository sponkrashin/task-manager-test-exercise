namespace TaskManager.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TaskManager.Core.Entities;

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
    }
}
