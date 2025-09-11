namespace TaskManager.Application.Tests.Features.Tasks;

using FluentValidation.TestHelper;

using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;

public class UpdateTaskCommandValidatorTests
{
    private readonly UpdateTaskCommendValidator validator = new();

    [Fact]
    public void UpdateTaskCommandValidator_ValidCommand_PassesValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateTaskCommandValidator_EmptyId_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.Empty,
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void UpdateTaskCommandValidator_EmptyTitle_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void UpdateTaskCommandValidator_EmptyAuthor_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Author);
    }

    [Fact]
    public void UpdateTaskCommandValidator_EmptyAssignee_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Assignee);
    }

    [Fact]
    public void UpdateTaskCommandValidator_InvalidStatus_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = (TaskStatus)999,
            Priority = TaskPriority.Low,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void UpdateTaskCommandValidator_InvalidPriority_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = (TaskPriority)999,
            ParentId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Priority);
    }

    [Fact]
    public void UpdateTaskCommandValidator_EmptyParentId_FailsValidation()
    {
        var command = new UpdateTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Author = "A",
            Assignee = "B",
            Status = TaskStatus.New,
            Priority = TaskPriority.Low,
            ParentId = Guid.Empty
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ParentId);
    }
}
