namespace TaskManager.Core.Entities;

public class TaskRelationship
{
    public TaskItem Task { get; set; } = null!;

    public TaskItem RelatedTo { get; set; } = null!;

    public required string Relationship { get; set; }
}
