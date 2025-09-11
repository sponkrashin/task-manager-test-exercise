namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskReadModel>;

internal class GetTaskByIdHandler(ITaskRepository repository) : IRequestHandler<GetTaskByIdQuery, TaskReadModel>
{
    public async Task<TaskReadModel> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException($"Task with Id {request.Id} is not found");
        }

        return new TaskReadModel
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
