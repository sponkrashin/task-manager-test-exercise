namespace TaskManager.Infrastructure.Mapping;

using TaskManager.Core.Entities;

public static class TaskItemMapping
{
    public static TaskItem ToModel(this Entities.TaskItem entity, bool includeNavigationProperties = false)
    {
        return new TaskItem
        {
            Id = entity.Id,
            Title = entity.Title,
            Author = entity.Author,
            Assignee = entity.Assignee,
            Status = entity.Status,
            Priority = entity.Priority,
            Parent = includeNavigationProperties
                ? entity.Parent?.ToModel()
                : null,
            Subtasks = includeNavigationProperties
                ? entity.Subtasks?.Select(x => x.ToModel()).ToArray() ?? []
                : [],
            RelatedTasks = includeNavigationProperties
                ? entity.RelatedTasks?.Select(TaskRelationshipMapping.ToModel).ToArray() ?? []
                : [],
        };
    }

    public static Entities.TaskItem ToEntity(this TaskItem task)
    {
        return new Entities.TaskItem
        {
            Id = task.Id,
            Title = task.Title,
            Author = task.Author,
            Assignee = task.Assignee,
            Status = task.Status,
            Priority = task.Priority,
            ParentId = task.Parent?.Id,
            Subtasks = task.Subtasks?.Select(ToEntity).ToArray() ?? [],
            RelatedTasks = task.RelatedTasks?.Select(TaskRelationshipMapping.ToEntity).ToArray() ?? [],
        };
    }
}
