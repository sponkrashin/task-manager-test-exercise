namespace TaskManager.Application.Tests.Features.Tasks;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public class UpdateTaskHandlerTests
{
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly UpdateTaskHandler handler;

    public UpdateTaskHandlerTests()
    {
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new UpdateTaskHandler(this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task UpdateTaskHandler_WhenTaskDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid(),
        };
        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateTaskHandler_ShouldCallUpdate_WhenTaskExists()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.Update(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                Author = "A",
                Assignee = "B",
                Status = TaskStatus.New,
                Priority = TaskPriority.Low,
            });
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid(),
        };
        await this.handler.Handle(command, CancellationToken.None);
        this.mockTaskRepository.Verify(r => r.Update(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskHandler_WhenParentTaskDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid(),
        };
        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(command, CancellationToken.None));
    }
}
