namespace TaskManager.Infrastructure.Mapping;

using TaskManager.Core.Entities;

public static class TaskRelationshipMapping
{
    public static TaskRelationship ToModel(this Entities.TaskRelationship entity)
    {
        if (entity.Task is null || entity.RelatedTo is null)
        {
            throw new ArgumentException("TaskRelationship entity Task and RelatedTo fields should not be null");
        }

        return new TaskRelationship
        {
            Task = entity.Task.ToModel(),
            RelatedTo = entity.RelatedTo.ToModel(),
            Relationship = entity.Relationship,
        };
    }

    public static Entities.TaskRelationship ToEntity(this TaskRelationship taskRelationship)
    {
        return new Entities.TaskRelationship
        {
            TaskId = taskRelationship.Task.Id,
            RelatedToId = taskRelationship.RelatedTo.Id,
            Relationship = taskRelationship.Relationship,
        };
    }
}
