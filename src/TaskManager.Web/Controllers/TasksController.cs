namespace TaskManager.Web.Controllers;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Exceptions;

[ApiController]
[Route("api/tasks")]
public class TasksController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllTasksQuery();
        var result = await mediator.Send(query, this.HttpContext.RequestAborted);
        return this.Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var query = new GetTaskByIdQuery(id);
            var result = await mediator.Send(query, this.HttpContext.RequestAborted);
            return this.Ok(result);
        }
        catch (NotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateTaskCommand cmd)
    {
        var command = new CreateTaskCommand
        {
            Title = cmd.Title,
            Author = cmd.Author,
            Assignee = cmd.Assignee,
            Status = cmd.Status,
            Priority = cmd.Priority,
        };
        var result = await mediator.Send(command, this.HttpContext.RequestAborted);
        return this.Accepted(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskCommand cmd)
    {
        try
        {
            var command = new UpdateTaskCommand
            {
                Id = id,
                Title = cmd.Title,
                Author = cmd.Author,
                Assignee = cmd.Assignee,
                Status = cmd.Status,
                Priority = cmd.Priority,
            };
            await mediator.Send(command, this.HttpContext.RequestAborted);
            return this.Accepted();
        }
        catch (NotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var command = new DeleteTaskCommand(id);
            await mediator.Send(command, this.HttpContext.RequestAborted);
            return this.NoContent();
        }
        catch (NotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
    }
}
