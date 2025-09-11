namespace TaskManager.Web.Models;

public record AddRelationshipRequest
{
    public string Relationship { get; set; } = null!;
}
