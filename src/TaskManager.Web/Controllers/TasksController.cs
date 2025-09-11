namespace TaskManager.Web.Controllers;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using TaskManager.Application.Features.Tasks;
using TaskManager.Web.Models;

[ApiController]
[Route("api/tasks")]
public class TasksController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllTasksQuery();
        var result = await mediator.Send(query, this.HttpContext.RequestAborted);

        return this.Ok(result.Select(x => new TaskDto
        {
            Id = x.Id,
            Title = x.Title,
            Author = x.Author,
            Assignee = x.Assignee,
            Status = x.Status,
            Priority = x.Priority,
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetTaskByIdQuery(id);
        var result = await mediator.Send(query, this.HttpContext.RequestAborted);

        return this.Ok(new TaskDto
        {
            Id = result.Id,
            Title = result.Title,
            Author = result.Author,
            Assignee = result.Assignee,
            Status = result.Status,
            Priority = result.Priority,
        });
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
        };
        var result = await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.Accepted(result);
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
        };
        await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.Accepted();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteTaskCommand(id);
        await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.NoContent();
    }
}
