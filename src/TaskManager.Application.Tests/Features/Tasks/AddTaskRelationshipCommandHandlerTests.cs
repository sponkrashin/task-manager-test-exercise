namespace TaskManager.Application.Tests.Features.Tasks;

using FluentAssertions;

using FluentValidation;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public class AddTaskRelationshipCommandHandlerTests
{
    private readonly Mock<ITaskRelationshipRepository> mockTaskRelationshipRepository;
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly AddTaskRelationshipCommandHandler handler;

    public AddTaskRelationshipCommandHandlerTests()
    {
        this.mockTaskRelationshipRepository = new Mock<ITaskRelationshipRepository>();
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new AddTaskRelationshipCommandHandler(this.mockTaskRelationshipRepository.Object, this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task AddTaskRelationshipCommandHandler_WhenRelationshipDoesNotExist_ShouldReturnReadModel()
    {
        var taskId = Guid.NewGuid();
        var relatedToId = Guid.NewGuid();

        this.mockTaskRelationshipRepository.Setup(r => r.Exists(taskId, relatedToId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        this.mockTaskRelationshipRepository.Setup(r => r.Add(taskId, relatedToId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskRelationship
            {
                Task = new TaskItem { Id = taskId, Title = "Test", Author = "A", Assignee = "B", Status = TaskStatus.New, Priority = TaskPriority.Low },
                RelatedTo = new TaskItem { Id = relatedToId, Title = "Related", Author = "C", Assignee = "D", Status = TaskStatus.New, Priority = TaskPriority.Low },
                Relationship = "parent",
            });

        this.mockTaskRepository.Setup(r => r.Exists(taskId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.Exists(relatedToId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var command = new AddTaskRelationshipCommand
        {
            TaskId = taskId,
            RelatedToId = relatedToId,
            Relationship = "parent",
        };

        var result = await this.handler.Handle(command, CancellationToken.None);
        result.Task.Id.Should().Be(command.TaskId);
        result.RelatedTo.Id.Should().Be(command.RelatedToId);
        result.Relationship.Should().Be("parent");
    }

    [Fact]
    public async Task AddTaskRelationshipCommandHandler_WhenRelationshipExists_ShouldThrowValidationException()
    {
        var taskId = Guid.NewGuid();
        var relatedToId = Guid.NewGuid();

        this.mockTaskRelationshipRepository.Setup(r => r.Exists(taskId, relatedToId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        this.mockTaskRepository.Setup(r => r.Exists(taskId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.Exists(relatedToId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var command = new AddTaskRelationshipCommand
        {
            TaskId = taskId,
            RelatedToId = relatedToId,
            Relationship = "parent",
        };

        await Assert.ThrowsAsync<ValidationException>(() => this.handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task AddTaskRelationshipCommandHandler_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        var taskId = Guid.NewGuid();
        var relatedToId = Guid.NewGuid();

        this.mockTaskRelationshipRepository.Setup(r => r.Exists(taskId, relatedToId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        this.mockTaskRepository.Setup(r => r.Exists(taskId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        this.mockTaskRepository.Setup(r => r.Exists(relatedToId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var command = new AddTaskRelationshipCommand
        {
            TaskId = taskId,
            RelatedToId = relatedToId,
            Relationship = "parent"
        };

        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(command, CancellationToken.None));
    }
}
