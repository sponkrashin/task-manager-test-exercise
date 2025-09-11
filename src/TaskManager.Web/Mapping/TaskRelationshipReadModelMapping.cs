namespace TaskManager.Web.Mapping;

using TaskManager.Application.Models;
using TaskManager.Web.Models;

public static class TaskRelationshipReadModelMapping
{
    public static TaskRelationshipDto ToDto(this TaskRelationshipReadModel model)
    {
        if (model.Task is null || model.RelatedTo is null)
        {
            throw new ArgumentException("TaskRelationship entity Task and RelatedTo fields should not be null");
        }

        return new TaskRelationshipDto
        {
            RelatedTo = model.RelatedTo.ToMetadataDto(),
            Relationship = model.Relationship,
        };
    }
}
