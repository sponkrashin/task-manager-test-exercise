namespace TaskManager.Web.Mapping;

using TaskManager.Application.Models;
using TaskManager.Web.Models;

public static class TaskDtoMapping
{
    public static TaskMetadataDto ToMetadataDto(this TaskReadModel model)
    {
        return new TaskMetadataDto
        {
            Id = model.Id,
            Title = model.Title,
            Author = model.Author,
            Assignee = model.Assignee,
            Status = model.Status,
            Priority = model.Priority,
        };
    }

    public static TaskDto ToDto(this TaskReadModel entity)
    {
        return new TaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Author = entity.Author,
            Assignee = entity.Assignee,
            Status = entity.Status,
            Priority = entity.Priority,
            Parent = entity.Parent?.ToMetadataDto(),
            Subtasks = entity.Subtasks.Select(ToMetadataDto).ToArray(),
            RelatedTasks = entity.RelatedTasks.Select(TaskRelationshipReadModelMapping.ToDto).ToArray(),
        };
    }
}
