namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record GetAllTasksQuery : IRequest<IEnumerable<TaskDto>>;

internal class GetAllTasksHandler(ITaskRepository repository) : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>>
{
    public async Task<IEnumerable<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await repository.GetAllAsync(cancellationToken);

        return tasks
            .Select(x => new TaskDto
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                Assignee = x.Assignee,
                Status = x.Status,
                Priority = x.Priority,
            })
            .ToList();
    }
}
