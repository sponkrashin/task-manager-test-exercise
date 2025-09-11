namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record GetAllTasksQuery : IRequest<IEnumerable<TaskReadModel>>;

internal class GetAllTasksHandler(ITaskRepository repository) : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskReadModel>>
{
    public async Task<IEnumerable<TaskReadModel>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await repository.GetAllAsync(cancellationToken);

        return tasks
            .Select(x => new TaskReadModel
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
