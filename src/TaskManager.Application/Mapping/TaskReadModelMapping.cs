namespace TaskManager.Application.Mapping;

using TaskManager.Application.Models;
using TaskManager.Core.Entities;

public static class TaskReadModelMapping
{
    public static TaskReadModel ToReadModel(this TaskItem entity, bool includeObjects = false)
    {
        return new TaskReadModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Author = entity.Author,
            Assignee = entity.Assignee,
            Status = entity.Status,
            Priority = entity.Priority,
            Parent = includeObjects
                ? entity.Parent?.ToReadModel()
                : null,
            Subtasks = includeObjects
                ? entity.Subtasks.Select(x => x.ToReadModel()).ToArray()
                : [],
            RelatedTasks = includeObjects
                ? entity.RelatedTasks.Select(TaskRelationshipReadModelMapping.ToReadModel).ToArray()
                : [],
        };
    }
}
