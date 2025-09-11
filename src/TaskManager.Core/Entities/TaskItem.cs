namespace TaskManager.Core.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Assignee { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }

    public TaskItem? Parent { get; set; }

    public ICollection<TaskItem> Subtasks { get; set; } = [];

    public ICollection<TaskRelationship> RelatedTasks { get; set; } = [];
}
