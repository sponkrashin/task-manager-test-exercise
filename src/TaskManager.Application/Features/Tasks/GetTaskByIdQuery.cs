namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;
using TaskManager.Core.Exceptions;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskDto>;

internal class GetTaskByIdHandler(ITaskRepository repository) : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException($"Task with Id {request.Id} is not found");
        }

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Author = task.Author,
            Assignee = task.Assignee,
            Status = task.Status,
            Priority = task.Priority,
        };
    }
}
