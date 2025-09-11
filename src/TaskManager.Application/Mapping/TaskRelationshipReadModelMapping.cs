namespace TaskManager.Application.Mapping;

using TaskManager.Application.Models;
using TaskManager.Core.Entities;

public static class TaskRelationshipReadModelMapping
{
    public static TaskRelationshipReadModel ToReadModel(this TaskRelationship entity)
    {
        if (entity.Task is null || entity.RelatedTo is null)
        {
            throw new ArgumentException("TaskRelationship entity Task and RelatedTo fields should not be null");
        }

        return new TaskRelationshipReadModel
        {
            Task = entity.Task.ToReadModel(),
            RelatedTo = entity.RelatedTo.ToReadModel(),
            Relationship = entity.Relationship,
        };
    }
}
