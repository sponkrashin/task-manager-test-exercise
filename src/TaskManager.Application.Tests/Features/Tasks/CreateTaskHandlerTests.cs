namespace TaskManager.Application.Tests.Features.Tasks;

using FluentAssertions;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public class CreateTaskHandlerTests
{
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly CreateTaskHandler handler;

    public CreateTaskHandlerTests()
    {
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new CreateTaskHandler(this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task CreateTaskHandler_WhenTaskCreated_ShouldReturnId()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.Add(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>())).ReturnsAsync(
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                Author = "A",
                Assignee = "B",
                Status = TaskStatus.New,
                Priority = TaskPriority.Low,
            });

        var command = new CreateTaskCommand
        {
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid(),
        };

        var result = await this.handler.Handle(command, CancellationToken.None);
        result.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task CreateTaskHandler_WhenParentTaskDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var command = new CreateTaskCommand
        {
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
