namespace TaskManager.Application.Models;

public record TaskRelationshipReadModel
{
    public required TaskReadModel Task { get; set; }
    public required TaskReadModel RelatedTo { get; set; }
    public required string Relationship { get; set; }
}
