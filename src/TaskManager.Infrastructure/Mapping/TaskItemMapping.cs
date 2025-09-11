namespace TaskManager.Infrastructure.Mapping;

using TaskManager.Core.Entities;

public static class TaskItemMapping
{
    public static TaskItem ToTaskItem(this Entities.TaskItem entity)
    {
        return new TaskItem
        {
            Id = entity.Id,
            Title = entity.Title,
            Author = entity.Author,
            Assignee = entity.Assignee,
            Status = entity.Status,
            Priority = entity.Priority,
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
        };
    }
}
