namespace TaskManager.Web.Models;

using TaskManager.Core.Entities;

public record TaskMetadataDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string Assignee { get; set; } = null!;
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
}
