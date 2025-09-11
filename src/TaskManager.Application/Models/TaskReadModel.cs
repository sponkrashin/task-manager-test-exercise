namespace TaskManager.Application.Models;

using TaskManager.Core.Entities;

public record TaskReadModel
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Assignee { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }

    public TaskReadModel? Parent { get; set; }
    public IEnumerable<TaskReadModel> Subtasks { get; set; } = [];
    public IEnumerable<TaskRelationshipReadModel> RelatedTasks { get; set; } = [];
}
