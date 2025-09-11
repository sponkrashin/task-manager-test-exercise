namespace TaskManager.Web.Models;

public record TaskRelationshipDto
{
    public TaskMetadataDto RelatedTo { get; set; } = null!;
    public string Relationship { get; set; } = null!;
}
