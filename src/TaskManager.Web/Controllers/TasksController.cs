namespace TaskManager.Web.Controllers;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TaskManager.Application.Features.Tasks;
using TaskManager.Web.Mapping;
using TaskManager.Web.Models;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllMetadata()
    {
        var query = new GetAllTasksMetadataQuery();
        var result = await mediator.Send(query, this.HttpContext.RequestAborted);
        return this.Ok(result.Select(x => x.ToMetadataDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetTaskByIdQuery(id);
        var result = await mediator.Send(query, this.HttpContext.RequestAborted);
        return this.Ok(result.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] UpdateTaskRequest request)
    {
        var command = new CreateTaskCommand
        {
            Title = request.Title,
            Author = request.Author,
            Assignee = request.Assignee,
            Status = request.Status,
            Priority = request.Priority,
            ParentId = request.ParentId,
        };
        var result = await mediator.Send(command, this.HttpContext.RequestAborted);

        var linkToGetByIdEndpoint = this.Url.Action(nameof(this.GetById), new { id = result });
        return this.Created(linkToGetByIdEndpoint, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequest request)
    {
        var command = new UpdateTaskCommand
        {
            Id = id,
            Title = request.Title,
            Author = request.Author,
            Assignee = request.Assignee,
            Status = request.Status,
            Priority = request.Priority,
            ParentId = request.ParentId,
        };
        await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteTaskCommand(id);
        await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.NoContent();
    }

    [HttpPost("{id:guid}/relationship/{relatedToId:guid}")]
    public async Task<IActionResult> AddRelationship(Guid id, Guid relatedToId, [FromBody] AddRelationshipRequest request)
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = id,
            RelatedToId = relatedToId,
            Relationship = request.Relationship,
        };
        var result = await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.Created((string?)null, result.ToDto());
    }

    [HttpDelete("{id:guid}/relationship/{relatedToId:guid}")]
    public async Task<IActionResult> RemoveRelationship(Guid id, Guid relatedToId)
    {
        var command = new DeleteTaskRelationshipCommand
        {
            TaskId = id,
            RelatedToId = relatedToId,
        };
        await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.NoContent();
    }
}
