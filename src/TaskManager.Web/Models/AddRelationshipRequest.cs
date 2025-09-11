namespace TaskManager.Web.Models;

public record AddRelationshipRequest
{
    public Guid TaskId { get; set; }
    public Guid RelatedToId { get; set; }
    public string Relationship { get; set; } = null!;
}
